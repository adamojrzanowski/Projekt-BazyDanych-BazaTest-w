-- ============================================================================
-- System generowania testow — bank pytan
-- Etap 4a: zapytania odczytujace (10+)
-- Plik: sql/05_zapytania.sql
--
-- Uruchomienie:
--   dotnet run --project tools/SqlRunner -c Release -- --file sql/05_zapytania.sql
--
-- Zapytania sa tylko do odczytu — nie zmieniaja danych.
-- ============================================================================

-- ----------------------------------------------------------------------------
-- Q1. Katalog pytan z przedmiotow, ktorych kod zaczyna sie na 'B'
-- Logika: nauczyciel przeglada pytania z BD1, BD2 i BEZ; pytanie moze nie miec
-- kategorii, dlatego LEFT JOIN. Liczba wariantow odpowiedzi jest wyliczana
-- podzapytaniem skorelowanym (dla kazdego pytania osobno).
-- Konstrukcje: INNER JOIN, LEFT JOIN, podzapytanie skorelowane, LIKE, ORDER BY
-- ----------------------------------------------------------------------------
SELECT p.id_pytania,
       p.kod_przedmiotu,
       pr.nazwa AS przedmiot,
       COALESCE(k.nazwa, '(brak kategorii)') AS kategoria,
       p.typ,
       p.poziom_trudnosci,
       p.punktacja,
       (SELECT COUNT(*) FROM ODPOWIEDZ o WHERE o.id_pytania = p.id_pytania) AS liczba_odpowiedzi,
       SUBSTR(p.tresc, 1, 55) AS fragment_tresci
FROM PYTANIE p
JOIN PRZEDMIOT pr ON pr.kod_przedmiotu = p.kod_przedmiotu
LEFT JOIN KATEGORIA k ON k.id_kategorii = p.id_kategorii
WHERE p.kod_przedmiotu LIKE 'B%'
ORDER BY p.kod_przedmiotu, p.id_pytania;

-- ----------------------------------------------------------------------------
-- Q2. Pytania z co najmniej dwoma tagami
-- Logika: wyszukiwanie pytań bogato otagowanych; agregacja w podzapytaniu
-- (GROUP BY + HAVING), lista tagow budowana funkcja LISTAGG.
-- Konstrukcje: INNER JOIN, GROUP BY, HAVING, LISTAGG, ORDER BY, FETCH FIRST
-- ----------------------------------------------------------------------------
SELECT p.id_pytania,
       SUBSTR(p.tresc, 1, 55) AS fragment_tresci,
       x.liczba_tagow,
       x.tagi
FROM PYTANIE p
JOIN (
    SELECT pt.id_pytania,
           COUNT(*) AS liczba_tagow,
           LISTAGG(t.nazwa, ', ') WITHIN GROUP (ORDER BY t.nazwa) AS tagi
    FROM PYTANIE_TAG pt
    JOIN TAG t ON t.id_tagu = pt.id_tagu
    GROUP BY pt.id_pytania
    HAVING COUNT(*) >= 2
) x ON x.id_pytania = p.id_pytania
ORDER BY x.liczba_tagow DESC, p.id_pytania
FETCH FIRST 12 ROWS ONLY;

-- ----------------------------------------------------------------------------
-- Q3. Testy z autorem, liczba pytan, suma punktow i sredni poziom trudnosci
-- Logika: raport kontrolny testow. LEFT JOIN sprawia, ze test bez pytan
-- rowniez pojawilby sie w wyniku (choc regula biznesowa tego zabrania).
-- Konstrukcje: INNER JOIN, LEFT JOIN, GROUP BY, HAVING, ORDER BY, FETCH FIRST
-- ----------------------------------------------------------------------------
SELECT t.kod,
       t.nazwa,
       u.login AS autor,
       COUNT(w.id_pytania) AS liczba_pytan,
       SUM(w.punkty) AS suma_punktow,
       CAST(AVG(CAST(q.poziom_trudnosci AS DECIMAL(4, 2))) AS DECIMAL(4, 2)) AS sredni_poziom
FROM TEST t
JOIN UZYTKOWNIK u ON u.id_uzytkownika = t.id_nauczyciela
LEFT JOIN PYTANIE_W_TESCIE w ON w.id_testu = t.id_testu
LEFT JOIN PYTANIE q ON q.id_pytania = w.id_pytania
GROUP BY t.id_testu, t.kod, t.nazwa, u.login
HAVING COUNT(w.id_pytania) >= 5
ORDER BY suma_punktow DESC, t.kod
FETCH FIRST 10 ROWS ONLY;

-- ----------------------------------------------------------------------------
-- Q4. Studenci, ktorzy nie podeszli do zadnego testu
-- Logika: lista studentow bez historii podejsc (do ponownego zaproszenia).
-- Konstrukcje: INNER JOIN, NOT EXISTS (podzapytanie nieskorelowane), ORDER BY
-- ----------------------------------------------------------------------------
SELECT s.nr_albumu,
       u.login,
       g.kod_grupy,
       s.rok_studiow
