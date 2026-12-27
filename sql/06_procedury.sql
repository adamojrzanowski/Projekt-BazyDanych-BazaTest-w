-- ============================================================================
-- System generowania testow — bank pytan
-- Etap 4b: procedury skladowane (IBM DB2 SQL PL)
-- Plik: sql/06_procedury.sql
--
-- Uruchomienie:
--   dotnet run --project tools/SqlRunner -c Release -- --file sql/06_procedury.sql
-- ============================================================================

--#SET TERMINATOR @

-- ----------------------------------------------------------------------------
-- SP_DODAJ_PYTANIE
-- Dodaje pytanie wraz z czterema odpowiedziami (dla typow zamknietych)
-- i maksymalnie dwoma tagami. Zwraca dwa zbiory wynikow:
--   1) podsumowanie pytania (ID, przedmiot, kategoria, typ, liczba odpowiedzi/tagow),
--   2) liste wariantow odpowiedzi.
-- Konstrukcje: petla FOR po wyniku zapytania, IF, obsluga wyjatkow
-- (CONTINUE HANDLER FOR NOT FOUND, EXIT HANDLER dla SQLSTATE 23505),
-- wlasne wyjatki SIGNAL, zwracanie wielu wierszy i kolumn (2 kursory).
-- ----------------------------------------------------------------------------
CREATE OR REPLACE PROCEDURE SP_DODAJ_PYTANIE (
    IN p_kod_przedmiotu VARCHAR(12),
    IN p_kategoria       VARCHAR(100),
    IN p_tresc           CLOB,
    IN p_typ             VARCHAR(20),
    IN p_poziom          SMALLINT,
    IN p_punktacja       DECIMAL(5, 2),
    IN p_odp_a           VARCHAR(500),
    IN p_odp_b           VARCHAR(500),
    IN p_odp_c           VARCHAR(500),
    IN p_odp_d           VARCHAR(500),
    IN p_poprawna        CHAR(1),
    IN p_tag1            VARCHAR(50),
    IN p_tag2            VARCHAR(50)
)
LANGUAGE SQL
DYNAMIC RESULT SETS 2
BEGIN
    DECLARE v_id             INTEGER;
    DECLARE v_id_kat         INTEGER;
    DECLARE v_id_tag         INTEGER;
    DECLARE v_brak           INTEGER DEFAULT 0;
    DECLARE v_istnieje       INTEGER DEFAULT 0;
    DECLARE v_ile_poprawnych INTEGER DEFAULT 0;

    DECLARE CONTINUE HANDLER FOR NOT FOUND SET v_brak = 1;
    DECLARE EXIT HANDLER FOR SQLSTATE '23505'
        SIGNAL SQLSTATE '75003' SET MESSAGE_TEXT = 'Naruszenie ograniczenia unikalnosci danych';

    -- Walidacja danych wejsciowych
    IF p_kod_przedmiotu IS NULL OR p_tresc IS NULL OR TRIM(p_tresc) = '' THEN
        SIGNAL SQLSTATE '75001' SET MESSAGE_TEXT = 'Kod przedmiotu i tresc pytania nie moga byc puste';
    END IF;

    IF p_typ NOT IN ('JEDNOKROTNY', 'WIELOKROTNY', 'OTWARTY') THEN
        SIGNAL SQLSTATE '75002' SET MESSAGE_TEXT = 'Nieznany typ pytania';
    END IF;

    IF p_poziom IS NULL OR p_poziom NOT BETWEEN 1 AND 5 THEN
        SIGNAL SQLSTATE '75004' SET MESSAGE_TEXT = 'Poziom trudnosci musi byc liczba z zakresu 1-5';
    END IF;

    IF p_punktacja IS NULL OR p_punktacja <= 0 THEN
        SIGNAL SQLSTATE '75005' SET MESSAGE_TEXT = 'Punktacja musi byc dodatnia';
    END IF;

    SELECT COUNT(*) INTO v_istnieje FROM PRZEDMIOT WHERE kod_przedmiotu = p_kod_przedmiotu;
    IF v_istnieje = 0 THEN
        SIGNAL SQLSTATE '75006' SET MESSAGE_TEXT = 'Przedmiot o podanym kodzie nie istnieje';
    END IF;

    -- Kategoria (opcjonalna) — uzycie CONTINUE HANDLER FOR NOT FOUND
    SET v_brak = 0;
    IF p_kategoria IS NOT NULL THEN
        SELECT id_kategorii INTO v_id_kat
        FROM KATEGORIA
        WHERE kod_przedmiotu = p_kod_przedmiotu AND nazwa = p_kategoria;
        IF v_brak = 1 THEN
            SIGNAL SQLSTATE '75007' SET MESSAGE_TEXT = 'Kategoria nie istnieje w podanym przedmiocie';
        END IF;
    END IF;

    -- Wstawienie pytania
    INSERT INTO PYTANIE (kod_przedmiotu, id_kategorii, tresc, typ, poziom_trudnosci, punktacja)
    VALUES (p_kod_przedmiotu, v_id_kat, p_tresc, p_typ, p_poziom, p_punktacja);

    SELECT MAX(id_pytania) INTO v_id FROM PYTANIE;

    -- Odpowiedzi dla pytan zamknietych
    IF p_typ IN ('JEDNOKROTNY', 'WIELOKROTNY') THEN
        IF p_odp_a IS NULL OR p_odp_b IS NULL OR p_odp_c IS NULL OR p_odp_d IS NULL OR p_poprawna IS NULL THEN
            SIGNAL SQLSTATE '75008' SET MESSAGE_TEXT = 'Pytanie zamkniete wymaga czterech odpowiedzi i wskazania poprawnej (A-D)';
        END IF;
        IF p_poprawna NOT IN ('A', 'B', 'C', 'D') THEN
            SIGNAL SQLSTATE '75009' SET MESSAGE_TEXT = 'Poprawna odpowiedz musi byc oznaczona litera A, B, C lub D';
        END IF;

        INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc)
        VALUES (v_id, p_odp_a, CASE WHEN p_poprawna = 'A' THEN 1 ELSE 0 END, 1);
        INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc)
        VALUES (v_id, p_odp_b, CASE WHEN p_poprawna = 'B' THEN 1 ELSE 0 END, 2);
        INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc)
        VALUES (v_id, p_odp_c, CASE WHEN p_poprawna = 'C' THEN 1 ELSE 0 END, 3);
        INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc)
        VALUES (v_id, p_odp_d, CASE WHEN p_poprawna = 'D' THEN 1 ELSE 0 END, 4);

        -- Petla FOR przegladajaca wynik zapytania: liczymy poprawne odpowiedzi
        FOR v_ans AS
            SELECT czy_poprawna FROM ODPOWIEDZ WHERE id_pytania = v_id
        DO
            IF v_ans.czy_poprawna = 1 THEN
                SET v_ile_poprawnych = v_ile_poprawnych + 1;
            END IF;
        END FOR;

        IF v_ile_poprawnych = 0 THEN
            SIGNAL SQLSTATE '75010' SET MESSAGE_TEXT = 'Pytanie musi miec co najmniej jedna poprawna odpowiedz';
        END IF;
    END IF;

    -- Tag 1
    IF p_tag1 IS NOT NULL THEN
        SELECT COUNT(*) INTO v_istnieje FROM TAG WHERE nazwa = p_tag1;
        IF v_istnieje = 0 THEN
            INSERT INTO TAG (nazwa) VALUES (p_tag1);
        END IF;
        SELECT id_tagu INTO v_id_tag FROM TAG WHERE nazwa = p_tag1;
        INSERT INTO PYTANIE_TAG (id_pytania, id_tagu) VALUES (v_id, v_id_tag);
    END IF;

    -- Tag 2 (pomijany, gdy jest taki sam jak tag 1)
    IF p_tag2 IS NOT NULL AND (p_tag1 IS NULL OR p_tag2 <> p_tag1) THEN
        SELECT COUNT(*) INTO v_istnieje FROM TAG WHERE nazwa = p_tag2;
        IF v_istnieje = 0 THEN
            INSERT INTO TAG (nazwa) VALUES (p_tag2);
        END IF;
        SELECT id_tagu INTO v_id_tag FROM TAG WHERE nazwa = p_tag2;
        INSERT INTO PYTANIE_TAG (id_pytania, id_tagu) VALUES (v_id, v_id_tag);
    END IF;

    -- Zwrocenie dwoch zbiorow wynikow
    BEGIN
        DECLARE c_podsumowanie CURSOR WITH RETURN TO CALLER FOR
            SELECT p.id_pytania,
                   p.kod_przedmiotu,
                   COALESCE(k.nazwa, '(brak kategorii)') AS kategoria,
                   p.typ,
                   p.poziom_trudnosci,
                   p.punktacja,
                   (SELECT COUNT(*) FROM ODPOWIEDZ o WHERE o.id_pytania = p.id_pytania) AS liczba_odpowiedzi,
                   (SELECT COUNT(*) FROM ODPOWIEDZ o WHERE o.id_pytania = p.id_pytania AND o.czy_poprawna = 1) AS poprawne_odpowiedzi,
                   (SELECT COUNT(*) FROM PYTANIE_TAG pt WHERE pt.id_pytania = p.id_pytania) AS liczba_tagow
            FROM PYTANIE p
            LEFT JOIN KATEGORIA k ON k.id_kategorii = p.id_kategorii
            WHERE p.id_pytania = v_id;

        DECLARE c_odpowiedzi CURSOR WITH RETURN TO CALLER FOR
            SELECT kolejnosc, tresc, czy_poprawna
            FROM ODPOWIEDZ
            WHERE id_pytania = v_id
            ORDER BY kolejnosc;

        OPEN c_podsumowanie;
        OPEN c_odpowiedzi;
    END;
