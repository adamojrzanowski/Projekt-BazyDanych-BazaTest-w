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

| Tabela | Liczba wierszy | Klucz główny | Opis |
|---|---:|---|---|
| `UZYTKOWNIK` | 35 | `id_uzytkownika` | Konta wspolne dla nauczycieli i studentow (nadencja hierarchii) |
| `NAUCZYCIEL` | 15 | `id_uzytkownika` | Podtyp uzytkownika: tytul i specjalizacja |
| `GRUPA` | 15 | `id_grupy` | Grupy studenckie |
| `STUDENT` | 20 | `id_uzytkownika` | Podtyp uzytkownika: album, rok studiow i grupa |
| `PRZEDMIOT` | 15 | `kod_przedmiotu` | Przedmioty (kody, semestry, punkty ECTS) |
| `KATEGORIA` | 35 | `id_kategorii` | Kategorie pytan w obrebie przedmiotu (z nadkategoria) |
| `TAG` | 30 | `id_tagu` | Slowa kluczowe (atrybut wielowartosciowy tagi) |
| `PYTANIE` | 45 | `id_pytania` | Pytania banku pytan |
| `ODPOWIEDZ` | 120 | `id_odpowiedzi` | Warianty odpowiedzi dla pytan zamknietych |
| `PYTANIE_TAG` | 57 | `id_pytania, id_tagu` | Zwiazek M:N PYTANIE - TAG |
| `TEST` | 18 | `id_testu` | Testy tworzone przez nauczycieli |
| `PYTANIE_W_TESCIE` | 90 | `id_testu, kolejnosc` | Pytania w tescie z punktacja i czasem (zwiazek z atrybutami) |
| `PODEJSCIE` | 40 | `id_podejscia` | Podejscia studentow do testow |
| `ODPOWIEDZ_STUDENTA` | 180 | `id_odp_studenta` | Odpowiedzi studentow w ramach podejsc |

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

### Tabela UZYTKOWNIK (35 wierszy)

| ID_UZYTKOWNIKA | LOGIN | HASLO_HASH | EMAIL | DATA_REJESTRACJI | CZY_AKTYWNY |
|---|---|---|---|---|---|
| 1 | nauczyciel01 | $2a$12$042e8050ff5a8fa728011bcc344b3d900a9b962a9e2a51d58a296 | nauczyciel01@uczelnia.pl | 2025-09-01 | 1 |
| 2 | nauczyciel02 | $2a$12$b69383ad3e8480347da0c14fd477ea7ee7f58e6b9140bab5dd63f | nauczyciel02@uczelnia.pl | 2025-09-01 | 1 |
| 3 | nauczyciel03 | $2a$12$5308fd3542e70e5186cfe53a5f03685144808197afa8ed4438dfa | nauczyciel03@uczelnia.pl | 2025-09-01 | 1 |
| 4 | nauczyciel04 | $2a$12$56fcbf0baad9f14bb283b9a64891faf45f0cce3bbd9f93fab2b72 | nauczyciel04@uczelnia.pl | 2025-09-01 | 1 |
| 5 | nauczyciel05 | $2a$12$8e12d34ca02e758d10e12bfabd50249895752bb1de86e7d6d4402 | nauczyciel05@uczelnia.pl | 2025-09-01 | 1 |
| 6 | nauczyciel06 | $2a$12$614ce2c9fa2fe80f7b900a0b8df815a05d0e02e995e44a213e7be | nauczyciel06@uczelnia.pl | 2025-09-01 | 1 |
| 7 | nauczyciel07 | $2a$12$461e8fabd23bd2eea5b2a6cf861403605e333969fcdaf1dd00d22 | nauczyciel07@uczelnia.pl | 2025-09-01 | 1 |
| 8 | nauczyciel08 | $2a$12$1f387b12bbc3d18110a835576c7ef4b6985a970ad75d870cc903b | nauczyciel08@uczelnia.pl | 2025-09-01 | 1 |
| 9 | nauczyciel09 | $2a$12$2e3c7cf3011805278679a9c90843c68ec16cabd001ebd0f1ea71e | nauczyciel09@uczelnia.pl | 2025-09-01 | 1 |
| 10 | nauczyciel10 | $2a$12$5e3bb4f83a68acec97d655674a87adadb5f218ea32a27fdabfa4f | nauczyciel10@uczelnia.pl | 2025-09-01 | 1 |
| 11 | nauczyciel11 | $2a$12$b7c1a8e889918243d3a4dccc6845f246d7591dc61cb5f942731c1 | nauczyciel11@uczelnia.pl | 2026-02-15 | 1 |
| 12 | nauczyciel12 | $2a$12$a1c7a0556f8be0dbe4025310baa3308d60ce0ca6263e434d0174f | nauczyciel12@uczelnia.pl | 2026-02-15 | 1 |
| 13 | nauczyciel13 | $2a$12$401d282f16aef603461da8770a1486a33b30644edcc303b4fec3d | nauczyciel13@uczelnia.pl | 2026-02-15 | 1 |
| 14 | nauczyciel14 | $2a$12$13bd7f96ea9e738477e6b4055168b2b21310cc5d4b27cb990624b | nauczyciel14@uczelnia.pl | 2026-02-15 | 1 |
| 15 | nauczyciel15 | $2a$12$59bdacbc55474bd7ee8ed4a4565086c996f8811e0c7b937595ebe | nauczyciel15@uczelnia.pl | 2026-02-15 | 0 |
| 16 | student01 | $2a$12$8ee2df8e371895c754f85ffb13049765686a81235af96bb44d14a | student01@student.uczelnia.pl | 2026-09-15 | 1 |
| 17 | student02 | $2a$12$ed00463d42fc203ae7aa99d8c6628c1de0edc5fd2d2e80e73df82 | student02@student.uczelnia.pl | 2026-09-15 | 1 |
| 18 | student03 | $2a$12$20949dda1061cba14b47795b6d5a7cbb3e0d773f735a6559636d0 | student03@student.uczelnia.pl | 2026-09-15 | 1 |
| 19 | student04 | $2a$12$7acf56138babde7d13e0ba39ad9f56263f9481ecdc8af0ee0d5b9 | student04@student.uczelnia.pl | 2026-09-15 | 1 |
| 20 | student05 | $2a$12$768c7eba9b362f72de6a1b7ca7bb8b194816fd1f1cfa9e9aef88a | student05@student.uczelnia.pl | 2026-09-15 | 1 |
| 21 | student06 | $2a$12$cf9be45a6d4f93e22d1f4b19a1eaea9b79fa4a14a56bcac7e2247 | student06@student.uczelnia.pl | 2026-09-15 | 1 |
| 22 | student07 | $2a$12$2602f8fdbbbf3a898ede22d7f68bce6f02d467fb9da6463b23e83 | student07@student.uczelnia.pl | 2026-09-15 | 1 |
| 23 | student08 | $2a$12$8065dda2874b17828c69c72cb73fe5b79e50ce574b36fed920c60 | student08@student.uczelnia.pl | 2026-09-15 | 1 |
| 24 | student09 | $2a$12$d926e3fd30846322d19826134d79f0bcd4cc6f471d8468a462866 | student09@student.uczelnia.pl | 2026-09-15 | 1 |
| 25 | student10 | $2a$12$d66a238b01b3081212555ebb9ec9a1a71a33af6d98894781a7885 | student10@student.uczelnia.pl | 2026-09-15 | 1 |
| 26 | student11 | $2a$12$a501776027a056a6444c737c5a4edb070576be3cb2dd521d2ef58 | student11@student.uczelnia.pl | 2026-09-15 | 1 |
| 27 | student12 | $2a$12$5e59a61f63d46759617ba48a92d56215665fdca7106c99de744c3 | student12@student.uczelnia.pl | 2026-09-15 | 1 |
| 28 | student13 | $2a$12$4faea1688ae6f4043ba5ea3e6d13e25408b1aba1314fa94e019bd | student13@student.uczelnia.pl | 2026-09-15 | 1 |
| 29 | student14 | $2a$12$0c328fefc3efe82a387fa7e8a50622bf35eb6258b4b93a73691af | student14@student.uczelnia.pl | 2026-09-15 | 1 |
| 30 | student15 | $2a$12$fbe4c89226b8a2f4af2457d7b9dae0a7a46f5003d5b6752f68527 | student15@student.uczelnia.pl | 2026-09-15 | 1 |
| 31 | student16 | $2a$12$152c3922111e1d6558d9450be0e8b4fcc535a30fe8f91b0a11afc | student16@student.uczelnia.pl | 2026-10-01 | 1 |
| 32 | student17 | $2a$12$2ceddde64e9405d2f16051b0362b0311c9ffb862e4a67029d4b4d | student17@student.uczelnia.pl | 2026-10-01 | 1 |
| 33 | student18 | $2a$12$c61bf4209e2417da399ae31bec324718dda0d25266c49eff443b5 | student18@student.uczelnia.pl | 2026-10-01 | 1 |
| 34 | student19 | $2a$12$7c66668ac93f7182ef7497cdf3d6721b8e0951b5540032b02e214 | student19@student.uczelnia.pl | 2026-10-01 | 0 |
| 35 | student20 | $2a$12$100814e27e92885baab0238341cb653f8afb783fcd86338108f66 | student20@student.uczelnia.pl | 2026-10-01 | 0 |

### Tabela NAUCZYCIEL (15 wierszy)

| ID_UZYTKOWNIKA | TYTUL | SPECJALIZACJA |
|---|---|---|
| 1 | mgr | Bazy danych i systemy informacyjne |
| 2 | mgr inż. | Inżynieria oprogramowania |
| 3 | dr | Programowanie obiektowe |
| 4 | dr hab. | Algorytmy i struktury danych |
| 5 | prof. dr hab. | Sieci komputerowe |
| 6 | mgr | Systemy operacyjne |
| 7 | mgr inż. | Matematyka dyskretna |
| 8 | dr | Architektura aplikacji |
| 9 | dr hab. | Inżynieria wymagań |
| 10 | prof. dr hab. | Technologie webowe |
| 11 | mgr | Bezpieczeństwo IT |
| 12 | mgr inż. | Sztuczna inteligencja |
| 13 | dr | Testowanie oprogramowania |
| 14 | dr hab. | Hurtownie danych |
| 15 | prof. dr hab. | Zarządzanie projektami |

### Tabela GRUPA (15 wierszy)

| ID_GRUPY | KOD_GRUPY | ROK_AKADEMICKI | SEMESTR |
|---|---|---|---|
| 1 | INF-1A | 2026/2027 | 1 |
| 2 | INF-1B | 2026/2027 | 1 |
| 3 | INF-2A | 2026/2027 | 2 |
| 4 | INF-2B | 2026/2027 | 2 |
| 5 | INF-3A | 2025/2026 | 3 |
| 6 | INF-3B | 2025/2026 | 3 |
| 7 | INF-4A | 2025/2026 | 4 |
| 8 | INF-4B | 2025/2026 | 4 |
| 9 | INF-5A | 2024/2025 | 5 |
| 10 | INF-5B | 2024/2025 | 5 |
| 11 | INF-6A | 2024/2025 | 6 |
| 12 | INF-6B | 2024/2025 | 6 |
| 13 | INF-7A | 2023/2024 | 7 |
| 14 | INF-7B | 2023/2024 | 7 |
| 15 | INF-7C | 2023/2024 | 7 |

### Tabela STUDENT (20 wierszy)

| ID_UZYTKOWNIKA | ID_GRUPY | NR_ALBUMU | ROK_STUDIOW |
|---|---|---|---|
| 16 | 1 | S10001 | 1 |
| 17 | 2 | S10002 | 1 |
| 18 | 3 | S10003 | 1 |
| 19 | 4 | S10004 | 1 |
| 20 | 5 | S10005 | 2 |
| 21 | 6 | S10006 | 2 |
| 22 | 7 | S10007 | 2 |
| 23 | 8 | S10008 | 2 |
| 24 | 9 | S10009 | 3 |
| 25 | 10 | S10010 | 3 |
| 26 | 11 | S10011 | 3 |
| 27 | 12 | S10012 | 3 |
| 28 | 13 | S10013 | 4 |
| 29 | 14 | S10014 | 4 |
| 30 | 15 | S10015 | 4 |
| 31 | 1 | S10016 | 1 |
| 32 | 2 | S10017 | 1 |
| 33 | 3 | S10018 | 1 |
| 34 | 4 | S10019 | 1 |
| 35 | 5 | S10020 | 2 |

### Tabela PRZEDMIOT (15 wierszy)

| KOD_PRZEDMIOTU | NAZWA | SEMESTR | ECTS |
|---|---|---|---|
| AI | Sztuczna inteligencja | 6 | 5 |
| ALG | Algorytmy i struktury danych | 3 | 6 |
| BD1 | Bazy danych I | 1 | 6 |
| BD2 | Bazy danych II | 3 | 6 |
| BEZ | Bezpieczeństwo systemów | 6 | 4 |
| HUR | Hurtownie danych | 6 | 4 |
| INZ | Inżynieria oprogramowania | 5 | 4 |
| MAT | Matematyka dyskretna | 1 | 6 |
| PA | Programowanie aplikacji | 5 | 5 |
| PRJ | Zarządzanie projektami IT | 7 | 3 |
| PROG | Programowanie obiektowe | 2 | 5 |
| SIE | Sieci komputerowe | 4 | 5 |
| SO | Systemy operacyjne | 4 | 5 |
| TST | Testowanie oprogramowania | 5 | 4 |
| WEB | Technologie webowe | 4 | 4 |