FROM STUDENT s
JOIN UZYTKOWNIK u ON u.id_uzytkownika = s.id_uzytkownika
JOIN GRUPA g ON g.id_grupy = s.id_grupy
WHERE NOT EXISTS (
    SELECT 1 FROM PODEJSCIE p WHERE p.id_studenta = s.id_uzytkownika
)
ORDER BY s.nr_albumu;

-- ----------------------------------------------------------------------------
-- Q5. Testy, do ktorych nikt nie podszedl
-- Logika: testy gotowe lub nieopublikowane, ktore nie maja jeszcze zadnego
-- podejscia (kandydaci do publikacji albo archiwizacji).
-- Konstrukcje: INNER JOIN, NOT EXISTS (podzapytanie nieskorelowane), ORDER BY
-- ----------------------------------------------------------------------------
SELECT t.kod,
       t.nazwa,
       t.czy_opublikowany,
       u.login AS autor
FROM TEST t
JOIN UZYTKOWNIK u ON u.id_uzytkownika = t.id_nauczyciela
WHERE NOT EXISTS (
    SELECT 1 FROM PODEJSCIE p WHERE p.id_testu = t.id_testu
)
ORDER BY t.kod;

-- ----------------------------------------------------------------------------
-- Q6. Podejscia z wynikiem powyzej sredniej dla danego testu
-- Logika: porownanie kazdego ukonczonego podejscia ze srednia liczonej tylko
-- dla tego samego testu; podzapytanie skorelowane uzywa p.id_testu.
-- Konstrukcje: INNER JOIN, podzapytanie skorelowane, AVG, ORDER BY, FETCH FIRST
-- ----------------------------------------------------------------------------
SELECT p.id_podejscia,
       u.login AS student,
       t.kod AS test,
       p.wynik_procent,
       CAST((
           SELECT AVG(p2.wynik_procent)
           FROM PODEJSCIE p2
           WHERE p2.id_testu = p.id_testu AND p2.status = 'ZAKONCZONE'
       ) AS DECIMAL(5, 2)) AS srednia_testu
FROM PODEJSCIE p
JOIN STUDENT s ON s.id_uzytkownika = p.id_studenta
JOIN UZYTKOWNIK u ON u.id_uzytkownika = s.id_uzytkownika
JOIN TEST t ON t.id_testu = p.id_testu
WHERE p.status = 'ZAKONCZONE'
  AND p.wynik_procent > (
      SELECT AVG(p2.wynik_procent)
      FROM PODEJSCIE p2
      WHERE p2.id_testu = p.id_testu AND p2.status = 'ZAKONCZONE'
  )
ORDER BY t.kod, p.wynik_procent DESC
FETCH FIRST 15 ROWS ONLY;

-- ----------------------------------------------------------------------------
-- Q7. Studenci, ktorzy zdali wszystkie swoje ukonczone podejscia (wynik >= 50%)
-- Logika: student musi miec co najmniej jedno ukonczone podejscie (EXISTS)
-- i zadnego ukonczonego podejscia ponizej 50% (NOT EXISTS).
-- Konstrukcje: INNER JOIN, EXISTS, NOT EXISTS, GROUP BY, ORDER BY
-- ----------------------------------------------------------------------------
SELECT u.login,
       COUNT(*) AS liczba_ukonczonych_podejsc,
       MIN(p.wynik_procent) AS najnizszy_wynik
FROM PODEJSCIE p
JOIN STUDENT s ON s.id_uzytkownika = p.id_studenta
JOIN UZYTKOWNIK u ON u.id_uzytkownika = s.id_uzytkownika
WHERE p.status = 'ZAKONCZONE'
  AND EXISTS (
      SELECT 1 FROM PODEJSCIE p3
      WHERE p3.id_studenta = p.id_studenta AND p3.status = 'ZAKONCZONE'
  )
  AND NOT EXISTS (
      SELECT 1 FROM PODEJSCIE p2
      WHERE p2.id_studenta = p.id_studenta
        AND p2.status = 'ZAKONCZONE'
        AND p2.wynik_procent < 50
  )
GROUP BY u.id_uzytkownika, u.login
ORDER BY liczba_ukonczonych_podejsc DESC, u.login;

-- ----------------------------------------------------------------------------
-- Q8. Pytania trudniejsze niz co najmniej jedno pytanie z przedmiotu BD1,
--     nalezace do przedmiotow z pierwszych trzech semestrow
-- Logika: ANY porownuje poziom trudnosci z kazdym wynikiem podzapytania;
-- IN filtruje przedmioty po semestrze (podzapytanie nieskorelowane).
-- Konstrukcje: > ANY, IN (podzapytania nieskorelowane), ORDER BY
-- ----------------------------------------------------------------------------
SELECT p.id_pytania,
       p.kod_przedmiotu,
       p.poziom_trudnosci,
       SUBSTR(p.tresc, 1, 60) AS fragment_tresci
FROM PYTANIE p
WHERE p.poziom_trudnosci > ANY (
          SELECT p2.poziom_trudnosci FROM PYTANIE p2 WHERE p2.kod_przedmiotu = 'BD1'
      )
  AND p.kod_przedmiotu IN (
          SELECT pr.kod_przedmiotu FROM PRZEDMIOT pr WHERE pr.semestr <= 3
      )
