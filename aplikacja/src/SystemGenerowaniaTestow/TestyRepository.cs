using IBM.Data.Db2;

namespace SystemGenerowaniaTestow;

public sealed class TestyRepository
{
    private readonly Db _db;

    public TestyRepository(Db db)
    {
        _db = db;
    }

    public List<NauczycielItem> GetNauczyciele()
    {
        using var connection = _db.Open();
        using var command = Db.Command(connection, null, """
            SELECT n.id_uzytkownika, u.login, n.tytul
            FROM NAUCZYCIEL n JOIN UZYTKOWNIK u ON u.id_uzytkownika = n.id_uzytkownika
            ORDER BY u.login
            """);
        using var reader = command.ExecuteReader();
        var list = new List<NauczycielItem>();
        while (reader.Read())
        {
            list.Add(new NauczycielItem
            {
                Id = reader.GetInt32(0),
                Login = reader.GetString(1),
                Tytul = reader.GetString(2)
            });
        }
        return list;
    }

    public List<PytanieWyborItem> GetPytaniaDoWyboru()
    {
        using var connection = _db.Open();
        using var command = Db.Command(connection, null, """
            SELECT p.id_pytania, p.kod_przedmiotu, p.typ, SUBSTR(p.tresc, 1, 90)
            FROM PYTANIE p
            ORDER BY p.kod_przedmiotu, p.id_pytania
            """);
        using var reader = command.ExecuteReader();
        var list = new List<PytanieWyborItem>();
        while (reader.Read())
        {
            var typ = reader.GetString(2);
            var typOpis = typ switch
            {
                "JEDNOKROTNY" => "jednokrotny",
                "WIELOKROTNY" => "wielokrotny",
                "OTWARTY" => "otwarty",
                _ => typ
            };
            list.Add(new PytanieWyborItem
            {
                Id = reader.GetInt32(0),
                Tekst = $"{reader.GetString(1)} | {typOpis} | {reader.GetString(3).Replace("\r", " ").Replace("\n", " ")}"
            });
        }
        return list;
    }

    public List<TestListRow> SzukajTestow(int? idNauczyciela, int? opublikowany, string? fraza)
    {
        using var connection = _db.Open();
        var sql = """
            SELECT t.id_testu, t.kod, t.nazwa, u.login AS autor, t.czas_trwania_min, t.czy_opublikowany,
                   (SELECT COUNT(*) FROM PYTANIE_W_TESCIE w WHERE w.id_testu = t.id_testu) AS liczba_pytan,
                   COALESCE((SELECT SUM(w.punkty) FROM PYTANIE_W_TESCIE w WHERE w.id_testu = t.id_testu), 0) AS suma_punktow
            FROM TEST t
            JOIN UZYTKOWNIK u ON u.id_uzytkownika = t.id_nauczyciela
            WHERE 1 = 1
            """;
        var parameters = new List<object?>();
        if (idNauczyciela.HasValue)
        {
            sql += " AND t.id_nauczyciela = ?";
            parameters.Add(idNauczyciela.Value);
        }
        if (opublikowany.HasValue)
        {
            sql += " AND t.czy_opublikowany = ?";
            parameters.Add(opublikowany.Value);
        }
        if (!string.IsNullOrWhiteSpace(fraza))
        {
            sql += " AND (LOWER(t.kod) LIKE ? OR LOWER(t.nazwa) LIKE ?)";
            var pattern = "%" + fraza.Trim().ToLowerInvariant() + "%";
            parameters.Add(pattern);
            parameters.Add(pattern);
        }
        sql += " ORDER BY t.kod";

        using var command = Db.Command(connection, null, sql, parameters.ToArray());
        using var reader = command.ExecuteReader();
        var list = new List<TestListRow>();
        while (reader.Read())
        {
            list.Add(new TestListRow
            {
                Id = reader.GetInt32(0),
                Kod = reader.GetString(1),
                Nazwa = reader.GetString(2),
                Autor = reader.GetString(3),
                CzasTrwaniaMin = Db.GetShort(reader, 4),
                Opublikowany = Db.GetBool(reader, 5),
                LiczbaPytan = Convert.ToInt32(reader.GetValue(6)),
                SumaPunktow = Db.GetDecimal(reader, 7)
            });
        }
        return list;
    }

