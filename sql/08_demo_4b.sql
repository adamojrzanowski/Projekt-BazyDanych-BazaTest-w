-- ============================================================================
-- System generowania testow — bank pytan
-- Etap 4b: demonstracja poprawna procedur i wyzwalaczy
-- Plik: sql/08_demo_4b.sql
--
-- Uruchomienie w transakcji wycofanej (dane bazowe bez zmian):
--   dotnet run --project tools/SqlRunner -c Release -- --tx rollback --file sql/08_demo_4b.sql
-- ============================================================================

-- D1. Procedura SP_DODAJ_PYTANIE — pytanie zamkniete z odpowiedziami i tagami
CALL SP_DODAJ_PYTANIE(
    'BD1', 'Podstawy',
    'DEMO-PROC: Ktory element jest kluczem glownym?',
    'JEDNOKROTNY', 2, 2,
    'Odpowiedz A', 'Odpowiedz B', 'Odpowiedz C', 'Odpowiedz D',
    'A', 'demo-proc', 'db2'
);

-- D2. Procedura SP_DODAJ_PYTANIE — pytanie otwarte (bez wariantow odpowiedzi)
CALL SP_DODAJ_PYTANIE(
    'BD2', 'Zadania praktyczne',
    'DEMO-PROC-OPEN: Opisz roznice miedzy INNER JOIN i LEFT JOIN.',
    'OTWARTY', 3, 4,
    CAST(NULL AS VARCHAR(500)), CAST(NULL AS VARCHAR(500)),
    CAST(NULL AS VARCHAR(500)), CAST(NULL AS VARCHAR(500)),
    CAST(NULL AS CHAR(1)), 'demo-proc', CAST(NULL AS VARCHAR(50))
);

-- D3. Wyzwalacz TRG_ODPOWIEDZ_STUDENTA_WALIDACJA — poprawne dopisanie odpowiedzi
-- Podejscie 12 ma status ROZPOCZETE. Pytanie 4 (zamkniete) — poprawna odpowiedz ma ID 9.
INSERT INTO ODPOWIEDZ_STUDENTA
    (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzyskane, czas_odpowiedzi_s)
VALUES (12, 4, 9, 1, 1, 40);

-- Pytanie 3 (otwarte) — id_odpowiedzi = NULL, punkty w granicach punktacji pytania (3)
INSERT INTO ODPOWIEDZ_STUDENTA
    (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzyskane, czas_odpowiedzi_s)
VALUES (12, 3, NULL, 0, 2, 120);

SELECT o.id_odp_studenta, o.id_pytania, o.id_odpowiedzi, o.czy_zaznaczona,
       o.punkty_uzyskane, o.czas_odpowiedzi_s, p.typ
FROM ODPOWIEDZ_STUDENTA o
JOIN PYTANIE p ON p.id_pytania = o.id_pytania
WHERE o.id_podejscia = 12
ORDER BY o.id_pytania;

-- D4. Wyzwalacz TRG_PWT_WALIDACJA — poprawna zmiana czasu pytania w nieopublikowanym tescie
UPDATE PYTANIE_W_TESCIE
SET czas_na_pytanie_s = 333
WHERE id_testu = 15 AND id_pytania = 43;

SELECT w.id_testu, t.kod, t.czy_opublikowany, w.id_pytania, w.kolejnosc, w.czas_na_pytanie_s
FROM PYTANIE_W_TESCIE w
JOIN TEST t ON t.id_testu = w.id_testu
WHERE w.id_testu = 15 AND w.id_pytania = 43;

-- D5. Procedura SP_ZAKONCZ_PODEJSCIE — zamkniecie podejscia 12 i zwrocenie 2 wynikow
CALL SP_ZAKONCZ_PODEJSCIE(12);
