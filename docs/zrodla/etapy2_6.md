
---

# Część II — etapy 2–6: baza, SQL, aplikacja, raporty i dokumentacja

> Poniższe rozdziały (14–23) oraz dodatki A–E rozszerzają dokumentację etapu 1 (rozdziały 1–13)
> o pełny opis realizacji projektu w IBM DB2. Wszystkie materiały źródłowe znajdują się w repozytorium
> Git; każdy etap został zapisany osobnym commitem i tagiem opisanym w `PLAN.md`.

## 14. Rozszerzona specyfikacja problemu (pkt 6a)

### 14.1. Cel systemu

System **generowania testów — bank pytań do kilku przedmiotów** jest warstwą bazodanową i aplikacyjną
służącą do prowadzenia banku pytań oraz komponowania z niego testów. System obsługuje wiele przedmiotów,
kategorie pytań (także hierarchiczne), warianty odpowiedzi, tagi, testy tworzone przez nauczycieli,
podejścia studentów oraz odpowiedzi studentów. Na podstawie danych generowane są raporty PDF
(tabelaryczne, grupowane, z wykresem i w formie formularza).

### 14.2. Aktorzy i zakres aplikacji

| Aktor | Rola w systemie |
|---|---|
| Nauczyciel | autor testów, opiekun banku pytań; korzysta z panelu aplikacji (baza pytań, testy, raporty) |
| Student | uczestnik testów; jego dane, grupy, podejścia i odpowiedzi są przechowywane w bazie i wykorzystywane w raportach |
| Administrator / prowadzący | utrzymuje bazę DB2, uruchamia skrypty SQL i testy |

Zakres funkcjonalny aplikacji klienckiej obejmuje **panel nauczyciela**: przeglądanie, wyszukiwanie,
dodawanie, edycję i usuwanie pytań oraz testów, a także generowanie raportów. Moduł przeprowadzania
egzaminu przez studenta nie jest częścią interfejsu (nie jest wymagany przez specyfikację), natomiast
model danych i raporty obejmują pełny cykl: student → grupa → podejście → odpowiedź studenta.

### 14.3. Wymagania funkcjonalne

1. Prowadzenie banku pytań przypisanych do przedmiotów; pytanie może (ale nie musi) mieć kategorię.
2. Obsługa pytań trzech typów: jednokrotnego wyboru, wielokrotnego wyboru i otwartych.
3. Warianty odpowiedzi dla pytań zamkniętych (co najmniej dwa warianty, co najmniej jeden poprawny);
   pytania otwarte nie mają wariantów odpowiedzi.
4. Tagowanie pytań (wiele tagów na pytanie).
5. Tworzenie testów przez nauczycieli; test ma autora, kod, nazwę, czas trwania i status
   (roboczy/opublikowany) oraz co najmniej jedno pytanie.
6. Dla każdego pytania w teście ustalana jest kolejność, punktacja i czas na pytanie.
7. Rejestracja podejść studentów i odpowiedzi studentów; dla pytań otwartych odpowiedź nie wskazuje
   wariantu (`id_odpowiedzi = NULL`), ale może otrzymać punkty.
8. Automatyczne wyliczanie wyniku procentowego podejścia na podstawie sumy punktów.
9. Raporty PDF: katalog pytań, pytania według kategorii (grupowanie), wyniki według grup (wykres),
   karta testu (formularz); każdy raport ma co najmniej dwa kryteria ustawiane w aplikacji.

### 14.4. Reguły biznesowe i ograniczenia

- Każde pytanie należy do dokładnie jednego przedmiotu; kategoria pytania (jeśli podana) musi należeć
  do tego samego przedmiotu.
- Każdy test ma dokładnie jednego autora (nauczyciela) i co najmniej jedno pytanie.
- Student należy do dokładnie jednej grupy; grupa może mieć wielu studentów.
- Każde podejście należy do jednego studenta i jednego testu; odpowiedź studenta należy do jednego
  podejścia i jednego pytania.
- Pytania z opublikowanego testu nie można dodawać ani modyfikować (wyzwalacz).
- Odpowiedzi do podejścia można dopisywać tylko wtedy, gdy podejście ma status `ROZPOCZETE` (wyzwalacz).
- Nie można usunąć pytania, które ma odpowiedzi studentów; nie można usunąć testu, który ma podejścia.
- Wynik procentowy podejścia jest wyliczany jako `100 * suma punktów uzyskanych / suma punktów testu`.

### 14.5. Wymagania pozafunkcjonalne

- Baza danych: IBM DB2 12.1, lokalna instancja `DB2`, baza `BANKTEST`, połączenie TCP/IP `127.0.0.1:25000`.
- Aplikacja: C# / .NET 10 / WinForms, provider `Net.IBM.Data.Db2`.
- Raporty: FastReport Open Source + OxyPlot, eksport PDF bez zależności od zewnętrznego serwera raportowego.
- Wszystkie skrypty SQL i testy są uruchamialne ponownie; dane demonstracyjne są deterministyczne.
- Kod źródłowy, SQL, diagramy, raporty i dokumentacja są wersjonowane w Git.

---

## 15. Model relacyjny i konwersja z modelu ER (pkt 6c)

### 15.1. Zastosowane reguły konwersji

1. **Encja → tabela**, atrybut → kolumna, identyfikator → `PRIMARY KEY`.
2. **Związek 1:N** → klucz obcy po stronie „wiele” (`PYTANIE.kod_przedmiotu`, `KATEGORIA.kod_przedmiotu`,
   `TEST.id_nauczyciela`, `ODPOWIEDZ.id_pytania`, `STUDENT.id_grupy`, `PODEJSCIE.id_studenta`,
   `PODEJSCIE.id_testu`, `ODPOWIEDZ_STUDENTA.id_podejscia`, `ODPOWIEDZ_STUDENTA.id_pytania`).
3. **Związek M:N z atrybutami** `TEST–PYTANIE` → tabela `PYTANIE_W_TESCIE` z kluczem złożonym
   `(id_testu, id_pytania)` oraz atrybutami związku: `kolejnosc`, `punkty`, `czas_na_pytanie_s`.
4. **Atrybut wielowartościowy** `tagi` → tabele `TAG` i `PYTANIE_TAG` (związek M:N `PYTANIE–TAG`).
5. **Hierarchia encji** `UŻYTKOWNIK → NAUCZYCIEL / STUDENT` → dwie tabele podtypów z kluczem głównym
   będącym jednocześnie kluczem obcym do `UZYTKOWNIK` (`PK = FK`); hierarchia jest zupełna i rozłączna.
