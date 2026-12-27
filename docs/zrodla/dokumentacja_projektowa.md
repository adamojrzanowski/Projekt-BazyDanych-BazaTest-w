# Streszczenie

Przedmiotem projektu jest zaprojektowanie i wykonanie warstwy bazodanowej oraz aplikacji klienckiej
dla systemu generowania testów opartego na banku pytań do wielu przedmiotów. Rozwiązanie zrealizowano
w systemie **IBM DB2 12.1** (baza `BANKTEST`), a aplikację kliencką w technologii **C# / .NET 10 /
Windows Forms**. Raporty generowane są z użyciem **FastReport Open Source** oraz biblioteki
**OxyPlot** (wykres osadzany w raporcie).

W pracy przedstawiono: rozszerzoną specyfikację problemu, trzy modele pojęciowe (notacje Chena,
Barkera i UML), konwersję do modelu relacyjnego (14 tabel), opis danych testowych, implementację
sekwencji DML i zapytań SQL, dwie procedury składowane i dwa wyzwalacze, aplikację kliencką
z widokami master-detail, cztery raporty PDF oraz wyniki testów i weryfikacji.

**Słowa kluczowe:** IBM DB2, model relacyjny, SQL, PL/SQL, procedury składowane, wyzwalacze,
system generowania testów, bank pytań, FastReport, OxyPlot, C# WinForms.

# 1. Wprowadzenie i zakres projektu

## 1.1. Cel projektu

Celem projektu jest budowa kompletnego systemu informatycznego wspierającego prowadzenie banku pytań
oraz tworzenie i przeprowadzanie testów z wielu przedmiotów. System ma zapewniać spójne przechowywanie
danych o użytkownikach, przedmiotach, kategoriach, pytaniach, odpowiedziach, testach, podejściach
studentów i ich odpowiedziach, a także umożliwiać generowanie raportów podsumowujących.

## 1.2. Zakres funkcjonalny

Zakres projektu obejmuje:

- projekt trzech modeli pojęciowych (Chen, Barker, UML) wraz z dokumentacją założeń,
- konwersję modelu pojęciowego do relacyjnego i utworzenie schematu w IBM DB2,
- wypełnienie bazy spójnymi danymi testowymi (co najmniej 15 wierszy w każdej tabeli),
- implementację sekwencji DML, zapytań odczytujących, procedur składowanych i wyzwalaczy,
- aplikację kliencką z funkcjami przeglądania, wyszukiwania, dodawania, edycji i usuwania danych,
- cztery raporty PDF z kryteriami wybieranymi w aplikacji (tabela, grupowanie, wykres, formularz),
- dokumentację projektową oraz testy weryfikujące poprawność rozwiązania.

## 1.3. Struktura dokumentu

Dokument składa się z części głównej (rozdziały 1–12) oraz dodatków A–E. W dodatkach zamieszczono
pełne wydruki zawartości tabel, kod SQL, przykładowe wyniki zapytań i sekwencji, dowody działania
procedur i wyzwalaczy oraz wybrane logi testów. Kompletny kod źródłowy, skrypty SQL oraz przykładowe
raporty zostały dołączone do projektu i udostępnione w repozytorium Git.

# 2. Rozszerzona specyfikacja problemu

## 2.1. Opis problemu biznesowego

Uczelnia prowadzi wiele przedmiotów, z których każde może mieć własny bank pytań. Pytania są
przypisane do przedmiotu, mogą należeć do kategorii (również zagnieżdżonych) i być opisane tagami.
Nauczyciele tworzą z pytań testy, ustalając dla każdego pytania kolejność, punktację i czas.
Studenci przystępują do testów; system rejestruje podejścia, odpowiedzi oraz wyniki procentowe.
Na tej podstawie generowane są raporty dydaktyczne.

## 2.2. Aktorzy i role

| Aktor | Zakres odpowiedzialności |
|---|---|
| Nauczyciel | zarządzanie bankiem pytań i testami w aplikacji, generowanie raportów |
| Student | udział w testach; dane studenta, grupa, podejścia i odpowiedzi są wykorzystywane w raportach |
| Administrator / prowadzący | utrzymanie instancji DB2, uruchamianie skryptów SQL i testów |

Aplikacja kliencka realizuje fragment systemu przeznaczony dla nauczyciela (panel autorski).
Moduł zdawania testów przez studenta nie jest częścią interfejsu; pełny model danych i raporty
obejmują jednak cały cykl dydaktyczny.

## 2.3. Wymagania funkcjonalne

1. Prowadzenie banku pytań przypisanych do przedmiotów; pytanie może nie mieć kategorii.
2. Obsługa trzech typów pytań: jednokrotnego wyboru, wielokrotnego wyboru oraz otwartych.
3. Warianty odpowiedzi dla pytań zamkniętych (co najmniej dwa warianty i co najmniej jeden poprawny);
   pytania otwarte nie posiadają wariantów odpowiedzi.
4. Tagowanie pytań — wiele tagów dla jednego pytania.
5. Tworzenie testów przez nauczycieli; test ma autora, kod, nazwę, czas trwania i status
   (roboczy/opublikowany) oraz co najmniej jedno pytanie.
6. Ustalanie dla każdego pytania w teście: kolejności, punktacji i czasu na odpowiedź.
7. Rejestracja podejść studentów oraz odpowiedzi; dla pytań otwartych odpowiedź nie wskazuje wariantu
   (`id_odpowiedzi = NULL`), ale może otrzymać punkty.
8. Automatyczne wyliczanie wyniku procentowego podejścia.
9. Generowanie raportów PDF: katalog pytań, pytania według kategorii, wyniki według grup, karta testu;
   każdy raport ma co najmniej dwa kryteria ustawiane w aplikacji.

## 2.4. Reguły biznesowe

