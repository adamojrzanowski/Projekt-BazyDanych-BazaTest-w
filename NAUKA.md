# NAUKA DO OBRONY — System generowania testów (IBM DB2)

Ten plik to ściąga do nauki przed obroną projektu. Zawiera tylko najważniejsze rzeczy: liczby,
model, SQL, procedury, wyzwalacze, aplikację, raporty, typowe pytania prowadzącego i plan demo.

---

## 1. Jak się uczyć (plan na 2–3 godziny)

1. **15 min:** przeczytaj sekcje 2–4 (co to za projekt, liczby, architektura, model).
2. **30 min:** przerysuj z pamięci model relacyjny i wypisz reguły konwersji (sekcja 5).
3. **30 min:** przejrzyj SQL: 12 zapytań, 10 sekwencji, 2 procedury, 2 wyzwalacze (sekcje 6–8).
4. **20 min:** aplikacja i raporty (sekcje 9–10).
5. **40 min:** odpowiedz ustnie na pytania z sekcji 13, potem sprawdź odpowiedzi.
6. **15 min:** przejdź plan demo (sekcja 14) i komendy (sekcja 15).

---

## 2. Winda — co powiedzieć na start (30 sekund)

> „Projekt to system generowania testów oparty na banku pytań do wielu przedmiotów.
> Baza działa w IBM DB2 12.1 (baza `BANKTEST`) i ma 14 tabel w 3NF. Model zawiera m.in. hierarchię
> użytkowników (nauczyciel/student), atrybut wielowartościowy `tagi`, związek unarny kategorii oraz
> związek z atrybutami TEST–PYTANIE. Aplikacja w C# WinForms obsługuje bank pytań i testy w widokach
> master-detail z ukrytymi kluczami. Dodatkowo są 2 procedury, 2 wyzwalacze, 12 zapytań i 4 raporty
> PDF generowane przez FastReport Open Source z wykresem OxyPlot.”

---

## 3. Liczby, które trzeba znać

| Liczba | Co oznacza |
|---:|---|
| **14** | tabele w modelu relacyjnym |
| **18** | klucze obce |
| **23** | ograniczenia CHECK |
| **38** | indeksy (w tym klucze główne i UNIQUE) |
| **715** | łączna liczba wierszy danych testowych |
| **15** | minimalna liczba wierszy w każdej tabeli (w praktyce 15–180) |
| **11** | encje podstawowe w modelu Chena (minimum to 10) |
| **13 / 12** | encje/klasy w modelu Barkera / UML |
| **45** | pytania (15 jednokrotnego wyboru, 15 wielokrotnego, 15 otwartych) |
| **120** | warianty odpowiedzi (30 pytań zamkniętych × 4) |
| **30** | tagi |
| **57** | powiązania PYTANIE–TAG |
| **18** | testy (15 opublikowanych, 3 robocze) |
| **90** | przypisania pytań do testów (18 × 5) |
| **40** | podejścia studentów |
| **180** | odpowiedzi studentów |
| **5 + 5** | sekwencje dodające / modyfikująco-usuwające |
| **12** | zapytania odczytujące |
| **2 + 2** | procedury składowane / wyzwalacze |
| **16** | testy negatywne procedur i wyzwalaczy (oczekiwane SQLSTATE) |
| **4** | raporty (każdy z 2 kryteriami, po 2 warianty przykładów = 8 PDF) |
| **24** | testy repozytoriów aplikacji |

Liczby wierszy tabel: `UZYTKOWNIK` 35, `NAUCZYCIEL` 15, `GRUPA` 15, `STUDENT` 20,
`PRZEDMIOT` 15, `KATEGORIA` 35, `TAG` 30, `PYTANIE` 45, `ODPOWIEDZ` 120, `PYTANIE_TAG` 57,
`TEST` 18, `PYTANIE_W_TESCIE` 90, `PODEJSCIE` 40, `ODPOWIEDZ_STUDENTA` 180.

---

## 4. Architektura i przepływ danych

```text
IBM DB2 12.1 (baza BANKTEST, schemat ADMIN, port 25000)
        │  Net.IBM.Data.Db2 (SQL parametryzowany, transakcje)
        ▼
Repozytoria C#: PytaniaRepository, TestyRepository, RaportyRepository
        │
        ├──► Aplikacja WinForms (MainForm + 2 formularze edycji)
        │         Baza pytań | Testy | Raporty
        │
        └──► RaportService: FastReport Open Source + OxyPlot
                  │
                  ▼
             PDF (PDFSimpleExport) ──► raporty/przyklady/*.pdf
```

- Baza: **IBM DB2 12.1.6000.324**, baza `BANKTEST`, użytkownik `admin`, port `25000`.
- Aplikacja: **C# / .NET 10 / WinForms**.
- Raporty: **FastReport Open Source** (składanie, grupowanie, PDF) + **OxyPlot** (wykres PNG).
- Testy: `tests/run_all.ps1` odtwarza bazę od zera i uruchamia wszystko.

---

## 5. Model pojęciowy i relacyjny

### 5.1. Encje — co robi każda tabela