ORDER BY p.poziom_trudnosci DESC, p.kod_przedmiotu, p.id_pytania;

-- ----------------------------------------------------------------------------
-- Q9. Pytania trudniejsze niz wszystkie pytania z kategorii 'Podstawy' BD1
-- Logika: ALL wymaga, aby poziom byl wiekszy od kazdego elementu podzapytania;
-- pytania bez kategorii sa pomijane w podzapytaniu (filtr IS NOT NULL).
-- Konstrukcje: > ALL (podzapytanie nieskorelowane), IS NOT NULL, ORDER BY
-- ----------------------------------------------------------------------------
SELECT p.id_pytania,
       p.kod_przedmiotu,
       p.poziom_trudnosci,
       SUBSTR(p.tresc, 1, 60) AS fragment_tresci
FROM PYTANIE p
WHERE p.poziom_trudnosci > ALL (
          SELECT p2.poziom_trudnosci
          FROM PYTANIE p2
          WHERE p2.kod_przedmiotu = 'BD1' AND p2.id_kategorii IS NOT NULL
      )
ORDER BY p.poziom_trudnosci DESC, p.id_pytania;

-- ----------------------------------------------------------------------------
-- Q10. Aktywni nauczyciele i ich testy (z uwzglednieniem nauczycieli bez testow)
-- Logika: LEFT JOIN pokazuje takze nauczycieli z zerem testow; NOT IN wylacza
-- nauczycieli majacych test krotszy niz 45 minut.
-- Konstrukcje: INNER JOIN, LEFT JOIN, NOT IN, LIKE, CASE, GROUP BY, ORDER BY
-- ----------------------------------------------------------------------------
SELECT u.login,
       n.tytul,
       COUNT(t.id_testu) AS liczba_testow,
       COALESCE(SUM(CASE WHEN t.czy_opublikowany = 1 THEN 1 ELSE 0 END), 0) AS opublikowane
FROM UZYTKOWNIK u
JOIN NAUCZYCIEL n ON n.id_uzytkownika = u.id_uzytkownika
LEFT JOIN TEST t ON t.id_nauczyciela = n.id_uzytkownika
WHERE u.czy_aktywny = 1
  AND u.login LIKE 'nauczyciel%'
  AND n.id_uzytkownika NOT IN (
      SELECT t2.id_nauczyciela FROM TEST t2 WHERE t2.czas_trwania_min < 45
  )
GROUP BY u.login, n.tytul
ORDER BY liczba_testow DESC, u.login;

-- ----------------------------------------------------------------------------
-- Q11. Hierarchia kategorii ( rekurencyjne CTE )
-- Logika: korzenie to kategorie bez nadkategorii (id_nadkategorii IS NULL);
-- czesc rekurencyjna dolacza podkategorie i buduje sciezke.
-- Konstrukcje: rekurencyjne CTE (WITH), UNION ALL, zlaczenie w WHERE, ORDER BY
-- ----------------------------------------------------------------------------
WITH hier (id_kategorii, kod_przedmiotu, nazwa, poziom, sciezka) AS (
    SELECT k.id_kategorii, k.kod_przedmiotu, k.nazwa, 1, k.nazwa
    FROM KATEGORIA k
    WHERE k.id_nadkategorii IS NULL
    UNION ALL
    SELECT k.id_kategorii, k.kod_przedmiotu, k.nazwa, h.poziom + 1,
           h.sciezka || ' > ' || k.nazwa
    FROM KATEGORIA k, hier h
    WHERE k.id_nadkategorii = h.id_kategorii
)
SELECT kod_przedmiotu,
       nazwa,
       poziom,
       sciezka
FROM hier
ORDER BY kod_przedmiotu, sciezka;

-- ----------------------------------------------------------------------------
-- Q12. Statystyki wynikow wedlug grup (tylko grupy ze srednia >= 40%)
-- Logika: sredni wynik, liczba ukonczonych podejsc i zdawalnosc (prog 50%).
-- Konstrukcje: INNER JOIN, GROUP BY, HAVING, CASE, ORDER BY
-- ----------------------------------------------------------------------------
SELECT g.kod_grupy,
       COUNT(p.id_podejscia) AS liczba_podejsc,
       CAST(AVG(p.wynik_procent) AS DECIMAL(5, 2)) AS sredni_wynik,
       SUM(CASE WHEN p.wynik_procent >= 50 THEN 1 ELSE 0 END) AS zdane,
       CAST(100.0 * SUM(CASE WHEN p.wynik_procent >= 50 THEN 1 ELSE 0 END) / COUNT(*) AS DECIMAL(5, 1)) AS zdawalnosc_proc
FROM GRUPA g
JOIN STUDENT s ON s.id_grupy = g.id_grupy
JOIN PODEJSCIE p ON p.id_studenta = s.id_uzytkownika
WHERE p.status = 'ZAKONCZONE'
GROUP BY g.id_grupy, g.kod_grupy
HAVING AVG(p.wynik_procent) >= 40
ORDER BY sredni_wynik DESC, g.kod_grupy;