- Każde pytanie należy do dokładnie jednego przedmiotu.
- Kategoria przypisana do pytania musi należeć do tego samego przedmiotu.
- Każdy test ma dokładnie jednego autora i co najmniej jedno pytanie.
- Student należy do dokładnie jednej grupy; grupa może mieć wielu studentów.
- Każde podejście należy do jednego studenta i jednego testu.
- Każda odpowiedź studenta należy do jednego podejścia i jednego pytania.
- Pytania w opublikowanym teście nie mogą być dodawane ani modyfikowane.
- Odpowiedzi studenta można zapisywać wyłącznie w podejściu o statusie `ROZPOCZETE`.
- Nie można usunąć pytania posiadającego odpowiedzi studentów ani testu posiadającego podejścia.
- Wynik procentowy podejścia jest równy `100 * suma punktów uzyskanych / suma punktów testu`.

## 2.5. Wymagania pozafunkcjonalne

- System bazodanowy: IBM DB2 12.1, baza `BANKTEST`, połączenie TCP/IP `127.0.0.1:25000`.
- Aplikacja: C# / .NET 10 / WinForms, provider `Net.IBM.Data.Db2`.
- Raporty: FastReport Open Source + OxyPlot, eksport PDF (`FastReport.OpenSource.Export.PdfSimple`).
- Skrypty SQL i testy są uruchamialne ponownie; dane demonstracyjne są deterministyczne.
- Kod, SQL, diagramy, raporty i dokumentacja są wersjonowane w Git.

# 3. Modele pojęciowe

## 3.1. Model w notacji Chena

![Model ER w notacji Chena](diagramy/podglad_chen.png)

Model Chena obejmuje 11 encji podstawowych połączonych związkami. Wyróżniono w nim:

- **atrybut wielowartościowy** `tagi` przy encji `PYTANIE` (podwójna elipsa),
- **hierarchię encji** `UŻYTKOWNIK → NAUCZYCIEL / STUDENT` (koło `d`, podwójna linia od nadencji),
- **udział obowiązkowy** (linie podwójne) m.in. dla `PRZEDMIOT–PYTANIE`, `PYTANIE–ODPOWIEDŹ`,
  `PODEJŚCIE–ODPOWIEDŹ_STUDENTA`,
- **udział opcjonalny** (linie pojedyncze) m.in. dla `NAUCZYCIEL–TEST`, `KATEGORIA–PYTANIE`,
  `STUDENT–PODEJŚCIE`, `TEST–PODEJŚCIE`,
- **związek unarny** `PODKATEGORIA` encji `KATEGORIA` z rolami `nadrzędna` / `podrzędne`,
- **związek z atrybutami** `ZAWIERA_PYTANIA` (`TEST–PYTANIE`) z atrybutami `kolejność`, `punkty`,
  `czas_na_pytanie_s`.

## 3.2. Model w notacji Barkera

![Model ER w notacji Barkera](diagramy/podglad_barker.png)

W notacji Barkera zastosowano oznaczenia `#` (identyfikator), `*` (atrybut obowiązkowy) oraz `o`
(atrybut opcjonalny). Ponieważ notacja Barkera nie przewiduje atrybutów przy związku ani atrybutów
wielowartościowych:

- związek `TEST–PYTANIE` z atrybutami odwzorowano jako encję pośrednią `PYTANIE_W_TESCIE`,
- atrybut `tagi` zastąpiono encją `TAG` połączoną związkiem M:N `OPISUJE`.

Hierarchia użytkowników jest przedstawiona przez podtypy `NAUCZYCIEL` i `STUDENT` zagnieżdżone
w prostokącie encji `UŻYTKOWNIK`; podtypy dziedziczą identyfikator nadencji.

## 3.3. Model klas UML

![Model klas UML](diagramy/podglad_uml.png)

Diagram UML przedstawia 12 klas: 11 encji podstawowych oraz klasę asocjacji `PYTANIE_W_TESCIE`.
Zastosowano:

- liczności `1..1`, `0..1`, `0..*`, `1..*` przy końcach asocjacji,
- generalizację ze strzałką i pustym trójkątem wskazującą nadklasę `UŻYTKOWNIK`,
- kompozycję dla par `PYTANIE–ODPOWIEDŹ` oraz `PODEJŚCIE–ODPOWIEDŹ_STUDENTA`,
- klasę asocjacji `PYTANIE_W_TESCIE` połączoną linią przerywaną z asocjacją `TEST–PYTANIE`,
- atrybut wielowartościowy `tagi : String [1..*]` z notatką opisującą docelową tabelę `TAG`.

## 3.4. Związki i założenia modelu

| Związek | Encje | Kardynalność | Udział | Uzasadnienie |
|---|---|---|---|---|
| TWORZY | NAUCZYCIEL – TEST | 1 : N | opcjonalny / obowiązkowy | każdy test ma jednego autora; nauczyciel może nie mieć testów |
| ZAWIERA | PRZEDMIOT – PYTANIE | 1 : N | obowiązkowy obustronnie | pytanie zawsze ma przedmiot |
| MA_KATEGORIE | PRZEDMIOT – KATEGORIA | 1 : N | obowiązkowy obustronnie | kategoria należy do przedmiotu |
| PRZYPISANE | KATEGORIA – PYTANIE | 1 : N | opcjonalny obustronnie | pytanie może nie mieć kategorii |
| PODKATEGORIA | KATEGORIA – KATEGORIA | 1 : N (unarny) | opcjonalny obustronnie | kategoria może mieć nadkategorię i podkategorie |
| POSIADA | PYTANIE – ODPOWIEDŹ | 1 : N | obowiązkowy obustronnie | pytanie zamknięte ma warianty odpowiedzi |
| ZAWIERA_PYTANIA | TEST – PYTANIE | M : N | obowiązkowy (test) / opcjonalny (pytanie) | test zawiera wiele pytań, pytanie może być w wielu testach |
| NALEŻY | GRUPA – STUDENT | 1 : N | obowiązkowy obustronnie | student ma dokładnie jedną grupę |
| PRZYSTĘPUJE | STUDENT – PODEJŚCIE | 1 : N | opcjonalny / obowiązkowy | student może nie mieć podejść |
| DOTYCZY | TEST – PODEJŚCIE | 1 : N | opcjonalny / obowiązkowy | podejście dotyczy jednego testu |
| UDZIELA | PODEJŚCIE – ODPOWIEDŹ_STUDENTA | 1 : N | obowiązkowy obustronnie | podejście ma odpowiedzi |
| ODNOSI_SIĘ | PYTANIE – ODPOWIEDŹ_STUDENTA | 1 : N | opcjonalny / obowiązkowy | odpowiedź dotyczy pytania |
| WYBIERA | ODPOWIEDŹ – ODPOWIEDŹ_STUDENTA | 0..1 : N | opcjonalny obustronnie | pytania otwarte nie mają wskazanej odpowiedzi |
| OPISUJE | PYTANIE – TAG | M : N | opcjonalny obustronnie | wiele tagów na pytanie (model Barkera) |