6. **Związek unarny** `PODKATEGORIA` → kolumna `KATEGORIA.id_nadkategorii` (FK do tej samej tabeli,
   `NULL` dla korzenia, `ON DELETE SET NULL`).
7. **Udział opcjonalny** → kolumny dopuszczające `NULL`: `KATEGORIA.id_nadkategorii`,
   `PYTANIE.id_kategorii`, `ODPOWIEDZ_STUDENTA.id_odpowiedzi`, `PYTANIE_W_TESCIE.czas_na_pytanie_s`,
   `PODEJSCIE.data_zakonczenia`, `PODEJSCIE.wynik_procent`, `ODPOWIEDZ_STUDENTA.czas_odpowiedzi_s`.
8. **Udział obowiązkowy** → `NOT NULL` oraz klucze obce z polityką `ON DELETE RESTRICT` lub `CASCADE`
   zgodnie z zależnością egzystencjalną (np. odpowiedź nie istnieje bez pytania → `CASCADE`,
   pytanie użyte w teście nie może zostać usunięte → `RESTRICT`).
9. **Klucze sztuczne** (`GENERATED BY DEFAULT AS IDENTITY`) dla wygody aplikacji; kody naturalne
   (`kod_przedmiotu`, `kod`, `nr_albumu`, `login`, `email`) mają ograniczenia `UNIQUE`.

### 15.2. Wynikowy schemat — 14 tabel

| Tabela | Klucz główny | Klucze obce / ważne ograniczenia |
|---|---|---|
| `UZYTKOWNIK` | `id_uzytkownika` | `login` UQ, `email` UQ, `czy_aktywny` CHECK 0/1 |
| `NAUCZYCIEL` | `id_uzytkownika` (PK=FK) | FK → `UZYTKOWNIK` ON DELETE CASCADE |
| `GRUPA` | `id_grupy` | `kod_grupy` UQ, `semestr` CHECK 1–8 |
| `STUDENT` | `id_uzytkownika` (PK=FK) | FK → `UZYTKOWNIK` CASCADE, FK → `GRUPA` RESTRICT, `nr_albumu` UQ |
| `PRZEDMIOT` | `kod_przedmiotu` | `nazwa` UQ, `semestr` 1–8, `ects` 1–30 |
| `KATEGORIA` | `id_kategorii` | FK → `PRZEDMIOT`, FK → `KATEGORIA` (SET NULL), UQ `(kod_przedmiotu, nazwa)`, UQ `(id_kategorii, kod_przedmiotu)`, CHECK `id_nadkategorii <> id_kategorii` |
| `TAG` | `id_tagu` | `nazwa` UQ |
| `PYTANIE` | `id_pytania` | FK → `PRZEDMIOT`, złożony FK `(id_kategorii, kod_przedmiotu)` → `KATEGORIA` (kategoria z tego samego przedmiotu), CHECK typu, poziomu i punktacji |
| `ODPOWIEDZ` | `id_odpowiedzi` | FK → `PYTANIE` CASCADE, UQ `(id_pytania, kolejnosc)`, CHECK `czy_poprawna IN (0,1)` |
| `PYTANIE_TAG` | `(id_pytania, id_tagu)` | oba FK CASCADE |
| `TEST` | `id_testu` | FK → `NAUCZYCIEL` RESTRICT, `kod` UQ, CHECK czasu 5–300 i publikacji 0/1 |
| `PYTANIE_W_TESCIE` | `(id_testu, id_pytania)` | FK → `TEST` CASCADE, FK → `PYTANIE` RESTRICT, UQ `(id_testu, kolejnosc)`, CHECK punktów i czasu |
| `PODEJSCIE` | `id_podejscia` | FK → `STUDENT` RESTRICT, FK → `TEST` RESTRICT, CHECK statusu, wyniku 0–100 i dat |
| `ODPOWIEDZ_STUDENTA` | `id_odp_studenta` | FK → `PODEJSCIE` CASCADE, FK → `PYTANIE` RESTRICT, FK → `ODPOWIEDZ` RESTRICT, CHECK punktów i czasu |

Dodatkowo utworzono 12 indeksów niekluczowych wspierających wyszukiwanie i raporty (m.in.
`ix_pyt_przedmiot`, `ix_pyt_kategoria`, `ix_pwt_pytanie`, `ix_podej_student`, `ix_odpstud_podej`).
Łącznie schemat zawiera **14 tabel, 18 kluczy obcych, 23 ograniczenia CHECK i 38 indeksów**.

### 15.3. Diagram modelu relacyjnego

![Model relacyjny — 14 tabel](diagramy/podglad_relacyjny.png)

Plik edytowalny: `diagramy/04_model_relacyjny.drawio`; generator diagramu:
`tools/generuj_diagram_relacyjny.py`.

### 15.4. Uwagi do konwersji i normalizacji

- Schemat jest w **3. postaci normalnej (3NF)**: atrybuty niekluczowe zależą wyłącznie od klucza
  głównego; dane słownikowe (przedmioty, kategorie, tagi, grupy) są wydzielone.
- W stosunku do szkicu z etapu 1 dodano `KATEGORIA.kod_przedmiotu` (realizacja związku
  `PRZEDMIOT–KATEGORIA`) oraz złożony klucz obcy `PYTANIE(id_kategorii, kod_przedmiotu)`, który
  wymusza, aby przypisana kategoria pochodziła z tego samego przedmiotu co pytanie.
- Minima biznesowe („test ma co najmniej jedno pytanie”, „grupa ma co najmniej jednego studenta”)
  nie są wyrażalne pojedynczym ograniczeniem tabeli i są egzekwowane przez logikę aplikacji,
  procedury oraz testy weryfikacyjne.
- Skrypt DDL: `sql/01_schemat.sql`; czyszczenie: `sql/00_reset.sql`.

---

## 16. IBM DB2 — środowisko, konfiguracja i uruchomienie

### 16.1. Instalacja i naprawa środowiska

- Zainstalowany produkt: **IBM DB2 12.1.6000.324 (DB2COPY1)** w `E:\IBM DB2`, instancja `DB2`,
  usługa `DB2-0`, port TCP/IP **25000**.
- Przyczyną początkowych problemów było włączone w Windows **Beta: Use Unicode UTF-8**
  (`ACP = 65001`), którego DB2 12.1 nie obsługuje. Objawiało się to błędami
  `SQLO_UNKCPCC` przy starcie usługi oraz `SQL10007N`/`SQL0805N`. Wyłączono tę opcję
  (`ACP=1252`, `OEMCP=850`, `MACCP=10000`), ustawiono `DB2CODEPAGE=1252` i zrestartowano system.