| Tabela | Rola | Klucz główny | Ważne |
|---|---|---|---|
| `UZYTKOWNIK` | wspólne konto nauczyciela/studenta | `id_uzytkownika` | login, hasło, e-mail, aktywny |
| `NAUCZYCIEL` | podtyp użytkownika | `id_uzytkownika` (PK=FK) | tytuł, specjalizacja |
| `STUDENT` | podtyp użytkownika | `id_uzytkownika` (PK=FK) | album, rok studiów, grupa |
| `GRUPA` | grupa studencka | `id_grupy` | kod, rok akademicki, semestr |
| `PRZEDMIOT` | przedmiot | `kod_przedmiotu` | nazwa, semestr, ECTS |
| `KATEGORIA` | kategoria pytań w przedmiocie | `id_kategorii` | nadkategoria, kolejność |
| `TAG` | słowo kluczowe | `id_tagu` | nazwa unikalna |
| `PYTANIE` | pytanie banku | `id_pytania` | przedmiot, kategoria (opcjonalna), typ, poziom, punkty, treść CLOB |
| `ODPOWIEDZ` | wariant odpowiedzi | `id_odpowiedzi` | pytanie, treść, poprawna, kolejność |
| `PYTANIE_TAG` | M:N pytanie–tag | `(id_pytania, id_tagu)` | — |
| `TEST` | test nauczyciela | `id_testu` | autor, kod, nazwa, czas, publikacja |
| `PYTANIE_W_TESCIE` | pytanie w teście (związek z atrybutami) | `(id_testu, id_pytania)` | kolejność, punkty, czas |
| `PODEJSCIE` | próba studenta | `id_podejscia` | student, test, daty, status, wynik % |
| `ODPOWIEDZ_STUDENTA` | odpowiedź w podejściu | `id_odp_studenta` | podejście, pytanie, odpowiedź (NULL dla otwartych), punkty, czas |

### 5.2. Wymagane elementy modelowania — ściąga

| Wymaganie | Gdzie w modelu | Chen | Barker | UML | Relacyjnie |
|---|---|---|---|---|---|
| Atrybut wielowartościowy | `tagi` pytania | podwójna elipsa | encja `TAG` + M:N | `tagi : String [1..*]` + notatka | `TAG` + `PYTANIE_TAG` |
| Hierarchia encji | `UZYTKOWNIK → NAUCZYCIEL / STUDENT` | koło `d`, podwójna linia, strzałki | podtypy zagnieżdżone w `UZYTKOWNIK` | generalizacja, pusty trójkąt | dwie tabele z `PK = FK` |
| Udział opcjonalny | np. `NAUCZYCIEL–TEST`, `KATEGORIA–PYTANIE`, `STUDENT–PODEJŚCIE` | linia pojedyncza | linia przerywana | `0..1` / `0..*` | kolumna `NULL` |
| Udział obowiązkowy | np. `PRZEDMIOT–PYTANIE`, `PYTANIE–ODPOWIEDŹ` | linia podwójna | linia ciągła | `1..1` / `1..*` | `NOT NULL` |
| Związek unarny | `PODKATEGORIA` (KATEGORIA–KATEGORIA) | romb + 2 linie + role | pętla + role | pętla + role | `id_nadkategorii` FK do tej samej tabeli |
| Związek z atrybutami | `TEST–PYTANIE` | atrybuty przy rombie `ZAWIERA_PYTANIA` | encja `PYTANIE_W_TESCIE` | klasa asocjacji | tabela `PYTANIE_W_TESCIE` |
| ≥ 10 encji | 11 encji podstawowych | 11 | 13 | 12 klas | 14 tabel |

### 5.3. Najważniejsze związki

- `NAUCZYCIEL 1:N TEST` — test ma jednego autora, nauczyciel może mieć 0 testów.
- `PRZEDMIOT 1:N PYTANIE` — każde pytanie ma przedmiot.
- `PRZEDMIOT 1:N KATEGORIA` — kategoria należy do przedmiotu.
- `KATEGORIA 0..1:N PYTANIE` — pytanie może nie mieć kategorii.
- `KATEGORIA 0..1:N KATEGORIA` — kategoria nadrzędna/podrzędna (unarny).
- `PYTANIE 1:N ODPOWIEDŹ` — warianty odpowiedzi.
- `TEST M:N PYTANIE` przez `PYTANIE_W_TESCIE` (z atrybutami: kolejność, punkty, czas).
- `GRUPA 1:N STUDENT` — student w jednej grupie.
- `STUDENT 1:N PODEJSCIE`, `TEST 1:N PODEJSCIE` — próby studenta.
- `PODEJSCIE 1:N ODPOWIEDZ_STUDENTA`, `PYTANIE 1:N ODPOWIEDZ_STUDENTA`,
  `ODPOWIEDZ 0..1:N ODPOWIEDZ_STUDENTA` — odpowiedzi studenta (opcjonalna odpowiedź dla otwartych).

### 5.4. Reguły konwersji ER → relacyjny (do wyrecytowania)

1. Encja → tabela, identyfikator → `PRIMARY KEY`.
2. Związek 1:N → klucz obcy po stronie „wiele”.
3. Związek M:N → tabela pośrednia z kluczem złożonym z dwóch FK.
4. Związek z atrybutami → atrybuty trafiają do tabeli pośredniej (`PYTANIE_W_TESCIE`).
5. Atrybut wielowartościowy → tabela słownikowa + tabela łącząca (`TAG`, `PYTANIE_TAG`).
6. Związek unarny 1:N → kolumna FK do tej samej tabeli (`id_nadkategorii`).
7. Hierarchia encji → dwie tabele podtypów z `PK = FK` do nadencji (wariant wybrany w projekcie).
8. Udział opcjonalny → `NULL`; obowiązkowy → `NOT NULL` + `ON DELETE` zgodne z regułami biznesowymi.

### 5.5. Pułapki projektowe — pytania „dlaczego tak?”

**Dlaczego `PYTANIE_W_TESCIE` ma klucz złożony `(id_testu, id_pytania)` bez sztucznego `id`?**
Para test–pytanie jest naturalnie unikalna; klucz złożony od razu wymusza brak duplikatu. Dodatkowo
`UNIQUE(id_testu, kolejnosc)` pilnuje unikalnej kolejności pytań w teście.

