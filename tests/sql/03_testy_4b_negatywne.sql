-- ============================================================================
-- Testy negatywne procedur i wyzwalaczy (etap 4b)
-- Kazda instrukcja powinna zakonczyc sie bledem z okreslonym kodem SQLSTATE.
--
-- Uruchomienie (transakcja wycofana, bledy nie przerywaja skryptu):
--   dotnet run --project tools/SqlRunner -c Release -- --tx rollback --ignore-errors --file tests/sql/03_testy_4b_negatywne.sql
-- ============================================================================

-- P1. SP_DODAJ_PYTANIE: nieistniejacy przedmiot -> SQLSTATE 75006
CALL SP_DODAJ_PYTANIE('NIE_ISTNIEJE', 'Podstawy', 'DEMO-BLEDNE P1', 'JEDNOKROTNY', 2, 2,
    'A', 'B', 'C', 'D', 'A', CAST(NULL AS VARCHAR(50)), CAST(NULL AS VARCHAR(50)));

-- P2. SP_DODAJ_PYTANIE: nieznany typ pytania -> SQLSTATE 75002
CALL SP_DODAJ_PYTANIE('BD1', 'Podstawy', 'DEMO-BLEDNE P2', 'ABC', 2, 2,
    'A', 'B', 'C', 'D', 'A', CAST(NULL AS VARCHAR(50)), CAST(NULL AS VARCHAR(50)));

-- P3. SP_DODAJ_PYTANIE: pytanie zamkniete bez wskazanej poprawnej -> SQLSTATE 75008
CALL SP_DODAJ_PYTANIE('BD1', 'Podstawy', 'DEMO-BLEDNE P3', 'JEDNOKROTNY', 2, 2,
    'A', 'B', 'C', 'D', CAST(NULL AS CHAR(1)), CAST(NULL AS VARCHAR(50)), CAST(NULL AS VARCHAR(50)));

-- P4. SP_ZAKONCZ_PODEJSCIE: nieistniejace podejscie -> SQLSTATE 75021
CALL SP_ZAKONCZ_PODEJSCIE(9999);

-- P5. SP_ZAKONCZ_PODEJSCIE: podejscie juz zakonczone (ID 1) -> SQLSTATE 75022
CALL SP_ZAKONCZ_PODEJSCIE(1);

-- P6. SP_ZAKONCZ_PODEJSCIE: podejscie przerwane (ID 16) -> SQLSTATE 75023
CALL SP_ZAKONCZ_PODEJSCIE(16);

-- T1. TRG_PWT_WALIDACJA: zmiana pytania w opublikowanym tescie 1 -> SQLSTATE 75102
UPDATE PYTANIE_W_TESCIE
SET czas_na_pytanie_s = 400
WHERE id_testu = 1 AND id_pytania = 1;

-- T2. TRG_PWT_WALIDACJA: czas pytania dluzszy niz caly test 15 -> SQLSTATE 75103
UPDATE PYTANIE_W_TESCIE
SET czas_na_pytanie_s = 9999
WHERE id_testu = 15 AND id_pytania = 43;

-- T2b. TRG_PWT_WALIDACJA: suma czasow pytan przekracza czas testu 15 -> SQLSTATE 75104
UPDATE PYTANIE_W_TESCIE
SET czas_na_pytanie_s = 1500
WHERE id_testu = 15 AND id_pytania = 43;

-- T3. TRG_ODPOWIEDZ_STUDENTA_WALIDACJA: odpowiedz do zakonczonego podejscia 1 -> SQLSTATE 75202
INSERT INTO ODPOWIEDZ_STUDENTA
    (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzyskane, czas_odpowiedzi_s)
VALUES (1, 1, 1, 1, 1, 30);

-- T4. TRG_ODPOWIEDZ_STUDENTA_WALIDACJA: pytanie zamkniete bez odpowiedzi -> SQLSTATE 75205
INSERT INTO ODPOWIEDZ_STUDENTA
    (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzyskane, czas_odpowiedzi_s)
VALUES (12, 4, NULL, 1, 1, 30);

-- T5. TRG_ODPOWIEDZ_STUDENTA_WALIDACJA: pytanie otwarte ze wskazana odpowiedzia -> SQLSTATE 75204
INSERT INTO ODPOWIEDZ_STUDENTA
    (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzyskane, czas_odpowiedzi_s)
VALUES (12, 3, 9, 1, 1, 30);

-- T6. TRG_ODPOWIEDZ_STUDENTA_WALIDACJA: odpowiedz z innego pytania -> SQLSTATE 75207
INSERT INTO ODPOWIEDZ_STUDENTA
    (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzyskane, czas_odpowiedzi_s)
VALUES (12, 4, 5, 1, 1, 30);

-- T7. TRG_ODPOWIEDZ_STUDENTA_WALIDACJA: bledna odpowiedz z punktami -> SQLSTATE 75208
INSERT INTO ODPOWIEDZ_STUDENTA
    (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzyskane, czas_odpowiedzi_s)
VALUES (12, 4, 10, 1, 1, 30);

-- T8. TRG_ODPOWIEDZ_STUDENTA_WALIDACJA: poprawna odpowiedz bez punktow -> SQLSTATE 75209
INSERT INTO ODPOWIEDZ_STUDENTA
    (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzyskane, czas_odpowiedzi_s)
VALUES (12, 4, 9, 1, 0, 30);

-- T9. TRG_ODPOWIEDZ_STUDENTA_WALIDACJA: punkty powyzej maksimum pytania -> SQLSTATE 75210
INSERT INTO ODPOWIEDZ_STUDENTA
    (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzyskane, czas_odpowiedzi_s)
VALUES (12, 4, 9, 1, 99, 30);
