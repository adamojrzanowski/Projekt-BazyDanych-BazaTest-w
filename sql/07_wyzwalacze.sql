-- ============================================================================
-- System generowania testow — bank pytan
-- Etap 4b: wyzwalacze (IBM DB2 SQL PL)
-- Plik: sql/07_wyzwalacze.sql
--
-- Uruchomienie:
--   dotnet run --project tools/SqlRunner -c Release -- --file sql/07_wyzwalacze.sql
-- ============================================================================

--#SET TERMINATOR @

-- ----------------------------------------------------------------------------
-- TRG_PWT_WALIDACJA (BEFORE INSERT OR UPDATE ON PYTANIE_W_TESCIE)
-- Reguly:
--   1) test musi istniec,
--   2) nie wolno dodawac ani zmieniac pytan w opublikowanym tescie,
--   3) czas_na_pytanie_s nie moze przekraczac calego czasu testu,
--   4) suma czasow pytan w tescie nie moze przekraczac czasu trwania testu.
-- Konstrukcje: petla FOR po wyniku zapytania (pozostale pytania testu), IF,
-- SELECT INTO, obsluga wyjatku NOT FOUND, wlasne wyjatki SIGNAL.
-- ----------------------------------------------------------------------------
CREATE OR REPLACE TRIGGER TRG_PWT_WALIDACJA
BEFORE INSERT OR UPDATE ON PYTANIE_W_TESCIE
REFERENCING NEW AS N
FOR EACH ROW
BEGIN
    DECLARE v_publikowany SMALLINT DEFAULT 0;
    DECLARE v_czas_min    SMALLINT DEFAULT 0;
    DECLARE v_suma_czasu  INTEGER DEFAULT 0;
    DECLARE v_brak        SMALLINT DEFAULT 0;
    DECLARE CONTINUE HANDLER FOR NOT FOUND SET v_brak = 1;

    SELECT czy_opublikowany, czas_trwania_min
    INTO v_publikowany, v_czas_min
    FROM TEST
    WHERE id_testu = N.id_testu;

    IF v_brak = 1 THEN
        SIGNAL SQLSTATE '75101' SET MESSAGE_TEXT = 'Test o podanym identyfikatorze nie istnieje';
    END IF;

    IF v_publikowany = 1 THEN
        SIGNAL SQLSTATE '75102' SET MESSAGE_TEXT = 'Nie mozna dodawac ani zmieniac pytan w opublikowanym tescie';
    END IF;

    IF N.czas_na_pytanie_s IS NOT NULL AND N.czas_na_pytanie_s > v_czas_min * 60 THEN
        SIGNAL SQLSTATE '75103' SET MESSAGE_TEXT = 'Czas na pytanie przekracza czas trwania calego testu';
    END IF;

    IF N.czas_na_pytanie_s IS NOT NULL THEN
        -- Petla FOR: suma czasow pozostalych pytan w tym tescie
        FOR v_istn AS
            SELECT w.czas_na_pytanie_s
            FROM PYTANIE_W_TESCIE w
            WHERE w.id_testu = N.id_testu AND w.id_pytania <> N.id_pytania
        DO
            IF v_istn.czas_na_pytanie_s IS NOT NULL THEN
                SET v_suma_czasu = v_suma_czasu + v_istn.czas_na_pytanie_s;
            END IF;
        END FOR;

        IF v_suma_czasu + N.czas_na_pytanie_s > v_czas_min * 60 THEN
            SIGNAL SQLSTATE '75104' SET MESSAGE_TEXT = 'Suma czasow pytan przekracza czas trwania testu';
        END IF;
    END IF;
END@