### Tabela KATEGORIA (35 wierszy)

| ID_KATEGORII | KOD_PRZEDMIOTU | ID_NADKATEGORII | NAZWA | KOLEJNOSC |
|---|---|---|---|---|
| 1 | BD1 | NULL | Podstawy | 1 |
| 2 | BD1 | NULL | Zadania praktyczne | 2 |
| 3 | BD2 | NULL | Podstawy | 1 |
| 4 | BD2 | NULL | Zadania praktyczne | 2 |
| 5 | PROG | NULL | Podstawy | 1 |
| 6 | PROG | NULL | Zadania praktyczne | 2 |
| 7 | ALG | NULL | Podstawy | 1 |
| 8 | ALG | NULL | Zadania praktyczne | 2 |
| 9 | SIE | NULL | Podstawy | 1 |
| 10 | SIE | NULL | Zadania praktyczne | 2 |
| 11 | SO | NULL | Podstawy | 1 |
| 12 | SO | NULL | Zadania praktyczne | 2 |
| 13 | MAT | NULL | Podstawy | 1 |
| 14 | MAT | NULL | Zadania praktyczne | 2 |
| 15 | PA | NULL | Podstawy | 1 |
| 16 | PA | NULL | Zadania praktyczne | 2 |
| 17 | INZ | NULL | Podstawy | 1 |
| 18 | INZ | NULL | Zadania praktyczne | 2 |
| 19 | WEB | NULL | Podstawy | 1 |
| 20 | WEB | NULL | Zadania praktyczne | 2 |
| 21 | BEZ | NULL | Podstawy | 1 |
| 22 | BEZ | NULL | Zadania praktyczne | 2 |
| 23 | AI | NULL | Podstawy | 1 |
| 24 | AI | NULL | Zadania praktyczne | 2 |
| 25 | TST | NULL | Podstawy | 1 |
| 26 | TST | NULL | Zadania praktyczne | 2 |
| 27 | HUR | NULL | Podstawy | 1 |
| 28 | HUR | NULL | Zadania praktyczne | 2 |
| 29 | PRJ | NULL | Podstawy | 1 |
| 30 | PRJ | NULL | Zadania praktyczne | 2 |
| 31 | BD1 | 1 | Zagadnienia zaawansowane | 3 |
| 32 | BD2 | 3 | Zagadnienia zaawansowane | 3 |
| 33 | PROG | 5 | Zagadnienia zaawansowane | 3 |
| 34 | ALG | 7 | Zagadnienia zaawansowane | 3 |
| 35 | SIE | 9 | Zagadnienia zaawansowane | 3 |

### Tabela TAG (30 wierszy)

| ID_TAGU | NAZWA |
|---|---|
| 1 | sql |
| 2 | select |
| 3 | zlaczenia |
| 4 | grupowanie |
| 5 | podzapytania |
| 6 | transakcje |
| 7 | indeksy |
| 8 | normalizacja |
| 9 | model-er |
| 10 | klucze |
| 11 | db2 |
| 12 | null |
| 13 | widoki |
| 14 | procedury |
| 15 | wyzwalacze |
| 16 | oop |
| 17 | algorytmy |
| 18 | struktury-danych |
| 19 | sieci |
| 20 | systemy-operacyjne |
| 21 | matematyka |
| 22 | web |
| 23 | bezpieczenstwo |
| 24 | sztuczna-inteligencja |
| 25 | testowanie |
| 26 | projektowanie |
| 27 | hurtownie-danych |
| 28 | etl |
| 29 | programowanie |
| 30 | relacje |

### Tabela PYTANIE (45 wierszy)

| ID_PYTANIA | KOD_PRZEDMIOTU | ID_KATEGORII | TRESC | TYP | POZIOM_TRUDNOSCI | PUNKTACJA |
|---|---|---|---|---|---|---|
| 1 | BD1 | 1 | Który klucz jednoznacznie identyfikuje każdy wiersz tabeli? | JEDNOKROTNY | 1 | 1 |
| 2 | BD1 | 2 | Które instrukcje należą do języka DML? | WIELOKROTNY | 2 | 2 |
| 3 | BD1 | NULL | Wyjaśnij różnicę między kluczem głównym a kluczem obcym. | OTWARTY | 2 | 3 |
| 4 | BD2 | 3 | Która klauzula służy do grupowania wierszy w zapytaniu SQL? | JEDNOKROTNY | 2 | 1 |
| 5 | BD2 | 4 | Które zdania o złączeniach są prawdziwe? | WIELOKROTNY | 3 | 2 |
| 6 | BD2 | NULL | Podaj przykład podzapytania skorelowanego i wyjaśnij, dlaczego wykonuje się ono dla każdego wiersza zapytania głównego. | OTWARTY | 4 | 4 |
| 7 | PROG | 5 | Który mechanizm umożliwia wywołanie tej samej metody dla obiektów różnych klas? | JEDNOKROTNY | 1 | 1 |
| 8 | PROG | 6 | Które cechy są charakterystyczne dla programowania obiektowego? | WIELOKROTNY | 2 | 2 |
| 9 | PROG | NULL | Wyjaśnij różnicę między klasą a obiektem. | OTWARTY | 1 | 3 |
| 10 | ALG | 7 | Jaka jest złożoność wyszukiwania binarnego w posortowanej tablicy? | JEDNOKROTNY | 2 | 1 |
| 11 | ALG | 8 | Które struktury danych działają w kolejności LIFO? | WIELOKROTNY | 2 | 2 |
| 12 | ALG | NULL | Opisz działanie sortowania szybkiego (quicksort) i podaj jego średnią złożoność. | OTWARTY | 3 | 4 |
| 13 | SIE | 9 | Który protokół warstwy transportowej zapewnia niezawodny, połączeniowy transfer? | JEDNOKROTNY | 1 | 1 |
| 14 | SIE | 10 | Które adresy są adresami prywatnymi IPv4? | WIELOKROTNY | 2 | 2 |
| 15 | SIE | NULL | Wyjaśnij różnicę między protokołami TCP i UDP. | OTWARTY | 2 | 3 |
| 16 | SO | 11 | Który algorytm szeregowania procesów może prowadzić do zagłodzenia przy bardzo długich procesach? | JEDNOKROTNY | 3 | 1 |
| 17 | SO | 12 | Które z poniższych są stanami procesu w systemie operacyjnym? | WIELOKROTNY | 2 | 2 |
| 18 | SO | NULL | Wyjaśnij pojęcie zakleszczenia (deadlock) i podaj warunki konieczne do jego powstania. | OTWARTY | 4 | 4 |
| 19 | MAT | 13 | Ile krawędzi ma pełny graf dwudzielny K(3,4)? | JEDNOKROTNY | 2 | 1 |
| 20 | MAT | 14 | Które relacje są zwrotne w zbiorze liczb całkowitych? | WIELOKROTNY | 2 | 2 |
| 21 | MAT | NULL | Zdefiniuj relację równoważności i podaj przykład takiej relacji. | OTWARTY | 3 | 4 |
| 22 | PA | 15 | Wzorzec MVVM jest najczęściej kojarzony z jaką technologią interfejsu? | JEDNOKROTNY | 2 | 1 |
| 23 | PA | 16 | Które elementy są typowe dla warstwy dostępu do danych? | WIELOKROTNY | 3 | 2 |
| 24 | PA | NULL | Wyjaśnij, czym jest wstrzykiwanie zależności (dependency injection) i jaki przynosi korzyść. | OTWARTY | 3 | 3 |
| 25 | INZ | 17 | Który diagram UML przedstawia przepływ sterowania między obiektami w czasie? | JEDNOKROTNY | 2 | 1 |
| 26 | INZ | 18 | Które elementy należą do cyklu życia oprogramowania? | WIELOKROTNY | 1 | 2 |
| 27 | INZ | NULL | Opisz różnicę między metodyką kaskadową a Scrum. | OTWARTY | 2 | 3 |
| 28 | WEB | 19 | Który status HTTP oznacza, że zasób nie został znaleziony? | JEDNOKROTNY | 1 | 1 |
| 29 | WEB | 20 | Które technologie działają po stronie przeglądarki? | WIELOKROTNY | 1 | 2 |
| 30 | WEB | NULL | Wyjaśnij różnicę między żądaniem HTTP GET i POST. | OTWARTY | 2 | 3 |
| 31 | BEZ | 21 | Który mechanizm pozwala wykryć modyfikację treści wiadomości? | JEDNOKROTNY | 3 | 1 |
| 32 | BEZ | 22 | Które z poniższych są dobrymi praktykami bezpieczeństwa aplikacji? | WIELOKROTNY | 1 | 2 |
| 33 | BEZ | NULL | Wyjaśnij różnicę między szyfrowaniem symetrycznym a asymetrycznym. | OTWARTY | 3 | 4 |
| 34 | AI | 23 | Który algorytm jest metodą uczenia nadzorowanego? | JEDNOKROTNY | 2 | 1 |
| 35 | AI | 24 | Które zadania są typowymi zadaniami uczenia maszynowego? | WIELOKROTNY | 1 | 2 |
| 36 | AI | NULL | Wyjaśnij pojęcie przeuczenia (overfittingu) i podaj jeden sposób jego ograniczania. | OTWARTY | 4 | 4 |
| 37 | TST | 25 | Który rodzaj testów sprawdza pojedynczą funkcję lub klasę w izolacji? | JEDNOKROTNY | 1 | 1 |
| 38 | TST | 26 | Które zdania o testach jednostkowych są prawdziwe? | WIELOKROTNY | 2 | 2 |
| 39 | TST | NULL | Wyjaśnij różnicę między testem jednostkowym a testem integracyjnym. | OTWARTY | 2 | 3 |
| 40 | HUR | 27 | Który schemat jest typowy dla hurtowni danych? | JEDNOKROTNY | 3 | 1 |
| 41 | HUR | 28 | Które operacje należą do procesu ETL? | WIELOKROTNY | 2 | 2 |
| 42 | HUR | NULL | Wyjaśnij różnicę między hurtownią danych a bazą operacyjną (OLTP). | OTWARTY | 4 | 4 |
| 43 | PRJ | 29 | Co oznacza skrót MVP w zarządzaniu produktem? | JEDNOKROTNY | 2 | 1 |
| 44 | PRJ | 30 | Które elementy należą do tradycyjnego trójkąta projektowego? | WIELOKROTNY | 1 | 2 |
| 45 | PRJ | NULL | Opisz różnicę między ryzykiem a problemem w projekcie IT. | OTWARTY | 2 | 3 |

### Tabela ODPOWIEDZ (120 wierszy)