**Dlaczego w `KATEGORIA` jest `UNIQUE(id_kategorii, kod_przedmiotu)` i złożony FK w `PYTANIE`?**
Żeby baza sama wymuszała, że kategoria przypisana do pytania pochodzi z tego samego przedmiotu.
Złożony FK `(id_kategorii, kod_przedmiotu) → KATEGORIA(id_kategorii, kod_przedmiotu)`; gdy
`id_kategorii` jest `NULL`, FK jest spełniony (kategoria opcjonalna).

**Dlaczego hierarchia użytkowników to dwie tabele zamiast jednej z kolumną `typ`?**
Bo tak wynika z modelu (podtypy mają własne atrybuty: `NAUCZYCIEL.tytul`, `STUDENT.nr_albumu`,
`STUDENT.id_grupy`) i jest to bliższe diagramom. `NAUCZYCIEL.id_uzytkownika` i
`STUDENT.id_uzytkownika` są jednocześnie PK i FK. Hierarchia jest zupełna i rozłączna.

**Które klucze obce mogą być `NULL`?**
`KATEGORIA.id_nadkategorii` (korzeń), `PYTANIE.id_kategorii` (brak kategorii),
`ODPOWIEDZ_STUDENTA.id_odpowiedzi` (pytanie otwarte), `PYTANIE_W_TESCIE.czas_na_pytanie_s`,
`PODEJSCIE.data_zakonczenia`, `PODEJSCIE.wynik_procent`, `ODPOWIEDZ_STUDENTA.czas_odpowiedzi_s`.

**Jakie są polityki `ON DELETE`?**
`CASCADE` tam, gdzie część nie może istnieć bez całości: `UZYTKOWNIK → NAUCZYCIEL/STUDENT`,
`PYTANIE → ODPOWIEDZ`, `PYTANIE → PYTANIE_TAG`, `TAG → PYTANIE_TAG`, `TEST → PYTANIE_W_TESCIE`,
`PODEJSCIE → ODPOWIEDZ_STUDENTA`; `RESTRICT` dla danych historycznych i słownikowych
(np. `PYTANIE_W_TESCIE → PYTANIE`, `PODEJSCIE → TEST`, `ODPOWIEDZ_STUDENTA → ODPOWIEDZ`);
`SET NULL` dla `KATEGORIA.id_nadkategorii`.

**Dlaczego model relacyjny jest w 3NF?**
Dane słownikowe są w osobnych tabelach (przedmioty, kategorie, tagi, grupy), a atrybuty niekluczowe
zależą tylko od klucza głównego. Nie ma list w kolumnach (tagi są w `PYTANIE_TAG`).

---

## 6. SQL — co trzeba umieć

### 6.1. Wymagana składnia i gdzie występuje

| Konstrukcja | Przykład w projekcie |
|---|---|
| INNER JOIN | Q1–Q7, Q10, Q12 |
| LEFT JOIN | Q1 (kategoria opcjonalna), Q3, Q10 (nauczyciele bez testów) |
| GROUP BY | Q2, Q3, Q7, Q10, Q12 |
| HAVING | Q2 (`COUNT(*) >= 2`), Q3 (`COUNT >= 5`), Q12 (`AVG >= 40`) |
| ORDER BY | wszystkie zapytania |
| Podzapytanie skorelowane | Q1 (liczba odpowiedzi per pytanie), Q6 (średnia dla tego testu), Q7 (EXISTS/NOT EXISTS) |
| Podzapytanie nieskorelowane | Q2, Q4, Q5, Q8, Q9, Q10 |
| `IN` | Q8 (`kod_przedmiotu IN (...)`) |
| `ANY` | Q8 (`poziom > ANY (...)`) |
| `ALL` | Q9 (`poziom > ALL (...)`) |
| `EXISTS` / `NOT EXISTS` | Q4, Q5, Q7 |
| `LIKE` | Q1 (`kod LIKE 'B%'`), Q10 (`login LIKE 'nauczyciel%'`) |

### 6.2. Dwanaście zapytań — jedno zdanie każde

- **Q1** — katalog pytań dla przedmiotów na `B%`; LEFT JOIN kategorią, skorelowane liczenie odpowiedzi.
- **Q2** — pytania z ≥ 2 tagami; `GROUP BY` + `HAVING` + `LISTAGG` (lista tagów).
- **Q3** — testy z autorem, liczbą pytań, sumą punktów, średnim poziomem; LEFT JOIN + HAVING + ORDER.
- **Q4** — studenci bez podejść (`NOT EXISTS`).
- **Q5** — testy bez podejść (`NOT EXISTS`).
- **Q6** — podejścia powyżej średniej dla danego testu (skorelowane podzapytanie z `AVG`).
- **Q7** — studenci, którzy zdali wszystkie ukończone podejścia (≥ 50%): `EXISTS` + `NOT EXISTS`.
- **Q8** — pytania trudniejsze niż co najmniej jedno pytanie z BD1, z przedmiotów sem. ≤ 3: `> ANY` + `IN`.
- **Q9** — pytania trudniejsze niż wszystkie pytania z kategorii „Podstawy” BD1: `> ALL`.
- **Q10** — aktywni nauczyciele i ich testy (także 0 testów) bez testów < 45 min: LEFT JOIN + NOT IN + LIKE.
- **Q11** — hierarchia kategorii: rekurencyjne CTE (`UNION ALL`), poziom i ścieżka.
- **Q12** — statystyki grup (średnia, liczba podejść, zdane, zdawalność): GROUP BY + HAVING + CASE.

### 6.3. Sekwencje DML — ściąga

**Dopisujące (A1–A5):**
- A1 — pytanie + 4 odpowiedzi + nowy tag + powiązania `PYTANIE_TAG`,
- A2 — test + 4 pytania z `ROW_NUMBER()` jako kolejnością,
- A3 — konto nauczyciela: `UZYTKOWNIK` → `NAUCZYCIEL`,
- A4 — konto studenta + `STUDENT` z grupą `INF-2A`,
- A5 — podejście `ROZPOCZETE` + odpowiedź zamknięta (poprawna) + odpowiedź otwarta (`NULL`).