END@

-- ----------------------------------------------------------------------------
-- SP_ZAKONCZ_PODEJSCIE
-- Konczy podejscie o statusie ROZPOCZETE: sumuje punkty odpowiedzi, wylicza
-- wynik procentowy, aktualizuje PODEJSCIE i zwraca dwa zbiory wynikow:
--   1) podsumowanie podejscia (student, test, suma/maks punktow, wynik),
--   2) szczegoly pytań w tescie z punktami uzyskanymi.
-- Konstrukcje: petla FOR po wyniku zapytania, IF, obsluga wyjatkow
-- (CONTINUE HANDLER FOR NOT FOUND), wlasne wyjatki SIGNAL, 2 kursory.
-- ----------------------------------------------------------------------------
CREATE OR REPLACE PROCEDURE SP_ZAKONCZ_PODEJSCIE (
    IN p_id_podejscia INTEGER
)
LANGUAGE SQL
DYNAMIC RESULT SETS 2
BEGIN
    DECLARE v_status      VARCHAR(20);
    DECLARE v_id_testu    INTEGER;
    DECLARE v_id_studenta INTEGER;
    DECLARE v_ile_odp     INTEGER DEFAULT 0;
    DECLARE v_suma        DECIMAL(10, 2) DEFAULT 0;
    DECLARE v_max         DECIMAL(10, 2) DEFAULT 0;
    DECLARE v_wynik       DECIMAL(5, 2);
    DECLARE v_brak        INTEGER DEFAULT 0;

    DECLARE CONTINUE HANDLER FOR NOT FOUND SET v_brak = 1;

    IF p_id_podejscia IS NULL THEN
        SIGNAL SQLSTATE '75020' SET MESSAGE_TEXT = 'Identyfikator podejscia nie moze byc pusty';
    END IF;

    SELECT status, id_testu, id_studenta
    INTO v_status, v_id_testu, v_id_studenta
    FROM PODEJSCIE
    WHERE id_podejscia = p_id_podejscia;

    IF v_brak = 1 THEN
        SIGNAL SQLSTATE '75021' SET MESSAGE_TEXT = 'Podejscie o podanym identyfikatorze nie istnieje';
    END IF;

    IF v_status = 'ZAKONCZONE' THEN
        SIGNAL SQLSTATE '75022' SET MESSAGE_TEXT = 'Podejscie jest juz zakonczone';
    END IF;

    IF v_status <> 'ROZPOCZETE' THEN
        SIGNAL SQLSTATE '75023' SET MESSAGE_TEXT = 'Zakonczyc mozna tylko podejscie o statusie ROZPOCZETE';
    END IF;

    -- Petla FOR po odpowiedziach studenta
    FOR v_odp AS
        SELECT punkty_uzyskane
        FROM ODPOWIEDZ_STUDENTA
        WHERE id_podejscia = p_id_podejscia
    DO
        SET v_suma = v_suma + v_odp.punkty_uzyskane;
        SET v_ile_odp = v_ile_odp + 1;
    END FOR;

    SELECT COALESCE(SUM(punkty), 0) INTO v_max
    FROM PYTANIE_W_TESCIE
    WHERE id_testu = v_id_testu;

    IF v_ile_odp = 0 THEN
        SIGNAL SQLSTATE '75024' SET MESSAGE_TEXT = 'Podejscie nie ma zapisanych odpowiedzi';
    END IF;

    IF v_max <= 0 THEN
        SIGNAL SQLSTATE '75025' SET MESSAGE_TEXT = 'Test nie ma zdefiniowanej punktacji';
    END IF;

    SET v_wynik = CAST(CAST(v_suma AS DECFLOAT) * 100 / CAST(v_max AS DECFLOAT) AS DECIMAL(5, 2));
    IF v_wynik > 100 THEN
        SET v_wynik = 100;
    END IF;

    UPDATE PODEJSCIE
    SET status = 'ZAKONCZONE',
        data_zakonczenia = CURRENT TIMESTAMP,
        wynik_procent = v_wynik
    WHERE id_podejscia = p_id_podejscia;

    -- Dwa zbiory wynikow
    BEGIN
        DECLARE c_podsumowanie CURSOR WITH RETURN TO CALLER FOR
            SELECT p.id_podejscia,
                   u.login AS student,
                   t.kod AS test,
                   p.status,
                   v_ile_odp AS liczba_odpowiedzi,
                   v_suma AS suma_punktow,
                   v_max AS maks_punktow,
                   v_wynik AS wynik_procent
            FROM PODEJSCIE p
            JOIN STUDENT s ON s.id_uzytkownika = p.id_studenta
            JOIN UZYTKOWNIK u ON u.id_uzytkownika = s.id_uzytkownika
            JOIN TEST t ON t.id_testu = p.id_testu
            WHERE p.id_podejscia = p_id_podejscia;

        DECLARE c_szczegoly CURSOR WITH RETURN TO CALLER FOR
            SELECT w.kolejnosc,
                   q.typ,
                   SUBSTR(q.tresc, 1, 60) AS fragment_pytania,
                   w.punkty AS punkty_max,
                   COALESCE(o.punkty_uzyskane, 0) AS punkty_uzyskane,
                   o.czas_odpowiedzi_s
            FROM PYTANIE_W_TESCIE w
            JOIN PYTANIE q ON q.id_pytania = w.id_pytania
            LEFT JOIN ODPOWIEDZ_STUDENTA o
                   ON o.id_podejscia = p_id_podejscia AND o.id_pytania = w.id_pytania
            WHERE w.id_testu = v_id_testu
            ORDER BY w.kolejnosc;

        OPEN c_podsumowanie;
        OPEN c_szczegoly;
    END;
END@

--#SET TERMINATOR ;