| ID_ODPOWIEDZI | ID_PYTANIA | TRESC | CZY_POPRAWNA | KOLEJNOSC |
|---|---|---|---|---|
| 1 | 1 | Klucz główny | 1 | 1 |
| 2 | 1 | Klucz obcy | 0 | 2 |
| 3 | 1 | Indeks | 0 | 3 |
| 4 | 1 | Widok | 0 | 4 |
| 5 | 2 | SELECT | 1 | 1 |
| 6 | 2 | INSERT | 1 | 2 |
| 7 | 2 | CREATE TABLE | 0 | 3 |
| 8 | 2 | DROP VIEW | 0 | 4 |
| 9 | 4 | GROUP BY | 1 | 1 |
| 10 | 4 | ORDER BY | 0 | 2 |
| 11 | 4 | WHERE | 0 | 3 |
| 12 | 4 | HAVING | 0 | 4 |
| 13 | 5 | LEFT JOIN zachowuje wszystkie wiersze lewej tabeli | 1 | 1 |
| 14 | 5 | INNER JOIN zwraca wiersze bez pary | 0 | 2 |
| 15 | 5 | FULL OUTER JOIN łączy wyniki LEFT i RIGHT JOIN | 1 | 3 |
| 16 | 5 | CROSS JOIN wymaga warunku ON | 0 | 4 |
| 17 | 7 | Polimorfizm | 1 | 1 |
| 18 | 7 | Hermetyzacja | 0 | 2 |
| 19 | 7 | Dziedziczenie | 0 | 3 |
| 20 | 7 | Kompozycja | 0 | 4 |
| 21 | 8 | Hermetyzacja | 1 | 1 |
| 22 | 8 | Polimorfizm | 1 | 2 |
| 23 | 8 | Programowanie proceduralne | 0 | 3 |
| 24 | 8 | Brak stanu obiektów | 0 | 4 |
| 25 | 10 | O(log n) | 1 | 1 |
| 26 | 10 | O(n) | 0 | 2 |
| 27 | 10 | O(n log n) | 0 | 3 |
| 28 | 10 | O(1) | 0 | 4 |
| 29 | 11 | Stos | 1 | 1 |
| 30 | 11 | Kolejka | 0 | 2 |
| 31 | 11 | Sterta | 0 | 3 |
| 32 | 11 | Stos wywołań | 1 | 4 |
| 33 | 13 | TCP | 1 | 1 |
| 34 | 13 | UDP | 0 | 2 |
| 35 | 13 | ICMP | 0 | 3 |
| 36 | 13 | ARP | 0 | 4 |
| 37 | 14 | 10.0.0.1 | 1 | 1 |
| 38 | 14 | 172.32.5.4 | 0 | 2 |
| 39 | 14 | 8.8.8.8 | 0 | 3 |
| 40 | 14 | 192.168.1.10 | 1 | 4 |
| 41 | 16 | SJF | 1 | 1 |
| 42 | 16 | FCFS | 0 | 2 |
| 43 | 16 | Round Robin | 0 | 3 |
| 44 | 16 | Wielopoziomowy z kwantem czasu | 0 | 4 |
| 45 | 17 | Gotowy | 1 | 1 |
| 46 | 17 | Oczekujący | 1 | 2 |
| 47 | 17 | Uruchomiony | 1 | 3 |
| 48 | 17 | Skompilowany | 0 | 4 |
| 49 | 19 | 12 | 1 | 1 |
| 50 | 19 | 7 | 0 | 2 |
| 51 | 19 | 9 | 0 | 3 |
| 52 | 19 | 16 | 0 | 4 |
| 53 | 20 | x ≤ x | 1 | 1 |
| 54 | 20 | x = x | 1 | 2 |
| 55 | 20 | x < x | 0 | 3 |
| 56 | 20 | x + 1 = x | 0 | 4 |
| 57 | 22 | WPF | 1 | 1 |
| 58 | 22 | HTTP | 0 | 2 |
| 59 | 22 | SQL | 0 | 3 |
| 60 | 22 | JSON | 0 | 4 |
| 61 | 23 | Repozytorium | 1 | 1 |
| 62 | 23 | Jednostka pracy (Unit of Work) | 1 | 2 |
| 63 | 23 | Klucz obcy | 0 | 3 |
| 64 | 23 | Widok tabeli przestawnej | 0 | 4 |
| 65 | 25 | Diagram sekwencji | 1 | 1 |
| 66 | 25 | Diagram klas | 0 | 2 |
| 67 | 25 | Diagram przypadków użycia | 0 | 3 |
| 68 | 25 | Diagram komponentów | 0 | 4 |
| 69 | 26 | Analiza wymagań | 1 | 1 |
| 70 | 26 | Faza księżyca | 0 | 2 |
| 71 | 26 | Testowanie | 1 | 3 |
| 72 | 26 | Kolor logo | 0 | 4 |
| 73 | 28 | 404 | 1 | 1 |
| 74 | 28 | 200 | 0 | 2 |
| 75 | 28 | 301 | 0 | 3 |
| 76 | 28 | 500 | 0 | 4 |
| 77 | 29 | HTML | 1 | 1 |
| 78 | 29 | CSS | 1 | 2 |
| 79 | 29 | JavaScript | 1 | 3 |
| 80 | 29 | SQL | 0 | 4 |
| 81 | 31 | Funkcja skrótu (hash) | 1 | 1 |
| 82 | 31 | Szyfrowanie symetryczne | 0 | 2 |
| 83 | 31 | Kompresja | 0 | 3 |
| 84 | 31 | Kodowanie Base64 | 0 | 4 |
| 85 | 32 | Walidacja danych wejściowych | 1 | 1 |
| 86 | 32 | Zasada najmniejszych uprawnień | 1 | 2 |
| 87 | 32 | Przechowywanie haseł jawnym tekstem | 0 | 3 |
| 88 | 32 | Wspólne konto administratora dla wszystkich | 0 | 4 |
| 89 | 34 | Regresja liniowa | 1 | 1 |
| 90 | 34 | K-średnich | 0 | 2 |
| 91 | 34 | PCA | 0 | 3 |
| 92 | 34 | Apriori | 0 | 4 |
| 93 | 35 | Klasyfikacja | 1 | 1 |
| 94 | 35 | Regresja | 1 | 2 |
| 95 | 35 | Kompilacja kodu | 0 | 3 |
| 96 | 35 | Sortowanie bąbelkowe | 0 | 4 |
| 97 | 37 | Testy jednostkowe | 1 | 1 |
| 98 | 37 | Testy systemowe | 0 | 2 |
| 99 | 37 | Testy akceptacyjne | 0 | 3 |
| 100 | 37 | Testy eksploracyjne | 0 | 4 |
| 101 | 38 | Powinny być szybkie | 1 | 1 |
| 102 | 38 | Zwykle są zautomatyzowane | 1 | 2 |
| 103 | 38 | Zawsze wymagają działającej bazy danych | 0 | 3 |
| 104 | 38 | Zastępują wszystkie testy integracyjne | 0 | 4 |
| 105 | 40 | Schemat gwiazdy | 1 | 1 |
| 106 | 40 | Schemat hierarchiczny | 0 | 2 |
| 107 | 40 | Schemat relacyjny w 3NF | 0 | 3 |
| 108 | 40 | Schemat dokumentowy | 0 | 4 |
| 109 | 41 | Ekstrakcja danych | 1 | 1 |
| 110 | 41 | Transformacja danych | 1 | 2 |
| 111 | 41 | Ładowanie danych | 1 | 3 |
| 112 | 41 | Rysowanie wykresów | 0 | 4 |
| 113 | 43 | Minimalny produkt pozwalający zweryfikować hipotezę | 1 | 1 |
| 114 | 43 | Największy możliwy produkt | 0 | 2 |
| 115 | 43 | Modelowanie procesów | 0 | 3 |
| 116 | 43 | Metryka wydajności | 0 | 4 |
| 117 | 44 | Zakres | 1 | 1 |
| 118 | 44 | Czas | 1 | 2 |
| 119 | 44 | Koszt | 1 | 3 |
| 120 | 44 | Kolor interfejsu | 0 | 4 |

### Tabela PYTANIE_TAG (57 wierszy)

| ID_PYTANIA | ID_TAGU |
|---|---|
| 1 | 9 |
| 1 | 10 |
| 2 | 1 |
| 2 | 11 |
| 4 | 1 |
| 4 | 4 |
| 5 | 2 |
| 5 | 3 |
| 7 | 16 |
| 7 | 29 |
| 8 | 16 |
| 8 | 30 |
| 10 | 17 |
| 10 | 18 |
| 11 | 17 |
| 11 | 18 |
| 13 | 19 |
| 14 | 19 |
| 14 | 23 |
| 16 | 17 |
| 16 | 20 |
| 17 | 20 |
| 19 | 21 |
| 19 | 30 |
| 20 | 21 |
| 20 | 30 |
| 22 | 16 |
| 22 | 29 |
| 23 | 29 |
| 23 | 30 |
| 25 | 16 |
| 25 | 26 |
| 26 | 25 |
| 26 | 26 |
| 28 | 19 |
| 28 | 22 |
| 29 | 22 |
| 29 | 29 |
| 31 | 23 |
| 32 | 1 |
| 32 | 23 |
| 34 | 17 |
| 34 | 24 |
| 35 | 17 |
| 35 | 24 |
| 37 | 25 |
| 37 | 29 |
| 38 | 11 |
| 38 | 25 |
| 40 | 9 |
| 40 | 27 |
| 41 | 27 |
| 41 | 28 |
| 43 | 26 |
| 43 | 29 |
| 44 | 26 |
| 44 | 30 |

### Tabela TEST (18 wierszy)

| ID_TESTU | ID_NAUCZYCIELA | KOD | NAZWA | CZAS_TRWANIA_MIN | CZY_OPUBLIKOWANY |
|---|---|---|---|---|---|
| 1 | 1 | SQL-01 | Podstawy SQL | 45 | 1 |
| 2 | 1 | SQL-02 | Zaawansowany SQL i podzapytania | 60 | 1 |
| 3 | 2 | BD1-KOL1 | Kolokwium 1 — Bazy danych I | 50 | 1 |
| 4 | 2 | BD2-KOL1 | Kolokwium 1 — Bazy danych II | 50 | 1 |
| 5 | 3 | PROG-KOL | Kolokwium — Programowanie obiektowe | 45 | 1 |
| 6 | 4 | ALG-KOL | Kolokwium — Algorytmy i struktury danych | 45 | 1 |
| 7 | 5 | SIE-KOL | Kolokwium — Sieci komputerowe | 45 | 1 |
| 8 | 6 | SO-KOL | Kolokwium — Systemy operacyjne | 45 | 1 |
| 9 | 7 | MAT-KOL | Kolokwium — Matematyka dyskretna | 40 | 1 |
| 10 | 8 | WEB-KOL | Kolokwium — Technologie webowe | 45 | 1 |
| 11 | 9 | BEZ-KOL | Kolokwium — Bezpieczeństwo systemów | 45 | 1 |
| 12 | 10 | AI-KOL | Kolokwium — Sztuczna inteligencja | 50 | 1 |
| 13 | 3 | TST-KOL | Kolokwium — Testowanie oprogramowania | 40 | 1 |
| 14 | 4 | HUR-KOL | Kolokwium — Hurtownie danych | 45 | 0 |
| 15 | 5 | PRJ-KOL | Kolokwium — Zarządzanie projektami IT | 40 | 0 |
| 16 | 6 | MIX-01 | Test przekrojowy — informatyka stosowana | 70 | 1 |
| 17 | 7 | MIX-02 | Test przekrojowy — programowanie i bazy | 60 | 1 |
| 18 | 8 | MIX-03 | Test przekrojowy — systemy i bezpieczeństwo | 60 | 0 |

### Tabela PYTANIE_W_TESCIE (90 wierszy)

| ID_TESTU | ID_PYTANIA | KOLEJNOSC | PUNKTY | CZAS_NA_PYTANIE_S |
|---|---|---|---|---|
| 1 | 1 | 1 | 1 | 300 |
| 1 | 2 | 2 | 2 | 300 |
| 1 | 3 | 3 | 3 | 360 |
| 1 | 4 | 4 | 1 | 360 |
| 1 | 5 | 5 | 2 | 420 |
| 2 | 4 | 1 | 1 | 300 |
| 2 | 5 | 2 | 2 | 300 |
| 2 | 6 | 3 | 4 | 360 |
| 2 | 2 | 4 | 2 | 360 |
| 2 | 41 | 5 | 2 | 420 |
| 3 | 1 | 1 | 1 | 300 |
| 3 | 2 | 2 | 2 | 300 |
| 3 | 3 | 3 | 3 | 360 |
| 3 | 4 | 4 | 1 | 360 |
| 3 | 6 | 5 | 4 | 420 |
| 4 | 4 | 1 | 1 | 300 |
| 4 | 5 | 2 | 2 | 300 |
| 4 | 6 | 3 | 4 | 360 |
| 4 | 40 | 4 | 1 | 360 |
| 4 | 42 | 5 | 4 | 420 |
| 5 | 7 | 1 | 1 | 300 |
| 5 | 8 | 2 | 2 | 300 |
| 5 | 9 | 3 | 3 | 360 |
| 5 | 22 | 4 | 1 | 360 |
| 5 | 24 | 5 | 3 | 420 |
| 6 | 10 | 1 | 1 | 300 |
| 6 | 11 | 2 | 2 | 300 |
| 6 | 12 | 3 | 4 | 360 |
| 6 | 19 | 4 | 1 | 360 |
| 6 | 21 | 5 | 4 | 420 |
| 7 | 13 | 1 | 1 | 300 |
| 7 | 14 | 2 | 2 | 300 |
| 7 | 15 | 3 | 3 | 360 |
| 7 | 28 | 4 | 1 | 360 |
| 7 | 30 | 5 | 3 | 420 |
| 8 | 16 | 1 | 1 | 300 |
| 8 | 17 | 2 | 2 | 300 |
| 8 | 18 | 3 | 4 | 360 |
| 8 | 10 | 4 | 1 | 360 |
| 8 | 11 | 5 | 2 | 420 |
| 9 | 19 | 1 | 1 | 300 |
| 9 | 20 | 2 | 2 | 300 |
| 9 | 21 | 3 | 4 | 360 |
| 9 | 10 | 4 | 1 | 360 |
| 9 | 12 | 5 | 4 | 420 |
| 10 | 28 | 1 | 1 | 300 |
| 10 | 29 | 2 | 2 | 300 |
| 10 | 30 | 3 | 3 | 360 |
| 10 | 13 | 4 | 1 | 360 |
| 10 | 14 | 5 | 2 | 420 |
| 11 | 31 | 1 | 1 | 300 |
| 11 | 32 | 2 | 2 | 300 |
| 11 | 33 | 3 | 4 | 360 |
| 11 | 13 | 4 | 1 | 360 |
| 11 | 15 | 5 | 3 | 420 |
| 12 | 34 | 1 | 1 | 300 |
| 12 | 35 | 2 | 2 | 300 |
| 12 | 36 | 3 | 4 | 360 |
| 12 | 10 | 4 | 1 | 360 |
| 12 | 11 | 5 | 2 | 420 |
| 13 | 37 | 1 | 1 | 300 |
| 13 | 38 | 2 | 2 | 300 |
| 13 | 39 | 3 | 3 | 360 |
| 13 | 7 | 4 | 1 | 360 |
| 13 | 9 | 5 | 3 | 420 |
| 14 | 40 | 1 | 1 | 300 |
| 14 | 41 | 2 | 2 | 300 |
| 14 | 42 | 3 | 4 | 360 |
| 14 | 4 | 4 | 1 | 360 |
| 14 | 6 | 5 | 4 | 420 |
| 15 | 43 | 1 | 1 | 300 |
| 15 | 44 | 2 | 2 | 300 |
| 15 | 45 | 3 | 3 | 360 |
| 15 | 25 | 4 | 1 | 360 |
| 15 | 27 | 5 | 3 | 420 |
| 16 | 1 | 1 | 1 | 300 |
| 16 | 4 | 2 | 1 | 300 |
| 16 | 10 | 3 | 1 | 360 |
| 16 | 13 | 4 | 1 | 360 |
| 16 | 16 | 5 | 1 | 420 |
| 17 | 7 | 1 | 1 | 300 |
| 17 | 8 | 2 | 2 | 300 |
| 17 | 22 | 3 | 1 | 360 |
| 17 | 23 | 4 | 2 | 360 |
| 17 | 28 | 5 | 1 | 420 |
| 18 | 31 | 1 | 1 | 300 |
| 18 | 32 | 2 | 2 | 300 |
| 18 | 34 | 3 | 1 | 360 |
| 18 | 35 | 4 | 2 | 360 |
| 18 | 40 | 5 | 1 | 420 |