    public List<TestPytanieRow> GetPytaniaTestu(int idTestu)
    {
        using var connection = _db.Open();
        using var command = Db.Command(connection, null, """
            SELECT w.kolejnosc, pr.nazwa AS przedmiot, SUBSTR(p.tresc, 1, 140) AS tresc,
                   p.typ, p.poziom_trudnosci, w.punkty, w.czas_na_pytanie_s
            FROM PYTANIE_W_TESCIE w
            JOIN PYTANIE p ON p.id_pytania = w.id_pytania
            JOIN PRZEDMIOT pr ON pr.kod_przedmiotu = p.kod_przedmiotu
            WHERE w.id_testu = ?
            ORDER BY w.kolejnosc
            """, idTestu);
        using var reader = command.ExecuteReader();
        var list = new List<TestPytanieRow>();
        while (reader.Read())
        {
            list.Add(new TestPytanieRow
            {
                Kolejnosc = Db.GetShort(reader, 0),
                Przedmiot = reader.GetString(1),
                Tresc = reader.GetString(2).Replace("\r", " ").Replace("\n", " "),
                Typ = reader.GetString(3),
                Poziom = Db.GetShort(reader, 4),
                Punkty = Db.GetDecimal(reader, 5),
                CzasNaPytanieS = Db.GetNullableInt(reader, 6)
            });
        }
        return list;
    }