- Po restarcie zweryfikowano: `CREATE DATABASE`, `CONNECT`, `SELECT` oraz połączenie z .NET
  (`Net.IBM.Data.Db2`). Testowa baza `OC_PING` została usunięta.
- `db2cmd.exe` okazało się zawodne przy ścieżce instalacji ze spacją (`E:\IBM DB2`); do wykonywania
  skryptów używany jest własny runner .NET (`tools/SqlRunner`) korzystający z providera
  `Net.IBM.Data.Db2` oraz polecenia `db2.exe` uruchamiane w razie potrzeby przez administratora.

### 16.2. Baza projektu i połączenie

- Baza: **`BANKTEST`** (nazwa maks. 8 znaków — wymóg DB2).
- Połączenie: `Server=127.0.0.1:25000;Database=BANKTEST;UID=admin;PWD=admin;`
  (plik `aplikacja/src/SystemGenerowaniaTestow/appsettings.json`; można nadpisać zmienną
  środowiskową `DB2_CONNECTION`).
- Wszystkie obiekty znajdują się w domyślnym schemacie `ADMIN`.

### 16.3. Kolejność uruchamiania skryptów

```powershell
# 1. czyszczenie (opcjonalne, gdy tabele już istnieją)
dotnet run --project tools/SqlRunner -c Release -- --ignore-errors --quiet --file sql/00_reset.sql
# 2. schemat (14 tabel, ograniczenia, indeksy)
dotnet run --project tools/SqlRunner -c Release -- --file sql/01_schemat.sql
# 3. dane testowe (715 wierszy, każda tabela >= 15)
dotnet run --project tools/SqlRunner -c Release -- --file sql/02_dane.sql
# 4. procedury i wyzwalacze
dotnet run --project tools/SqlRunner -c Release -- --file sql/06_procedury.sql
dotnet run --project tools/SqlRunner -c Release -- --file sql/07_wyzwalacze.sql
# 5. pełny test odtworzenia bazy, SQL, aplikacji i raportów
powershell -ExecutionPolicy Bypass -File tests/run_all.ps1
```

Runner obsługuje:
- `--file <plik>` — wykonanie skryptu z podziałem na instrukcje (także `--#SET TERMINATOR @`),
- `--tx rollback` / `--tx commit` — wykonanie całego pliku w transakcji (demonstracje sekwencji),
- `--ignore-errors` — kontynuacja po błędach (testy negatywne wyzwalaczy/procedur),
- `--quiet` — tryb cichy.

### 16.4. Wynik pełnego testu

Skrypt `tests/run_all.ps1` odtwarza bazę od zera, ładuje dane, tworzy procedury i wyzwalacze,
wykonuje wszystkie zapytania, sekwencje, demonstracje i testy negatywne, uruchamia 24 testy
repozytoriów aplikacji oraz generuje 8 przykładowych raportów PDF. Ostatni wynik:
**`WYNIK: WSZYSTKIE TESTY PRZESZLY.`** Logi znajdują się w `docs/generated/`.

---

## 17. Dane testowe (pkt 6d)

Dane generuje deterministyczny skrypt `tools/generuj_dane.py` (ziarno `20261227`) do pliku
`sql/02_dane.sql` (724 instrukcje). Liczby wierszy w tabelach:

{{TABELE_PODSUMOWANIE}}

Każda z 14 tabel ma **co najmniej 15 wierszy** (od 15 do 180). Po wstawieniu danych liczniki
`IDENTITY` są restartowane (`ALTER TABLE ... ALTER COLUMN ... RESTART WITH ...`), aby kolejne
wstawienia z aplikacji nie kolidowały z danymi demonstracyjnymi.

Dane zostały dobrane tak, aby udowadniać działanie zapytań, procedur, wyzwalaczy i raportów:
- 5 nauczycieli nie ma żadnego testu (`nauczyciel11`–`nauczyciel15`), 4 studentów nie ma podejść,
- istnieją pytania bez kategorii (15 pytań otwartych) oraz kategorie bez pytań (5 podkategorii),
- istnieją testy opublikowane bez podejść, testy robocze i testy z podejściami,
- 40 podejść ma różne statusy (`ZAKONCZONE`, `ROZPOCZETE`, `PRZERWANE`), a wyniki grup są zróżnicowane,
- 57 powiązań `PYTANIE_TAG` obejmuje 30 tagów; 3 pytania zamknięte mają po jednym tagu.

Pełne wydruki zawartości wszystkich tabel (715 wierszy) znajdują się w **Dodatku A**.

---

## 18. Sekwencje DML i zapytania SQL (pkt 6e)

### 18.1. Sekwencje dopisujące dane (5)

Plik: `sql/03_sekwencje_dodawanie.sql`; pełny kod i wyniki: **Dodatek C.1–C.2**.
Wszystkie sekwencje są wykonywane w transakcji wycofanej (`--tx rollback`), więc nie zmieniają
danych bazowych.

| Nr | Sekwencja | Logika biznesowa | Tabele |
|---|---|---|---|
| A1 | Dodanie pytania z odpowiedziami i tagami | `INSERT` pytania z kategorią wybraną po nazwie, 4 odpowiedzi, nowy tag, powiązania `PYTANIE_TAG`; wynik: podsumowanie pytania | `PYTANIE`, `ODPOWIEDZ`, `TAG`, `PYTANIE_TAG`, `KATEGORIA` |
| A2 | Utworzenie testu z pytaniami | `INSERT` testu (autor po loginie), `INSERT` 4 pytań BD1 z kolejnością z `ROW_NUMBER()` | `TEST`, `PYTANIE_W_TESCIE`, `UZYTKOWNIK`, `PYTANIE` |
| A3 | Dodanie konta nauczyciela | `INSERT` do nadencji `UZYTKOWNIK`, następnie `INSERT` podtypu `NAUCZYCIEL` | `UZYTKOWNIK`, `NAUCZYCIEL` |
| A4 | Dodanie studenta do grupy | `INSERT` konta, `INSERT` studenta z grupą wybraną po kodzie `INF-2A` | `UZYTKOWNIK`, `STUDENT`, `GRUPA` |
| A5 | Rozpoczęcie podejścia i zapis odpowiedzi | `INSERT` podejścia `ROZPOCZETE`, odpowiedź na pytanie zamknięte (poprawna), odpowiedź na pytanie otwarte (`id_odpowiedzi = NULL`) | `PODEJSCIE`, `ODPOWIEDZ_STUDENTA`, `PYTANIE_W_TESCIE`, `ODPOWIEDZ`, `TEST` |

### 18.2. Sekwencje modyfikujące i usuwające (5)