### Tabela PODEJSCIE (40 wierszy)

| ID_PODEJSCIA | ID_STUDENTA | ID_TESTU | DATA_ROZPOCZECIA | DATA_ZAKONCZENIA | STATUS | WYNIK_PROCENT |
|---|---|---|---|---|---|---|
| 1 | 19 | 1 | 2026-11-02 09:00:00 | 2026-11-02 09:29:00 | ZAKONCZONE | 38.89 |
| 2 | 20 | 1 | 2026-11-03 10:15:00 | 2026-11-03 10:38:00 | ZAKONCZONE | 100 |
| 3 | 21 | 1 | 2026-11-04 09:30:00 | 2026-11-04 10:06:00 | ZAKONCZONE | 66.67 |
| 4 | 22 | 1 | 2026-11-05 10:45:00 | 2026-11-05 11:09:00 | ZAKONCZONE | 66.67 |
| 5 | 22 | 2 | 2026-11-04 09:00:00 | 2026-11-04 09:34:00 | ZAKONCZONE | 90.91 |
| 6 | 23 | 2 | 2026-11-05 10:15:00 | 2026-11-05 10:45:00 | ZAKONCZONE | 72.73 |
| 7 | 24 | 2 | 2026-11-06 09:30:00 | 2026-11-06 10:02:00 | ZAKONCZONE | 27.27 |
| 8 | 25 | 2 | 2026-11-07 10:45:00 | 2026-11-07 11:21:00 | ZAKONCZONE | 63.64 |
| 9 | 25 | 3 | 2026-11-06 09:00:00 | 2026-11-06 09:35:00 | ZAKONCZONE | 81.82 |
| 10 | 26 | 3 | 2026-11-07 10:15:00 | 2026-11-07 10:55:00 | ZAKONCZONE | 13.64 |
| 11 | 27 | 3 | 2026-11-08 09:30:00 | 2026-11-08 09:59:00 | ZAKONCZONE | 59.09 |
| 12 | 28 | 3 | 2026-11-09 10:45:00 | NULL | ROZPOCZETE | NULL |
| 13 | 28 | 4 | 2026-11-08 09:00:00 | 2026-11-08 09:25:00 | ZAKONCZONE | 33.33 |
| 14 | 29 | 4 | 2026-11-09 10:15:00 | 2026-11-09 10:49:00 | ZAKONCZONE | 25 |
| 15 | 30 | 4 | 2026-11-10 09:30:00 | 2026-11-10 10:07:00 | ZAKONCZONE | 75 |
| 16 | 31 | 4 | 2026-11-11 10:45:00 | 2026-11-11 11:03:00 | PRZERWANE | NULL |
| 17 | 31 | 5 | 2026-11-10 09:00:00 | 2026-11-10 09:29:00 | ZAKONCZONE | 80 |
| 18 | 16 | 5 | 2026-11-11 10:15:00 | 2026-11-11 10:36:00 | ZAKONCZONE | 100 |
| 19 | 17 | 5 | 2026-11-12 09:30:00 | 2026-11-12 09:58:00 | ZAKONCZONE | 45 |
| 20 | 18 | 6 | 2026-11-12 09:00:00 | 2026-11-12 09:22:00 | ZAKONCZONE | 100 |
| 21 | 19 | 6 | 2026-11-13 10:15:00 | 2026-11-13 10:36:00 | ZAKONCZONE | 66.67 |
| 22 | 20 | 6 | 2026-11-14 09:30:00 | NULL | ROZPOCZETE | NULL |
| 23 | 21 | 7 | 2026-11-14 09:00:00 | 2026-11-14 09:27:00 | ZAKONCZONE | 60 |
| 24 | 22 | 7 | 2026-11-15 10:15:00 | 2026-11-15 10:35:00 | ZAKONCZONE | 85 |
| 25 | 23 | 7 | 2026-11-16 09:30:00 | 2026-11-16 09:50:00 | ZAKONCZONE | 60 |
| 26 | 24 | 8 | 2026-11-16 09:00:00 | 2026-11-16 09:37:00 | ZAKONCZONE | 60 |
| 27 | 25 | 8 | 2026-11-17 10:15:00 | 2026-11-17 10:41:00 | ZAKONCZONE | 50 |
| 28 | 26 | 8 | 2026-11-18 09:30:00 | 2026-11-18 09:45:00 | PRZERWANE | NULL |
| 29 | 27 | 9 | 2026-11-18 09:00:00 | 2026-11-18 09:24:00 | ZAKONCZONE | 16.67 |
| 30 | 28 | 9 | 2026-11-19 10:15:00 | 2026-11-19 10:39:00 | ZAKONCZONE | 41.67 |
| 31 | 29 | 9 | 2026-11-20 09:30:00 | NULL | ROZPOCZETE | NULL |
| 32 | 30 | 10 | 2026-11-20 09:00:00 | 2026-11-20 09:20:00 | ZAKONCZONE | 22.22 |
| 33 | 31 | 10 | 2026-11-21 10:15:00 | 2026-11-21 10:53:00 | ZAKONCZONE | 88.89 |
| 34 | 16 | 10 | 2026-11-22 09:30:00 | 2026-11-22 09:39:00 | PRZERWANE | NULL |
| 35 | 17 | 11 | 2026-11-22 09:00:00 | 2026-11-22 09:26:00 | ZAKONCZONE | 90.91 |
| 36 | 18 | 11 | 2026-11-23 10:15:00 | 2026-11-23 10:43:00 | ZAKONCZONE | 86.36 |
| 37 | 19 | 11 | 2026-11-24 09:30:00 | NULL | ROZPOCZETE | NULL |
| 38 | 23 | 13 | 2026-11-26 09:00:00 | 2026-11-26 09:30:00 | ZAKONCZONE | 35 |
| 39 | 24 | 13 | 2026-11-27 10:15:00 | 2026-11-27 10:43:00 | ZAKONCZONE | 70 |
| 40 | 25 | 13 | 2026-11-28 09:30:00 | 2026-11-28 09:49:00 | PRZERWANE | NULL |

### Tabela ODPOWIEDZ_STUDENTA (180 wierszy)