Przyjęte założenia:

1. Hierarchia `UŻYTKOWNIK → NAUCZYCIEL / STUDENT` jest zupełna i rozłączna; każde konto jest kontem
   nauczyciela albo studenta.
2. Pytanie zawsze należy do przedmiotu, a kategoria jest opcjonalna.
3. Test zawiera co najmniej jedno pytanie; to samo pytanie może występować w wielu testach.
4. Student należy do dokładnie jednej grupy; grupa ma co najmniej jednego studenta.
5. Podejście należy do jednego studenta i jednego testu; student może nie mieć podejść.
6. Odpowiedź studenta na pytanie otwarte nie wskazuje wariantu odpowiedzi.

# 4. Model relacyjny

## 4.1. Konwersja modelu pojęciowego

| Element modelu pojęciowego | Reguła konwersji | Realizacja relacyjna |
|---|---|---|
| Encja | tabela, identyfikator → klucz główny | 14 tabel, klucze `PRIMARY KEY` |
| Związek 1:N | klucz obcy po stronie „wiele” | m.in. `PYTANIE.kod_przedmiotu`, `TEST.id_nauczyciela` |
| Związek M:N z atrybutami | tabela pośrednia z kluczem złożonym | `PYTANIE_W_TESCIE(id_testu, id_pytania, kolejnosc, punkty, czas_na_pytanie_s)` |
| Atrybut wielowartościowy | tabela słownikowa + tabela łącząca | `TAG`, `PYTANIE_TAG` |
| Hierarchia encji | tabele podtypów z `PK = FK` | `NAUCZYCIEL.id_uzytkownika`, `STUDENT.id_uzytkownika` |
| Związek unarny | klucz obcy do tej samej tabeli | `KATEGORIA.id_nadkategorii` |
| Udział opcjonalny | kolumna `NULL` | m.in. `PYTANIE.id_kategorii`, `ODPOWIEDZ_STUDENTA.id_odpowiedzi` |
| Udział obowiązkowy | `NOT NULL` + odpowiednia polityka `ON DELETE` | `RESTRICT` dla danych historycznych, `CASCADE` dla części zależnych |

Dodatkowo w tabeli `KATEGORIA` wprowadzono atrybut `kod_przedmiotu` (realizacja związku
`PRZEDMIOT–KATEGORIA`) oraz złożone ograniczenie `UNIQUE (id_kategorii, kod_przedmiotu)`. Tabela
`PYTANIE` posiada złożony klucz obcy `(id_kategorii, kod_przedmiotu)` wskazujący na `KATEGORIA`,
dzięki czemu baza wymusza, że kategoria pytania pochodzi z tego samego przedmiotu.

## 4.2. Struktura tabel

| Tabela | Klucz główny | Najważniejsze kolumny i ograniczenia |
|---|---|---|
| `UZYTKOWNIK` | `id_uzytkownika` | `login` UQ, `haslo_hash`, `email` UQ, `data_rejestracji`, `czy_aktywny` CHECK 0/1 |
| `NAUCZYCIEL` | `id_uzytkownika` (PK=FK) | `tytul`, `specjalizacja`; FK → `UZYTKOWNIK` CASCADE |
| `GRUPA` | `id_grupy` | `kod_grupy` UQ, `rok_akademicki`, `semestr` CHECK 1–8 |
| `STUDENT` | `id_uzytkownika` (PK=FK) | `id_grupy` FK, `nr_albumu` UQ, `rok_studiow` CHECK 1–5 |
| `PRZEDMIOT` | `kod_przedmiotu` | `nazwa` UQ, `semestr` 1–8, `ects` 1–30 |
| `KATEGORIA` | `id_kategorii` | `kod_przedmiotu` FK, `id_nadkategorii` FK, `nazwa`, `kolejnosc`; UQ `(kod_przedmiotu, nazwa)` |
| `TAG` | `id_tagu` | `nazwa` UQ |
| `PYTANIE` | `id_pytania` | `kod_przedmiotu` FK, `id_kategorii` FK (złożony z przedmiotem), `tresc` CLOB, `typ`, `poziom_trudnosci` 1–5, `punktacja` > 0 |
| `ODPOWIEDZ` | `id_odpowiedzi` | `id_pytania` FK CASCADE, `tresc`, `czy_poprawna` 0/1, `kolejnosc`; UQ `(id_pytania, kolejnosc)` |
| `PYTANIE_TAG` | `(id_pytania, id_tagu)` | oba FK CASCADE |
| `TEST` | `id_testu` | `id_nauczyciela` FK, `kod` UQ, `nazwa`, `czas_trwania_min` 5–300, `czy_opublikowany` 0/1 |
| `PYTANIE_W_TESCIE` | `(id_testu, id_pytania)` | `kolejnosc`, `punkty` > 0, `czas_na_pytanie_s`; FK do `TEST` CASCADE i `PYTANIE` RESTRICT; UQ `(id_testu, kolejnosc)` |
| `PODEJSCIE` | `id_podejscia` | `id_studenta` FK, `id_testu` FK, daty, `status`, `wynik_procent` 0–100 |
| `ODPOWIEDZ_STUDENTA` | `id_odp_studenta` | `id_podejscia` FK CASCADE, `id_pytania` FK, `id_odpowiedzi` FK (opcjonalny), `czy_zaznaczona`, `punkty_uzyskane`, `czas_odpowiedzi_s` |