Plik: `sql/04_sekwencje_modyfikacje_usuwanie.sql`; pełny kod i wyniki: **Dodatek C.3–C.4**.

| Nr | Sekwencja | Logika biznesowa | Tabele |
|---|---|---|---|
| B1 | Edycja pytania (treść, punktacja, odpowiedzi, tagi) | `UPDATE` pytania, wymiana wariantów odpowiedzi i tagów; wybrano pytanie 23 bez odpowiedzi studentów | `PYTANIE`, `ODPOWIEDZ`, `PYTANIE_TAG`, `TAG` |
| B2 | Publikacja testu i zmiana czasu | `UPDATE` testu `HUR-KOL`: publikacja i zmiana czasu 45 → 50 min | `TEST` |
| B3 | Zamiana kolejności i punktacji pytań w teście | Test nieopublikowany 15: kolejność tymczasowa 99, zamiana miejsc i korekta punktów (obejście `UNIQUE`) | `PYTANIE_W_TESCIE` |
| B4 | Bezpieczne usunięcie pytania | Usunięcie powiązań z testami, odpowiedzi, tagów i pytania, każdy krok z `NOT EXISTS` względem `ODPOWIEDZ_STUDENTA` | `PYTANIE_W_TESCIE`, `ODPOWIEDZ`, `PYTANIE_TAG`, `PYTANIE` |
| B5 | Usunięcie testu bez podejść | Próba usunięcia `SQL-01` usuwa 0 wierszy (są podejścia); usunięcie `PRJ-KOL` usuwa test i kaskadowo pytania | `TEST`, `PYTANIE_W_TESCIE`, `PODEJSCIE` |

### 18.3. Zapytania odczytujące (12)

Plik: `sql/05_zapytania.sql`; pełny kod: **Dodatek B.1**, pełne przykładowe odpowiedzi:
**Dodatek B.2**. Wszystkie zapytania są tylko do odczytu.

| Nr | Logika biznesowa | Główne konstrukcje | Liczba wierszy |
|---|---|---|---:|
| Q1 | Katalog pytań z przedmiotów o kodzie zaczynającym się na `B`; kategoria opcjonalna, liczba odpowiedzi | INNER JOIN, LEFT JOIN, podzapytanie skorelowane, LIKE, ORDER BY | 9 |
| Q2 | Pytania z co najmniej dwoma tagami; lista tagów | INNER JOIN, GROUP BY, HAVING, LISTAGG, ORDER BY, FETCH FIRST | 12 |
| Q3 | Testy z autorem, liczbą pytań, sumą punktów i średnim poziomem | INNER JOIN, LEFT JOIN, GROUP BY, HAVING, ORDER BY | 10 |
| Q4 | Studenci bez żadnego podejścia | INNER JOIN, NOT EXISTS, ORDER BY | 4 |
| Q5 | Testy, do których nikt nie podszedł | INNER JOIN, NOT EXISTS, ORDER BY | 6 |
| Q6 | Podejścia powyżej średniej dla danego testu | INNER JOIN, podzapytanie skorelowane, AVG, ORDER BY | 15 |
| Q7 | Studenci, którzy zdali wszystkie swoje ukończone podejścia (≥ 50%) | EXISTS, NOT EXISTS, GROUP BY, ORDER BY | 7 |
| Q8 | Pytania trudniejsze niż co najmniej jedno pytanie z BD1 (przedmioty z sem. ≤ 3) | `> ANY`, `IN`, podzapytania nieskorelowane, ORDER BY | 12 |
| Q9 | Pytania trudniejsze niż wszystkie pytania z kategorii „Podstawy” BD1 | `> ALL`, podzapytanie nieskorelowane, ORDER BY | 13 |
| Q10 | Aktywni nauczyciele i ich testy (także bez testów), bez testów krótszych niż 45 min | INNER JOIN, LEFT JOIN, NOT IN, LIKE, CASE, GROUP BY | 11 |
| Q11 | Hierarchia kategorii z poziomem i ścieżką | rekurencyjne CTE, UNION ALL, ORDER BY | 35 |
| Q12 | Statystyki wyników według grup (grupy ze średnią ≥ 40%) | INNER JOIN, GROUP BY, HAVING, CASE, ORDER BY | 11 |

### 18.4. Macierz pokrycia wymaganej składni SQL

| Konstrukcja | Q1 | Q2 | Q3 | Q4 | Q5 | Q6 | Q7 | Q8 | Q9 | Q10 | Q11 | Q12 |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| INNER JOIN | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |  |  | ✓ |  | ✓ |
| LEFT JOIN | ✓ |  | ✓ |  |  |  |  |  |  | ✓ |  |  |
| GROUP BY |  | ✓ | ✓ |  |  |  | ✓ |  |  | ✓ |  | ✓ |
| HAVING |  | ✓ | ✓ |  |  |  |  |  |  |  |  | ✓ |
| ORDER BY | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Podzapytanie skorelowane | ✓ |  |  |  |  | ✓ | ✓ |  |  |  |  |  |
| Podzapytanie nieskorelowane |  | ✓ |  | ✓ | ✓ |  |  | ✓ | ✓ | ✓ |  |  |
| IN |  |  |  |  |  |  |  | ✓ |  |  |  |  |
| ANY |  |  |  |  |  |  |  | ✓ |  |  |  |  |
| ALL |  |  |  |  |  |  |  |  | ✓ |  |  |  |
| EXISTS / NOT EXISTS |  |  |  | ✓ | ✓ |  | ✓ |  |  |  |  |  |
| LIKE | ✓ |  |  |  |  |  |  |  |  | ✓ |  |  |

Uwagi techniczne DB2:
- rekurencyjne CTE w DB2 nie używa słowa `RECURSIVE` i w części rekurencyjnej nie może zawierać
  `JOIN ... ON` — związek zapisano w `WHERE`;
- `LISTAGG` służy do budowy listy tagów oraz wariantów odpowiedzi;
- funkcje agregujące i `CAST` na `DECFLOAT` użyto tam, gdzie potrzebna jest dokładna wartość procentowa;
- w Q1, Q2 i Q6 użyto `SUBSTR` na `CLOB`/`VARCHAR`; w kartach testu stosowano `RTRIM` dla `VARCHAR`,
  aby uniknąć dopełniania spacjami.

---

## 19. Procedury składowane i wyzwalacze (pkt 6f)

Pełny kod: **Dodatek D.1**. Demonstracja poprawna: **Dodatek D.2**. Testy negatywne:
**Dodatek D.3**. Weryfikacja obiektów: **Dodatek D.4**.

### 19.1. Procedura `SP_DODAJ_PYTANIE`