**Modyfikująco-usuwające (B1–B5):**
- B1 — edycja pytania 23 (bez odpowiedzi studentów): `UPDATE`, wymiana odpowiedzi i tagów,
- B2 — publikacja `HUR-KOL` i zmiana czasu 45 → 50,
- B3 — zmiana kolejności i punktów w teście 15 (nieopublikowanym): kolejność tymczasowa 99,
- B4 — bezpieczne usunięcie pytania 45 z warunkami `NOT EXISTS` względem `ODPOWIEDZ_STUDENTA`,
- B5 — `SQL-01` nie da się usunąć (są podejścia, 0 wierszy), `PRJ-KOL` usuwa się kaskadowo.

Sekwencje demo uruchamiane są w transakcji `ROLLBACK` (`--tx rollback`), więc nie zmieniają danych
bazowych. Uwaga: `IDENTITY` w DB2 nie cofa się po `ROLLBACK` — liczniki mogą się przesunąć.

### 6.4. Smaczki DB2, o które mogą pytać

- **Rekurencyjne CTE**: bez słowa `RECURSIVE`; w części rekurencyjnej DB2 nie pozwala na
  `JOIN ... ON` — związek zapisujemy w `WHERE` (`FROM KATEGORIA k, hier h WHERE ...`).
- **`SUBSTR` na `VARCHAR`** dopełnia wynik spacjami do długości wejściowej — w karcie testu użyto
  `RTRIM(SUBSTR(...))`, żeby odpowiedzi nie miały ogonów spacji.
- **`CLOB`** (treść pytania): nie można grupować po CLOB; w GROUP BY jest `id_pytania`, a fragment
  treści pobierany jest poza grupowaniem.
- **Procenty**: dzielenie `DECIMAL` w DB2 może obcinać skalę; w wyliczeniach użyto `DECFLOAT`
  (procedura, Q12, walidacja).
- **`LISTAGG`** — lista tagów w Q1/Q2/Q3 oraz warianty odpowiedzi w raporcie karty testu.
- **`ROW_NUMBER()`** — kolejność pytań przy tworzeniu testu (A2) i numeracja w raporcie grupowanym.
- **Widok `FINAL TABLE`** nie był potrzebny — po `INSERT` identyfikator pobierany jest przez
  `SELECT MAX(id)` w tej samej transakcji (lub `MAX(id_pytania)`).

---

## 7. Procedury składowane

### 7.1. `SP_DODAJ_PYTANIE`

- **Co robi:** dodaje pytanie + 4 odpowiedzi (dla zamkniętych) + maks. 2 tagi; zwraca 2 zbiory wyników.
- **Parametry:** kod przedmiotu, kategoria (może NULL), treść, typ, poziom, punktacja, odpowiedzi A–D,
  poprawna (`A`–`D`), tag1, tag2.
- **Konstrukcje wymagane:**
  - pętla `FOR v_ans AS SELECT ... FROM ODPOWIEDZ ...` — zlicza poprawne odpowiedzi,
  - `IF` — walidacje (przedmiot, typ, poziom, punktacja, odpowiedzi, tagi),
  - obsługa wyjątków: `CONTINUE HANDLER FOR NOT FOUND`, `EXIT HANDLER FOR SQLSTATE '23505'`,
  - własne wyjątki: `SIGNAL SQLSTATE '75001'–'75010'`,
  - zwracanie wielu wierszy/kolumn: `DYNAMIC RESULT SETS 2` + dwa kursory `WITH RETURN TO CALLER`
    (podsumowanie pytania + lista odpowiedzi).
- **Przykład:** `CALL SP_DODAJ_PYTANIE('BD1','Podstawy','DEMO-PROC: ...','JEDNOKROTNY',2,2,'A','B','C','D','A','demo-proc','db2');`
  → wynik 1: 4 odpowiedzi, 1 poprawna, 2 tagi; wynik 2: 4 wiersze odpowiedzi.
- **Pytanie otwarte:** `p_typ='OTWARTY'`, puste odpowiedzi → 0 wariantów w wyniku 2.

### 7.2. `SP_ZAKONCZ_PODEJSCIE`

- **Co robi:** dla podejścia `ROZPOCZETE` sumuje punkty, liczy procent, ustawia status `ZAKONCZONE`,
  datę zakończenia i wynik; zwraca 2 zbiory wyników (podsumowanie + szczegóły pytań).
- **Konstrukcje:** pętla `FOR` po `ODPOWIEDZ_STUDENTA`, `IF` (czy istnieje, czy już zamknięte, czy
  `ROZPOCZETE`, czy są odpowiedzi), `CONTINUE HANDLER FOR NOT FOUND`, `SIGNAL '75020'–'75025'`,
  2 kursory `WITH RETURN TO CALLER`.
- **Przykład:** `CALL SP_ZAKONCZ_PODEJSCIE(12);` — 4 odpowiedzi, 3/11 punktów → **27,27%**,
  status `ZAKONCZONE`; drugi wynik: 5 wierszy pytań (punktacja max i uzyskana).
- **Wzór:** `wynik = 100 * suma(punkty_uzyskane) / suma(PYTANIE_W_TESCIE.punkty)`.

---

## 8. Wyzwalacze

### 8.1. `TRG_PWT_WALIDACJA` (`BEFORE INSERT OR UPDATE ON PYTANIE_W_TESCIE`)