| ID_ODP_STUDENTA | ID_PODEJSCIA | ID_PYTANIA | ID_ODPOWIEDZI | CZY_ZAZNACZONA | PUNKTY_UZYSKANE | CZAS_ODPOWIEDZI_S |
|---|---|---|---|---|---|---|
| 1 | 1 | 1 | 4 | 1 | 0 | 138 |
| 2 | 1 | 2 | 6 | 1 | 2 | 40 |
| 3 | 1 | 3 | NULL | 0 | 1.5 | 147 |
| 4 | 1 | 4 | 11 | 1 | 0 | 57 |
| 5 | 1 | 5 | 14 | 1 | 0 | 108 |
| 6 | 2 | 1 | 1 | 1 | 1 | 103 |
| 7 | 2 | 2 | 5 | 1 | 2 | 58 |
| 8 | 2 | 3 | NULL | 0 | 3 | 195 |
| 9 | 2 | 4 | 9 | 1 | 1 | 83 |
| 10 | 2 | 5 | 15 | 1 | 2 | 90 |
| 11 | 3 | 1 | 1 | 1 | 1 | 92 |
| 12 | 3 | 2 | 5 | 1 | 2 | 134 |
| 13 | 3 | 3 | NULL | 0 | 3 | 196 |
| 14 | 3 | 4 | 10 | 1 | 0 | 55 |
| 15 | 3 | 5 | 16 | 1 | 0 | 51 |
| 16 | 4 | 1 | 3 | 1 | 0 | 91 |
| 17 | 4 | 2 | 5 | 1 | 2 | 29 |
| 18 | 4 | 3 | NULL | 0 | 3 | 137 |
| 19 | 4 | 4 | 9 | 1 | 1 | 128 |
| 20 | 4 | 5 | 16 | 1 | 0 | 73 |
| 21 | 5 | 4 | 11 | 1 | 0 | 126 |
| 22 | 5 | 5 | 15 | 1 | 2 | 46 |
| 23 | 5 | 6 | NULL | 0 | 4 | 104 |
| 24 | 5 | 2 | 5 | 1 | 2 | 132 |
| 25 | 5 | 41 | 109 | 1 | 2 | 125 |
| 26 | 6 | 4 | 10 | 1 | 0 | 128 |
| 27 | 6 | 5 | 13 | 1 | 2 | 74 |
| 28 | 6 | 6 | NULL | 0 | 2 | 123 |
| 29 | 6 | 2 | 6 | 1 | 2 | 64 |
| 30 | 6 | 41 | 110 | 1 | 2 | 136 |
| 31 | 7 | 4 | 9 | 1 | 1 | 61 |
| 32 | 7 | 5 | 14 | 1 | 0 | 126 |
| 33 | 7 | 6 | NULL | 0 | 0 | 286 |
| 34 | 7 | 2 | 6 | 1 | 2 | 44 |
| 35 | 7 | 41 | 112 | 1 | 0 | 134 |
| 36 | 8 | 4 | 9 | 1 | 1 | 95 |
| 37 | 8 | 5 | 14 | 1 | 0 | 131 |
| 38 | 8 | 6 | NULL | 0 | 4 | 160 |
| 39 | 8 | 2 | 7 | 1 | 0 | 33 |
| 40 | 8 | 41 | 111 | 1 | 2 | 25 |
| 41 | 9 | 1 | 1 | 1 | 1 | 65 |
| 42 | 9 | 2 | 7 | 1 | 0 | 40 |
| 43 | 9 | 3 | NULL | 0 | 3 | 146 |
| 44 | 9 | 4 | 9 | 1 | 1 | 64 |
| 45 | 9 | 6 | NULL | 0 | 4 | 180 |
| 46 | 10 | 1 | 2 | 1 | 0 | 137 |
| 47 | 10 | 2 | 7 | 1 | 0 | 34 |
| 48 | 10 | 3 | NULL | 0 | 1.5 | 266 |
| 49 | 10 | 4 | 12 | 1 | 0 | 30 |
| 50 | 10 | 6 | NULL | 0 | 0 | 90 |
| 51 | 11 | 1 | 1 | 1 | 1 | 98 |
| 52 | 11 | 2 | 8 | 1 | 0 | 54 |
| 53 | 11 | 3 | NULL | 0 | 1.5 | 230 |
| 54 | 11 | 4 | 12 | 1 | 0 | 64 |
| 55 | 11 | 6 | NULL | 0 | 4 | 135 |
| 56 | 12 | 1 | 4 | 1 | 0 | 81 |
| 57 | 12 | 2 | 8 | 1 | 0 | 36 |
| 58 | 13 | 4 | 11 | 1 | 0 | 96 |
| 59 | 13 | 5 | 14 | 1 | 0 | 37 |
| 60 | 13 | 6 | NULL | 0 | 4 | 122 |
| 61 | 13 | 40 | 107 | 1 | 0 | 46 |
| 62 | 13 | 42 | NULL | 0 | 0 | 134 |
| 63 | 14 | 4 | 12 | 1 | 0 | 64 |
| 64 | 14 | 5 | 16 | 1 | 0 | 26 |
| 65 | 14 | 6 | NULL | 0 | 2 | 191 |
| 66 | 14 | 40 | 105 | 1 | 1 | 75 |
| 67 | 14 | 42 | NULL | 0 | 0 | 207 |
| 68 | 15 | 4 | 12 | 1 | 0 | 136 |
| 69 | 15 | 5 | 14 | 1 | 0 | 129 |
| 70 | 15 | 6 | NULL | 0 | 4 | 187 |
| 71 | 15 | 40 | 105 | 1 | 1 | 111 |
| 72 | 15 | 42 | NULL | 0 | 4 | 117 |
| 73 | 16 | 4 | 9 | 1 | 1 | 96 |
| 74 | 16 | 5 | 16 | 1 | 0 | 70 |
| 75 | 16 | 6 | NULL | 0 | 0 | 286 |
| 76 | 17 | 7 | 17 | 1 | 1 | 127 |
| 77 | 17 | 8 | 23 | 1 | 0 | 76 |
| 78 | 17 | 9 | NULL | 0 | 3 | 160 |
| 79 | 17 | 22 | 57 | 1 | 1 | 94 |
| 80 | 17 | 24 | NULL | 0 | 3 | 118 |
| 81 | 18 | 7 | 17 | 1 | 1 | 49 |
| 82 | 18 | 8 | 22 | 1 | 2 | 71 |
| 83 | 18 | 9 | NULL | 0 | 3 | 170 |
| 84 | 18 | 22 | 57 | 1 | 1 | 78 |
| 85 | 18 | 24 | NULL | 0 | 3 | 254 |
| 86 | 19 | 7 | 18 | 1 | 0 | 130 |
| 87 | 19 | 8 | 23 | 1 | 0 | 97 |
| 88 | 19 | 9 | NULL | 0 | 1.5 | 289 |
| 89 | 19 | 22 | 58 | 1 | 0 | 35 |
| 90 | 19 | 24 | NULL | 0 | 3 | 116 |
| 91 | 20 | 10 | 25 | 1 | 1 | 127 |
| 92 | 20 | 11 | 32 | 1 | 2 | 114 |
| 93 | 20 | 12 | NULL | 0 | 4 | 149 |
| 94 | 20 | 19 | 49 | 1 | 1 | 27 |
| 95 | 20 | 21 | NULL | 0 | 4 | 250 |
| 96 | 21 | 10 | 25 | 1 | 1 | 128 |
| 97 | 21 | 11 | 30 | 1 | 0 | 65 |
| 98 | 21 | 12 | NULL | 0 | 2 | 271 |
| 99 | 21 | 19 | 49 | 1 | 1 | 125 |
| 100 | 21 | 21 | NULL | 0 | 4 | 139 |
| 101 | 22 | 10 | 25 | 1 | 1 | 41 |
| 102 | 22 | 11 | 30 | 1 | 0 | 100 |
| 103 | 23 | 13 | 36 | 1 | 0 | 41 |
| 104 | 23 | 14 | 39 | 1 | 0 | 111 |
| 105 | 23 | 15 | NULL | 0 | 3 | 173 |
| 106 | 23 | 28 | 76 | 1 | 0 | 61 |
| 107 | 23 | 30 | NULL | 0 | 3 | 297 |
| 108 | 24 | 13 | 33 | 1 | 1 | 130 |
| 109 | 24 | 14 | 37 | 1 | 2 | 56 |
| 110 | 24 | 15 | NULL | 0 | 1.5 | 92 |
| 111 | 24 | 28 | 73 | 1 | 1 | 37 |
| 112 | 24 | 30 | NULL | 0 | 3 | 232 |
| 113 | 25 | 13 | 33 | 1 | 1 | 124 |
| 114 | 25 | 14 | 37 | 1 | 2 | 65 |
| 115 | 25 | 15 | NULL | 0 | 0 | 164 |
| 116 | 25 | 28 | 74 | 1 | 0 | 133 |
| 117 | 25 | 30 | NULL | 0 | 3 | 217 |
| 118 | 26 | 16 | 41 | 1 | 1 | 125 |
| 119 | 26 | 17 | 45 | 1 | 2 | 75 |
| 120 | 26 | 18 | NULL | 0 | 2 | 217 |
| 121 | 26 | 10 | 25 | 1 | 1 | 47 |
| 122 | 26 | 11 | 31 | 1 | 0 | 97 |
| 123 | 27 | 16 | 41 | 1 | 1 | 33 |
| 124 | 27 | 17 | 48 | 1 | 0 | 112 |
| 125 | 27 | 18 | NULL | 0 | 4 | 299 |
| 126 | 27 | 10 | 26 | 1 | 0 | 85 |
| 127 | 27 | 11 | 30 | 1 | 0 | 50 |
| 128 | 28 | 16 | 43 | 1 | 0 | 26 |
| 129 | 28 | 17 | 48 | 1 | 0 | 29 |
| 130 | 28 | 18 | NULL | 0 | 0 | 109 |
| 131 | 29 | 19 | 52 | 1 | 0 | 66 |
| 132 | 29 | 20 | 55 | 1 | 0 | 89 |
| 133 | 29 | 21 | NULL | 0 | 2 | 154 |
| 134 | 29 | 10 | 28 | 1 | 0 | 131 |
| 135 | 29 | 12 | NULL | 0 | 0 | 109 |
| 136 | 30 | 19 | 52 | 1 | 0 | 132 |
| 137 | 30 | 20 | 55 | 1 | 0 | 67 |
| 138 | 30 | 21 | NULL | 0 | 0 | 160 |
| 139 | 30 | 10 | 25 | 1 | 1 | 40 |
| 140 | 30 | 12 | NULL | 0 | 4 | 177 |
| 141 | 31 | 19 | 51 | 1 | 0 | 39 |
| 142 | 31 | 20 | 55 | 1 | 0 | 73 |
| 143 | 32 | 28 | 74 | 1 | 0 | 121 |
| 144 | 32 | 29 | 78 | 1 | 2 | 95 |
| 145 | 32 | 30 | NULL | 0 | 0 | 184 |
| 146 | 32 | 13 | 36 | 1 | 0 | 111 |
| 147 | 32 | 14 | 38 | 1 | 0 | 29 |
| 148 | 33 | 28 | 74 | 1 | 0 | 40 |
| 149 | 33 | 29 | 77 | 1 | 2 | 70 |
| 150 | 33 | 30 | NULL | 0 | 3 | 200 |
| 151 | 33 | 13 | 33 | 1 | 1 | 96 |
| 152 | 33 | 14 | 40 | 1 | 2 | 121 |
| 153 | 34 | 28 | 73 | 1 | 1 | 83 |
| 154 | 34 | 29 | 77 | 1 | 2 | 91 |
| 155 | 34 | 30 | NULL | 0 | 0 | 220 |
| 156 | 35 | 31 | 81 | 1 | 1 | 86 |
| 157 | 35 | 32 | 86 | 1 | 2 | 38 |
| 158 | 35 | 33 | NULL | 0 | 4 | 152 |
| 159 | 35 | 13 | 35 | 1 | 0 | 98 |
| 160 | 35 | 15 | NULL | 0 | 3 | 204 |
| 161 | 36 | 31 | 81 | 1 | 1 | 51 |
| 162 | 36 | 32 | 85 | 1 | 2 | 111 |
| 163 | 36 | 33 | NULL | 0 | 4 | 234 |
| 164 | 36 | 13 | 33 | 1 | 1 | 42 |
| 165 | 36 | 15 | NULL | 0 | 1.5 | 274 |
| 166 | 37 | 31 | 81 | 1 | 1 | 79 |
| 167 | 37 | 32 | 88 | 1 | 0 | 34 |
| 168 | 38 | 37 | 97 | 1 | 1 | 138 |
| 169 | 38 | 38 | 103 | 1 | 0 | 111 |
| 170 | 38 | 39 | NULL | 0 | 0 | 291 |
| 171 | 38 | 7 | 17 | 1 | 1 | 54 |
| 172 | 38 | 9 | NULL | 0 | 1.5 | 100 |
| 173 | 39 | 37 | 97 | 1 | 1 | 94 |
| 174 | 39 | 38 | 102 | 1 | 2 | 67 |
| 175 | 39 | 39 | NULL | 0 | 1.5 | 158 |
| 176 | 39 | 7 | 17 | 1 | 1 | 50 |
| 177 | 39 | 9 | NULL | 0 | 1.5 | 138 |
| 178 | 40 | 37 | 98 | 1 | 0 | 51 |
| 179 | 40 | 38 | 102 | 1 | 2 | 85 |
| 180 | 40 | 39 | NULL | 0 | 0 | 206 |

## Dodatek B. Zapytania SQL — kod i przykładowe wyniki

### B.1. Kod zapytań (`sql/05_zapytania.sql`)

```sql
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
```

### B.2. Przykładowe wyniki

