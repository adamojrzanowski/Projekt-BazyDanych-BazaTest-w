using System.Text;
using IBM.Data.Db2;

Console.OutputEncoding = new UTF8Encoding(false);

string? file = null;
string? connectionString = Environment.GetEnvironmentVariable("DB2_CONNECTION");
bool quiet = false;
bool ignoreErrors = false;
string? txMode = null;

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--file":
        case "-f":
            file = args[++i];
            break;
        case "--conn":
        case "-c":
            connectionString = args[++i];
            break;
        case "--quiet":
        case "-q":
            quiet = true;
            break;
        case "--ignore-errors":
            ignoreErrors = true;
            break;
        case "--tx":
            txMode = args[++i].ToLowerInvariant();
            if (txMode != "commit" && txMode != "rollback")
            {
                Console.Error.WriteLine("--tx przyjmuje wartosc commit albo rollback");
                return 2;
            }
            break;
        default:
            Console.Error.WriteLine($"Nieznany argument: {args[i]}");
            return 2;
    }
}

if (string.IsNullOrWhiteSpace(file))
{
    Console.Error.WriteLine("Uzycie: SqlRunner --file <skrypt.sql> [--conn <connection-string>] [--quiet]");
    return 2;
}

if (string.IsNullOrWhiteSpace(connectionString))
{
    connectionString = "Server=127.0.0.1:25000;Database=BANKTEST;UID=admin;PWD=admin;";
}

if (!File.Exists(file))
{
    Console.Error.WriteLine($"Brak pliku: {file}");
    return 2;
}

var script = File.ReadAllText(file, Encoding.UTF8);
var statements = SqlScriptSplitter.Split(script);

if (!quiet)
{
    Console.WriteLine($"Plik: {Path.GetFileName(file)} | instrukcji: {statements.Count}");
}

await using var connection = new DB2Connection(connectionString);
try
{
    connection.Open();
}
catch (Exception ex)
{
    Console.Error.WriteLine($"BLAD polaczenia: {ex.Message}");
    return 3;
}

DB2Transaction? transaction = txMode is null ? null : connection.BeginTransaction();

int number = 0;
foreach (var statement in statements)
{
    number++;
    var preview = FirstLine(statement, 100);
    try
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = statement;
        command.CommandTimeout = 180;

        await using var reader = await command.ExecuteReaderAsync();
        int resultSet = 0;
        do
        {
            if (reader.FieldCount > 0)
            {
                resultSet++;
                if (!quiet)
                {
                    Console.WriteLine();
                    Console.WriteLine($"--- [{number}] WYNIK {resultSet}: {preview}");
                }
                PrintResultSet(reader);
            }
            else if (!quiet)
            {
                Console.WriteLine($"[{number}] OK ({reader.RecordsAffected} wierszy): {preview}");
            }
        } while (await reader.NextResultAsync());
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine();
        Console.Error.WriteLine($"!!! BLAD w instrukcji [{number}]: {preview}");
        Console.Error.WriteLine(ex.Message);
        if (ex.InnerException is not null)
        {
            Console.Error.WriteLine($"--- przyczyna: {ex.InnerException.Message}");
        }
        if (transaction is not null)
        {
            transaction.Rollback();
            transaction = null;
        }
        if (!ignoreErrors)
        {
            return 1;
        }
    }
}

if (transaction is not null)
{
    if (txMode == "commit")
    {
        transaction.Commit();
    }
    else
    {
        transaction.Rollback();
    }
    transaction.Dispose();
    transaction = null;
    if (!quiet)
    {
        Console.WriteLine($"Transakcja: {txMode!.ToUpperInvariant()}.");
    }
}

if (!quiet)
{
    Console.WriteLine();
    Console.WriteLine($"Zakonczono: {statements.Count} instrukcji.");
}
return 0;

static string FirstLine(string text, int max)
{
    var line = text.Replace("\r", " ").Replace("\n", " ").Trim();
    while (line.Contains("  ", StringComparison.Ordinal))
    {
        line = line.Replace("  ", " ", StringComparison.Ordinal);
    }
    return line.Length <= max ? line : line[..max] + "...";
}

static void PrintResultSet(System.Data.Common.DbDataReader reader)
{
    var columns = new string[reader.FieldCount];
    for (int i = 0; i < reader.FieldCount; i++)
    {
        columns[i] = reader.GetName(i);
    }
    Console.WriteLine(string.Join(" | ", columns));
    Console.WriteLine(string.Join("-+-", columns.Select(c => new string('-', Math.Min(Math.Max(c.Length, 4), 24)))));

    int rows = 0;
    while (reader.Read())
    {
        rows++;
        var values = new string[reader.FieldCount];
        for (int i = 0; i < reader.FieldCount; i++)
        {
            if (reader.IsDBNull(i))
            {
                values[i] = "NULL";
            }
            else
            {
                var value = reader.GetValue(i);
                values[i] = value switch
                {
                    DateTime dt when dt.TimeOfDay == TimeSpan.Zero => dt.ToString("yyyy-MM-dd"),
                    DateTime dt => dt.ToString("yyyy-MM-dd HH:mm:ss"),
                    decimal dec => dec.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture),
                    double dbl => dbl.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture),
                    _ => value.ToString() ?? string.Empty
                };
                values[i] = values[i].Replace("\r", " ").Replace("\n", " ");
            }
        }
        Console.WriteLine(string.Join(" | ", values));
    }
    Console.WriteLine($"({rows} wierszy)");
}