| Kod | Kiedy |
|---|---|
| `75101` | test nie istnieje |
| `75102` | test jest opublikowany (`czy_opublikowany=1`) — nie wolno zmieniać pytań |
| `75103` | czas pojedynczego pytania > czas testu w sekundach |
| `75104` | suma czasów pytań w teście > czas testu (pętla `FOR` po pozostałych wierszach!) |

- Zawiera: `FOR` po wyniku zapytania, `IF`, `CONTINUE HANDLER FOR NOT FOUND`, własne `SIGNAL`.
- **Dowód:** test 15 (nieopublikowany) — zmiana czasu na 333 s OK; test 1 (opublikowany) → `75102`;
  czas 9999 s → `75103`; czas 1500 s (suma > 2400 s) → `75104`.

### 8.2. `TRG_ODPOWIEDZ_STUDENTA_WALIDACJA` (`BEFORE INSERT OR UPDATE ON ODPOWIEDZ_STUDENTA`)

| Kod | Kiedy |
|---|---|
| `75201` | podejście nie istnieje |
| `75202` | podejście nie ma statusu `ROZPOCZETE` (np. już zakończone) |
| `75203` | pytanie nie istnieje |
| `75204` | pytanie otwarte, a podano `id_odpowiedzi` |
| `75205` | pytanie zamknięte, a brak `id_odpowiedzi` |
| `75206` | pytanie zamknięte, a `czy_zaznaczona <> 1` |
| `75207` | wskazana odpowiedź nie należy do pytania (sprawdzane pętlą `FOR` po `ODPOWIEDZ`) |
| `75208` | błędna odpowiedź ma punkty > 0 |
| `75209` | poprawna odpowiedź ma punkty ≤ 0 |
| `75210` | punkty > maksymalna punktacja pytania |

- Zawiera: `FOR` po wariantach odpowiedzi, `IF`, `CONTINUE HANDLER FOR NOT FOUND`, własne `SIGNAL`.
- **Dowód:** poprawne dodanie odpowiedzi do podejścia 12 (pytanie 4: poprawna odpowiedź ID 9, 1 pkt;
  pytanie 3 otwarte: `NULL`, 2 pkt) — sukces; 9 przypadków błędnych daje `752xx`.

**Ważne:** wyzwalacze w DB2 **nie mogą zwracać zbiorów wyników** — wymóg „zwracanie kilku wierszy/
kolumn” realizują procedury przez `DYNAMIC RESULT SETS`. Wyzwalacze mają pętle `FOR`, `IF`, obsługę
wyjątków i własne `SIGNAL`.

---

## 9. Aplikacja kliencka

- **Baza pytań:** filtry (przedmiot, kategoria, typ, poziom, tag, fragment treści), tabela pytań
  (bez ID) + panel odpowiedzi wybranego pytania (master-detail), dodawanie/edycja/usuwanie.
- **Testy:** filtry (autor, status, kod/nazwa), tabela testów + panel pytań wybranego testu
  (master-detail), dodawanie/edycja/usuwanie, publikacja/cofnięcie publikacji.
- **Raporty:** wybór raportu, 2 kryteria, przycisk „Generuj PDF...”, otwarcie ostatniego raportu.
- **Ukryte klucze:** użytkownik wybiera przedmiot, kategorię, tagi, autora i pytania po nazwach;
  ID generuje DB2 (`IDENTITY`), nie widać ich w tabelach ani formularzach.
- **Transakcje:** każda operacja modyfikująca używa `BeginTransaction` / `Commit` / `Rollback`.
- **Tabele w CRUD (10):** `UZYTKOWNIK`, `NAUCZYCIEL`, `PRZEDMIOT`, `KATEGORIA`, `PYTANIE`,
  `ODPOWIEDZ`, `TAG`, `PYTANIE_TAG`, `TEST`, `PYTANIE_W_TESCIE`.
- **Raporty używają wszystkich 14 tabel** (dodatkowo `STUDENT`, `GRUPA`, `PODEJSCIE`,
  `ODPOWIEDZ_STUDENTA`).
- **Mapowanie operacji na sekwencje SQL:** dodanie pytania → A1; edycja pytania → B1; usunięcie
  pytania → B4; dodanie testu → A2; edycja testu → B3; usunięcie testu → B5; publikacja → B2.
- **Zabezpieczenia:** nie można usunąć pytania z odpowiedziami studentów ani z opublikowanego testu;
  nie można usunąć testu z podejściami; nie można edytować opublikowanego testu; nie można cofnąć
  publikacji testu z podejściami. Pytanie z odpowiedziami studentów można edytować tylko w zakresie
  metadanych (bez zmiany wariantów odpowiedzi).
- **Testy:** 24 testy repozytoriów (`tests/aplikacja/...`), wszystkie przechodzą.

---

## 10. Raporty — FastReport Open Source + OxyPlot

| Raport | Kryterium 1 | Kryterium 2 | Cecha |
|---|---|---|---|
| 1. Katalog pytań | przedmiot | typ pytania | tabela |
| 2. Pytania według kategorii | przedmiot | minimalny poziom trudności | grupowanie (`GroupHeaderBand`) |
| 3. Wyniki według grup | test | grupa (wszystkie lub konkretna) | wykres + tabela |
| 4. Karta testu | test | typ pytań | formularz |

- **Dane:** `RaportyRepository` zwraca `DataTable` na podstawie kryteriów.
- **FastReport:** `Report`, `ReportPage`, `ReportTitleBand`, `PageHeaderBand`, `PageFooterBand`,
  `DataBand`, `GroupHeaderBand`, `TextObject`, `PictureObject`; eksport `PDFSimpleExport`.
- **Grupowanie:** `GroupHeaderBand.Condition = "[Kategorie.Kategoria]"` + `Data = dataBand`;
  dane sortowane po kategorii.
