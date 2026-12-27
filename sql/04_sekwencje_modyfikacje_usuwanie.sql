-- ============================================================================
-- System generowania testow — bank pytan
-- Etap 4a: sekwencje zapytan modyfikujacych i usuwajacych dane (5 sekwencji)
-- Plik: sql/04_sekwencje_modyfikacje_usuwanie.sql
--
-- Demonstracja w transakcji wycofanej (dane bazowe pozostaja bez zmian):
--   dotnet run --project tools/SqlRunner -c Release -- --tx rollback --file sql/04_sekwencje_modyfikacje_usuwanie.sql
-- ============================================================================

-- ----------------------------------------------------------------------------
-- B1. Edycja pytania: zmiana tresci i punktacji, wymiana odpowiedzi oraz tagow
-- Logika: aktualizacja PYTANIE, usuniecie starych i wstawienie nowych
-- odpowiedzi, usuniecie starych i wstawienie nowych powiazan z tagami.
-- Wybrano pytanie 23, ktore nie ma jeszcze odpowiedzi studentow (test MIX-02
-- nie ma podejsc), wiec wymiana wariantow odpowiedzi jest dozwolona.
-- Tabele: PYTANIE, ODPOWIEDZ, PYTANIE_TAG, TAG
-- ----------------------------------------------------------------------------
UPDATE PYTANIE
SET punktacja = 3,
    poziom_trudnosci = 3,
    tresc = tresc || ' (wersja demo)'
WHERE id_pytania = 23;

DELETE FROM ODPOWIEDZ WHERE id_pytania = 23;

INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc) VALUES (23, 'Repozytorium (poprawna)', 1, 1);
INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc) VALUES (23, 'Jednostka pracy (Unit of Work) (poprawna)', 1, 2);
INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc) VALUES (23, 'Klucz obcy', 0, 3);
INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc) VALUES (23, 'Widok tabeli przestawnej', 0, 4);

DELETE FROM PYTANIE_TAG WHERE id_pytania = 23;

INSERT INTO PYTANIE_TAG (id_pytania, id_tagu)
SELECT 23, id_tagu FROM TAG WHERE nazwa IN ('programowanie', 'relacje', 'db2');

SELECT p.id_pytania, p.punktacja, p.poziom_trudnosci,
       SUBSTR(p.tresc, 1, 70) AS tresc,
       (SELECT COUNT(*) FROM ODPOWIEDZ o WHERE o.id_pytania = p.id_pytania) AS liczba_odpowiedzi,
       (SELECT COUNT(*) FROM PYTANIE_TAG pt WHERE pt.id_pytania = p.id_pytania) AS liczba_tagow
FROM PYTANIE p
WHERE p.id_pytania = 23;

-- ----------------------------------------------------------------------------
-- B2. Publikacja testu i zmiana czasu trwania
-- Logika: nauczyciel publikuje test HUR-KOL i wydluza czas z 45 do 50 minut.
-- Tabele: TEST
-- ----------------------------------------------------------------------------
UPDATE TEST
SET czy_opublikowany = 1,
    czas_trwania_min = 50
WHERE kod = 'HUR-KOL';

SELECT kod, nazwa, czas_trwania_min, czy_opublikowany
FROM TEST
WHERE kod = 'HUR-KOL';

-- ----------------------------------------------------------------------------
-- B3. Zamiana kolejnosci dwoch pytan w tescie i korekta punktacji
-- Logika: modyfikacja dotyczy nieopublikowanego testu 15 (PRJ-KOL), wiec nie
-- narusza wyzwalacza TRG_PWT_WALIDACJA. Aby obejsc ograniczenie
-- UNIQUE(id_testu, kolejnosc), pierwsze pytanie dostaje tymczasowa kolejnosc 99,
-- drugie przejmuje 1, a pierwsze 2. Korekcie ulega tez punktacja obu pytan.
-- Tabele: PYTANIE_W_TESCIE
-- ----------------------------------------------------------------------------
UPDATE PYTANIE_W_TESCIE SET kolejnosc = 99 WHERE id_testu = 15 AND id_pytania = 43;
UPDATE PYTANIE_W_TESCIE SET kolejnosc = 1, punkty = 3 WHERE id_testu = 15 AND id_pytania = 44;
UPDATE PYTANIE_W_TESCIE SET kolejnosc = 2, punkty = 2 WHERE id_testu = 15 AND id_pytania = 43;