```text
Plik: 05_zapytania.sql | instrukcji: 12

--- [1] WYNIK 1: SELECT p.id_pytania, p.kod_przedmiotu, pr.nazwa AS przedmiot, COALESCE(k.nazwa, '(brak kategorii)') ...
ID_PYTANIA | KOD_PRZEDMIOTU | PRZEDMIOT | KATEGORIA | TYP | POZIOM_TRUDNOSCI | PUNKTACJA | LICZBA_ODPOWIEDZI | FRAGMENT_TRESCI
-----------+----------------+-----------+-----------+------+------------------+-----------+-------------------+----------------
1 | BD1 | Bazy danych I | Podstawy | JEDNOKROTNY | 1 | 1 | 4 | Który klucz jednoznacznie identyfikuje każdy wiersz t
2 | BD1 | Bazy danych I | Zadania praktyczne | WIELOKROTNY | 2 | 2 | 4 | Które instrukcje należą do języka DML?             
3 | BD1 | Bazy danych I | (brak kategorii) | OTWARTY | 2 | 3 | 0 | Wyjaśnij różnicę między kluczem głównym a klucze
4 | BD2 | Bazy danych II | Podstawy | JEDNOKROTNY | 2 | 1 | 4 | Która klauzula służy do grupowania wierszy w zapytan
5 | BD2 | Bazy danych II | Zadania praktyczne | WIELOKROTNY | 3 | 2 | 4 | Które zdania o złączeniach są prawdziwe?           
6 | BD2 | Bazy danych II | (brak kategorii) | OTWARTY | 4 | 4 | 0 | Podaj przykład podzapytania skorelowanego i wyjaśnij,
31 | BEZ | Bezpieczeństwo systemów | Podstawy | JEDNOKROTNY | 3 | 1 | 4 | Który mechanizm pozwala wykryć modyfikację treści w
32 | BEZ | Bezpieczeństwo systemów | Zadania praktyczne | WIELOKROTNY | 1 | 2 | 4 | Które z poniższych są dobrymi praktykami bezpieczeń
33 | BEZ | Bezpieczeństwo systemów | (brak kategorii) | OTWARTY | 3 | 4 | 0 | Wyjaśnij różnicę między szyfrowaniem symetrycznym 
(9 wierszy)

--- [2] WYNIK 1: SELECT p.id_pytania, SUBSTR(p.tresc, 1, 55) AS fragment_tresci, x.liczba_tagow, x.tagi FROM PYTANIE ...
ID_PYTANIA | FRAGMENT_TRESCI | LICZBA_TAGOW | TAGI
-----------+-----------------+--------------+-----
1 | Który klucz jednoznacznie identyfikuje każdy wiersz t | 2 | klucze, model-er
2 | Które instrukcje należą do języka DML?              | 2 | db2, sql
4 | Która klauzula służy do grupowania wierszy w zapytan | 2 | grupowanie, sql
5 | Które zdania o złączeniach są prawdziwe?            | 2 | select, zlaczenia
7 | Który mechanizm umożliwia wywołanie tej samej metody | 2 | oop, programowanie
8 | Które cechy są charakterystyczne dla programowania ob | 2 | oop, relacje
10 | Jaka jest złożoność wyszukiwania binarnego w posort | 2 | algorytmy, struktury-danych
11 | Które struktury danych działają w kolejności LIFO?  | 2 | algorytmy, struktury-danych
14 | Które adresy są adresami prywatnymi IPv4?             | 2 | bezpieczenstwo, sieci
16 | Który algorytm szeregowania procesów może prowadzić | 2 | algorytmy, systemy-operacyjne
19 | Ile krawędzi ma pełny graf dwudzielny K(3,4)?         | 2 | matematyka, relacje
20 | Które relacje są zwrotne w zbiorze liczb całkowitych | 2 | matematyka, relacje
(12 wierszy)

--- [3] WYNIK 1: SELECT t.kod, t.nazwa, u.login AS autor, COUNT(w.id_pytania) AS liczba_pytan, SUM(w.punkty) AS suma_...
KOD | NAZWA | AUTOR | LICZBA_PYTAN | SUMA_PUNKTOW | SREDNI_POZIOM
-----+-------+-------+--------------+--------------+--------------
ALG-KOL | Kolokwium — Algorytmy i struktury danych | nauczyciel04 | 5 | 12 | 2.4
BD2-KOL1 | Kolokwium 1 — Bazy danych II | nauczyciel02 | 5 | 12 | 3.2
HUR-KOL | Kolokwium — Hurtownie danych | nauczyciel04 | 5 | 12 | 3
MAT-KOL | Kolokwium — Matematyka dyskretna | nauczyciel07 | 5 | 12 | 2.4
BD1-KOL1 | Kolokwium 1 — Bazy danych I | nauczyciel02 | 5 | 11 | 2.2
BEZ-KOL | Kolokwium — Bezpieczeństwo systemów | nauczyciel09 | 5 | 11 | 2
SQL-02 | Zaawansowany SQL i podzapytania | nauczyciel01 | 5 | 11 | 2.6
AI-KOL | Kolokwium — Sztuczna inteligencja | nauczyciel10 | 5 | 10 | 2.2
PRJ-KOL | Kolokwium — Zarządzanie projektami IT | nauczyciel05 | 5 | 10 | 1.8
PROG-KOL | Kolokwium — Programowanie obiektowe | nauczyciel03 | 5 | 10 | 1.8
(10 wierszy)

--- [4] WYNIK 1: SELECT s.nr_albumu, u.login, g.kod_grupy, s.rok_studiow FROM STUDENT s JOIN UZYTKOWNIK u ON u.id_uzy...
NR_ALBUMU | LOGIN | KOD_GRUPY | ROK_STUDIOW
----------+-------+-----------+------------
S10017 | student17 | INF-1B | 1
S10018 | student18 | INF-2A | 1
S10019 | student19 | INF-2B | 1
S10020 | student20 | INF-3A | 2
(4 wierszy)

--- [5] WYNIK 1: SELECT t.kod, t.nazwa, t.czy_opublikowany, u.login AS autor FROM TEST t JOIN UZYTKOWNIK u ON u.id_uz...
KOD | NAZWA | CZY_OPUBLIKOWANY | AUTOR
-----+-------+------------------+------
AI-KOL | Kolokwium — Sztuczna inteligencja | 1 | nauczyciel10
HUR-KOL | Kolokwium — Hurtownie danych | 0 | nauczyciel04
MIX-01 | Test przekrojowy — informatyka stosowana | 1 | nauczyciel06
MIX-02 | Test przekrojowy — programowanie i bazy | 1 | nauczyciel07
MIX-03 | Test przekrojowy — systemy i bezpieczeństwo | 0 | nauczyciel08
PRJ-KOL | Kolokwium — Zarządzanie projektami IT | 0 | nauczyciel05
(6 wierszy)

--- [6] WYNIK 1: SELECT p.id_podejscia, u.login AS student, t.kod AS test, p.wynik_procent, CAST(( SELECT AVG(p2.wyni...
ID_PODEJSCIA | STUDENT | TEST | WYNIK_PROCENT | SREDNIA_TESTU
-------------+---------+------+---------------+--------------
20 | student03 | ALG-KOL | 100 | 83.33
9 | student10 | BD1-KOL1 | 81.82 | 51.51
11 | student12 | BD1-KOL1 | 59.09 | 51.51
15 | student15 | BD2-KOL1 | 75 | 44.44
35 | student02 | BEZ-KOL | 90.91 | 88.63
30 | student13 | MAT-KOL | 41.67 | 29.17
18 | student01 | PROG-KOL | 100 | 75
17 | student16 | PROG-KOL | 80 | 75
24 | student07 | SIE-KOL | 85 | 68.33
26 | student09 | SO-KOL | 60 | 55
2 | student05 | SQL-01 | 100 | 68.05
5 | student07 | SQL-02 | 90.91 | 63.63
6 | student08 | SQL-02 | 72.73 | 63.63
8 | student10 | SQL-02 | 63.64 | 63.63
39 | student09 | TST-KOL | 70 | 52.5
(15 wierszy)

--- [7] WYNIK 1: SELECT u.login, COUNT(*) AS liczba_ukonczonych_podejsc, MIN(p.wynik_procent) AS najnizszy_wynik FROM...
LOGIN | LICZBA_UKONCZONYCH_PODEJSC | NAJNIZSZY_WYNIK
------+--------------------------+----------------
student07 | 3 | 66.67
student10 | 3 | 50
student03 | 2 | 86.36
student06 | 2 | 60
student16 | 2 | 80
student01 | 1 | 100
student05 | 1 | 100
(7 wierszy)

--- [8] WYNIK 1: SELECT p.id_pytania, p.kod_przedmiotu, p.poziom_trudnosci, SUBSTR(p.tresc, 1, 60) AS fragment_tresci...
ID_PYTANIA | KOD_PRZEDMIOTU | POZIOM_TRUDNOSCI | FRAGMENT_TRESCI
-----------+----------------+------------------+----------------
6 | BD2 | 4 | Podaj przykład podzapytania skorelowanego i wyjaśnij, dlac
12 | ALG | 3 | Opisz działanie sortowania szybkiego (quicksort) i podaj je
5 | BD2 | 3 | Które zdania o złączeniach są prawdziwe?                
21 | MAT | 3 | Zdefiniuj relację równoważności i podaj przykład takiej
10 | ALG | 2 | Jaka jest złożoność wyszukiwania binarnego w posortowane
11 | ALG | 2 | Które struktury danych działają w kolejności LIFO?      
2 | BD1 | 2 | Które instrukcje należą do języka DML?                  
3 | BD1 | 2 | Wyjaśnij różnicę między kluczem głównym a kluczem obc
4 | BD2 | 2 | Która klauzula służy do grupowania wierszy w zapytaniu SQ
19 | MAT | 2 | Ile krawędzi ma pełny graf dwudzielny K(3,4)?             
20 | MAT | 2 | Które relacje są zwrotne w zbiorze liczb całkowitych?    
8 | PROG | 2 | Które cechy są charakterystyczne dla programowania obiekto
(12 wierszy)

--- [9] WYNIK 1: SELECT p.id_pytania, p.kod_przedmiotu, p.poziom_trudnosci, SUBSTR(p.tresc, 1, 60) AS fragment_tresci...
ID_PYTANIA | KOD_PRZEDMIOTU | POZIOM_TRUDNOSCI | FRAGMENT_TRESCI
-----------+----------------+------------------+----------------
6 | BD2 | 4 | Podaj przykład podzapytania skorelowanego i wyjaśnij, dlac
18 | SO | 4 | Wyjaśnij pojęcie zakleszczenia (deadlock) i podaj warunki 
36 | AI | 4 | Wyjaśnij pojęcie przeuczenia (overfittingu) i podaj jeden 
42 | HUR | 4 | Wyjaśnij różnicę między hurtownią danych a bazą opera
5 | BD2 | 3 | Które zdania o złączeniach są prawdziwe?                
12 | ALG | 3 | Opisz działanie sortowania szybkiego (quicksort) i podaj je
16 | SO | 3 | Który algorytm szeregowania procesów może prowadzić do z
21 | MAT | 3 | Zdefiniuj relację równoważności i podaj przykład takiej
23 | PA | 3 | Które elementy są typowe dla warstwy dostępu do danych?  
24 | PA | 3 | Wyjaśnij, czym jest wstrzykiwanie zależności (dependency 
31 | BEZ | 3 | Który mechanizm pozwala wykryć modyfikację treści wiadom
33 | BEZ | 3 | Wyjaśnij różnicę między szyfrowaniem symetrycznym a asy
40 | HUR | 3 | Który schemat jest typowy dla hurtowni danych?             
(13 wierszy)

--- [10] WYNIK 1: SELECT u.login, n.tytul, COUNT(t.id_testu) AS liczba_testow, COALESCE(SUM(CASE WHEN t.czy_opublikowa...
LOGIN | TYTUL | LICZBA_TESTOW | OPUBLIKOWANE
------+-------+---------------+-------------
nauczyciel01 | mgr | 2 | 2
nauczyciel02 | mgr inż. | 2 | 2
nauczyciel04 | dr hab. | 2 | 1
nauczyciel06 | mgr | 2 | 2
nauczyciel08 | dr | 2 | 1
nauczyciel09 | dr hab. | 1 | 1
nauczyciel10 | prof. dr hab. | 1 | 1
nauczyciel11 | mgr | 0 | 0
nauczyciel12 | mgr inż. | 0 | 0
nauczyciel13 | dr | 0 | 0
nauczyciel14 | dr hab. | 0 | 0
(11 wierszy)

--- [11] WYNIK 1: WITH hier (id_kategorii, kod_przedmiotu, nazwa, poziom, sciezka) AS ( SELECT k.id_kategorii, k.kod_p...
KOD_PRZEDMIOTU | NAZWA | POZIOM | SCIEZKA
---------------+-------+--------+--------
AI | Podstawy | 1 | Podstawy
AI | Zadania praktyczne | 1 | Zadania praktyczne
ALG | Podstawy | 1 | Podstawy
ALG | Zagadnienia zaawansowane | 2 | Podstawy > Zagadnienia zaawansowane
ALG | Zadania praktyczne | 1 | Zadania praktyczne
BD1 | Podstawy | 1 | Podstawy
BD1 | Zagadnienia zaawansowane | 2 | Podstawy > Zagadnienia zaawansowane
BD1 | Zadania praktyczne | 1 | Zadania praktyczne
BD2 | Podstawy | 1 | Podstawy
BD2 | Zagadnienia zaawansowane | 2 | Podstawy > Zagadnienia zaawansowane
BD2 | Zadania praktyczne | 1 | Zadania praktyczne
BEZ | Podstawy | 1 | Podstawy
BEZ | Zadania praktyczne | 1 | Zadania praktyczne
HUR | Podstawy | 1 | Podstawy
HUR | Zadania praktyczne | 1 | Zadania praktyczne
INZ | Podstawy | 1 | Podstawy
INZ | Zadania praktyczne | 1 | Zadania praktyczne
MAT | Podstawy | 1 | Podstawy
MAT | Zadania praktyczne | 1 | Zadania praktyczne
PA | Podstawy | 1 | Podstawy
PA | Zadania praktyczne | 1 | Zadania praktyczne
PRJ | Podstawy | 1 | Podstawy
PRJ | Zadania praktyczne | 1 | Zadania praktyczne
PROG | Podstawy | 1 | Podstawy
PROG | Zagadnienia zaawansowane | 2 | Podstawy > Zagadnienia zaawansowane
PROG | Zadania praktyczne | 1 | Zadania praktyczne
SIE | Podstawy | 1 | Podstawy
SIE | Zagadnienia zaawansowane | 2 | Podstawy > Zagadnienia zaawansowane
SIE | Zadania praktyczne | 1 | Zadania praktyczne
SO | Podstawy | 1 | Podstawy
SO | Zadania praktyczne | 1 | Zadania praktyczne
TST | Podstawy | 1 | Podstawy
TST | Zadania praktyczne | 1 | Zadania praktyczne
WEB | Podstawy | 1 | Podstawy
WEB | Zadania praktyczne | 1 | Zadania praktyczne
(35 wierszy)

--- [12] WYNIK 1: SELECT g.kod_grupy, COUNT(p.id_podejscia) AS liczba_podejsc, CAST(AVG(p.wynik_procent) AS DECIMAL(5,...
KOD_GRUPY | LICZBA_PODEJSC | SREDNI_WYNIK | ZDANE | ZDAWALNOSC_PROC
----------+----------------+--------------+-------+----------------
INF-3A | 1 | 100 | 1 | 100
INF-2A | 2 | 93.18 | 2 | 100
INF-1A | 3 | 89.63 | 3 | 100
INF-4A | 3 | 80.86 | 3 | 100
INF-1B | 2 | 67.95 | 1 | 50
INF-5B | 3 | 65.15 | 3 | 100
INF-3B | 2 | 63.33 | 2 | 100
INF-4B | 3 | 55.91 | 2 | 66.6
INF-2B | 2 | 52.78 | 1 | 50
INF-5A | 3 | 52.42 | 2 | 66.6
INF-7C | 2 | 48.61 | 1 | 50
(11 wierszy)

Zakonczono: 12 instrukcji.
```

## Dodatek C. Sekwencje DML — kod i przykładowe wyniki

### C.1. Sekwencje dopisujące (`sql/03_sekwencje_dodawanie.sql`)

```sql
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
```

### C.2. Wynik demonstracji sekwencji dopisujących (transakcja wycofana)