- **Cel:** dodanie pytania wraz z czterema odpowiedziami (dla typów zamkniętych) i maksymalnie dwoma
  tagami; zwraca dwa zbiory wyników (podsumowanie pytania oraz listę odpowiedzi).
- **Parametry:** kod przedmiotu, nazwa kategorii (opcjonalna), treść, typ, poziom, punktacja,
  odpowiedzi A–D, oznaczenie poprawnej (`A`–`D`), dwa tagi (opcjonalne).
- **Konstrukcje:** pętla `FOR v_ans AS SELECT ... FROM ODPOWIEDZ ... DO ... END FOR` (zliczanie
  poprawnych odpowiedzi), liczne `IF`, `CONTINUE HANDLER FOR NOT FOUND`, `EXIT HANDLER FOR SQLSTATE '23505'`,
  własne wyjątki `SIGNAL SQLSTATE '750xx'`, dwa kursory `WITH RETURN TO CALLER` (`DYNAMIC RESULT SETS 2`).
- **Przykład:** `CALL SP_DODAJ_PYTANIE('BD1', 'Podstawy', 'DEMO-PROC: ...', 'JEDNOKROTNY', 2, 2, 'Odpowiedz A', ..., 'A', 'demo-proc', 'db2');`
  → wynik 1: `KOD_PRZEDMIOTU=BD1`, `KATEGORIA=Podstawy`, `TYP=JEDNOKROTNY`, `LICZBA_ODPOWIEDZI=4`,
  `POPRAWNE_ODPOWIEDZI=1`, `LICZBA_TAGOW=2`; wynik 2: cztery wiersze odpowiedzi (A poprawna).
- **Pytanie otwarte:** wywołanie z `p_typ='OTWARTY'` i pustymi odpowiedziami dodaje pytanie bez
  wariantów odpowiedzi (wynik 2 ma 0 wierszy).

### 19.2. Procedura `SP_ZAKONCZ_PODEJSCIE`

- **Cel:** zamknięcie podejścia o statusie `ROZPOCZETE`: suma punktów odpowiedzi, wyliczenie wyniku
  procentowego, aktualizacja `PODEJSCIE` i zwrócenie dwóch zbiorów wyników (podsumowanie oraz
  szczegóły wszystkich pytań testu z punktami uzyskanymi).
- **Konstrukcje:** pętla `FOR v_odp AS SELECT punkty_uzyskane FROM ODPOWIEDZ_STUDENTA ...`,
  `IF` (walidacje), `CONTINUE HANDLER FOR NOT FOUND`, własne wyjątki `SIGNAL SQLSTATE '7502x'`,
  dwa kursory `WITH RETURN TO CALLER`.
- **Przykład:** `CALL SP_ZAKONCZ_PODEJSCIE(12);` — podejście 12 (student13, test `BD1-KOL1`,
  status `ROZPOCZETE`) po wcześniejszym dopisaniu odpowiedzi na pytania 3 i 4 ma 4 odpowiedzi,
  3 punkty z 11 możliwych → wynik **27,27%**, status `ZAKONCZONE`, data zakończenia ustawiona.
  Drugi zbiór wyników zawiera 5 wierszy (pytania 1–5) z punktami maksymalnymi i uzyskanymi.
- **Błędy:** nieistniejące podejście (`75021`), już zakończone (`75022`), status inny niż `ROZPOCZETE`
  (`75023`), brak odpowiedzi (`75024`).

### 19.3. Wyzwalacz `TRG_PWT_WALIDACJA`

- **Moment:** `BEFORE INSERT OR UPDATE ON PYTANIE_W_TESCIE`, `FOR EACH ROW`.
- **Reguły:** test musi istnieć (`75101`); nie wolno dodawać ani zmieniać pytań w opublikowanym teście
  (`75102`); pojedynczy czas pytania nie może przekraczać czasu testu (`75103`); suma czasów pytań
  w teście (pętla `FOR` po pozostałych wierszach `PYTANIE_W_TESCIE`) nie może przekraczać czasu testu
  (`75104`).
- **Obsługa wyjątków:** `CONTINUE HANDLER FOR NOT FOUND`; własne wyjątki `SIGNAL`.
- **Dowód działania (Dodatek D.2–D.3):**
  - poprawna zmiana `czas_na_pytanie_s = 333` dla testu 15 (nieopublikowany) kończy się sukcesem;
  - aktualizacja pytania w opublikowanym teście 1 → `SQLSTATE 75102` i komunikat o zakazie zmian;
  - ustawienie czasu 9999 s w teście 15 → `SQLSTATE 75103`;
  - ustawienie czasu 1500 s (suma z pozostałymi pytaniami > 2400 s) → `SQLSTATE 75104`.

### 19.4. Wyzwalacz `TRG_ODPOWIEDZ_STUDENTA_WALIDACJA`

- **Moment:** `BEFORE INSERT OR UPDATE ON ODPOWIEDZ_STUDENTA`, `FOR EACH ROW`.
- **Reguły:** podejście musi istnieć (`75201`) i mieć status `ROZPOCZETE` (`75202`); pytanie musi
  istnieć (`75203`); pytanie otwarte nie może mieć wskazanej odpowiedzi (`75204`); pytanie zamknięte
  wymaga odpowiedzi (`75205`) i `czy_zaznaczona = 1` (`75206`); wskazana odpowiedź musi należeć do
  pytania (`75207`, sprawdzane pętlą `FOR` po wariantach odpowiedzi); niepoprawna odpowiedź nie może
  mieć punktów (`75208`), poprawna musi mieć dodatnie punkty (`75209`); punkty nie mogą przekraczać
  maksimum pytania (`75210`).
- **Konstrukcje:** pętla `FOR v_ans AS SELECT id_odpowiedzi, czy_poprawna FROM ODPOWIEDZ ...`,
  `IF`, `CONTINUE HANDLER FOR NOT FOUND`, własne wyjątki `SIGNAL`.
- **Dowód działania:** poprawne dopisanie odpowiedzi na pytania 4 (zamknięte, poprawna odpowiedź ID 9,
  1 pkt) i 3 (otwarte, `id_odpowiedzi = NULL`, 2 pkt) do podejścia 12 kończy się sukcesem i jest
  widoczne w zapytaniu kontrolnym; wszystkie 9 przypadków błędnych z testów negatywnych zwraca
  oczekiwane kody `752xx`.

### 19.5. Zestawienie własnych kodów SQLSTATE