- **Wykres:** OxyPlot `BarSeries` (poziome słupki!) — `CategoryAxis` na osi **Left (Y)**,
  `LinearAxis` 0–100 na osi **Bottom (X)**; eksport `PngExporter` do PNG; PNG trafia do
  `PictureObject.Image` w raporcie FastReport.
- **Dlaczego OxyPlot, a nie Chart FastReport?** FastReport Open Source nie zawiera obiektu wykresu
  (jest w płatnej wersji); wykres OxyPlot jest osadzany jako obraz w raporcie PDF — raport nadal
  jest generowany przez FastReport.
- **Przykłady:** 8 PDF w `raporty/przyklady/` (po 2 warianty kryteriów na raport).
- **Karta testu:** nagłówek w formie pól (kod, status, nazwa, autor, czas, liczba pytań, suma
  punktów, typ pytań) + tabela pytań z wariantami odpowiedzi.

---

## 11. Środowisko DB2 — co powiedzieć, gdy zapytają o problemy

- DB2 12.1 nie działa poprawnie z włączoną opcją Windows **Beta: Use Unicode UTF-8**
  (`ACP=65001`) — usługa nie startowała (`SQLO_UNKCPCC`), a CLI zwracało `SQL10007N`/`SQL0805N`.
- Rozwiązanie: wyłączenie opcji UTF-8 Beta (`ACP=1252`, `OEMCP=850`, `MACCP=10000`),
  `DB2CODEPAGE=1252`, restart; po restarcie `CREATE DATABASE`, `CONNECT`, `SELECT` działają.