Schemat zawiera łącznie **14 tabel, 18 kluczy obcych, 23 ograniczenia CHECK i 38 indeksów**.
Wszystkie tabele spełniają wymagania 3. postaci normalnej (3NF); dane słownikowe zostały wydzielone
do osobnych tabel.

## 4.3. Diagram modelu relacyjnego

![Model relacyjny — 14 tabel](diagramy/podglad_relacyjny.png)

Plik edytowalny diagramu: `diagramy/04_model_relacyjny.drawio`.

# 5. Środowisko realizacji

## 5.1. System bazodanowy

- **IBM DB2 12.1.6000.324** (kopia `DB2COPY1`), instalacja `E:\IBM DB2`, instancja `DB2`, usługa `DB2-0`.
- Baza danych: **`BANKTEST`** (nazwa bazy w DB2 może mieć maksymalnie 8 znaków).
- Połączenie TCP/IP: host `127.0.0.1`, port `25000`, użytkownik `admin`.
- Parametry połączenia w aplikacji: `appsettings.json` (możliwość nadpisania zmienną `DB2_CONNECTION`).

W celu zapewnienia poprawnej pracy DB2 12.1 w środowisku Windows wyłączono systemową opcję
„Beta: Use Unicode UTF-8 for worldwide language support” (przywrócono `ACP=1252`, `OEMCP=850`,
`MACCP=10000`) oraz ustawiono `DB2CODEPAGE=1252`. Dzięki temu działają polecenia `CREATE DATABASE`,
`CONNECT` oraz połączenie z providerem `Net.IBM.Data.Db2`.

