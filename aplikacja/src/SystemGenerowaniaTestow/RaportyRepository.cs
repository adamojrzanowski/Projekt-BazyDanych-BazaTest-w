using System.Data;

namespace SystemGenerowaniaTestow;

public sealed class TestDoRaportu
{
    public int Id { get; init; }
    public string Kod { get; init; } = string.Empty;
    public string Nazwa { get; init; } = string.Empty;
    public string Opis => $"{Kod} — {Nazwa}";
    public override string ToString() => Opis;
}

public sealed class GrupaDoRaportu
{
    public int Id { get; init; }
    public string Kod { get; init; } = string.Empty;
    public string Opis { get; init; } = string.Empty;
    public override string ToString() => Opis;
}

public sealed class TestNaglowek
{
    public string Kod { get; init; } = string.Empty;
    public string Nazwa { get; init; } = string.Empty;
    public string Autor { get; init; } = string.Empty;
    public short CzasTrwaniaMin { get; init; }
    public string Status { get; init; } = string.Empty;
    public int LiczbaPytan { get; init; }
    public decimal SumaPunktow { get; init; }
}

public sealed class RaportyRepository
{
    private readonly Db _db;

    public RaportyRepository(Db db)
    {
        _db = db;
    }

    public List<TestDoRaportu> GetTesty()
    {
        using var connection = _db.Open();
        using var command = Db.Command(connection, null,
            "SELECT id_testu, kod, nazwa FROM TEST ORDER BY kod");
        using var reader = command.ExecuteReader();
        var list = new List<TestDoRaportu>();
        while (reader.Read())
        {
            list.Add(new TestDoRaportu
            {
                Id = reader.GetInt32(0),
                Kod = reader.GetString(1),
                Nazwa = reader.GetString(2)
            });
        }
        return list;
    }

    public List<GrupaDoRaportu> GetGrupy()
    {
        using var connection = _db.Open();
        using var command = Db.Command(connection, null,
            "SELECT id_grupy, kod_grupy, rok_akademicki, semestr FROM GRUPA ORDER BY kod_grupy");
        using var reader = command.ExecuteReader();
        var list = new List<GrupaDoRaportu>();
        while (reader.Read())
        {
            var kod = reader.GetString(1);
            var rok = reader.GetString(2);
            var sem = Db.GetShort(reader, 3);
            list.Add(new GrupaDoRaportu
            {
                Id = reader.GetInt32(0),
                Kod = kod,
                Opis = $"{kod} (sem. {sem}, {rok})"
            });
        }
        return list;
    }

    public string GetPrzedmiotNazwa(string kodPrzedmiotu)
    {
        using var connection = _db.Open();
        using var command = Db.Command(connection, null,
            "SELECT nazwa FROM PRZEDMIOT WHERE kod_przedmiotu = ?", kodPrzedmiotu);
        return Convert.ToString(command.ExecuteScalar()) ?? kodPrzedmiotu;
    }