| Kod | Obiekt | Znaczenie |
|---|---|---|
| 75001–75010 | `SP_DODAJ_PYTANIE` | walidacja danych pytania, przedmiotu, kategorii, odpowiedzi i tagów |
| 75020–75025 | `SP_ZAKONCZ_PODEJSCIE` | walidacja podejscia, statusu, odpowiedzi i punktacji testu |
| 75101–75104 | `TRG_PWT_WALIDACJA` | walidacja testu, publikacji i czasów pytania |
| 75201–75210 | `TRG_ODPOWIEDZ_STUDENTA_WALIDACJA` | walidacja podejscia, pytania, wariantu odpowiedzi i punktów |

Wszystkie własne wyjątki są zgłaszane przez `SIGNAL SQLSTATE ... SET MESSAGE_TEXT = ...`, a w
procedurach dodatkowo obsługiwane są wyjątki systemowe (`NOT FOUND`, naruszenie unikalności `23505`).
Zwracanie wielu wierszy i kolumn realizują obie procedury przez `DYNAMIC RESULT SETS` i kursory
`WITH RETURN TO CALLER` (wyzwalacze w DB2 nie zwracają zbiorów wyników).

---

## 20. Aplikacja kliencka i integracja raportów (pkt 6g, 6h)

### 20.1. Architektura

- Solution: `aplikacja/SystemGenerowaniaTestow.slnx`.
- Projekt: `aplikacja/src/SystemGenerowaniaTestow/SystemGenerowaniaTestow.csproj`
  (`net10.0-windows`, WinForms, `Net.IBM.Data.Db2`, `FastReport.OpenSource`,
  `FastReport.OpenSource.Export.PdfSimple`, `OxyPlot.WindowsForms`).
- Warstwy:
  - `Db.cs`, `AppConfig.cs` — połączenie z DB2 i konfiguracja (`appsettings.json`, `DB2_CONNECTION`),
  - `PytaniaRepository.cs`, `TestyRepository.cs`, `RaportyRepository.cs` — dostęp do danych (parametryzowane zapytania),
  - `RaportService.cs` — budowa raportów FastReport i wykresów OxyPlot,
  - `MainForm.cs`, `PytanieEditForm.cs`, `TestEditForm.cs` — interfejs użytkownika,
  - `Models.cs` — modele widoków i formularzy.
- Testy repozytoriów: `tests/aplikacja/SystemGenerowaniaTestow.Testy/` — 24 testy (wynik:
  `ZAKONCZONO TESTOW: 24`).

### 20.2. Widok „Baza pytań” (master-detail)

- Tabela pytań (master) nie pokazuje technicznych identyfikatorów — widoczne są nazwy przedmiotu,
  kategorii, treść, typ, poziom, punktacja, tagi i liczba odpowiedzi.
- Filtry: przedmiot, kategoria (zawężana do przedmiotu), typ, poziom, tag, fragment treści (LIKE).
- Dolny panel (detail) pokazuje odpowiedzi aktualnie wybranego pytania — równocześnie widocznych jest
  wiele wierszy pytań i powiązane wiersze `ODPOWIEDZ` (klucz obcy `id_pytania`).
- Operacje: dodawanie, edycja i usuwanie pytań; formularz dodawania/edycji ukrywa klucze (przedmiot,
  kategoria i tagi wybierane po nazwach; identyfikatory generuje DB2).
- Walidacja formularza: treść wymagana; pytanie zamknięte wymaga co najmniej 2 odpowiedzi i poprawnej;
  pytanie jednokrotnego wyboru wymaga dokładnie jednej poprawnej; pytanie otwarte nie ma wariantów.

### 20.3. Widok „Testy” (master-detail)

- Tabela testów (master): kod, nazwa, autor, czas, status, liczba pytań, suma punktów.
- Filtry: autor, status (opublikowany/roboczy), kod lub nazwa.
- Dolny panel (detail): pytania wybranego testu (`PYTANIE_W_TESCIE` połączone z `PYTANIE` i
  `PRZEDMIOT`) z kolejnością, typem, poziomem, punktami i czasem.
- Operacje: dodawanie testu (autor wybierany z listy nauczycieli, pytania zaznaczane na liście opisowej),
  edycja testu roboczego, usuwanie testu bez podejść, publikacja/cofnięcie publikacji.
- Edycja opublikowanego testu jest zablokowana w interfejsie i repozytorium (spójne z wyzwalaczem).

### 20.4. Powiązanie operacji aplikacji z sekwencjami SQL

| Operacja w aplikacji | Metoda repozytorium | Odpowiednik w SQL |
|---|---|---|
| Dodanie pytania z odpowiedziami i tagami | `PytaniaRepository.DodajPytanie` | A1 |
| Edycja pytania (treść, punktacja, odpowiedzi, tagi) | `PytaniaRepository.EdytujPytanie` | B1 |
| Usunięcie pytania | `PytaniaRepository.UsunPytanie` | B4 |
| Dodanie testu z pytaniami | `TestyRepository.DodajTest` | A2 |
| Edycja testu (dane + zestaw pytań) | `TestyRepository.EdytujTest` | B3 |
| Usunięcie testu | `TestyRepository.UsunTest` | B5 |
| Publikacja / cofnięcie publikacji | `TestyRepository.PrzelaczPublikacje` | B2 |

Wszystkie operacje modyfikujące korzystają z `BeginTransaction()`, `Commit()` i `Rollback()`.
Aplikacja używa 10 tabel w widokach CRUD (wymagane min. 6), a raporty sięgają łącznie po wszystkie
14 tabel.

### 20.5. Zrzuty ekranu interfejsu

**Baza pytań — master-detail (pytanie → odpowiedzi):**

![Baza pytań](docs/screenshots/01_baza_pytan.png)

**Testy — master-detail (test → pytania w teście):**

![Testy](docs/screenshots/02_testy.png)

**Formularz dodawania pytania (ukryte klucze, odpowiedzi, tagi):**

![Dodawanie pytania](docs/screenshots/03_dodaj_pytanie.png)

**Formularz dodawania testu (autor i pytania wybierane opisowo):**

![Dodawanie testu](docs/screenshots/04_dodaj_test.png)

**Zakładka Raporty — wybór raportu i kryteria:**

![Raporty](docs/screenshots/05_raporty.png)

**Zakładka Raporty — kryteria raportu z wykresem (test i grupa):**

![Raporty — wyniki według grup](docs/screenshots/06_raporty_wyniki.png)

### 20.6. Integracja raportów (FastReport Open Source + OxyPlot)

Raporty są budowane programowo w `RaportService` i eksportowane do PDF przez `PDFSimpleExport`.
Dane pobiera `RaportyRepository` zapytaniami parametryzowanymi; kryteria pochodzą z formularza w
zakładce **Raporty**. Każdy raport ma dwa kryteria:

| Raport | Kryterium 1 | Kryterium 2 | Cecha wymagana |
|---|---|---|---|
| 1. Katalog pytań | przedmiot | typ pytania | raport tabelaryczny |
| 2. Pytania według kategorii | przedmiot | minimalny poziom trudności | grupowanie (`GroupHeaderBand`) |
| 3. Wyniki według grup | test | grupa (wszystkie lub konkretna) | wykres (`OxyPlot`) + tabela |
| 4. Karta testu | test | typ pytań | formularz z polami i listą pytań |

Kluczowe elementy integracji (`RaportService.cs`):

```csharp
// eksport raportu FastReport do PDF
report.RegisterData(table, "Katalog");
report.GetDataSource("Katalog")!.Enabled = true;
...
report.Prepare();
using var pdf = new PDFSimpleExport();
report.Export(pdf, sciezkaPdf);

// grupowanie w raporcie 2
var groupHeader = new GroupHeaderBand {
    Condition = "[Kategorie.Kategoria]", FillColor = LightBlue, Height = Mm(10) };
page.Bands.Add(groupHeader);
groupHeader.Data = dataBand;

// wykres OxyPlot jako PNG osadzany w raporcie 3
var chartPng = CreateChartPng(table);
page.ReportTitle.Objects.Add(new PictureObject {
    Bounds = new RectangleF(0, Mm(29), Mm(ContentWidthMm), Mm(100)),
    Image = BytesToImage(chartPng), SizeMode = PictureBoxSizeMode.Zoom });
```

```csharp
// fragment generowania wykresu OxyPlot (BarSeries = poziome słupki)
var series = new BarSeries {
    FillColor = OxyColor.FromRgb(37, 99, 235),
    LabelPlacement = LabelPlacement.Outside, LabelFormatString = "{0:0.0}" };
foreach (DataRow row in table.Rows)
    series.Items.Add(new BarItem(Convert.ToDouble(row["SredniWynik"])));
model.Series.Add(series);
var exporter = new PngExporter { Width = 1500, Height = 760 };
exporter.Export(model, stream);
```

W aplikacji przycisk **Generuj PDF...** otwiera `SaveFileDialog`, wywołuje `RaportService.GenerujPdf`,
zapisuje plik i proponuje jego otwarcie w systemowej przeglądarce PDF. Te same klasy są używane przez
narzędzie `tools/GeneratorRaportow` do wygenerowania przykładów.

Przykładowe raporty (po dwa warianty kryteriów dla każdego raportu) znajdują się w
`raporty/przyklady/`; podglądy stron: `raporty/przyklady/podglady/`.

**Raport 1 — Katalog pytań (BD1, wszystkie typy):**

![Raport katalog pytań](raporty/przyklady/podglady/01_katalog_BD1_wszystkie_s1.png)

**Raport 2 — Pytania według kategorii (BD1, poziom min. 1):**

![Raport grupowany](raporty/przyklady/podglady/02_kategorie_BD1_poziom1_s1.png)

**Raport 3 — Wyniki według grup (SQL-01, wszystkie grupy):**

![Raport z wykresem](raporty/przyklady/podglady/03_wyniki_SQL-01_wszystkie_grupy_s1.png)

**Raport 4 — Karta testu (SQL-01, wszystkie typy pytań):**

![Raport karta testu](raporty/przyklady/podglady/04_karta_SQL-01_wszystkie_s1.png)

---

## 21. Testy i weryfikacja końcowa

| Obszar | Test / dowód | Wynik |
|---|---|---|
| Odtworzenie bazy | `tests/run_all.ps1`: reset, schemat, dane, procedury, wyzwalacze | OK |
| Schemat | `tests/sql/01_weryfikacja_schematu.sql`: 14 tabel, 18 FK, 23 CHECK, 38 indeksów | OK |
| Dane | `tests/sql/02_weryfikacja_danych.sql`: wszystkie tabele ≥ 15 wierszy, 6 kontroli reguł = 0 | OK |
| Zapytania | 12 zapytań w `sql/05_zapytania.sql` | 12/12 OK |
| Sekwencje DML | 5 + 5 sekwencji w transakcjach `ROLLBACK` | 10/10 OK |
| Procedury i wyzwalacze | demo poprawne + 16 przypadków negatywnych z oczekiwanymi SQLSTATE | OK |
| Testy aplikacji | 24 testy repozytoriów (CRUD, wyszukiwanie, publikacja, ochrona danych) | 24/24 OK |
| Raporty | 4 raporty × 2 warianty kryteriów, wykres, grupowanie, formularz | 8/8 PDF OK |
| Interfejs | 6 zrzutów ekranu w `docs/screenshots/` | OK |

Pełne logi: `docs/generated/` (m.in. `testy_aplikacji_wynik.txt`, `raporty_generacja_wynik.txt`,
`03_testy_4b_negatywne_wynik.txt`, `05_zapytania_wynik.txt`). Skrypt testowy można uruchomić ponownie
w dowolnym momencie:

```powershell
powershell -ExecutionPolicy Bypass -File tests/run_all.ps1
```

---

## 22. Checklista zgodności z wymaganiami