SELECT w.kolejnosc, w.id_pytania, w.punkty, SUBSTR(p.tresc, 1, 50) AS fragment_tresci
FROM PYTANIE_W_TESCIE w
JOIN PYTANIE p ON p.id_pytania = w.id_pytania
WHERE w.id_testu = 15
ORDER BY w.kolejnosc;

-- ----------------------------------------------------------------------------
-- B4. Bezpieczne usuniecie pytania (tylko gdy nie ma odpowiedzi studentow)
-- Logika: najpierw usuwane sa powiazania z testami i tagami oraz warianty
-- odpowiedzi, ale kazdy DELETE jest zabezpieczony NOT EXISTS. Na koncu
-- usuwane jest pytanie tylko wtedy, gdy nie istnieje zadna odpowiedz studenta.
-- Tabele: PYTANIE_W_TESCIE, ODPOWIEDZ, PYTANIE_TAG, PYTANIE, ODPOWIEDZ_STUDENTA
-- ----------------------------------------------------------------------------
DELETE FROM PYTANIE_W_TESCIE
WHERE id_pytania = 45
  AND NOT EXISTS (SELECT 1 FROM ODPOWIEDZ_STUDENTA os WHERE os.id_pytania = 45);

DELETE FROM ODPOWIEDZ
WHERE id_pytania = 45
  AND NOT EXISTS (SELECT 1 FROM ODPOWIEDZ_STUDENTA os WHERE os.id_pytania = 45);

DELETE FROM PYTANIE_TAG
WHERE id_pytania = 45
  AND NOT EXISTS (SELECT 1 FROM ODPOWIEDZ_STUDENTA os WHERE os.id_pytania = 45);

DELETE FROM PYTANIE
WHERE id_pytania = 45
  AND NOT EXISTS (SELECT 1 FROM ODPOWIEDZ_STUDENTA os WHERE os.id_pytania = 45);

SELECT (SELECT COUNT(*) FROM PYTANIE WHERE id_pytania = 45) AS pozostale_pytanie_45,
       (SELECT COUNT(*) FROM PYTANIE_W_TESCIE WHERE id_testu = 15) AS pytania_w_tescie_15
FROM SYSIBM.SYSDUMMY1;

-- ----------------------------------------------------------------------------
-- B5. Usuniecie testu tylko wtedy, gdy nie ma do niego podejsc
-- Logika: proba usuniecia SQL-01 konczy sie usunieciem 0 wierszy (sa podejscia);
-- usuniecie PRJ-KOL usuwa test i kaskadowo jego pytania (ON DELETE CASCADE).
-- Tabele: TEST, PYTANIE_W_TESCIE, PODEJSCIE
-- ----------------------------------------------------------------------------
DELETE FROM TEST
WHERE kod = 'SQL-01'
  AND NOT EXISTS (SELECT 1 FROM PODEJSCIE p WHERE p.id_testu = TEST.id_testu);

DELETE FROM TEST
WHERE kod = 'PRJ-KOL'
  AND NOT EXISTS (SELECT 1 FROM PODEJSCIE p WHERE p.id_testu = TEST.id_testu);

SELECT (SELECT COUNT(*) FROM TEST WHERE kod = 'SQL-01') AS sql01_po_probie,
       (SELECT COUNT(*) FROM TEST WHERE kod = 'PRJ-KOL') AS prj_po_usunieciu,
       (SELECT COUNT(*) FROM PYTANIE_W_TESCIE WHERE id_testu = 15) AS pwt_testu_15_po_kaskadzie
FROM SYSIBM.SYSDUMMY1;
