-- ============================================================================
-- System generowania testow — bank pytan
-- Etap 4a: sekwencje zapytan dopisujacych dane (5 sekwencji)
-- Plik: sql/03_sekwencje_dodawanie.sql
--
-- Demonstracja w transakcji wycofanej (dane bazowe pozostaja bez zmian):
--   dotnet run --project tools/SqlRunner -c Release -- --tx rollback --file sql/03_sekwencje_dodawanie.sql
--
-- W aplikacji te same sekwencje sa wykonywane w transakcji i zatwierdzane (COMMIT).
-- ============================================================================

-- ----------------------------------------------------------------------------
-- A1. Dodanie nowego pytania wraz z odpowiedziami i tagami
-- Logika: 1) INSERT pytania (kategoria wybierana po nazwie, nie po ID),
--         2) INSERT czterech odpowiedzi,
--         3) dodanie nowego tagu i powiazanie tagow z pytaniem.
-- Tabele: PYTANIE, ODPOWIEDZ, TAG, PYTANIE_TAG, KATEGORIA
-- ----------------------------------------------------------------------------
INSERT INTO PYTANIE (kod_przedmiotu, id_kategorii, tresc, typ, poziom_trudnosci, punktacja)
VALUES (
    'BD1',
    (SELECT id_kategorii FROM KATEGORIA WHERE kod_przedmiotu = 'BD1' AND nazwa = 'Podstawy'),
    'DEMO-A1: Ktory typ zlaczenia zwraca tylko wiersze pasujace w obu tabelach?',
    'JEDNOKROTNY', 2, 2
);

INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc)
SELECT id_pytania, 'INNER JOIN', 1, 1 FROM PYTANIE
WHERE tresc = 'DEMO-A1: Ktory typ zlaczenia zwraca tylko wiersze pasujace w obu tabelach?';

INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc)
SELECT id_pytania, 'LEFT JOIN', 0, 2 FROM PYTANIE
WHERE tresc = 'DEMO-A1: Ktory typ zlaczenia zwraca tylko wiersze pasujace w obu tabelach?';

INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc)
SELECT id_pytania, 'RIGHT JOIN', 0, 3 FROM PYTANIE
WHERE tresc = 'DEMO-A1: Ktory typ zlaczenia zwraca tylko wiersze pasujace w obu tabelach?';

INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc)
SELECT id_pytania, 'FULL OUTER JOIN', 0, 4 FROM PYTANIE
WHERE tresc = 'DEMO-A1: Ktory typ zlaczenia zwraca tylko wiersze pasujace w obu tabelach?';

INSERT INTO TAG (nazwa) VALUES ('demo-sekwencje');

INSERT INTO PYTANIE_TAG (id_pytania, id_tagu)
SELECT p.id_pytania, t.id_tagu
FROM PYTANIE p, TAG t
WHERE p.tresc = 'DEMO-A1: Ktory typ zlaczenia zwraca tylko wiersze pasujace w obu tabelach?'
  AND t.nazwa IN ('demo-sekwencje', 'zlaczenia');

SELECT p.id_pytania, p.kod_przedmiotu, p.typ, p.punktacja,
       (SELECT COUNT(*) FROM ODPOWIEDZ o WHERE o.id_pytania = p.id_pytania) AS liczba_odpowiedzi,
       (SELECT LISTAGG(t.nazwa, ', ') WITHIN GROUP (ORDER BY t.nazwa)
        FROM PYTANIE_TAG pt JOIN TAG t ON t.id_tagu = pt.id_tagu
        WHERE pt.id_pytania = p.id_pytania) AS tagi
FROM PYTANIE p
WHERE p.tresc = 'DEMO-A1: Ktory typ zlaczenia zwraca tylko wiersze pasujace w obu tabelach?';