| Wymaganie z `założenia.txt` | Status | Dowód |
|---|---|---|
| 1. Trzy diagramy ER (Chen, Barker, UML) z wymaganymi elementami, ≥ 10 encji | ✓ | rozdziały 1–13, `diagramy/*.drawio`, `diagramy/AUDYT_ETAP1.md` |
| 2. Konwersja do modelu relacyjnego i schemat w DB2 | ✓ | rozdział 15, `sql/01_schemat.sql`, `diagramy/04_model_relacyjny.drawio` |
| 3. Wypełnienie bazy, ≥ 15 wierszy w każdej tabeli | ✓ | rozdział 17, Dodatek A, `sql/02_dane.sql` |
| 4a. ≥ 5 sekwencji dopisujących | ✓ | rozdział 18.1, Dodatek C.1–C.2 |
| 4b. ≥ 5 sekwencji modyfikujących/usuwających | ✓ | rozdział 18.2, Dodatek C.3–C.4 |
| 4c. ≥ 10 zapytań odczytujących + wymagana składnia | ✓ | rozdział 18.3–18.4, Dodatek B |
| 4d. ≥ 2 procedury i ≥ 2 wyzwalacze z pętlami, IF, wyjątkami, SIGNAL, wieloma wierszami | ✓ | rozdział 19, Dodatek D |
| 5a. Aplikacja kliencka (C#), ≥ 6 tabel, wyszukiwanie, dodawanie, usuwanie, ukryte klucze, master-detail, ≥ 5 sekwencji SQL | ✓ | rozdział 20.1–20.5, `aplikacja/`, testy 24/24 |
| 5b. ≥ 4 raporty, po 2 kryteria, grupowanie, wykres, formularz, integracja | ✓ | rozdział 20.6, `raporty/przyklady/`, `tools/GeneratorRaportow` |
| 6a. Rozszerzona specyfikacja problemu | ✓ | rozdział 14 |
| 6b. Trzy modele ER z opisem powiązań, warunków i założeń | ✓ | rozdziały 1–13 |
| 6c. Diagram modelu relacyjnego + opis konwersji | ✓ | rozdział 15 |
| 6d. Wydruki zawartości tabel | ✓ | Dodatek A (wszystkie 715 wierszy) |
| 6e. SQL: logika, kod, przykładowe odpowiedzi | ✓ | rozdział 18, Dodatki B i C |
| 6f. Procedury/wyzwalacze: kod, opis, wywołania, odpowiedzi, scenariusze i dowody | ✓ | rozdział 19, Dodatek D |
| 6g. Opis integracji narzędzia raportowego + kluczowe fragmenty kodu | ✓ | rozdział 20.6 |
| 6h. Zrzuty ekranu interfejsu | ✓ | rozdział 20.5, `docs/screenshots/` |
| 6i. Dokumentacja PDF/DOCX + kod SQL i aplikacji (ZIP) | ✓ | `DOKUMENTACJA.pdf`, `DOKUMENTACJA.docx`, `DOKUMENTACJA.md`, `dist/SystemGenerowaniaTestow_v1.0.zip` |

---

## 23. Instrukcja uruchomienia i struktura projektu

### 23.1. Struktura katalogów

```text
sql/                    skrypty DB2: reset, schemat, dane, sekwencje, zapytania, procedury, wyzwalacze, demo
aplikacja/              solution, projekt WinForms, README aplikacji
raporty/przyklady/      8 przykładowych PDF + podglądy PNG
docs/                   źródła dokumentacji, logi generowane, zrzuty ekranu, materiał etapu 1
diagramy/               diagramy draw.io + podglądy PNG + audyt etapu 1
tests/                  testy SQL, testy repozytoriów C#, skrypt run_all.ps1
tools/                  SqlRunner, GeneratorRaportow, generatory danych/diagramów/tabel/dokumentacji
PLAN.md                 plan etapów, tagi Git, status
DOKUMENTACJA.md/.docx/.pdf  pełna dokumentacja
dist/                   końcowa paczka ZIP
```

### 23.2. Wymagania i start

1. Uruchom usługę DB2 (`DB2-0`) z bazą `BANKTEST` (lub utwórz bazę: `CREATE DATABASE BANKTEST`).
2. W katalogu projektu uruchom `powershell -ExecutionPolicy Bypass -File tests/run_all.ps1` —
   spowoduje to odtworzenie bazy, danych, obiektów, testów i raportów przykładowych.
3. Uruchom aplikację:
   `dotnet run --project aplikacja/src/SystemGenerowaniaTestow/SystemGenerowaniaTestow.csproj -c Release`.
4. Raporty można wygenerować z zakładki **Raporty** lub zbiorczo:
   `dotnet run --project tools/GeneratorRaportow/GeneratorRaportow.csproj -c Release`.

### 23.3. Ponowne wygenerowanie dokumentacji

```powershell
python -X utf8 tools/generuj_tabele.py
python -X utf8 tools/generuj_dokumentacje.py
```

---

<!-- LANDSCAPE -->

## Dodatek A. Wydruki zawartości wszystkich tabel

Poniżej znajdują się pełne wydruki zawartości 14 tabel (715 wierszy) wygenerowane bezpośrednio
z bazy `BANKTEST` poleceniem `SELECT * FROM <tabela> ORDER BY <klucz>`. Wydruki wygenerowano
skryptem `tools/generuj_tabele.py`; źródła: `docs/generated/tabele/`.

{{TABELE_WSZYSTKIE}}

## Dodatek B. Zapytania SQL — kod i przykładowe wyniki

### B.1. Kod zapytań (`sql/05_zapytania.sql`)

{{CODE:sql/05_zapytania.sql}}

### B.2. Przykładowe wyniki (zrzut działania SqlRunnera)

{{TEXT:docs/generated/05_zapytania_wynik.txt}}

## Dodatek C. Sekwencje DML — kod i przykładowe wyniki

### C.1. Sekwencje dopisujące (`sql/03_sekwencje_dodawanie.sql`)

{{CODE:sql/03_sekwencje_dodawanie.sql}}

### C.2. Wynik demonstracji sekwencji dopisujących (transakcja wycofana)

{{TEXT:docs/generated/03_sekwencje_dodawanie_wynik.txt}}

### C.3. Sekwencje modyfikujące i usuwające (`sql/04_sekwencje_modyfikacje_usuwanie.sql`)

{{CODE:sql/04_sekwencje_modyfikacje_usuwanie.sql}}

### C.4. Wynik demonstracji sekwencji modyfikujących (transakcja wycofana)

{{TEXT:docs/generated/04_sekwencje_modyfikacje_usuwanie_wynik.txt}}

## Dodatek D. Procedury składowane i wyzwalacze — kod i dowody działania

### D.1. Kod procedur (`sql/06_procedury.sql`) i wyzwalaczy (`sql/07_wyzwalacze.sql`)

{{CODE:sql/06_procedury.sql}}

{{CODE:sql/07_wyzwalacze.sql}}

### D.2. Demonstracja poprawna (wywołania procedur, poprawne operacje wyzwalaczy)

{{TEXT:docs/generated/08_demo_4b_wynik.txt}}

### D.3. Testy negatywne (16 błędów z oczekiwanymi kodami SQLSTATE)

{{TEXT:docs/generated/03_testy_4b_negatywne_wynik.txt}}

### D.4. Weryfikacja obiektów po demonstracjach

{{TEXT:docs/generated/04_weryfikacja_4b_wynik.txt}}

## Dodatek E. Logi testów końcowych

### E.1. Testy repozytoriów aplikacji (24 testy)

{{TEXT:docs/generated/testy_aplikacji_wynik.txt}}

### E.2. Generowanie raportów przykładowych (8 PDF)

{{TEXT:docs/generated/raporty_generacja_wynik.txt}}

### E.3. Weryfikacja liczby wierszy i reguł danych

{{TEXT:docs/generated/02_weryfikacja_danych_wynik.txt}}

### E.4. Weryfikacja schematu

{{TEXT:docs/generated/01_weryfikacja_schematu_wynik.txt}}