internal static class SqlScriptSplitter
{
    public static List<string> Split(string script)
    {
        script = script.Replace("\r\n", "\n").Replace('\r', '\n');
        var statements = new List<string>();
        var sb = new StringBuilder();
        string terminator = ";";
        int i = 0;
        bool atLineStart = true;

        while (i < script.Length)
        {
            // Dyrektywa CLP: --#SET TERMINATOR x (rozpoznawana na poczatku linii, gdy bufor jest pusty)
            if (atLineStart && sb.ToString().Trim().Length == 0 && IsDirectiveAt(script, i, out string? newTerminator, out int afterDirective))
            {
                sb.Clear();
                terminator = newTerminator!;
                i = afterDirective;
                atLineStart = true;
                continue;
            }

            if (atLineStart && sb.ToString().Trim().Length == 0 && string.CompareOrdinal(script, i, "--#SET TERMINATOR", 0, 17) == 0)
            {
                int lineEnd = script.IndexOf('\n', i);
                if (lineEnd < 0) lineEnd = script.Length;
                var directive = script[(i + 17)..lineEnd].Trim();
                if (directive.Length > 0)
                {
                    terminator = directive;
                }
                sb.Clear();
                i = lineEnd < script.Length ? lineEnd + 1 : script.Length;
                atLineStart = true;
                continue;
            }

            // Terminator
            if (string.CompareOrdinal(script, i, terminator, 0, terminator.Length) == 0)
            {
                var stmt = sb.ToString().Trim();
                if (stmt.Length > 0)
                {
                    statements.Add(stmt);
                }
                sb.Clear();
                i += terminator.Length;
                atLineStart = false;
                continue;
            }

            char c = script[i];

            // Komentarz liniowy
            if (c == '-' && i + 1 < script.Length && script[i + 1] == '-')
            {
                int lineEnd = script.IndexOf('\n', i);
                if (lineEnd < 0)
                {
                    i = script.Length;
                }
                else
                {
                    sb.Append('\n');
                    i = lineEnd + 1;
                    atLineStart = true;
                }
                continue;
            }

            // Komentarz blokowy
            if (c == '/' && i + 1 < script.Length && script[i + 1] == '*')
            {
                int end = script.IndexOf("*/", i + 2, StringComparison.Ordinal);
                if (end < 0)
                {
                    i = script.Length;
                }
                else
                {
                    sb.Append(' ');
                    i = end + 2;
                }
                atLineStart = false;
                continue;
            }

            // Napis w apostrofach
            if (c == '\'')
            {
                sb.Append(c);
                i++;
                while (i < script.Length)
                {
                    sb.Append(script[i]);
                    if (script[i] == '\'')
                    {
                        if (i + 1 < script.Length && script[i + 1] == '\'')
                        {
                            sb.Append(script[i + 1]);
                            i += 2;
                            continue;
                        }
                        i++;
                        break;
                    }
                    i++;
                }
                atLineStart = false;
                continue;
            }

            // Identyfikator w cudzyslowie
            if (c == '"')
            {
                sb.Append(c);
                i++;
                while (i < script.Length)
                {
                    sb.Append(script[i]);
                    if (script[i] == '"')
                    {
                        if (i + 1 < script.Length && script[i + 1] == '"')
                        {
                            sb.Append(script[i + 1]);
                            i += 2;
                            continue;
                        }
                        i++;
                        break;
                    }
                    i++;
                }
                atLineStart = false;
                continue;
            }

            sb.Append(c);
            if (c == '\n')
            {
                atLineStart = true;
            }
            else if (!char.IsWhiteSpace(c))
            {
                atLineStart = false;
            }
            i++;
        }

        var last = sb.ToString().Trim();
        if (last.Length > 0)
        {
            statements.Add(last);
        }
        return statements;
    }

    private static bool IsDirectiveAt(string script, int index, out string? terminator, out int after)
    {
        terminator = null;
        after = index;
        const string prefix = "--#SET TERMINATOR";
        if (string.CompareOrdinal(script, index, prefix, 0, prefix.Length) != 0)
        {
            return false;
        }
        int lineEnd = script.IndexOf('\n', index);
        if (lineEnd < 0) lineEnd = script.Length;
        var value = script[(index + prefix.Length)..lineEnd].Trim();
        if (value.Length == 0)
        {
            return false;
        }
        terminator = value;
        after = lineEnd < script.Length ? lineEnd + 1 : script.Length;
        return true;
    }
}
