using IBM.Data.Db2;

namespace SystemGenerowaniaTestow;

public sealed class Db
{
    public string ConnectionString { get; }

    public Db(string connectionString)
    {
        ConnectionString = connectionString;
    }

    public DB2Connection Open()
    {
        var connection = new DB2Connection(ConnectionString);
        connection.Open();
        return connection;
    }

    public static DB2Command Command(DB2Connection connection, DB2Transaction? transaction, string sql, params object?[] parameters)
    {
        var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        for (int i = 0; i < parameters.Length; i++)
        {
            var parameter = new DB2Parameter
            {
                ParameterName = "p" + (i + 1),
                Value = parameters[i] ?? DBNull.Value
            };
            command.Parameters.Add(parameter);
        }
        return command;
    }

    public static string? GetNullableString(DB2DataReader reader, int ordinal)
        => reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

    public static int? GetNullableInt(DB2DataReader reader, int ordinal)
        => reader.IsDBNull(ordinal) ? null : Convert.ToInt32(reader.GetValue(ordinal));

    public static short GetShort(DB2DataReader reader, int ordinal)
        => Convert.ToInt16(reader.GetValue(ordinal));

    public static short? GetNullableShort(DB2DataReader reader, int ordinal)
        => reader.IsDBNull(ordinal) ? null : Convert.ToInt16(reader.GetValue(ordinal));

    public static decimal GetDecimal(DB2DataReader reader, int ordinal)
        => Convert.ToDecimal(reader.GetValue(ordinal));

    public static decimal? GetNullableDecimal(DB2DataReader reader, int ordinal)
        => reader.IsDBNull(ordinal) ? null : Convert.ToDecimal(reader.GetValue(ordinal));

    public static bool GetBool(DB2DataReader reader, int ordinal)
        => !reader.IsDBNull(ordinal) && Convert.ToInt32(reader.GetValue(ordinal)) == 1;
}