Skrypty SQL są wykonywane za pomocą narzędzia `tools/SqlRunner` (C# / .NET 10 / `Net.IBM.Data.Db2`),
ponieważ `db2cmd.exe` okazało się zawodne przy ścieżce instalacji zawierającej spację (`E:\IBM DB2`).

## 5.2. Stos technologiczny

| Warstwa | Technologia |
|---|---|
| Baza danych | IBM DB2 12.1, SQL PL |
| Aplikacja kliencka | C# 13, .NET 10, Windows Forms, `Net.IBM.Data.Db2` |
| Raportowanie | FastReport Open Source 2027.1.0, `FastReport.OpenSource.Export.PdfSimple` |
| Wykresy | OxyPlot 2.2.1 (`OxyPlot.WindowsForms`) |
| Narzędzia pomocnicze | Python 3.13 (generatory, dokumentacja), Microsoft Word (DOCX → PDF) |
| Wersjonowanie | Git, GitHub |

## 5.3. Uruchamianie skryptów

```powershell
dotnet run --project tools/SqlRunner -c Release -- --ignore-errors --quiet --file sql/00_reset.sql
dotnet run --project tools/SqlRunner -c Release -- --file sql/01_schemat.sql
dotnet run --project tools/SqlRunner -c Release -- --file sql/02_dane.sql
dotnet run --project tools/SqlRunner -c Release -- --file sql/06_procedury.sql
dotnet run --project tools/SqlRunner -c Release -- --file sql/07_wyzwalacze.sql
powershell -ExecutionPolicy Bypass -File tests/run_all.ps1
```

# 6. Dane testowe

Dane testowe generowane są deterministycznie (ziarno `20261227`) przez skrypt
`tools/generuj_dane.py` do pliku `sql/02_dane.sql`. Liczba wierszy w tabelach:

{{TABELE_PODSUMOWANIE}}

Każda z 14 tabel zawiera co najmniej 15 wierszy (od 15 do 180; łącznie 715 wierszy). Po wstawieniu
danych liczniki `IDENTITY` są restartowane, aby kolejne operacje aplikacji nie kolidowały
z identyfikatorami danych demonstracyjnych.

Dane obejmują przypadki brzegowe potrzebne do weryfikacji zapytań, procedur i raportów: nauczycieli
bez testów, studentów bez podejść, pytania bez kategorii i tagów, puste kategorie, testy opublikowane
bez podejść, testy robocze oraz podejścia o różnych statusach. Pełne wydruki zawartości wszystkich
tabel zamieszczono w **Dodatku A**.

# 7. Warstwa SQL — sekwencje i zapytania

## 7.1. Sekwencje dopisujące dane

| Nr | Sekwencja | Opis logiki biznesowej | Tabele |
|---|---|---|---|
| A1 | Dodanie pytania z odpowiedziami i tagami | `INSERT` pytania, czterech odpowiedzi, nowego tagu i powiązań `PYTANIE_TAG`; kategoria wybierana po nazwie | `PYTANIE`, `ODPOWIEDZ`, `TAG`, `PYTANIE_TAG`, `KATEGORIA` |
| A2 | Utworzenie testu z pytaniami | `INSERT` testu (autor po loginie) oraz czterech pytań BD1 z kolejnością z `ROW_NUMBER()` | `TEST`, `PYTANIE_W_TESCIE`, `UZYTKOWNIK`, `PYTANIE` |
| A3 | Dodanie konta nauczyciela | `INSERT` do nadencji `UZYTKOWNIK`, następnie do podtypu `NAUCZYCIEL` | `UZYTKOWNIK`, `NAUCZYCIEL` |
| A4 | Dodanie studenta do grupy | `INSERT` konta oraz studenta z grupą wybraną po kodzie `INF-2A` | `UZYTKOWNIK`, `STUDENT`, `GRUPA` |
| A5 | Rozpoczęcie podejścia i zapis odpowiedzi | `INSERT` podejścia `ROZPOCZETE`, odpowiedzi na pytanie zamknięte (poprawna) i otwarte (`NULL`) | `PODEJSCIE`, `ODPOWIEDZ_STUDENTA`, `PYTANIE_W_TESCIE`, `ODPOWIEDZ`, `TEST` |

## 7.2. Sekwencje modyfikujące i usuwające dane

| Nr | Sekwencja | Opis logiki biznesowej | Tabele |
|---|---|---|---|
| B1 | Edycja pytania | `UPDATE` pytania, wymiana wariantów odpowiedzi i tagów (pytanie 23 bez odpowiedzi studentów) | `PYTANIE`, `ODPOWIEDZ`, `PYTANIE_TAG`, `TAG` |
| B2 | Publikacja testu i zmiana czasu | `UPDATE` testu `HUR-KOL`: publikacja oraz zmiana czasu z 45 na 50 minut | `TEST` |
| B3 | Zmiana kolejności i punktacji pytań | test 15 (nieopublikowany): kolejność tymczasowa 99, zamiana miejsc i korekta punktów | `PYTANIE_W_TESCIE` |
| B4 | Bezpieczne usunięcie pytania | usunięcie powiązań, odpowiedzi, tagów i pytania z warunkami `NOT EXISTS` względem odpowiedzi studentów | `PYTANIE_W_TESCIE`, `ODPOWIEDZ`, `PYTANIE_TAG`, `PYTANIE` |
| B5 | Usunięcie testu bez podejść | próba usunięcia `SQL-01` kończy się usunięciem 0 wierszy; usunięcie `PRJ-KOL` usuwa test i kaskadowo pytania | `TEST`, `PYTANIE_W_TESCIE`, `PODEJSCIE` |

Pełny kod sekwencji wraz z przykładowymi wynikami zamieszczono w **Dodatku C**.

## 7.3. Zapytania odczytujące

| Nr | Opis logiki biznesowej | Główne konstrukcje | Liczba wierszy |
|---|---|---|---:|
| Q1 | Katalog pytań z przedmiotów o kodzie zaczynającym się na `B` | INNER JOIN, LEFT JOIN, podzapytanie skorelowane, LIKE, ORDER BY | 9 |
| Q2 | Pytania z co najmniej dwoma tagami i lista tagów | INNER JOIN, GROUP BY, HAVING, LISTAGG, ORDER BY, FETCH FIRST | 12 |
| Q3 | Testy z autorem, liczbą pytań, sumą punktów i średnim poziomem | INNER JOIN, LEFT JOIN, GROUP BY, HAVING, ORDER BY | 10 |
| Q4 | Studenci bez żadnego podejścia | INNER JOIN, NOT EXISTS, ORDER BY | 4 |
| Q5 | Testy, do których nikt nie podszedł | INNER JOIN, NOT EXISTS, ORDER BY | 6 |
| Q6 | Podejścia powyżej średniej dla danego testu | INNER JOIN, podzapytanie skorelowane, AVG, ORDER BY | 15 |
| Q7 | Studenci, którzy zdali wszystkie ukończone podejścia (≥ 50%) | EXISTS, NOT EXISTS, GROUP BY, ORDER BY | 7 |
| Q8 | Pytania trudniejsze niż co najmniej jedno pytanie z BD1 (semestr ≤ 3) | `> ANY`, `IN`, podzapytania nieskorelowane, ORDER BY | 12 |
| Q9 | Pytania trudniejsze niż wszystkie pytania z kategorii „Podstawy” BD1 | `> ALL`, podzapytanie nieskorelowane, ORDER BY | 13 |
| Q10 | Aktywni nauczyciele i ich testy (także bez testów), bez testów krótszych niż 45 min | INNER JOIN, LEFT JOIN, NOT IN, LIKE, CASE, GROUP BY | 11 |
| Q11 | Hierarchia kategorii z poziomem i ścieżką | rekurencyjne CTE, UNION ALL, ORDER BY | 35 |
| Q12 | Statystyki wyników według grup (grupy ze średnią ≥ 40%) | INNER JOIN, GROUP BY, HAVING, CASE, ORDER BY | 11 |

### 7.3.1. Macierz pokrycia wymaganej składni SQL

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

Pełny kod zapytań i przykładowe wyniki znajdują się w **Dodatku B**.

# 8. Procedury składowane i wyzwalacze

## 8.1. Procedura `SP_DODAJ_PYTANIE`

Procedura dodaje pytanie wraz z czterema odpowiedziami (dla typów zamkniętych) oraz maksymalnie dwoma
tagami i zwraca dwa zbiory wyników: podsumowanie pytania oraz listę wariantów odpowiedzi.

- **Parametry:** kod przedmiotu, nazwa kategorii (opcjonalna), treść, typ, poziom trudności,
  punktacja, treści odpowiedzi A–D, oznaczenie poprawnej odpowiedzi (`A`–`D`), dwa tagi (opcjonalne).
- **Konstrukcje:** pętla `FOR` po wariantach odpowiedzi (zliczanie poprawnych), instrukcje `IF`,
  `CONTINUE HANDLER FOR NOT FOUND`, `EXIT HANDLER FOR SQLSTATE '23505'`, własne wyjątki `SIGNAL
  SQLSTATE '750xx'`, dwa kursory `WITH RETURN TO CALLER` (`DYNAMIC RESULT SETS 2`).
- **Przykładowe wywołanie:**

```sql
CALL SP_DODAJ_PYTANIE(
    'BD1', 'Podstawy', 'DEMO-PROC: Ktory element jest kluczem glownym?',
    'JEDNOKROTNY', 2, 2, 'Odpowiedz A', 'Odpowiedz B', 'Odpowiedz C', 'Odpowiedz D',
    'A', 'demo-proc', 'db2');
```

- **Odpowiedź:** wynik 1 — `KOD_PRZEDMIOTU = BD1`, `KATEGORIA = Podstawy`, `TYP = JEDNOKROTNY`,
  `LICZBA_ODPOWIEDZI = 4`, `POPRAWNE_ODPOWIEDZI = 1`, `LICZBA_TAGOW = 2`; wynik 2 — cztery wiersze
  odpowiedzi (A oznaczona jako poprawna). Dla typu `OTWARTY` procedura dodaje pytanie bez wariantów
  odpowiedzi (wynik 2 zawiera 0 wierszy).

## 8.2. Procedura `SP_ZAKONCZ_PODEJSCIE`

Procedura zamyka podejście o statusie `ROZPOCZETE`: sumuje punkty odpowiedzi, wylicza wynik
procentowy, aktualizuje tabelę `PODEJSCIE` i zwraca dwa zbiory wyników (podsumowanie oraz szczegóły
wszystkich pytań testu z punktami maksymalnymi i uzyskanymi).

- **Konstrukcje:** pętla `FOR` po odpowiedziach studenta, `IF` (walidacje statusu i kompletności
  danych), `CONTINUE HANDLER FOR NOT FOUND`, własne wyjątki `SIGNAL SQLSTATE '7502x'`, dwa kursory
  `WITH RETURN TO CALLER`.
- **Przykład:** `CALL SP_ZAKONCZ_PODEJSCIE(12);` — podejście 12 (student13, test `BD1-KOL1`)
  po dopisaniu odpowiedzi na pytania 3 i 4 posiada 4 odpowiedzi i 3 punkty z 11 możliwych,
  co daje wynik **27,27%** i status `ZAKONCZONE`.
- **Błędy:** nieistniejące podejście (`75021`), podejście już zakończone (`75022`), status inny niż
  `ROZPOCZETE` (`75023`), brak zapisanych odpowiedzi (`75024`).

## 8.3. Wyzwalacz `TRG_PWT_WALIDACJA`

- **Zdarzenie:** `BEFORE INSERT OR UPDATE ON PYTANIE_W_TESCIE`, `FOR EACH ROW`.
- **Reguły:** test musi istnieć (`75101`); nie wolno modyfikować pytań w opublikowanym teście
  (`75102`); czas pojedynczego pytania nie może przekraczać czasu testu (`75103`); suma czasów pytań
  w teście (pętla `FOR` po pozostałych wierszach) nie może przekraczać czasu testu (`75104`).
- **Dowód działania:** poprawna zmiana czasu pytania w nieopublikowanym teście 15 kończy się
  sukcesem; aktualizacja pytania w opublikowanym teście 1 zwraca `SQLSTATE 75102`; ustawienie czasu
  9999 s zwraca `75103`; ustawienie czasu 1500 s (suma z pozostałymi pytaniami przekracza 2400 s)
  zwraca `75104`.

## 8.4. Wyzwalacz `TRG_ODPOWIEDZ_STUDENTA_WALIDACJA`

- **Zdarzenie:** `BEFORE INSERT OR UPDATE ON ODPOWIEDZ_STUDENTA`, `FOR EACH ROW`.
- **Reguły:** podejście musi istnieć i mieć status `ROZPOCZETE` (`75201`, `75202`); pytanie musi
  istnieć (`75203`); pytanie otwarte nie może mieć wskazanej odpowiedzi (`75204`); pytanie zamknięte
  wymaga odpowiedzi (`75205`) i `czy_zaznaczona = 1` (`75206`); wskazana odpowiedź musi należeć do
  pytania (`75207`, weryfikacja pętlą `FOR` po wariantach); błędna odpowiedź nie może mieć punktów
  (`75208`), poprawna musi mieć dodatnie punkty (`75209`); punkty nie mogą przekraczać maksimum
  pytania (`75210`).
- **Dowód działania:** poprawne dopisanie odpowiedzi na pytanie 4 (zamknięte, poprawna odpowiedź
  ID 9, 1 pkt) i pytanie 3 (otwarte, `id_odpowiedzi = NULL`, 2 pkt) do podejścia 12 kończy się
  sukcesem; wszystkie przypadki błędne zwracają oczekiwane kody `752xx`.

## 8.5. Zestawienie własnych kodów SQLSTATE

| Kod | Obiekt | Znaczenie |
|---|---|---|
| 75001–75010 | `SP_DODAJ_PYTANIE` | walidacja pytania, przedmiotu, kategorii, odpowiedzi, tagów |
| 75020–75025 | `SP_ZAKONCZ_PODEJSCIE` | walidacja podejścia, statusu, odpowiedzi, punktacji |
| 75101–75104 | `TRG_PWT_WALIDACJA` | walidacja testu, publikacji i czasów pytania |
| 75201–75210 | `TRG_ODPOWIEDZ_STUDENTA_WALIDACJA` | walidacja podejścia, pytania, odpowiedzi i punktów |

Wszystkie własne wyjątki są zgłaszane przez `SIGNAL SQLSTATE ... SET MESSAGE_TEXT = ...`. Zwracanie
wielu wierszy i kolumn realizują obie procedury za pomocą `DYNAMIC RESULT SETS` i kursorów
`WITH RETURN TO CALLER` (wyzwalacze w DB2 nie zwracają zbiorów wyników). Pełny kod oraz dowody
działania znajdują się w **Dodatku D**.

# 9. Aplikacja kliencka

## 9.1. Architektura

Aplikacja została zrealizowana jako projekt Windows Forms w .NET 10:

- `AppConfig.cs`, `Db.cs` — konfiguracja połączenia i warstwa dostępu do DB2,
- `PytaniaRepository.cs`, `TestyRepository.cs`, `RaportyRepository.cs` — repozytoria danych
  (zapytania parametryzowane, transakcje),
- `RaportService.cs` — budowa raportów FastReport i wykresów OxyPlot,
- `MainForm.cs`, `PytanieEditForm.cs`, `TestEditForm.cs` — interfejs użytkownika,
- `Models.cs` — modele widoków i formularzy.

## 9.2. Widok „Baza pytań”

Widok realizuje przeglądanie, wyszukiwanie, dodawanie, edycję i usuwanie pytań. Tabela pytań (master)
nie zawiera technicznych identyfikatorów — widoczne są nazwy przedmiotu, kategorii, treść, typ,
poziom, punktacja, tagi i liczba odpowiedzi. Filtry obejmują: przedmiot, kategorię (zawężaną do
przedmiotu), typ, poziom trudności, tag oraz fragment treści (`LIKE`). Dolny panel (detail) prezentuje
warianty odpowiedzi aktualnie wybranego pytania, dzięki czemu jednocześnie widoczne są wiersze
pytań i powiązane z nimi wiersze tabeli `ODPOWIEDZ`.

Formularz dodawania i edycji ukrywa klucze: przedmiot, kategoria, typ i tagi wybierane są opisowo,
a identyfikatory generuje DB2. Walidacja wymusza treść pytania, co najmniej dwa warianty odpowiedzi
i co najmniej jedną odpowiedź poprawną (dla pytań jednokrotnego wyboru — dokładnie jedną).

## 9.3. Widok „Testy”

Widok prezentuje listę testów (master) oraz pytania wybranego testu (detail). Filtry obejmują autora,
status (opublikowany/roboczy) oraz kod lub nazwę testu. Dostępne operacje: dodanie testu (autor
wybierany z listy nauczycieli, pytania zaznaczane na liście opisowej), edycja testu roboczego,
usunięcie testu bez podejść oraz publikacja/cofnięcie publikacji. Edycja opublikowanego testu jest
zablokowana w interfejsie i repozytorium, co jest spójne z wyzwalaczem `TRG_PWT_WALIDACJA`.

## 9.4. Wykorzystanie sekwencji SQL i ukrywanie kluczy

| Operacja w aplikacji | Metoda repozytorium | Odpowiednik w SQL |
|---|---|---|
| Dodanie pytania z odpowiedziami i tagami | `PytaniaRepository.DodajPytanie` | A1 |
| Edycja pytania | `PytaniaRepository.EdytujPytanie` | B1 |
| Usunięcie pytania | `PytaniaRepository.UsunPytanie` | B4 |
| Dodanie testu z pytaniami | `TestyRepository.DodajTest` | A2 |
| Edycja testu | `TestyRepository.EdytujTest` | B3 |
| Usunięcie testu | `TestyRepository.UsunTest` | B5 |
| Publikacja / cofnięcie publikacji | `TestyRepository.PrzelaczPublikacje` | B2 |

Wszystkie operacje modyfikujące korzystają z transakcji (`BeginTransaction`, `Commit`, `Rollback`).
Aplikacja używa 10 tabel w widokach CRUD (wymagane minimum to 6), a raporty obejmują łącznie
wszystkie 14 tabel.

## 9.5. Zrzuty ekranu interfejsu użytkownika

![Baza pytań — widok master-detail](docs/screenshots/01_baza_pytan.png)

![Testy — widok master-detail](docs/screenshots/02_testy.png)

![Formularz dodawania pytania](docs/screenshots/03_dodaj_pytanie.png)

![Formularz dodawania testu](docs/screenshots/04_dodaj_test.png)

![Zakładka Raporty](docs/screenshots/05_raporty.png)

![Zakładka Raporty — kryteria raportu z wykresem](docs/screenshots/06_raporty_wyniki.png)

# 10. Raporty i integracja narzędzia raportowego

## 10.1. Zakres raportów

| Nr | Raport | Kryterium 1 | Kryterium 2 | Wymagana cecha |
|---|---|---|---|---|
| 1 | Katalog pytań | przedmiot | typ pytania | raport tabelaryczny |
| 2 | Pytania według kategorii | przedmiot | minimalny poziom trudności | grupowanie (`GroupHeaderBand`) |
| 3 | Wyniki według grup | test | grupa (wszystkie lub konkretna) | wykres (`OxyPlot`) + tabela |
| 4 | Karta testu | test | typ pytań | formularz z polami i listą pytań |

## 10.2. Sposób integracji

Raporty są budowane programowo w klasie `RaportService` i eksportowane do PDF przez
`PDFSimpleExport`. Dane pobiera `RaportyRepository` zapytaniami parametryzowanymi, a kryteria są
przekazywane z formularza w zakładce **Raporty**. Po wygenerowaniu raport można otworzyć bezpośrednio
z aplikacji w systemowej przeglądarce PDF.

Kluczowe fragmenty kodu:

```csharp
// eksport raportu FastReport do PDF
report.RegisterData(table, "Katalog");
report.GetDataSource("Katalog")!.Enabled = true;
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
// generowanie wykresu OxyPlot (BarSeries = poziome słupki)
var series = new BarSeries {
    FillColor = OxyColor.FromRgb(37, 99, 235),
    LabelPlacement = LabelPlacement.Outside, LabelFormatString = "{0:0.0}" };
foreach (DataRow row in table.Rows)
    series.Items.Add(new BarItem(Convert.ToDouble(row["SredniWynik"])));
model.Series.Add(series);
var exporter = new PngExporter { Width = 1500, Height = 760 };
exporter.Export(model, stream);
```

## 10.3. Przykładowe raporty

Dla każdego raportu wygenerowano po dwa warianty kryteriów (łącznie 8 plików PDF) w katalogu
`raporty/przyklady/`. Poniżej przedstawiono przykładowe strony raportów.

![Raport 1 — Katalog pytań (BD1, wszystkie typy)](raporty/przyklady/podglady/01_katalog_BD1_wszystkie_s1.png)

![Raport 2 — Pytania według kategorii (BD1, poziom min. 1)](raporty/przyklady/podglady/02_kategorie_BD1_poziom1_s1.png)

![Raport 3 — Wyniki według grup (SQL-01, wszystkie grupy)](raporty/przyklady/podglady/03_wyniki_SQL-01_wszystkie_grupy_s1.png)

![Raport 4 — Karta testu (SQL-01, wszystkie typy)](raporty/przyklady/podglady/04_karta_SQL-01_wszystkie_s1.png)

# 11. Testy i weryfikacja

Weryfikacja rozwiązania obejmuje automatyczne odtworzenie bazy od zera, testy poprawności danych,
wykonanie wszystkich zapytań i sekwencji, demonstracje procedur i wyzwalaczy (scenariusze poprawne
i błędne), testy repozytoriów aplikacji oraz eksport raportów. Skrypt sterujący:
`tests/run_all.ps1`.

| Obszar | Zakres weryfikacji | Wynik |
|---|---|---|
| Schemat bazy | 14 tabel, 18 kluczy obcych, 23 ograniczenia CHECK, 38 indeksów | OK |
| Dane testowe | wszystkie tabele ≥ 15 wierszy; 6 kontroli reguł biznesowych = 0 błędów | OK |
| Zapytania SQL | 12 zapytań odczytujących | 12/12 OK |
| Sekwencje DML | 5 sekwencji dopisujących i 5 modyfikująco-usuwających (transakcje `ROLLBACK`) | 10/10 OK |
| Procedury i wyzwalacze | demonstracja poprawna oraz 16 przypadków negatywnych z oczekiwanymi SQLSTATE | OK |
| Testy aplikacji | 24 testy repozytoriów (CRUD, wyszukiwanie, publikacja, ochrona danych) | 24/24 OK |
| Raporty | 4 raporty × 2 warianty kryteriów; wykres, grupowanie, formularz | 8/8 PDF OK |

Wybrane logi testów zamieszczono w **Dodatku E**. Pełny zestaw logów znajduje się w katalogu
`docs/generated/`.

# 12. Podsumowanie

Zrealizowany projekt obejmuje kompletny cykl wytwarzania warstwy bazodanowej i aplikacji klienckiej:
od modeli pojęciowych, przez schemat relacyjny i dane testowe, po zapytania SQL, procedury, wyzwalacze,
aplikację z raportami oraz testy. Wszystkie wymagania specyfikacji zostały spełnione:

- 3 modele pojęciowe zawierają wymagane elementy (atrybut wielowartościowy, hierarchia encji, udziały
  opcjonalny i obowiązkowy, związek unarny, związek z atrybutami, ≥ 10 encji),
- model relacyjny liczy 14 tabel i jest zaimplementowany w IBM DB2 12.1,
- każda tabela zawiera co najmniej 15 wierszy (łącznie 715),
- przygotowano 5 + 5 sekwencji DML oraz 12 zapytań pokrywających wymaganą składnię SQL,
- zaimplementowano 2 procedury i 2 wyzwalacze z pętlami, warunkami, obsługą wyjątków i własnymi
  wyjątkami,
- aplikacja WinForms obsługuje bank pytań i testy w widokach master-detail z ukrytymi kluczami,
- przygotowano 4 raporty PDF (tabela, grupowanie, wykres, formularz) zintegrowane z aplikacją.

Naturalnym rozwinięciem systemu może być moduł przeprowadzania testów przez studentów, obsługa
logowania użytkowników w aplikacji oraz eksport raportów do formatów innych niż PDF.

# Bibliografia i źródła

1. Materiały z wykładu: *Wstęp do baz danych* (`wstep do baz danych - w-lab.pdf`).
2. Dokumentacja IBM Db2 12.1 — SQL PL, procedury składowane, wyzwalacze, eksport i konfiguracja.
3. Dokumentacja FastReport Open Source oraz FastReport.OpenSource.Export.PdfSimple.
4. Dokumentacja OxyPlot (wykresy w aplikacjach .NET).
5. Dokumentacja Microsoft .NET 10 i Windows Forms.
6. Repozytorium projektu: <https://github.com/adamojrzanowski/Projekt-BazyDanych-BazaTest-w>.

<!-- LANDSCAPE -->

## Dodatek A. Wydruki zawartości wszystkich tabel

Poniżej zamieszczono pełne wydruki zawartości 14 tabel (715 wierszy) wygenerowane bezpośrednio
z bazy `BANKTEST` poleceniem `SELECT * FROM <tabela> ORDER BY <klucz>`.

{{TABELE_WSZYSTKIE}}

## Dodatek B. Zapytania SQL — kod i przykładowe wyniki

### B.1. Kod zapytań (`sql/05_zapytania.sql`)

{{CODE:sql/05_zapytania.sql}}

### B.2. Przykładowe wyniki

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

### D.2. Demonstracja poprawna

{{TEXT:docs/generated/08_demo_4b_wynik.txt}}

### D.3. Testy negatywne (16 przypadków z oczekiwanymi kodami SQLSTATE)

{{TEXT:docs/generated/03_testy_4b_negatywne_wynik.txt}}

### D.4. Weryfikacja obiektów po demonstracjach

{{TEXT:docs/generated/04_weryfikacja_4b_wynik.txt}}

## Dodatek E. Wybrane logi testów końcowych

### E.1. Testy repozytoriów aplikacji (24 testy)

{{TEXT:docs/generated/testy_aplikacji_wynik.txt}}

### E.2. Generowanie raportów przykładowych (8 PDF)

{{TEXT:docs/generated/raporty_generacja_wynik.txt}}

### E.3. Weryfikacja liczby wierszy i reguł danych

{{TEXT:docs/generated/02_weryfikacja_danych_wynik.txt}}

### E.4. Weryfikacja schematu

{{TEXT:docs/generated/01_weryfikacja_schematu_wynik.txt}}