-- ----------------------------------------------------------------------------
-- A2. Utworzenie testu i przypisanie do niego pytan z przedmiotu BD1
-- Logika: 1) INSERT testu (autor wybierany po loginie),
--         2) INSERT przypisan pytan z kolejnoscia wyliczona funkcja ROW_NUMBER.
-- Tabele: TEST, PYTANIE_W_TESCIE, UZYTKOWNIK, PYTANIE
-- ----------------------------------------------------------------------------
INSERT INTO TEST (id_nauczyciela, kod, nazwa, czas_trwania_min, czy_opublikowany)
SELECT id_uzytkownika, 'DEMO-T01', 'DEMO-A2: Test demonstracyjny', 30, 0
FROM UZYTKOWNIK
WHERE login = 'nauczyciel01';

INSERT INTO PYTANIE_W_TESCIE (id_testu, id_pytania, kolejnosc, punkty, czas_na_pytanie_s)
SELECT t.id_testu, p.id_pytania,
       ROW_NUMBER() OVER (ORDER BY p.id_pytania) AS kolejnosc,
       p.punktacja, 300
FROM TEST t, PYTANIE p
WHERE t.kod = 'DEMO-T01' AND p.kod_przedmiotu = 'BD1';

SELECT t.kod, t.nazwa, u.login AS autor, t.czas_trwania_min, t.czy_opublikowany,
       COUNT(w.id_pytania) AS liczba_pytan, SUM(w.punkty) AS suma_punktow
FROM TEST t
JOIN UZYTKOWNIK u ON u.id_uzytkownika = t.id_nauczyciela
JOIN PYTANIE_W_TESCIE w ON w.id_testu = t.id_testu
WHERE t.kod = 'DEMO-T01'
GROUP BY t.kod, t.nazwa, u.login, t.czas_trwania_min, t.czy_opublikowany;

-- ----------------------------------------------------------------------------
-- A3. Dodanie nowego konta nauczyciela
-- Logika: 1) INSERT wspolnego konta w UZYTKOWNIK,
--         2) INSERT rekordu podtypu NAUCZYCIEL (PK = FK).
-- Tabele: UZYTKOWNIK, NAUCZYCIEL
-- ----------------------------------------------------------------------------
INSERT INTO UZYTKOWNIK (login, haslo_hash, email, data_rejestracji, czy_aktywny)
VALUES ('demo_nauczyciel', '$2a$12$demoHashDemoHashDemoHashDemoHashDemoHashDemoHashDemoHa',
        'demo_nauczyciel@uczelnia.pl', CURRENT DATE, 1);

INSERT INTO NAUCZYCIEL (id_uzytkownika, tytul, specjalizacja)
SELECT id_uzytkownika, 'mgr', 'Specjalizacja demonstracyjna'
FROM UZYTKOWNIK
WHERE login = 'demo_nauczyciel';

SELECT u.id_uzytkownika, u.login, u.email, n.tytul, n.specjalizacja
FROM UZYTKOWNIK u JOIN NAUCZYCIEL n ON n.id_uzytkownika = u.id_uzytkownika
WHERE u.login = 'demo_nauczyciel';

-- ----------------------------------------------------------------------------
-- A4. Dodanie nowego studenta i przypisanie go do istniejacej grupy
-- Logika: 1) INSERT konta, 2) INSERT studenta z grupa wybrana po kodzie.
-- Tabele: UZYTKOWNIK, STUDENT, GRUPA
-- ----------------------------------------------------------------------------
INSERT INTO UZYTKOWNIK (login, haslo_hash, email, data_rejestracji, czy_aktywny)
VALUES ('demo_student', '$2a$12$demoHashDemoHashDemoHashDemoHashDemoHashDemoHashDemoHa',
        'demo_student@student.uczelnia.pl', CURRENT DATE, 1);

INSERT INTO STUDENT (id_uzytkownika, id_grupy, nr_albumu, rok_studiow)
SELECT u.id_uzytkownika, g.id_grupy, 'DEMO-ALB-01', 2
FROM UZYTKOWNIK u, GRUPA g
WHERE u.login = 'demo_student' AND g.kod_grupy = 'INF-2A';

SELECT u.login, s.nr_albumu, g.kod_grupy, g.rok_akademicki, s.rok_studiow
FROM STUDENT s
JOIN UZYTKOWNIK u ON u.id_uzytkownika = s.id_uzytkownika
JOIN GRUPA g ON g.id_grupy = s.id_grupy
WHERE u.login = 'demo_student';