```text
Plik: 03_sekwencje_dodawanie.sql | instrukcji: 21
[1] OK (1 wierszy): INSERT INTO PYTANIE (kod_przedmiotu, id_kategorii, tresc, typ, poziom_trudnosci, punktacja) VALUES (...
[2] OK (1 wierszy): INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc) SELECT id_pytania, 'INNER JOIN', ...
[3] OK (1 wierszy): INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc) SELECT id_pytania, 'LEFT JOIN', 0...
[4] OK (1 wierszy): INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc) SELECT id_pytania, 'RIGHT JOIN', ...
[5] OK (1 wierszy): INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc) SELECT id_pytania, 'FULL OUTER JO...
[6] OK (1 wierszy): INSERT INTO TAG (nazwa) VALUES ('demo-sekwencje')
[7] OK (2 wierszy): INSERT INTO PYTANIE_TAG (id_pytania, id_tagu) SELECT p.id_pytania, t.id_tagu FROM PYTANIE p, TAG t W...

--- [8] WYNIK 1: SELECT p.id_pytania, p.kod_przedmiotu, p.typ, p.punktacja, (SELECT COUNT(*) FROM ODPOWIEDZ o WHERE o...
ID_PYTANIA | KOD_PRZEDMIOTU | TYP | PUNKTACJA | LICZBA_ODPOWIEDZI | TAGI
-----------+----------------+------+-----------+-------------------+-----
46 | BD1 | JEDNOKROTNY | 2 | 4 | demo-sekwencje, zlaczenia
(1 wierszy)
[9] OK (1 wierszy): INSERT INTO TEST (id_nauczyciela, kod, nazwa, czas_trwania_min, czy_opublikowany) SELECT id_uzytkown...
[10] OK (4 wierszy): INSERT INTO PYTANIE_W_TESCIE (id_testu, id_pytania, kolejnosc, punkty, czas_na_pytanie_s) SELECT t.i...

--- [11] WYNIK 1: SELECT t.kod, t.nazwa, u.login AS autor, t.czas_trwania_min, t.czy_opublikowany, COUNT(w.id_pytania)...
KOD | NAZWA | AUTOR | CZAS_TRWANIA_MIN | CZY_OPUBLIKOWANY | LICZBA_PYTAN | SUMA_PUNKTOW
-----+-------+-------+------------------+------------------+--------------+-------------
DEMO-T01 | DEMO-A2: Test demonstracyjny | nauczyciel01 | 30 | 0 | 4 | 8
(1 wierszy)
[12] OK (1 wierszy): INSERT INTO UZYTKOWNIK (login, haslo_hash, email, data_rejestracji, czy_aktywny) VALUES ('demo_naucz...
[13] OK (1 wierszy): INSERT INTO NAUCZYCIEL (id_uzytkownika, tytul, specjalizacja) SELECT id_uzytkownika, 'mgr', 'Specjal...

--- [14] WYNIK 1: SELECT u.id_uzytkownika, u.login, u.email, n.tytul, n.specjalizacja FROM UZYTKOWNIK u JOIN NAUCZYCIE...
ID_UZYTKOWNIKA | LOGIN | EMAIL | TYTUL | SPECJALIZACJA
---------------+-------+-------+-------+--------------
36 | demo_nauczyciel | demo_nauczyciel@uczelnia.pl | mgr | Specjalizacja demonstracyjna
(1 wierszy)
[15] OK (1 wierszy): INSERT INTO UZYTKOWNIK (login, haslo_hash, email, data_rejestracji, czy_aktywny) VALUES ('demo_stude...
[16] OK (1 wierszy): INSERT INTO STUDENT (id_uzytkownika, id_grupy, nr_albumu, rok_studiow) SELECT u.id_uzytkownika, g.id...

--- [17] WYNIK 1: SELECT u.login, s.nr_albumu, g.kod_grupy, g.rok_akademicki, s.rok_studiow FROM STUDENT s JOIN UZYTKO...
LOGIN | NR_ALBUMU | KOD_GRUPY | ROK_AKADEMICKI | ROK_STUDIOW
------+-----------+-----------+----------------+------------
demo_student | DEMO-ALB-01 | INF-2A | 2026/2027 | 2
(1 wierszy)
[18] OK (1 wierszy): INSERT INTO PODEJSCIE (id_studenta, id_testu, data_rozpoczecia, status) SELECT s.id_uzytkownika, t.i...
[19] OK (1 wierszy): INSERT INTO ODPOWIEDZ_STUDENTA (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzys...
[20] OK (1 wierszy): INSERT INTO ODPOWIEDZ_STUDENTA (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzys...

--- [21] WYNIK 1: SELECT p.id_podejscia, u.login AS student, t.kod AS test, p.status, COUNT(o.id_odp_studenta) AS zapi...
ID_PODEJSCIA | STUDENT | TEST | STATUS | ZAPISANE_ODPOWIEDZI | SUMA_PUNKTOW
-------------+---------+------+--------+---------------------+-------------
41 | student01 | SQL-01 | ROZPOCZETE | 2 | 1
(1 wierszy)
Transakcja: ROLLBACK.

Zakonczono: 21 instrukcji.
```

### C.3. Sekwencje modyfikujące i usuwające (`sql/04_sekwencje_modyfikacje_usuwanie.sql`)

```sql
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
```

### C.4. Wynik demonstracji sekwencji modyfikujących (transakcja wycofana)

```text
Plik: 04_sekwencje_modyfikacje_usuwanie.sql | instrukcji: 23
[1] OK (1 wierszy): UPDATE PYTANIE SET punktacja = 3, poziom_trudnosci = 3, tresc = tresc || ' (wersja demo)' WHERE id_p...
[2] OK (4 wierszy): DELETE FROM ODPOWIEDZ WHERE id_pytania = 23
[3] OK (1 wierszy): INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc) VALUES (23, 'Repozytorium (popraw...
[4] OK (1 wierszy): INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc) VALUES (23, 'Jednostka pracy (Uni...
[5] OK (1 wierszy): INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc) VALUES (23, 'Klucz obcy', 0, 3)
[6] OK (1 wierszy): INSERT INTO ODPOWIEDZ (id_pytania, tresc, czy_poprawna, kolejnosc) VALUES (23, 'Widok tabeli przesta...
[7] OK (2 wierszy): DELETE FROM PYTANIE_TAG WHERE id_pytania = 23
[8] OK (3 wierszy): INSERT INTO PYTANIE_TAG (id_pytania, id_tagu) SELECT 23, id_tagu FROM TAG WHERE nazwa IN ('programow...

--- [9] WYNIK 1: SELECT p.id_pytania, p.punktacja, p.poziom_trudnosci, SUBSTR(p.tresc, 1, 70) AS tresc, (SELECT COUNT...
ID_PYTANIA | PUNKTACJA | POZIOM_TRUDNOSCI | TRESC | LICZBA_ODPOWIEDZI | LICZBA_TAGOW
-----------+-----------+------------------+-------+-------------------+-------------
23 | 3 | 3 | Które elementy są typowe dla warstwy dostępu do danych? (wersja dem | 4 | 3
(1 wierszy)
[10] OK (1 wierszy): UPDATE TEST SET czy_opublikowany = 1, czas_trwania_min = 50 WHERE kod = 'HUR-KOL'

--- [11] WYNIK 1: SELECT kod, nazwa, czas_trwania_min, czy_opublikowany FROM TEST WHERE kod = 'HUR-KOL'
KOD | NAZWA | CZAS_TRWANIA_MIN | CZY_OPUBLIKOWANY
-----+-------+------------------+-----------------
HUR-KOL | Kolokwium — Hurtownie danych | 50 | 1
(1 wierszy)
[12] OK (1 wierszy): UPDATE PYTANIE_W_TESCIE SET kolejnosc = 99 WHERE id_testu = 15 AND id_pytania = 43
[13] OK (1 wierszy): UPDATE PYTANIE_W_TESCIE SET kolejnosc = 1, punkty = 3 WHERE id_testu = 15 AND id_pytania = 44
[14] OK (1 wierszy): UPDATE PYTANIE_W_TESCIE SET kolejnosc = 2, punkty = 2 WHERE id_testu = 15 AND id_pytania = 43

--- [15] WYNIK 1: SELECT w.kolejnosc, w.id_pytania, w.punkty, SUBSTR(p.tresc, 1, 50) AS fragment_tresci FROM PYTANIE_W...
KOLEJNOSC | ID_PYTANIA | PUNKTY | FRAGMENT_TRESCI
----------+------------+--------+----------------
1 | 44 | 3 | Które elementy należą do tradycyjnego trójkąt
2 | 43 | 2 | Co oznacza skrót MVP w zarządzaniu produktem?   
3 | 45 | 3 | Opisz różnicę między ryzykiem a problemem w pr
4 | 25 | 1 | Który diagram UML przedstawia przepływ sterowani
5 | 27 | 3 | Opisz różnicę między metodyką kaskadową a Sc
(5 wierszy)
[16] OK (1 wierszy): DELETE FROM PYTANIE_W_TESCIE WHERE id_pytania = 45 AND NOT EXISTS (SELECT 1 FROM ODPOWIEDZ_STUDENTA ...
[17] OK (0 wierszy): DELETE FROM ODPOWIEDZ WHERE id_pytania = 45 AND NOT EXISTS (SELECT 1 FROM ODPOWIEDZ_STUDENTA os WHER...
[18] OK (0 wierszy): DELETE FROM PYTANIE_TAG WHERE id_pytania = 45 AND NOT EXISTS (SELECT 1 FROM ODPOWIEDZ_STUDENTA os WH...
[19] OK (1 wierszy): DELETE FROM PYTANIE WHERE id_pytania = 45 AND NOT EXISTS (SELECT 1 FROM ODPOWIEDZ_STUDENTA os WHERE ...

--- [20] WYNIK 1: SELECT (SELECT COUNT(*) FROM PYTANIE WHERE id_pytania = 45) AS pozostale_pytanie_45, (SELECT COUNT(*...
POZOSTALE_PYTANIE_45 | PYTANIA_W_TESCIE_15
---------------------+--------------------
0 | 4
(1 wierszy)
[21] OK (0 wierszy): DELETE FROM TEST WHERE kod = 'SQL-01' AND NOT EXISTS (SELECT 1 FROM PODEJSCIE p WHERE p.id_testu = T...
[22] OK (1 wierszy): DELETE FROM TEST WHERE kod = 'PRJ-KOL' AND NOT EXISTS (SELECT 1 FROM PODEJSCIE p WHERE p.id_testu = ...

--- [23] WYNIK 1: SELECT (SELECT COUNT(*) FROM TEST WHERE kod = 'SQL-01') AS sql01_po_probie, (SELECT COUNT(*) FROM TE...
SQL01_PO_PROBIE | PRJ_PO_USUNIECIU | PWT_TESTU_15_PO_KASKADZIE
----------------+------------------+-------------------------
1 | 0 | 0
(1 wierszy)
Transakcja: ROLLBACK.

Zakonczono: 23 instrukcji.
```

## Dodatek D. Procedury składowane i wyzwalacze — kod i dowody działania

### D.1. Kod procedur (`sql/06_procedury.sql`) i wyzwalaczy (`sql/07_wyzwalacze.sql`)

```sql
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
```

```sql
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
```

### D.2. Demonstracja poprawna

```text
Plik: 08_demo_4b.sql | instrukcji: 8

--- [1] WYNIK 1: CALL SP_DODAJ_PYTANIE( 'BD1', 'Podstawy', 'DEMO-PROC: Ktory element jest kluczem glownym?', 'JEDNOKR...
ID_PYTANIA | KOD_PRZEDMIOTU | KATEGORIA | TYP | POZIOM_TRUDNOSCI | PUNKTACJA | LICZBA_ODPOWIEDZI | POPRAWNE_ODPOWIEDZI | LICZBA_TAGOW
-----------+----------------+-----------+------+------------------+-----------+-------------------+---------------------+-------------
66 | BD1 | Podstawy | JEDNOKROTNY | 2 | 2 | 4 | 1 | 2
(1 wierszy)

--- [1] WYNIK 2: CALL SP_DODAJ_PYTANIE( 'BD1', 'Podstawy', 'DEMO-PROC: Ktory element jest kluczem glownym?', 'JEDNOKR...
KOLEJNOSC | TRESC | CZY_POPRAWNA
----------+-------+-------------
1 | Odpowiedz A | 1
2 | Odpowiedz B | 0
3 | Odpowiedz C | 0
4 | Odpowiedz D | 0
(4 wierszy)

--- [2] WYNIK 1: CALL SP_DODAJ_PYTANIE( 'BD2', 'Zadania praktyczne', 'DEMO-PROC-OPEN: Opisz roznice miedzy INNER JOIN...
ID_PYTANIA | KOD_PRZEDMIOTU | KATEGORIA | TYP | POZIOM_TRUDNOSCI | PUNKTACJA | LICZBA_ODPOWIEDZI | POPRAWNE_ODPOWIEDZI | LICZBA_TAGOW
-----------+----------------+-----------+------+------------------+-----------+-------------------+---------------------+-------------
67 | BD2 | Zadania praktyczne | OTWARTY | 3 | 4 | 0 | 0 | 1
(1 wierszy)

--- [2] WYNIK 2: CALL SP_DODAJ_PYTANIE( 'BD2', 'Zadania praktyczne', 'DEMO-PROC-OPEN: Opisz roznice miedzy INNER JOIN...
KOLEJNOSC | TRESC | CZY_POPRAWNA
----------+-------+-------------
(0 wierszy)
[3] OK (1 wierszy): INSERT INTO ODPOWIEDZ_STUDENTA (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzys...
[4] OK (1 wierszy): INSERT INTO ODPOWIEDZ_STUDENTA (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzys...

--- [5] WYNIK 1: SELECT o.id_odp_studenta, o.id_pytania, o.id_odpowiedzi, o.czy_zaznaczona, o.punkty_uzyskane, o.czas...
ID_ODP_STUDENTA | ID_PYTANIA | ID_ODPOWIEDZI | CZY_ZAZNACZONA | PUNKTY_UZYSKANE | CZAS_ODPOWIEDZI_S | TYP
----------------+------------+---------------+----------------+-----------------+-------------------+-----
56 | 1 | 4 | 1 | 0 | 81 | JEDNOKROTNY
57 | 2 | 8 | 1 | 0 | 36 | WIELOKROTNY
202 | 3 | NULL | 0 | 2 | 120 | OTWARTY
201 | 4 | 9 | 1 | 1 | 40 | JEDNOKROTNY
(4 wierszy)
[6] OK (1 wierszy): UPDATE PYTANIE_W_TESCIE SET czas_na_pytanie_s = 333 WHERE id_testu = 15 AND id_pytania = 43

--- [7] WYNIK 1: SELECT w.id_testu, t.kod, t.czy_opublikowany, w.id_pytania, w.kolejnosc, w.czas_na_pytanie_s FROM PY...
ID_TESTU | KOD | CZY_OPUBLIKOWANY | ID_PYTANIA | KOLEJNOSC | CZAS_NA_PYTANIE_S
---------+------+------------------+------------+-----------+------------------
15 | PRJ-KOL | 0 | 43 | 1 | 333
(1 wierszy)

--- [8] WYNIK 1: CALL SP_ZAKONCZ_PODEJSCIE(12)
ID_PODEJSCIA | STUDENT | TEST | STATUS | LICZBA_ODPOWIEDZI | SUMA_PUNKTOW | MAKS_PUNKTOW | WYNIK_PROCENT
-------------+---------+------+--------+-------------------+--------------+--------------+--------------
12 | student13 | BD1-KOL1 | ZAKONCZONE | 4 | 3 | 11 | 27.27
(1 wierszy)

--- [8] WYNIK 2: CALL SP_ZAKONCZ_PODEJSCIE(12)
KOLEJNOSC | TYP | FRAGMENT_PYTANIA | PUNKTY_MAX | PUNKTY_UZYSKANE | CZAS_ODPOWIEDZI_S
----------+------+------------------+------------+-----------------+------------------
1 | JEDNOKROTNY | Który klucz jednoznacznie identyfikuje każdy wiersz tabeli | 1 | 0 | 81
2 | WIELOKROTNY | Które instrukcje należą do języka DML?                   | 2 | 0 | 36
3 | OTWARTY | Wyjaśnij różnicę między kluczem głównym a kluczem obc | 3 | 2 | 120
4 | JEDNOKROTNY | Która klauzula służy do grupowania wierszy w zapytaniu SQ | 1 | 1 | 40
5 | OTWARTY | Podaj przykład podzapytania skorelowanego i wyjaśnij, dlac | 4 | 0 | NULL
(5 wierszy)
Transakcja: ROLLBACK.

Zakonczono: 8 instrukcji.
```