    public TestEditModel? GetTest(int idTestu)
    {
        using var connection = _db.Open();
        TestEditModel? model = null;
        using (var command = Db.Command(connection, null,
            "SELECT id_nauczyciela, kod, nazwa, czas_trwania_min, czy_opublikowany FROM TEST WHERE id_testu = ?", idTestu))
        using (var reader = command.ExecuteReader())
        {
            if (reader.Read())
            {
                model = new TestEditModel
                {
                    Id = idTestu,
                    IdNauczyciela = reader.GetInt32(0),
                    Kod = reader.GetString(1),
                    Nazwa = reader.GetString(2),
                    CzasTrwaniaMin = Db.GetShort(reader, 3)
                };
            }
        }
        if (model is null)
        {
            return null;
        }

        using (var command = Db.Command(connection, null,
            "SELECT id_pytania FROM PYTANIE_W_TESCIE WHERE id_testu = ? ORDER BY kolejnosc", idTestu))
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                model.PytaniaIds.Add(reader.GetInt32(0));
            }
        }
        return model;
    }

    public int DodajTest(TestEditModel model)
    {
        if (model.PytaniaIds.Count == 0)
        {
            throw new InvalidOperationException("Test musi zawierać co najmniej jedno pytanie.");
        }

        using var connection = _db.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            using (var command = Db.Command(connection, transaction, """
                INSERT INTO TEST (id_nauczyciela, kod, nazwa, czas_trwania_min, czy_opublikowany)
                VALUES (?, ?, ?, ?, 0)
                """, model.IdNauczyciela, model.Kod.Trim(), model.Nazwa.Trim(), model.CzasTrwaniaMin))
            {
                command.ExecuteNonQuery();
            }

            int idTestu;
            using (var idCommand = Db.Command(connection, transaction, "SELECT MAX(id_testu) FROM TEST"))
            {
                idTestu = Convert.ToInt32(idCommand.ExecuteScalar());
            }

            InsertTestQuestions(connection, transaction, idTestu, model.PytaniaIds);
            transaction.Commit();
            return idTestu;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void EdytujTest(TestEditModel model)
    {
        if (!model.Id.HasValue)
        {
            throw new ArgumentException("Brak identyfikatora edytowanego testu.");
        }
        if (model.PytaniaIds.Count == 0)
        {
            throw new InvalidOperationException("Test musi zawierać co najmniej jedno pytanie.");
        }

        using var connection = _db.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            using (var command = Db.Command(connection, transaction,
                "SELECT czy_opublikowany FROM TEST WHERE id_testu = ?", model.Id.Value))
            {
                var value = command.ExecuteScalar();
                if (value is not null && Convert.ToInt32(value) == 1)
                {
                    throw new InvalidOperationException(
                        "Opublikowanego testu nie można edytować. Najpierw cofnij publikację (jeżeli test nie ma podejść).");
                }
            }

            using (var command = Db.Command(connection, transaction, """
                UPDATE TEST
                SET id_nauczyciela = ?, kod = ?, nazwa = ?, czas_trwania_min = ?
                WHERE id_testu = ?
                """, model.IdNauczyciela, model.Kod.Trim(), model.Nazwa.Trim(), model.CzasTrwaniaMin, model.Id.Value))
            {
                command.ExecuteNonQuery();
            }

            using (var command = Db.Command(connection, transaction, "DELETE FROM PYTANIE_W_TESCIE WHERE id_testu = ?", model.Id.Value))
            {
                command.ExecuteNonQuery();
            }

            InsertTestQuestions(connection, transaction, model.Id.Value, model.PytaniaIds);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void UsunTest(int idTestu)
    {
        using var connection = _db.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            using (var command = Db.Command(connection, transaction,
                "SELECT COUNT(*) FROM PODEJSCIE WHERE id_testu = ?", idTestu))
            {
                var count = Convert.ToInt32(command.ExecuteScalar());
                if (count > 0)
                {
                    throw new InvalidOperationException(
                        "Nie można usunąć testu, który ma podejścia studentów. Można go cofnąć z publikacji.");
                }
            }

            using (var command = Db.Command(connection, transaction, "DELETE FROM TEST WHERE id_testu = ?", idTestu))
            {
                command.ExecuteNonQuery();
            }
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void PrzelaczPublikacje(int idTestu)
    {
        using var connection = _db.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            int published;
            using (var command = Db.Command(connection, transaction,
                "SELECT czy_opublikowany FROM TEST WHERE id_testu = ?", idTestu))
            {
                var value = command.ExecuteScalar();
                if (value is null)
                {
                    throw new InvalidOperationException("Test nie istnieje.");
                }
                published = Convert.ToInt32(value);
            }

            if (published == 1)
            {
                using var attemptsCommand = Db.Command(connection, transaction,
                    "SELECT COUNT(*) FROM PODEJSCIE WHERE id_testu = ?", idTestu);
                var attempts = Convert.ToInt32(attemptsCommand.ExecuteScalar());
                if (attempts > 0)
                {
                    throw new InvalidOperationException(
                        "Nie można cofnąć publikacji testu, który ma podejścia studentów.");
                }
            }
            else
            {
                using var questionsCommand = Db.Command(connection, transaction,
                    "SELECT COUNT(*) FROM PYTANIE_W_TESCIE WHERE id_testu = ?", idTestu);
                var questions = Convert.ToInt32(questionsCommand.ExecuteScalar());
                if (questions == 0)
                {
                    throw new InvalidOperationException("Nie można opublikować testu bez pytań.");
                }
            }

            using (var command = Db.Command(connection, transaction,
                "UPDATE TEST SET czy_opublikowany = ? WHERE id_testu = ?", 1 - published, idTestu))
            {
                command.ExecuteNonQuery();
            }
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static void InsertTestQuestions(DB2Connection connection, DB2Transaction transaction, int idTestu, List<int> pytaniaIds)
    {
        short order = 0;
        foreach (var idPytania in pytaniaIds)
        {
            order++;
            using var command = Db.Command(connection, transaction, """
                INSERT INTO PYTANIE_W_TESCIE (id_testu, id_pytania, kolejnosc, punkty, czas_na_pytanie_s)
                SELECT ?, p.id_pytania, ?, p.punktacja, 300
                FROM PYTANIE p
                WHERE p.id_pytania = ?
                """, idTestu, order, idPytania);
            command.ExecuteNonQuery();
        }
    }
}
