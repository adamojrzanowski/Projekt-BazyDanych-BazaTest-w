-- ============================================================================
-- Czyszczenie wszystkich tabel projektu (kolejnosc zgodna z kluczami obcymi).
-- Uruchamiac z opcja --ignore-errors, gdy czesc tabel moze jeszcze nie istniec:
--   dotnet run --project tools/SqlRunner -c Release -- --ignore-errors -q --file sql/00_reset.sql
-- ============================================================================

DROP TABLE ODPOWIEDZ_STUDENTA;
DROP TABLE PODEJSCIE;
DROP TABLE PYTANIE_W_TESCIE;
DROP TABLE TEST;
DROP TABLE PYTANIE_TAG;
DROP TABLE TAG;
DROP TABLE ODPOWIEDZ;
DROP TABLE PYTANIE;
DROP TABLE KATEGORIA;
DROP TABLE PRZEDMIOT;
DROP TABLE STUDENT;
DROP TABLE NAUCZYCIEL;
DROP TABLE GRUPA;
DROP TABLE UZYTKOWNIK;