-- ----------------------------------------------------------------------------
-- TRG_ODPOWIEDZ_STUDENTA_WALIDACJA (BEFORE INSERT OR UPDATE ON ODPOWIEDZ_STUDENTA)
-- Reguly:
--   1) podejscie musi istniec i miec status ROZPOCZETE,
--   2) pytanie musi istniec,
--   3) pytanie otwarte nie moze miec wskazanej odpowiedzi,
--   4) pytanie zamkniete wymaga odpowiedzi nalezacej do tego pytania,
--   5) niepoprawna odpowiedz nie moze miec punktow, a poprawna musi miec > 0,
--   6) punkty nie moga przekraczac maksimum pytania.
-- Konstrukcje: petla FOR po wyniku zapytania (warianty odpowiedzi), IF,
-- obsluga wyjatku NOT FOUND, wlasne wyjatki SIGNAL.
-- ----------------------------------------------------------------------------
CREATE OR REPLACE TRIGGER TRG_ODPOWIEDZ_STUDENTA_WALIDACJA
BEFORE INSERT OR UPDATE ON ODPOWIEDZ_STUDENTA
REFERENCING NEW AS N
FOR EACH ROW
BEGIN
    DECLARE v_status       VARCHAR(20);
    DECLARE v_typ          VARCHAR(20);
    DECLARE v_max_pkt      DECIMAL(5, 2);
    DECLARE v_id_pytania   INTEGER;
    DECLARE v_id_odp       INTEGER;
    DECLARE v_znaleziona   SMALLINT DEFAULT 0;
    DECLARE v_czy_poprawna SMALLINT DEFAULT 0;
    DECLARE v_brak         SMALLINT DEFAULT 0;
    DECLARE CONTINUE HANDLER FOR NOT FOUND SET v_brak = 1;

    SET v_id_pytania = N.id_pytania;
    SET v_id_odp = N.id_odpowiedzi;

    -- 1. Status podejscia
    SELECT status INTO v_status
    FROM PODEJSCIE
    WHERE id_podejscia = N.id_podejscia;

    IF v_brak = 1 THEN
        SIGNAL SQLSTATE '75201' SET MESSAGE_TEXT = 'Podejscie o podanym identyfikatorze nie istnieje';
    END IF;

    IF v_status <> 'ROZPOCZETE' THEN
        SIGNAL SQLSTATE '75202' SET MESSAGE_TEXT = 'Odpowiedzi mozna zapisywac tylko w podejsciu o statusie ROZPOCZETE';
    END IF;

    -- 2. Pytanie
    SET v_brak = 0;
    SELECT typ, punktacja INTO v_typ, v_max_pkt
    FROM PYTANIE
    WHERE id_pytania = v_id_pytania;

    IF v_brak = 1 THEN
        SIGNAL SQLSTATE '75203' SET MESSAGE_TEXT = 'Pytanie o podanym identyfikatorze nie istnieje';
    END IF;

    IF v_typ = 'OTWARTY' THEN
        -- Pytanie otwarte: brak wskazanej odpowiedzi
        IF v_id_odp IS NOT NULL THEN
            SIGNAL SQLSTATE '75204' SET MESSAGE_TEXT = 'Pytanie otwarte nie moze miec wskazanej odpowiedzi';
        END IF;
    ELSE
        -- Pytanie zamkniete: wymagana odpowiedz z tego pytania
        IF v_id_odp IS NULL THEN
            SIGNAL SQLSTATE '75205' SET MESSAGE_TEXT = 'Pytanie zamkniete wymaga wskazania odpowiedzi';
        END IF;

        IF N.czy_zaznaczona <> 1 THEN
            SIGNAL SQLSTATE '75206' SET MESSAGE_TEXT = 'Zamknieta odpowiedz musi miec czy_zaznaczona = 1';
        END IF;

        -- Petla FOR po wariantach odpowiedzi danego pytania
        SET v_znaleziona = 0;
        SET v_czy_poprawna = 0;
        FOR v_ans AS
            SELECT id_odpowiedzi, czy_poprawna
            FROM ODPOWIEDZ
            WHERE id_pytania = v_id_pytania
        DO
            IF v_ans.id_odpowiedzi = v_id_odp THEN
                SET v_znaleziona = 1;
                SET v_czy_poprawna = v_ans.czy_poprawna;
            END IF;
        END FOR;

        IF v_znaleziona = 0 THEN
            SIGNAL SQLSTATE '75207' SET MESSAGE_TEXT = 'Wskazana odpowiedz nie nalezy do tego pytania';
        END IF;

        IF v_czy_poprawna = 0 AND N.punkty_uzyskane > 0 THEN
            SIGNAL SQLSTATE '75208' SET MESSAGE_TEXT = 'Niepoprawna odpowiedz nie moze miec punktow';
        END IF;

        IF v_czy_poprawna = 1 AND N.punkty_uzyskane <= 0 THEN
            SIGNAL SQLSTATE '75209' SET MESSAGE_TEXT = 'Poprawna odpowiedz musi miec dodatnie punkty';
        END IF;
    END IF;

    -- 6. Punkty nie moga przekraczac maksimum pytania
    IF N.punkty_uzyskane > v_max_pkt THEN
        SIGNAL SQLSTATE '75210' SET MESSAGE_TEXT = 'Punkty uzyskane przekraczaja maksymalna punktacje pytania';
    END IF;
END@

--#SET TERMINATOR ;
