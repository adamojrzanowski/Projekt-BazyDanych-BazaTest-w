using IBM.Data.Db2;

namespace SystemGenerowaniaTestow;

public sealed class PytaniaRepository
{
    private readonly Db _db;

    public PytaniaRepository(Db db)
    {
        _db = db;
    }

    public List<PrzedmiotItem> GetPrzedmioty()
    {
        using var connection = _db.Open();
        using var command = Db.Command(connection, null,
            "SELECT kod_przedmiotu, nazwa FROM PRZEDMIOT ORDER BY nazwa");
        using var reader = command.ExecuteReader();
        var list = new List<PrzedmiotItem>();
        while (reader.Read())
        {
            list.Add(new PrzedmiotItem
            {
                Kod = reader.GetString(0),
                Nazwa = reader.GetString(1)
            });
        }
        return list;
    }

    public List<KategoriaItem> GetKategorie(string? kodPrzedmiotu)
    {
        using var connection = _db.Open();
        var sql = "SELECT id_kategorii, kod_przedmiotu, nazwa FROM KATEGORIA ";
        DB2Command command;
        if (string.IsNullOrWhiteSpace(kodPrzedmiotu))
        {
            command = Db.Command(connection, null, sql + "ORDER BY kod_przedmiotu, kolejnosc, nazwa");
        }
        else
        {
            command = Db.Command(connection, null,
                sql + "WHERE kod_przedmiotu = ? ORDER BY kolejnosc, nazwa", kodPrzedmiotu);
        }
        using (command)
        using (var reader = command.ExecuteReader())
        {
            var list = new List<KategoriaItem>();
            while (reader.Read())
            {
                list.Add(new KategoriaItem
                {
                    Id = reader.GetInt32(0),
                    KodPrzedmiotu = reader.GetString(1),
                    Nazwa = reader.GetString(2)
                });
            }
            return list;
        }
    }

    public List<TagItem> GetTagi()
    {
        using var connection = _db.Open();
        using var command = Db.Command(connection, null, "SELECT id_tagu, nazwa FROM TAG ORDER BY nazwa");
        using var reader = command.ExecuteReader();
        var list = new List<TagItem>();
        while (reader.Read())
        {
            list.Add(new TagItem { Id = reader.GetInt32(0), Nazwa = reader.GetString(1) });
        }
        return list;
    }

    public List<PytanieListRow> SzukajPytan(
        string? kodPrzedmiotu, int? idKategorii, string? typ, short? poziom, int? idTagu, string? fraza)
    {
        using var connection = _db.Open();
        var sql = """
            SELECT p.id_pytania,
                   pr.nazwa AS przedmiot,
                   COALESCE(k.nazwa, '(brak kategorii)') AS kategoria,
                   SUBSTR(p.tresc, 1, 180) AS tresc,
                   p.typ,
                   p.poziom_trudnosci,
                   p.punktacja,
                   COALESCE((
                       SELECT LISTAGG(t.nazwa, ', ') WITHIN GROUP (ORDER BY t.nazwa)
                       FROM PYTANIE_TAG pt JOIN TAG t ON t.id_tagu = pt.id_tagu
                       WHERE pt.id_pytania = p.id_pytania
                   ), '') AS tagi,
                   (SELECT COUNT(*) FROM ODPOWIEDZ o WHERE o.id_pytania = p.id_pytania) AS liczba_odp
            FROM PYTANIE p
            JOIN PRZEDMIOT pr ON pr.kod_przedmiotu = p.kod_przedmiotu
            LEFT JOIN KATEGORIA k ON k.id_kategorii = p.id_kategorii
            WHERE 1 = 1
            """;
        var parameters = new List<object?>();
        if (!string.IsNullOrWhiteSpace(kodPrzedmiotu))
        {
            sql += " AND p.kod_przedmiotu = ?";
            parameters.Add(kodPrzedmiotu);
        }
        if (idKategorii.HasValue)
        {
            sql += " AND p.id_kategorii = ?";
            parameters.Add(idKategorii.Value);
        }
        if (!string.IsNullOrWhiteSpace(typ))
        {
            sql += " AND p.typ = ?";
            parameters.Add(typ);
        }
        if (poziom.HasValue)
        {
            sql += " AND p.poziom_trudnosci = ?";
            parameters.Add(poziom.Value);
        }
        if (idTagu.HasValue)
        {
            sql += " AND EXISTS (SELECT 1 FROM PYTANIE_TAG pt WHERE pt.id_pytania = p.id_pytania AND pt.id_tagu = ?)";
            parameters.Add(idTagu.Value);
        }
        if (!string.IsNullOrWhiteSpace(fraza))
        {
            sql += " AND LOWER(CAST(p.tresc AS VARCHAR(2000))) LIKE ?";
            parameters.Add("%" + fraza.Trim().ToLowerInvariant() + "%");
        }
        sql += " ORDER BY pr.nazwa, p.id_pytania";

        using var command = Db.Command(connection, null, sql, parameters.ToArray());
        using var reader = command.ExecuteReader();
        var list = new List<PytanieListRow>();
        while (reader.Read())
        {
            list.Add(new PytanieListRow
            {
                Id = reader.GetInt32(0),
                Przedmiot = reader.GetString(1),
                Kategoria = reader.GetString(2),
                Tresc = reader.GetString(3).Replace("\r", " ").Replace("\n", " "),
                Typ = reader.GetString(4),
                Poziom = Db.GetShort(reader, 5),
                Punktacja = Db.GetDecimal(reader, 6),
                Tagi = reader.GetString(7),
                LiczbaOdpowiedzi = Convert.ToInt32(reader.GetValue(8))
            });
        }
        return list;
    }