    public TestNaglowek GetTestNaglowek(int idTestu)
    {
        using var connection = _db.Open();
        using var command = Db.Command(connection, null, """
            SELECT t.kod, t.nazwa, u.login AS autor, t.czas_trwania_min,
                   CASE WHEN t.czy_opublikowany = 1 THEN 'Opublikowany' ELSE 'Roboczy' END AS status,
                   COUNT(w.id_pytania) AS liczba_pytan,
                   COALESCE(SUM(w.punkty), 0) AS suma_punktow
            FROM TEST t
            JOIN UZYTKOWNIK u ON u.id_uzytkownika = t.id_nauczyciela
            LEFT JOIN PYTANIE_W_TESCIE w ON w.id_testu = t.id_testu
            WHERE t.id_testu = ?
            GROUP BY t.kod, t.nazwa, u.login, t.czas_trwania_min, t.czy_opublikowany
            """, idTestu);
        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            throw new InvalidOperationException("Nie znaleziono testu o podanym identyfikatorze.");
        }
        return new TestNaglowek
        {
            Kod = reader.GetString(0),
            Nazwa = reader.GetString(1),
            Autor = reader.GetString(2),
            CzasTrwaniaMin = Db.GetShort(reader, 3),
            Status = reader.GetString(4),
            LiczbaPytan = Convert.ToInt32(reader.GetValue(5)),
            SumaPunktow = Db.GetDecimal(reader, 6)
        };
    }

    public DataTable KatalogPytan(string kodPrzedmiotu, string? typ)
    {
        var sql = """
            SELECT pr.nazwa AS "Przedmiot",
                   COALESCE(k.nazwa, '(brak kategorii)') AS "Kategoria",
                   SUBSTR(p.tresc, 1, 220) AS "Tresc",
                   CASE p.typ
                       WHEN 'JEDNOKROTNY' THEN 'Jednokrotny'
                       WHEN 'WIELOKROTNY' THEN 'Wielokrotny'
                       ELSE 'Otwarty'
                   END AS "TypOpis",
                   p.poziom_trudnosci AS "Poziom",
                   p.punktacja AS "Punkty",
                   COALESCE((
                       SELECT LISTAGG(t.nazwa, ', ') WITHIN GROUP (ORDER BY t.nazwa)
                       FROM PYTANIE_TAG pt JOIN TAG t ON t.id_tagu = pt.id_tagu
                       WHERE pt.id_pytania = p.id_pytania
                   ), '') AS "Tagi",
                   (SELECT COUNT(*) FROM ODPOWIEDZ o WHERE o.id_pytania = p.id_pytania) AS "LiczbaOdpowiedzi"
            FROM PYTANIE p
            JOIN PRZEDMIOT pr ON pr.kod_przedmiotu = p.kod_przedmiotu
            LEFT JOIN KATEGORIA k ON k.id_kategorii = p.id_kategorii
            WHERE p.kod_przedmiotu = ?
            """;
        var parameters = new List<object?> { kodPrzedmiotu };
        if (!string.IsNullOrWhiteSpace(typ))
        {
            sql += " AND p.typ = ?";
            parameters.Add(typ);
        }
        sql += " ORDER BY CASE WHEN k.id_kategorii IS NULL THEN 1 ELSE 0 END, k.kolejnosc, p.id_pytania";
        return QueryTable(sql, parameters.ToArray());
    }

    public DataTable PytaniaWKategoriach(string kodPrzedmiotu, short minimalnyPoziom)
    {
        var sql = """
            SELECT COALESCE(k.nazwa, '(brak kategorii)') AS "Kategoria",
                   ROW_NUMBER() OVER (
                       PARTITION BY COALESCE(k.nazwa, '(brak kategorii)')
                       ORDER BY p.id_pytania
                   ) AS "Lp",
                   SUBSTR(p.tresc, 1, 200) AS "Tresc",
                   CASE p.typ
                       WHEN 'JEDNOKROTNY' THEN 'Jednokrotny'
                       WHEN 'WIELOKROTNY' THEN 'Wielokrotny'
                       ELSE 'Otwarty'
                   END AS "TypOpis",
                   p.poziom_trudnosci AS "Poziom",
                   p.punktacja AS "Punkty",
                   COALESCE((
                       SELECT LISTAGG(t.nazwa, ', ') WITHIN GROUP (ORDER BY t.nazwa)
                       FROM PYTANIE_TAG pt JOIN TAG t ON t.id_tagu = pt.id_tagu
                       WHERE pt.id_pytania = p.id_pytania
                   ), '') AS "Tagi"
            FROM PYTANIE p
            LEFT JOIN KATEGORIA k ON k.id_kategorii = p.id_kategorii
            WHERE p.kod_przedmiotu = ? AND p.poziom_trudnosci >= ?
            ORDER BY CASE WHEN k.id_kategorii IS NULL THEN 1 ELSE 0 END, k.kolejnosc, p.id_pytania
            """;
        return QueryTable(sql, kodPrzedmiotu, minimalnyPoziom);
    }

    public DataTable WynikiGrup(int idTestu, int? idGrupy)
    {
        var sql = """
            SELECT g.kod_grupy AS "Grupa",
                   COUNT(*) AS "Podejscia",
                   CAST(AVG(p.wynik_procent) AS DECIMAL(5, 2)) AS "SredniWynik",
                   CAST(MIN(p.wynik_procent) AS DECIMAL(5, 2)) AS "MinWynik",
                   CAST(MAX(p.wynik_procent) AS DECIMAL(5, 2)) AS "MaxWynik",
                   SUM(CASE WHEN p.wynik_procent >= 50 THEN 1 ELSE 0 END) AS "Zdane",
                   CAST(CAST(100 AS DECFLOAT) * SUM(CASE WHEN p.wynik_procent >= 50 THEN 1 ELSE 0 END) / COUNT(*) AS DECIMAL(5, 1)) AS "Zdawalnosc"
            FROM GRUPA g
            JOIN STUDENT s ON s.id_grupy = g.id_grupy
            JOIN PODEJSCIE p ON p.id_studenta = s.id_uzytkownika
            WHERE p.id_testu = ? AND p.status = 'ZAKONCZONE' AND p.wynik_procent IS NOT NULL
            """;
        var parameters = new List<object?> { idTestu };
        if (idGrupy.HasValue)
        {
            sql += " AND g.id_grupy = ?";
            parameters.Add(idGrupy.Value);
        }
        sql += " GROUP BY g.id_grupy, g.kod_grupy ORDER BY g.kod_grupy";
        return QueryTable(sql, parameters.ToArray());
    }

    public DataTable KartaTestuPytania(int idTestu, string? typ)
    {
        var sql = """
            SELECT w.kolejnosc AS "Lp",
                   SUBSTR(p.tresc, 1, 260) AS "Tresc",
                   COALESCE((
                       SELECT LISTAGG(
                           CASE o.kolejnosc
                               WHEN 1 THEN 'A) '
                               WHEN 2 THEN 'B) '
                               WHEN 3 THEN 'C) '
                               WHEN 4 THEN 'D) '
                               ELSE '?) '
                           END || RTRIM(SUBSTR(o.tresc, 1, 120)) ||
                           CASE WHEN o.czy_poprawna = 1 THEN ' (poprawna)' ELSE '' END,
                           CHR(10)
                       ) WITHIN GROUP (ORDER BY o.kolejnosc)
                       FROM ODPOWIEDZ o WHERE o.id_pytania = p.id_pytania
                   ), '— pytanie otwarte —') AS "Odpowiedzi",
                   CASE p.typ
                       WHEN 'JEDNOKROTNY' THEN 'Jednokrotny'
                       WHEN 'WIELOKROTNY' THEN 'Wielokrotny'
                       ELSE 'Otwarty'
                   END AS "TypOpis",
                   w.punkty AS "Punkty",
                   w.czas_na_pytanie_s AS "Czas"
            FROM PYTANIE_W_TESCIE w
            JOIN PYTANIE p ON p.id_pytania = w.id_pytania
            WHERE w.id_testu = ?
            """;
        var parameters = new List<object?> { idTestu };
        if (!string.IsNullOrWhiteSpace(typ))
        {
            sql += " AND p.typ = ?";
            parameters.Add(typ);
        }
        sql += " ORDER BY w.kolejnosc";

        var raw = QueryTable(sql, parameters.ToArray());
        var result = new DataTable("Karta");
        result.Columns.Add("Lp", typeof(int));
        result.Columns.Add("Pytanie", typeof(string));
        result.Columns.Add("TypOpis", typeof(string));
        result.Columns.Add("Punkty", typeof(decimal));
        result.Columns.Add("Czas", typeof(string));
        foreach (DataRow row in raw.Rows)
        {
            var tresc = Convert.ToString(row["Tresc"]) ?? string.Empty;
            var odpowiedzi = Convert.ToString(row["Odpowiedzi"]) ?? string.Empty;
            var czas = row["Czas"] == DBNull.Value ? "—" : $"{row["Czas"]} s";
            result.Rows.Add(
                Convert.ToInt32(row["Lp"]),
                tresc + "\n" + odpowiedzi,
                Convert.ToString(row["TypOpis"]),
                Convert.ToDecimal(row["Punkty"]),
                czas);
        }
        return result;
    }

    private DataTable QueryTable(string sql, params object?[] parameters)
    {
        using var connection = _db.Open();
        using var command = Db.Command(connection, null, sql, parameters);
        using var reader = command.ExecuteReader();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }
}