### D.3. Testy negatywne (16 przypadków z oczekiwanymi kodami SQLSTATE)

```text
Plik: 03_testy_4b_negatywne.sql | instrukcji: 16

!!! BLAD w instrukcji [1]: CALL SP_DODAJ_PYTANIE('NIE_ISTNIEJE', 'Podstawy', 'DEMO-BLEDNE P1', 'JEDNOKROTNY', 2, 2, 'A', 'B', '...
ERROR [75006] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Przedmiot o podanym kodzie nie istnieje".

!!! BLAD w instrukcji [2]: CALL SP_DODAJ_PYTANIE('BD1', 'Podstawy', 'DEMO-BLEDNE P2', 'ABC', 2, 2, 'A', 'B', 'C', 'D', 'A', CAS...
ERROR [75002] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Nieznany typ pytania".

!!! BLAD w instrukcji [3]: CALL SP_DODAJ_PYTANIE('BD1', 'Podstawy', 'DEMO-BLEDNE P3', 'JEDNOKROTNY', 2, 2, 'A', 'B', 'C', 'D', ...
ERROR [75008] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Pytanie zamkniete wymaga czterech odpowiedzi i wskazania poprawnej (A-".

!!! BLAD w instrukcji [4]: CALL SP_ZAKONCZ_PODEJSCIE(9999)
ERROR [75021] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Podejscie o podanym identyfikatorze nie istnieje".

!!! BLAD w instrukcji [5]: CALL SP_ZAKONCZ_PODEJSCIE(1)
ERROR [75022] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Podejscie jest juz zakonczone".

!!! BLAD w instrukcji [6]: CALL SP_ZAKONCZ_PODEJSCIE(16)
ERROR [75023] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Zakonczyc mozna tylko podejscie o statusie ROZPOCZETE".

!!! BLAD w instrukcji [7]: UPDATE PYTANIE_W_TESCIE SET czas_na_pytanie_s = 400 WHERE id_testu = 1 AND id_pytania = 1
ERROR [75102] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Nie mozna dodawac ani zmieniac pytan w opublikowanym tescie".

!!! BLAD w instrukcji [8]: UPDATE PYTANIE_W_TESCIE SET czas_na_pytanie_s = 9999 WHERE id_testu = 15 AND id_pytania = 43
ERROR [75103] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Czas na pytanie przekracza czas trwania calego testu".

!!! BLAD w instrukcji [9]: UPDATE PYTANIE_W_TESCIE SET czas_na_pytanie_s = 1500 WHERE id_testu = 15 AND id_pytania = 43
ERROR [75104] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Suma czasow pytan przekracza czas trwania testu".

!!! BLAD w instrukcji [10]: INSERT INTO ODPOWIEDZ_STUDENTA (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzys...
ERROR [75202] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Odpowiedzi mozna zapisywac tylko w podejsciu o statusie ROZPOCZETE".

!!! BLAD w instrukcji [11]: INSERT INTO ODPOWIEDZ_STUDENTA (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzys...
ERROR [75205] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Pytanie zamkniete wymaga wskazania odpowiedzi".

!!! BLAD w instrukcji [12]: INSERT INTO ODPOWIEDZ_STUDENTA (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzys...
ERROR [75204] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Pytanie otwarte nie moze miec wskazanej odpowiedzi".

!!! BLAD w instrukcji [13]: INSERT INTO ODPOWIEDZ_STUDENTA (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzys...
ERROR [75207] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Wskazana odpowiedz nie nalezy do tego pytania".

!!! BLAD w instrukcji [14]: INSERT INTO ODPOWIEDZ_STUDENTA (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzys...
ERROR [75208] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Niepoprawna odpowiedz nie moze miec punktow".

!!! BLAD w instrukcji [15]: INSERT INTO ODPOWIEDZ_STUDENTA (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzys...
ERROR [75209] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Poprawna odpowiedz musi miec dodatnie punkty".

!!! BLAD w instrukcji [16]: INSERT INTO ODPOWIEDZ_STUDENTA (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzys...
ERROR [75210] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Punkty uzyskane przekraczaja maksymalna punktacje pytania".

Zakonczono: 16 instrukcji.
```

### D.4. Weryfikacja obiektów po demonstracjach

```text
Plik: 04_weryfikacja_4b.sql | instrukcji: 3

--- [1] WYNIK 1: SELECT ROUTINENAME AS procedura, ROUTINETYPE AS typ, CREATE_TIME AS utworzono FROM SYSCAT.ROUTINES W...
PROCEDURA | TYP | UTWORZONO
----------+------+----------
SP_DODAJ_PYTANIE | P | 2026-12-27 11:19:18
SP_ZAKONCZ_PODEJSCIE | P | 2026-12-27 11:19:18
(2 wierszy)

--- [2] WYNIK 1: SELECT TRIGNAME AS wyzwalacz, TABNAME AS tabela, TRIGTIME AS moment, TRIGEVENT AS zdarzenie FROM SYS...
WYZWALACZ | TABELA | MOMENT | ZDARZENIE
----------+--------+--------+----------
TRG_ODPOWIEDZ_STUDENTA_WALIDACJA | ODPOWIEDZ_STUDENTA | B | M
TRG_PWT_WALIDACJA | PYTANIE_W_TESCIE | B | M
(2 wierszy)

--- [3] WYNIK 1: SELECT (SELECT COUNT(*) FROM PYTANIE WHERE tresc LIKE 'DEMO-%') AS pytania_demo, (SELECT COUNT(*) FR...
PYTANIA_DEMO | TESTY_DEMO | UZYTKOWNICY_DEMO | PODEJSCIE_12_ROZPOCZETE | PYTANIE_45_ISTNIEJE | TEST_PRJ_ISTNIEJE
-------------+------------+------------------+-------------------------+---------------------+------------------
0 | 0 | 0 | 1 | 1 | 1
(1 wierszy)

Zakonczono: 3 instrukcji.
```

## Dodatek E. Wybrane logi testów końcowych

### E.1. Testy repozytoriów aplikacji (24 testy)

```text
Testy repozytoriow aplikacji (DB2)
OK: lista przedmiotow ma 15 pozycji
OK: wyszukiwanie bez filtrow zwraca 45 pytan
OK: filtr przedmiotu BD1 zwraca 3 pytania
OK: wyszukiwanie LIKE po tresci dziala
OK: filtr typu OTWARTY zwraca 15 pytan bez odpowiedzi
OK: DodajPytanie zwraca identyfikator nowego pytania
OK: nowe pytanie widoczne w wyszukiwaniu z 4 odpowiedziami
OK: nowe pytanie ma zapisane 2 tagi
OK: edycja pytania i odpowiedzi dziala
OK: usuniecie nowego pytania dziala
OK: lista nauczycieli ma 15 pozycji
OK: lista pytan do wyboru ma 45 pozycji
OK: wyszukiwanie testow zwraca 18 pozycji
OK: DodajTest zwraca identyfikator testu
OK: nowy test jest roboczy i ma 3 pytania
OK: szczegoly testu zwracaja 3 pytania
OK: edycja testu dziala
OK: publikacja testu dziala
OK: edycja opublikowanego testu jest zablokowana
OK: cofniecie publikacji testu bez podejsc dziala
OK: usuniecie testu bez podejsc dziala
OK: nie mozna usunac pytania z odpowiedziami studentow (ID 1)
OK: pytanie 1 nadal istnieje po nieudanej probie usuniecia
OK: nie mozna usunac testu z podejsciami (ID 1)

ZAKONCZONO TESTOW: 24
```

### E.2. Generowanie raportów przykładowych (8 PDF)

```text
OK  01_katalog_BD1_wszystkie.pdf  (317481 B)
OK  01_katalog_BD1_otwarte.pdf  (245970 B)
OK  02_kategorie_BD1_poziom1.pdf  (340209 B)
OK  02_kategorie_AI_poziom3.pdf  (269080 B)
OK  03_wyniki_SQL-01_wszystkie_grupy.pdf  (397773 B)
OK  03_wyniki_SQL-01_INF-4A.pdf  (324254 B)
OK  04_karta_SQL-01_wszystkie.pdf  (578753 B)
OK  04_karta_BD1-KOL1_otwarte.pdf  (411473 B)
Wygenerowano 8/8 raportow w katalogu: E:\StudiaLab\BazyDanych projekt\raporty\przyklady
```

### E.3. Weryfikacja liczby wierszy i reguł danych

```text
Plik: 02_weryfikacja_danych.sql | instrukcji: 2

--- [1] WYNIK 1: SELECT 'UZYTKOWNIK' AS tabela, COUNT(*) AS liczba_wierszy FROM UZYTKOWNIK UNION ALL SELECT 'NAUCZYCI...
TABELA | LICZBA_WIERSZY
-------+---------------
GRUPA | 15
KATEGORIA | 35
NAUCZYCIEL | 15
ODPOWIEDZ | 120
ODPOWIEDZ_STUDENTA | 180
PODEJSCIE | 40
PRZEDMIOT | 15
PYTANIE | 45
PYTANIE_TAG | 57
PYTANIE_W_TESCIE | 90
STUDENT | 20
TAG | 30
TEST | 18
UZYTKOWNIK | 35
(14 wierszy)

--- [2] WYNIK 1: SELECT 'pytania_zamkniete_bez_odpowiedzi' AS kontrola, COUNT(*) AS liczba FROM PYTANIE p WHERE p.typ...
KONTROLA | LICZBA
---------+-------
pytania_zamkniete_bez_odpowiedzi | 0
pytania_otwarte_z_odpowiedziami | 0
testy_bez_pytan | 0
grupy_bez_studentow | 0
niepublikowane_testy_z_podejsciami | 0
wyniki_niezgodne_z_odpowiedziami | 0
(6 wierszy)

Zakonczono: 2 instrukcji.
```

### E.4. Weryfikacja schematu

```text
Plik: 01_weryfikacja_schematu.sql | instrukcji: 5

--- [1] WYNIK 1: SELECT COUNT(*) AS liczba_tabel FROM SYSCAT.TABLES WHERE TABSCHEMA = CURRENT SCHEMA AND TYPE = 'T'
LICZBA_TABEL
------------
14
(1 wierszy)

--- [2] WYNIK 1: SELECT COUNT(*) AS liczba_kluczy_obcych FROM SYSCAT.REFERENCES WHERE TABSCHEMA = CURRENT SCHEMA
LICZBA_KLUCZY_OBCYCH
--------------------
18
(1 wierszy)

--- [3] WYNIK 1: SELECT COUNT(*) AS liczba_ograniczen_check FROM SYSCAT.CHECKS WHERE TABSCHEMA = CURRENT SCHEMA
LICZBA_OGRANICZEN_CHECK
-----------------------
23
(1 wierszy)

--- [4] WYNIK 1: SELECT COUNT(*) AS liczba_indeksow FROM SYSCAT.INDEXES WHERE TABSCHEMA = CURRENT SCHEMA
LICZBA_INDEKSOW
---------------
38
(1 wierszy)

--- [5] WYNIK 1: SELECT TABNAME AS tabela FROM SYSCAT.TABLES WHERE TABSCHEMA = CURRENT SCHEMA AND TYPE = 'T' ORDER BY...
TABELA
------
GRUPA
KATEGORIA
NAUCZYCIEL
ODPOWIEDZ
ODPOWIEDZ_STUDENTA
PODEJSCIE
PRZEDMIOT
PYTANIE
PYTANIE_TAG
PYTANIE_W_TESCIE
STUDENT
TAG
TEST
UZYTKOWNIK
(14 wierszy)

Zakonczono: 5 instrukcji.
```