-- ----------------------------------------------------------------------------
-- A5. Rozpoczecie podejscia przez studenta i zapis dwoch odpowiedzi
-- Logika: 1) INSERT nowego podejscia (status ROZPOCZETE),
--         2) zapis odpowiedzi na pytanie zamkniete (poprawna odpowiedz),
--         3) zapis odpowiedzi na pytanie otwarte (id_odpowiedzi = NULL).
-- Tabele: PODEJSCIE, ODPOWIEDZ_STUDENTA, PYTANIE_W_TESCIE, ODPOWIEDZ, TEST
-- ----------------------------------------------------------------------------
INSERT INTO PODEJSCIE (id_studenta, id_testu, data_rozpoczecia, status)
SELECT s.id_uzytkownika, t.id_testu, CURRENT TIMESTAMP, 'ROZPOCZETE'
FROM STUDENT s
JOIN UZYTKOWNIK u ON u.id_uzytkownika = s.id_uzytkownika
JOIN TEST t ON t.kod = 'SQL-01'
WHERE u.login = 'student01';

INSERT INTO ODPOWIEDZ_STUDENTA
    (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzyskane, czas_odpowiedzi_s)
SELECT p.id_podejscia, w.id_pytania, o.id_odpowiedzi, 1, w.punkty, 45
FROM PODEJSCIE p
JOIN UZYTKOWNIK u ON u.id_uzytkownika = p.id_studenta AND u.login = 'student01'
JOIN TEST t ON t.id_testu = p.id_testu AND t.kod = 'SQL-01'
JOIN PYTANIE_W_TESCIE w ON w.id_testu = t.id_testu AND w.kolejnosc = 1
JOIN ODPOWIEDZ o ON o.id_pytania = w.id_pytania AND o.czy_poprawna = 1
WHERE p.status = 'ROZPOCZETE'
  AND p.data_rozpoczecia = (
      SELECT MAX(p2.data_rozpoczecia) FROM PODEJSCIE p2
      WHERE p2.id_studenta = p.id_studenta AND p2.id_testu = p.id_testu
  );

INSERT INTO ODPOWIEDZ_STUDENTA
    (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzyskane, czas_odpowiedzi_s)
SELECT p.id_podejscia, w.id_pytania, NULL, 0, 0, 90
FROM PODEJSCIE p
JOIN UZYTKOWNIK u ON u.id_uzytkownika = p.id_studenta AND u.login = 'student01'
JOIN TEST t ON t.id_testu = p.id_testu AND t.kod = 'SQL-01'
JOIN PYTANIE_W_TESCIE w ON w.id_testu = t.id_testu AND w.kolejnosc = 3
WHERE p.status = 'ROZPOCZETE'
  AND p.data_rozpoczecia = (
      SELECT MAX(p2.data_rozpoczecia) FROM PODEJSCIE p2
      WHERE p2.id_studenta = p.id_studenta AND p2.id_testu = p.id_testu
  );

SELECT p.id_podejscia, u.login AS student, t.kod AS test, p.status,
       COUNT(o.id_odp_studenta) AS zapisane_odpowiedzi,
       COALESCE(SUM(o.punkty_uzyskane), 0) AS suma_punktow
FROM PODEJSCIE p
JOIN STUDENT s ON s.id_uzytkownika = p.id_studenta
JOIN UZYTKOWNIK u ON u.id_uzytkownika = s.id_uzytkownika
JOIN TEST t ON t.id_testu = p.id_testu
LEFT JOIN ODPOWIEDZ_STUDENTA o ON o.id_podejscia = p.id_podejscia
WHERE u.login = 'student01' AND t.kod = 'SQL-01'
  AND p.id_podejscia = (
      SELECT MAX(p2.id_podejscia) FROM PODEJSCIE p2 WHERE p2.id_studenta = p.id_studenta
  )
GROUP BY p.id_podejscia, u.login, t.kod, p.status;