    public List<OdpowiedzRow> GetOdpowiedzi(int idPytania)
    {
        using var connection = _db.Open();
        using var command = Db.Command(connection, null,
            "SELECT id_odpowiedzi, kolejnosc, tresc, czy_poprawna FROM ODPOWIEDZ WHERE id_pytania = ? ORDER BY kolejnosc",
            idPytania);
        using var reader = command.ExecuteReader();
        var list = new List<OdpowiedzRow>();
        while (reader.Read())
        {
            list.Add(new OdpowiedzRow
            {
                Id = reader.GetInt32(0),
                Kolejnosc = Db.GetShort(reader, 1),
                Tresc = reader.GetString(2),
                Poprawna = Db.GetBool(reader, 3)
            });
        }
        return list;
    }

    public PytanieEditModel? GetPytanie(int idPytania)
    {
        using var connection = _db.Open();
        PytanieEditModel? model = null;
        using (var command = Db.Command(connection, null,
            "SELECT kod_przedmiotu, id_kategorii, tresc, typ, poziom_trudnosci, punktacja FROM PYTANIE WHERE id_pytania = ?",
            idPytania))
        using (var reader = command.ExecuteReader())
        {
            if (reader.Read())
            {
                model = new PytanieEditModel
                {
                    Id = idPytania,
                    KodPrzedmiotu = reader.GetString(0),
                    IdKategorii = Db.GetNullableInt(reader, 1),
                    Tresc = reader.GetString(2),
                    Typ = reader.GetString(3),
                    Poziom = Db.GetShort(reader, 4),
                    Punktacja = Db.GetDecimal(reader, 5)
                };
            }
        }
        if (model is null)
        {
            return null;
        }

        model.Odpowiedzi = GetOdpowiedzi(idPytania)
            .Select(o => new OdpowiedzEdit { Tresc = o.Tresc, Poprawna = o.Poprawna })
            .ToList();

        using (var command = Db.Command(connection, null,
            "SELECT id_tagu FROM PYTANIE_TAG WHERE id_pytania = ?", idPytania))
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                model.TagiIds.Add(reader.GetInt32(0));
            }
        }
        return model;
    }

    public int DodajPytanie(PytanieEditModel model)
    {
        using var connection = _db.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            var id = InsertQuestion(connection, transaction, model);
            InsertChildren(connection, transaction, id, model);
            transaction.Commit();
            return id;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void EdytujPytanie(PytanieEditModel model)
    {
        if (!model.Id.HasValue)
        {
            throw new ArgumentException("Brak identyfikatora edytowanego pytania.");
        }

        using var connection = _db.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            string oldTyp;
            using (var command = Db.Command(connection, transaction, "SELECT typ FROM PYTANIE WHERE id_pytania = ?", model.Id.Value))
            {
                oldTyp = Convert.ToString(command.ExecuteScalar()) ?? string.Empty;
            }

            var oldAnswers = new List<(string Tresc, bool Poprawna)>();
            using (var command = Db.Command(connection, transaction,
                "SELECT tresc, czy_poprawna FROM ODPOWIEDZ WHERE id_pytania = ? ORDER BY kolejnosc", model.Id.Value))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    oldAnswers.Add((reader.GetString(0).Trim(), Db.GetBool(reader, 1)));
                }
            }

            var oldTags = new HashSet<int>();
            using (var command = Db.Command(connection, transaction, "SELECT id_tagu FROM PYTANIE_TAG WHERE id_pytania = ?", model.Id.Value))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    oldTags.Add(reader.GetInt32(0));
                }
            }

            var newAnswers = model.Odpowiedzi
                .Select(a => (a.Tresc.Trim(), a.Poprawna))
                .ToList();
            var newTags = model.TagiIds.Distinct().ToHashSet();
            bool answersChanged = oldTyp != model.Typ || !oldAnswers.SequenceEqual(newAnswers);
            bool tagsChanged = !oldTags.SetEquals(newTags);

            using (var command = Db.Command(connection, transaction, """
                UPDATE PYTANIE
                SET kod_przedmiotu = ?, id_kategorii = ?, tresc = ?, typ = ?, poziom_trudnosci = ?, punktacja = ?
                WHERE id_pytania = ?
                """, model.KodPrzedmiotu, model.IdKategorii, model.Tresc, model.Typ, model.Poziom, model.Punktacja, model.Id.Value))
            {
                command.ExecuteNonQuery();
            }

            if (answersChanged)
            {
                using var deleteCommand = Db.Command(connection, transaction, "DELETE FROM ODPOWIEDZ WHERE id_pytania = ?", model.Id.Value);
                deleteCommand.ExecuteNonQuery();
                InsertAnswers(connection, transaction, model.Id.Value, model);
            }

            if (tagsChanged)
            {
                using var deleteCommand = Db.Command(connection, transaction, "DELETE FROM PYTANIE_TAG WHERE id_pytania = ?", model.Id.Value);
                deleteCommand.ExecuteNonQuery();
                InsertTags(connection, transaction, model.Id.Value, model);
            }

            transaction.Commit();
        }
        catch (DB2Exception ex) when (ex.Message.Contains("SQL0532") || ex.Message.Contains("23503"))
        {
            transaction.Rollback();
            throw new InvalidOperationException(
                "Nie można wymienić odpowiedzi pytania, które ma już odpowiedzi studentów. " +
                "Zmień tylko treść lub punktację albo pozostaw odpowiedzi bez zmian.", ex);
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void UsunPytanie(int idPytania)
    {
        using var connection = _db.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            using (var command = Db.Command(connection, transaction,
                "SELECT COUNT(*) FROM ODPOWIEDZ_STUDENTA WHERE id_pytania = ?", idPytania))
            {
                var count = Convert.ToInt32(command.ExecuteScalar());
                if (count > 0)
                {
                    throw new InvalidOperationException(
                        "Nie można usunąć pytania, które ma już odpowiedzi studentów.");
                }
            }

            using (var command = Db.Command(connection, transaction, """
                SELECT COUNT(*)
                FROM PYTANIE_W_TESCIE w JOIN TEST t ON t.id_testu = w.id_testu
                WHERE w.id_pytania = ? AND t.czy_opublikowany = 1
                """, idPytania))
            {
                var count = Convert.ToInt32(command.ExecuteScalar());
                if (count > 0)
                {
                    throw new InvalidOperationException(
                        "Nie można usunąć pytania z opublikowanego testu. Najpierw usuń je z testu lub cofnij publikację.");
                }
            }

            foreach (var sql in new[]
            {
                "DELETE FROM PYTANIE_W_TESCIE WHERE id_pytania = ?",
                "DELETE FROM ODPOWIEDZ WHERE id_pytania = ?",
                "DELETE FROM PYTANIE_TAG WHERE id_pytania = ?",
                "DELETE FROM PYTANIE WHERE id_pytania = ?"
            })
            {
                using var command = Db.Command(connection, transaction, sql, idPytania);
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

    private static int InsertQuestion(DB2Connection connection, DB2Transaction transaction, PytanieEditModel model)
    {
        using (var command = Db.Command(connection, transaction, """
            INSERT INTO PYTANIE (kod_przedmiotu, id_kategorii, tresc, typ, poziom_trudnosci, punktacja)
            VALUES (?, ?, ?, ?, ?, ?)
            """, model.KodPrzedmiotu, model.IdKategorii, model.Tresc, model.Typ, model.Poziom, model.Punktacja))
        {
            command.ExecuteNonQuery();
        }

        using var idCommand = Db.Command(connection, transaction, "SELECT MAX(id_pytania) FROM PYTANIE");
        return Convert.ToInt32(idCommand.ExecuteScalar());
    }

    private static void InsertChildren(DB2Connection connection, DB2Transaction transaction, int idPytania, PytanieEditModel model)
    {
        InsertAnswers(connection, transaction, idPytania, model);
        InsertTags(connection, transaction, idPytania, model);
    }

    private static void InsertAnswers(DB2Connection connection, DB2Transaction transaction, int idPytania, PytanieEditModel model)
    {
        short order = 0;
        foreach (var answer in model.Odpowiedzi)
        {
            order++;
            using var command = Db.Command(connection, transaction, """
                INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc)
                VALUES (?, ?, ?, ?)
                """, idPytania, answer.Tresc.Trim(), answer.Poprawna ? 1 : 0, order);
            command.ExecuteNonQuery();
        }
    }

    private static void InsertTags(DB2Connection connection, DB2Transaction transaction, int idPytania, PytanieEditModel model)
    {
        foreach (var tagId in model.TagiIds.Distinct())
        {
            using var command = Db.Command(connection, transaction,
                "INSERT INTO PYTANIE_TAG (id_pytania, id_tagu) VALUES (?, ?)", idPytania, tagId);
            command.ExecuteNonQuery();
        }
    }
}