- `db2cmd.exe` jest zawodne przy ścieżce ze spacją (`E:\IBM DB2`), dlatego używamy
  `tools/SqlRunner` (C# + `Net.IBM.Data.Db2`) do skryptów; `db2.exe` działa poprawnie.
- Baza `BANKTEST` (max 8 znaków w nazwie DB2), port 25000, użytkownik `admin`.
- Pełny test: `powershell -ExecutionPolicy Bypass -File tests/run_all.ps1`.

---

## 12. Wyniki końcowe — co pokazać

- schemat: 14 tabel, 18 FK, 23 CHECK, 38 indeksów — `tests/sql/01_weryfikacja_schematu.sql`;
- dane: 715 wierszy, każda tabela ≥ 15, kontrole reguł = 0 — `tests/sql/02_weryfikacja_danych.sql`;
- 12 zapytań — `sql/05_zapytania.sql` + `docs/generated/05_zapytania_wynik.txt`;
- 10 sekwencji DML — `sql/03_...`, `sql/04_...` + wyniki w `docs/generated/`;
- procedury i wyzwalacze — `sql/06_...`, `sql/07_...`, demo `sql/08_demo_4b.sql`,
  testy negatywne `tests/sql/03_testy_4b_negatywne.sql` (16 SQLSTATE);
- 24 testy aplikacji — `tests/aplikacja/SystemGenerowaniaTestow.Testy/`;
- 8 raportów PDF — `raporty/przyklady/`; generator `tools/GeneratorRaportow/`.

---

## 13. Pytania na obronę i krótkie odpowiedzi

**1. Dlaczego wybrano IBM DB2?**
Bo takie było wymaganie projektu (IBNDB2); zainstalowana wersja to DB2 12.1, baza `BANKTEST`.

**2. Czym jest model relacyjny?**
Modelem danych opartym na tabelach (relacjach) z kluczami; w projekcie 14 tabel w 3NF.

**3. Co to jest klucz główny i klucz obcy?**
PK jednoznacznie identyfikuje wiersz; FK wskazuje PK innej (lub tej samej) tabeli i wymusza
integralność referencyjną. Przykład: `PYTANIE.id_pytania` (PK), `ODPOWIEDZ.id_pytania` (FK).

**4. Jak odwzorowano hierarchię użytkowników?**
Dwie tabele podtypów `NAUCZYCIEL` i `STUDENT` z `PK = FK` do `UZYTKOWNIK`; hierarchia zupełna
i rozłączna.

**5. Jak odwzorowano atrybut wielowartościowy `tagi`?**
Tabela `TAG` + tabela łącząca `PYTANIE_TAG` (M:N). W Chen podwójna elipsa, w Barkerze `TAG`,
w UML `String [1..*]` z notatką.

**6. Jak odwzorowano związek unarny?**
`KATEGORIA.id_nadkategorii` jako FK do tej samej tabeli (NULL dla korzenia, `ON DELETE SET NULL`).

**7. Jak odwzorowano związek z atrybutami TEST–PYTANIE?**
Tabela `PYTANIE_W_TESCIE` z kluczem złożonym `(id_testu, id_pytania)` i atrybutami `kolejnosc`,
`punkty`, `czas_na_pytanie_s`; w Chen atrybuty przy rombie, w Barkerze encja pośrednia, w UML klasa asocjacji.

**8. Dlaczego PYTANIE_W_TESCIE nie ma własnego `id`?**
Para `(id_testu, id_pytania)` jest unikalna i wystarcza jako klucz; dodano `UNIQUE(id_testu, kolejnosc)`.

**9. Jak zapewniono, że kategoria należy do tego samego przedmiotu co pytanie?**
`KATEGORIA` ma `UNIQUE(id_kategorii, kod_przedmiotu)`, a `PYTANIE` ma złożony FK
`(id_kategorii, kod_przedmiotu)`; przy `id_kategorii = NULL` FK jest spełniony.

**10. Które kolumny FK są opcjonalne?**
`KATEGORIA.id_nadkategorii`, `PYTANIE.id_kategorii`, `ODPOWIEDZ_STUDENTA.id_odpowiedzi`,
`PYTANIE_W_TESCIE.czas_na_pytanie_s`, daty/wynik podejścia, czas odpowiedzi studenta.

**11. Czym różni się INNER JOIN od LEFT JOIN i gdzie ich użyto?**
INNER zwraca tylko dopasowane wiersze; LEFT zachowuje wszystkie wiersze lewej tabeli. LEFT JOIN
w Q1 (pytania bez kategorii), Q3 (testy bez pytań), Q10 (nauczyciele bez testów).

**12. Czym różni się podzapytanie skorelowane od nieskorelowanego?**
Skorelowane odwołuje się do wiersza zapytania głównego i wykonuje się dla każdego wiersza
(np. Q1, Q6); nieskorelowane można wykonać raz (Q4, Q5, Q8, Q9).

**13. Do czego służy HAVING i czym różni się od WHERE?**
WHERE filtruje wiersze przed grupowaniem; HAVING filtruje grupy po GROUP BY. Przykłady: Q2
(`COUNT(*) >= 2`), Q3 (`COUNT >= 5`), Q12 (`AVG >= 40`).

**14. Gdzie użyto ANY, ALL, IN, EXISTS, LIKE?**
ANY — Q8 (`> ANY`), ALL — Q9 (`> ALL`), IN — Q8, EXISTS/NOT EXISTS — Q4, Q5, Q7,
LIKE — Q1 (`kod LIKE 'B%'`), Q10 (`login LIKE 'nauczyciel%'`).

**15. Jak działa Q11 (hierarchia kategorii)?**
Rekurencyjne CTE: korzenie (`id_nadkategorii IS NULL`), potem `UNION ALL` dołącza dzieci; w DB2
bez `RECURSIVE` i bez `JOIN ... ON` w części rekurencyjnej (warunek w WHERE).

**16. Jak liczony jest wynik procentowy podejścia?**
`100 * suma punktów uzyskanych / suma punktów pytań testu` — w `SP_ZAKONCZ_PODEJSCIE` i w danych
demo; `DECFLOAT` zapobiega utracie precyzji.

**17. Jakie konstrukcje zawierają procedury?**
`FOR` po wyniku zapytania, `IF`, `CONTINUE HANDLER FOR NOT FOUND`, `EXIT HANDLER` dla 23505,
własne `SIGNAL`, dwa kursory `WITH RETURN TO CALLER` (`DYNAMIC RESULT SETS 2`).

**18. Jakie konstrukcje zawierają wyzwalacze?**
`FOR` (pętla po wyniku), `IF`, `CONTINUE HANDLER FOR NOT FOUND`, własne `SIGNAL`. Nie zwracają
wierszy — to robią procedury.

**19. Pokaż działanie wyzwalacza `TRG_PWT_WALIDACJA`.**
Test 1 jest opublikowany → edycja PWT daje `SQLSTATE 75102`; test 15 nieopublikowany → zmiana
czasu na 333 s przechodzi; czas 9999 s → `75103`; 1500 s (suma > 2400 s) → `75104`.

**20. Pokaż działanie wyzwalacza `TRG_ODPOWIEDZ_STUDENTA_WALIDACJA`.**
Poprawne odpowiedzi do podejścia 12 (ROZPOCZETE) przechodzą; odpowiedź do zakończonego podejścia
→ `75202`; pytanie zamknięte bez odpowiedzi → `75205`; otwarte z odpowiedzią → `75204`;
odpowiedź z innego pytania → `75207`; błędna z punktami → `75208`; poprawna bez punktów → `75209`;
punkty ponad maksimum → `75210`.

**21. Jak aplikacja ukrywa klucze?**
Tabele nie pokazują ID; wybory (przedmiot, kategoria, tag, autor, pytania) są po nazwach; ID
generuje DB2 (`IDENTITY`); użytkownik nie wpisuje żadnego klucza.

**22. Gdzie w aplikacji jest master-detail?**
Baza pytań → odpowiedzi wybranego pytania; Testy → pytania wybranego testu.

**23. Z ilu sekwencji SQL korzysta aplikacja?**
Z co najmniej 5: A1 (dodanie pytania), B1 (edycja pytania), B4 (usunięcie pytania), A2 (dodanie
testu), B3 (edycja testu), B5 (usunięcie testu), B2 (publikacja/cofnięcie).

**24. Jak zintegrowano raporty z aplikacją?**
Zakładka Raporty → kryteria → `SaveFileDialog` → `RaportService.GenerujPdf` → FastReport +
OxyPlot → PDF → można otworzyć w przeglądarce.

**25. Jak działa wykres w raporcie?**
OxyPlot generuje PNG (`BarSeries`, `CategoryAxis` na Y, `LinearAxis` na X); PNG jest wstawiany
jako `PictureObject` do raportu FastReport i eksportowany do PDF.

**26. Dlaczego wybrano OxyPlot zamiast wbudowanego wykresu FastReport?**
FastReport Open Source nie ma obiektu wykresu (jest w wersji płatnej); OxyPlot jest darmowy
i osadzany w raporcie jako obraz — raport nadal powstaje w FastReport.

**27. Jakie raporty powstały?**
Katalog pytań (przedmiot, typ), Pytania według kategorii (przedmiot, min. poziom — grupowanie),
Wyniki według grup (test, grupa — wykres), Karta testu (test, typ pytań — formularz).

**28. Co było najtrudniejsze?**
Konfiguracja DB2 (UTF-8 Beta / `DB2CODEPAGE`), obejście `db2cmd` przez własny runner, złożone FK
i triggery oraz dopasowanie raportów FastReport (jednostki `Units.Millimeters`, grupowanie).

**29. Jakie są ograniczenia projektu?**
Brak modułu logowania i zdawania testów w interfejsie (zakres: panel nauczyciela + raporty);
raport PDF na bazie FastReport Open Source z wykresem OxyPlot zamiast natywnego wykresu.

**30. Co można rozwinąć?**
Moduł egzaminu dla studenta, logowanie ról, eksport raportów do XLSX/CSV, więcej raportów
(np. frekwencja, trudność pytań), obsługa pytań wielokrotnego wyboru z częściowymi punktami.

---

## 14. Plan demo na obronę (5–7 minut)

1. **Pokaż bazę i pliki:** `sql/01_schemat.sql`, `diagramy/04_model_relacyjny.drawio` / podgląd;
   wspomnij 14 tabel, 18 FK, 23 CHECK, 38 indeksów.
2. **Uruchom aplikację:** `dotnet run --project aplikacja/src/SystemGenerowaniaTestow/SystemGenerowaniaTestow.csproj -c Release`.
3. **Baza pytań:** ustaw filtr (np. przedmiot BD1, typ), kliknij Szukaj, wybierz pytanie — pokaż
   odpowiedzi w dolnym panelu (master-detail). Otwórz „Dodaj pytanie” — pokaż, że nie ma pól ID.
4. **Testy:** przejdź do zakładki Testy, pokaż filtr i master-detail; wybierz test roboczy
   (np. HUR-KOL) i pokaż pytania; opublikuj/cofnij publikację (bez podejść).
5. **Raporty:** zakładka Raporty → wybierz „Wyniki według grup”, ustaw test SQL-01 i grupę
   (wszystkie), kliknij „Generuj PDF...”, zapisz i otwórz PDF — pokaż wykres i tabelę.
6. **SQL/procedury (opcjonalnie):** uruchom `tests/run_all.ps1` lub pokaż log
   `docs/generated/08_demo_4b_wynik.txt` i testy negatywne; wskaż 16 kodów SQLSTATE.
7. **Podsumuj:** 5 + 5 sekwencji, 12 zapytań, 2 procedury, 2 wyzwalacze, 4 raporty,
   24 testy aplikacji, dokumentacja PDF/DOCX.

---

## 15. Komendy i pliki — ściąga

```powershell
# Pełny test (odtwarza bazę, dane, obiekty, testy, raporty)
powershell -ExecutionPolicy Bypass -File tests/run_all.ps1

# Aplikacja
dotnet run --project aplikacja\src\SystemGenerowaniaTestow\SystemGenerowaniaTestow.csproj -c Release

# Raporty przykładowe
dotnet run --project tools\GeneratorRaportow\GeneratorRaportow.csproj -c Release

# Testy repozytoriów
dotnet run --project tests\aplikacja\SystemGenerowaniaTestow.Testy\SystemGenerowaniaTestow.Testy.csproj -c Release

# Regeneracja dokumentacji profesjonalnej
python -X utf8 tools\generuj_dokumentacje_profesjonalna.py
```

| Plik | Co zawiera |
|---|---|
| `DOKUMENTACJA_PROJEKTOWA.pdf` / `.docx` / `.md` | profesjonalna dokumentacja dla prowadzącego (75 stron) |
| `DOKUMENTACJA.pdf` / `.docx` / `.md` | pełna dokumentacja wewnętrzna z logami (81 stron) |
| `NAUKA.md` / `.docx` / `.pdf` | materiał do nauki przed obroną (ten plik; 10 stron PDF) |
| `diagramy/01..04_*.drawio` + `podglad_*.png` | modele Chen, Barker, UML i model relacyjny |
| `sql/01_schemat.sql` | DDL 14 tabel + indeksy |
| `sql/02_dane.sql` | dane testowe (715 wierszy) |
| `sql/03_*.sql`, `sql/04_*.sql` | sekwencje DML (5 + 5) |
| `sql/05_zapytania.sql` | 12 zapytań |
| `sql/06_procedury.sql`, `sql/07_wyzwalacze.sql` | 2 procedury + 2 wyzwalacze |
| `sql/08_demo_4b.sql` | demo procedur i wyzwalaczy |
| `tests/sql/03_testy_4b_negatywne.sql` | 16 testów negatywnych SQLSTATE |
| `docs/generated/` | logi, wyniki zapytań, tabele, raporty |
| `raporty/przyklady/` | 8 przykładowych PDF + podglądy |
| `docs/screenshots/` | 6 zrzutów ekranu |

---

## 16. Checklista „przed wejściem”

- [ ] Pamiętam: **14 tabel, 18 FK, 23 CHECK, 38 indeksów, 715 wierszy, min. 15/tabelę**.
- [ ] Pamiętam: **11 encji w Chen, 13 w Barkerze, 12 klas w UML, 4 tabele w PWT/TAG**.
- [ ] Umiem wymienić wymagane elementy modelu i podać przykład dla każdego.
- [ ] Umiem wyrecytować 8 reguł konwersji ER → relacyjny.
- [ ] Umiem wyjaśnić złożony FK w `PYTANIE` i `UNIQUE` w `KATEGORIA`.
- [ ] Pamiętam 12 zapytań i konstrukcje: JOIN, GROUP BY/HAVING, skorelowane/nieskorelowane, ANY/ALL/IN/EXISTS/LIKE, CTE.
- [ ] Pamiętam 5 + 5 sekwencji i że demo działają w `ROLLBACK`.
- [ ] Umiem opowiedzieć obie procedury (2 wyniki, pętla, IF, wyjątki, SIGNAL).
- [ ] Pamiętam kody 75102/75103/75104 i 75202/75204/75205/75207/75208/75209/75210.
- [ ] Wiem, że wyzwalacze nie zwracają wierszy — robią to procedury.
- [ ] Umiem pokazać master-detail i wyjaśnić ukrywanie kluczy.
- [ ] Pamiętam 4 raporty i 2 kryteria każdego; wiem, że wykres to OxyPlot w FastReport.
- [ ] Wiem, jak uruchomić `run_all.ps1` i aplikację.
