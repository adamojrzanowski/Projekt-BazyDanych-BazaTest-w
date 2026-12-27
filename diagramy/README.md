# Zadanie 1 — modele ER systemu generowania testów

Folder zawiera trzy edytowalne diagramy w formacie **draw.io** (otwierane w VS Code przez rozszerzenie
`hediet.vscode-drawio`):

| Plik | Zawartość |
|---|---|
| `01_model_er_chen.drawio` | model ER w notacji Chena |
| `02_model_er_barker.drawio` | model ER w notacji Barkera |
| `03_model_er_uml.drawio` | diagram klas UML (odpowiednik modelu ER) |
| `04_model_relacyjny.drawio` | model relacyjny (14 tabel, klucze i relacje) — etap 2 |
| `podglad_chen.png`, `podglad_barker.png`, `podglad_uml.png`, `podglad_relacyjny.png` | podglądowe zrzuty (opcjonalne) |

Aby otworzyć diagram: w VS Code kliknij dwukrotnie plik `.drawio` (rozszerzenie draw.io otworzy go
w edytorze graficznym). Pliki są w pełni edytowalne — można przesuwać encje, dodawać atrybuty i związki.

---

## 1. Opis problemu

Projekt dotyczy **systemu generowania testów**: bazy pytań do wielu przedmiotów.

- Nauczyciel tworzy testy i pytania; pytania są pogrupowane w przedmioty i kategorie.
- Pytanie ma treść, typ, poziom trudności i punktację, a także dowolną liczbę **tagów**.
- Test składa się z pytań; dla każdego pytania w teście ustalana jest kolejność, liczba punktów
  i czas na odpowiedź.
- Student należy do grupy i przystępuje do testów. System zapisuje podejścia oraz odpowiedzi studenta
  (dla pytań zamkniętych — wybraną odpowiedź, dla otwartych — brak wybranej odpowiedzi).
- Każdy użytkownik jest nauczycielem albo studentem (wspólne konto i dane logowania).

Model obejmuje **11 encji podstawowych** (plus encje pośrednie `PYTANIE_W_TESCIE` i `TAG`
w notacji Barkera), czyli spełnia wymóg minimalnie 10 encji połączonych związkami.

---

## 2. Encje i atrybuty

| Encja | Atrybuty | Uwagi |
|---|---|---|
| **UŻYTKOWNIK** | `id_użytkownika` (PK), `login`, `hasło_hash`, `email`, `data_rejestracji`, `czy_aktywny` | nadencja hierarchii |
| **NAUCZYCIEL** | `id_użytkownika` (PK/FK), `tytuł`, `specjalizacja` | podtyp użytkownika |
| **STUDENT** | `id_użytkownika` (PK/FK), `nr_albumu` (U), `rok_studiów` | podtyp użytkownika |
| **GRUPA** | `id_grupy` (PK), `kod_grupy`, `rok_akademicki`, `semestr` | |
| **PRZEDMIOT** | `kod_przedmiotu` (PK), `nazwa`, `semestr`, `ECTS` | |
| **KATEGORIA** | `id_kategorii` (PK), `nazwa`, `kolejność` | hierarchia kategorii (związek unarny) |
| **PYTANIE** | `id_pytania` (PK), `treść`, `typ`, `poziom_trudności`, `punktacja`, `tagi` | `tagi` — atrybut wielowartościowy |
| **ODPOWIEDŹ** | `id_odpowiedzi` (PK), `treść`, `czy_poprawna`, `kolejność` | warianty odpowiedzi do pytania |
| **TEST** | `id_testu` (PK), `kod` (U), `nazwa`, `czas_trwania_min`, `czy_opublikowany` | |
| **PODEJŚCIE** | `id_podejścia` (PK), `data_rozpoczęcia`, `data_zakończenia`, `status`, `wynik_procent` | jedna próba studenta |
| **ODPOWIEDŹ_STUDENTA** | `id_odp_studenta` (PK), `czy_zaznaczona`, `punkty_uzyskane`, `czas_odpowiedzi_s` | odpowiedź w ramach podejścia |
| **PYTANIE_W_TESCIE** | `id_testu` (PK/FK), `id_pytania` (PK/FK), `kolejność`, `punkty`, `czas_na_pytanie_s` | encja pośrednia dla M:N |
| **TAG** | `id_tagu` (PK), `nazwa` | tylko w notacji Barkera (zamiast atrybutu wielowartościowego) |

---

## 3. Związki i liczności

| Związek | Encje | Liczność | Udział | Uwagi |
|---|---|---|---|---|
| **TWORZY** | NAUCZYCIEL – TEST | 1 : N | opcjonalny (nauczyciel) / obowiązkowy (test) | każdy test ma autora |
| **ZAWIERA** | PRZEDMIOT – PYTANIE | 1 : N | obowiązkowy obustronnie | pytanie zawsze należy do przedmiotu |
| **MA_KATEGORIE** | PRZEDMIOT – KATEGORIA | 1 : N | obowiązkowy obustronnie | kategoria należy do przedmiotu |
| **PRZYPISANE** | KATEGORIA – PYTANIE | 1 : N | opcjonalny obustronnie | pytanie może nie mieć kategorii |
| **PODKATEGORIA** | KATEGORIA – KATEGORIA | 0..1 : N | opcjonalny obustronnie | **związek unarny** (kategoria nadrzędna/podrzędna) |
| **POSIADA** | PYTANIE – ODPOWIEDŹ | 1 : N | obowiązkowy obustronnie | pytanie ma co najmniej jedną odpowiedź |
| **ZAWIERA_PYTANIA** | TEST – PYTANIE | M : N | obowiązkowy (test) / opcjonalny (pytanie) | **związek z atrybutami**: kolejność, punkty, czas_na_pytanie_s |
| **NALEŻY** | GRUPA – STUDENT | 1 : N | obowiązkowy obustronnie | student należy do jednej grupy |
| **PRZYSTĘPUJE** | STUDENT – PODEJŚCIE | 1 : N | opcjonalny (student) / obowiązkowy (podejście) | student może mieć 0 prób |
| **DOTYCZY** | TEST – PODEJŚCIE | 1 : N | opcjonalny (test) / obowiązkowy (podejście) | każda próba dotyczy testu |
| **UDZIELA** | PODEJŚCIE – ODPOWIEDŹ_STUDENTA | 1 : N | obowiązkowy obustronnie | próba ma odpowiedzi |
| **ODNOSI_SIĘ** | PYTANIE – ODPOWIEDŹ_STUDENTA | 1 : N | opcjonalny (pytanie) / obowiązkowy (odpowiedź) | odpowiedź dotyczy pytania |
| **WYBIERA** | ODPOWIEDŹ – ODPOWIEDŹ_STUDENTA | 0..1 : N | opcjonalny obustronnie | pytania otwarte nie mają wybranej odpowiedzi |
| **OPISUJE** | PYTANIE – TAG | M : N | opcjonalny obustronnie | tylko w notacji Barkera |

---

## 4. Spełnienie wymagań zadania 1

| Wymagany element | Gdzie występuje |
|---|---|
| **Atrybut wielowartościowy** | `tagi` w encji PYTANIE — podwójna elipsa w Chen; w Barkerze osobna encja `TAG`; w UML `tagi : String [1..*]` z notatką |
| **Hierarchia encji** | UŻYTKOWNIK → NAUCZYCIEL, STUDENT; w Chen koło **d** (rozłączna) z podwójną linią od nadencji (zupełna), w Barkerze podtypy zagnieżdżone w prostokącie nadencji, w UML generalizacja (pusty trójkąt) |
| **Udział opcjonalny** | np. NAUCZYCIEL–TEST, KATEGORIA–PYTANIE, PODKATEGORIA, TEST–PODEJŚCIE |
| **Udział obowiązkowy** | np. PRZEDMIOT–PYTANIE, PYTANIE–ODPOWIEDŹ, GRUPA–STUDENT, PODEJŚCIE–ODPOWIEDŹ_STUDENTA |
| **Związek unarny** | PODKATEGORIA: KATEGORIA–KATEGORIA (kategoria nadrzędna / podrzędna) |
| **Związek z atrybutami** | ZAWIERA_PYTANIA (TEST–PYTANIE) z atrybutami: kolejność, punkty, czas_na_pytanie_s |
| **Min. 10 encji połączonych związkami** | 11 encji podstawowych + `PYTANIE_W_TESCIE` i `TAG` w Barkerze; 12 klas w UML |

---

## 5. Oznaczenia w diagramach

### Chen
- prostokąt — encja, romb — związek, elipsa — atrybut;
- podwójna elipsa — atrybut wielowartościowy;
- podkreślona nazwa — atrybut kluczowy;
- linia pojedyncza — udział opcjonalny, linia podwójna — udział obowiązkowy;
- `1`, `N`, `M` — kardynalność;
- koło `d` — hierarchia encji (`d` = rozłączna, `o` = nakładająca się); podwójna linia od nadencji = hierarchia zupełna;
- `nadrzędna` / `podrzędne` — role w związku unarnym.

### Barker
- `#` — identyfikator, `*` — atrybut obowiązkowy, `o` — atrybut opcjonalny;
- linia ciągła — udział obowiązkowy, linia przerywana — udział opcjonalny;
- rozwidlona linia (crow's foot) — strona „wiele”;
- podtypy są **zagnieżdżone w prostokącie encji nadrzędnej** i dziedziczą jej identyfikator (brak `#` w podtypach).

### UML
- klasa = encja, atrybuty z typami i oznaczeniami `{PK}`, `{FK}`, `{U}`;
- liczności przy końcach asocjacji w zapisie z wykładu: `1..1`, `0..1`, `0..*`, `1..*`;
- pusty trójkąt — generalizacja, czarny romb — kompozycja;
- `PYTANIE_W_TESCIE` — klasa asocjacji (linia przerywana do asocjacji TEST–PYTANIE).

---

## 6. Założenia modelu

1. Każdy użytkownik jest nauczycielem albo studentem; hierarchia jest zupełna i rozłączna.
   Konto administracyjne nie jest częścią modelu dydaktycznego.
2. Pytanie zawsze należy do dokładnie jednego przedmiotu; może natomiast nie mieć kategorii.
3. Test zawiera co najmniej jedno pytanie. To samo pytanie może być użyte w wielu testach.
4. Student należy do dokładnie jednej grupy; grupa ma co najmniej jednego studenta.
5. Podejście dotyczy jednego testu i jednego studenta. Student może nie mieć żadnego podejścia.
6. Odpowiedź studenta dotyczy jednego pytania i jednego podejścia. Dla pytania otwartego nie ma
   wskazanej odpowiedzi (pole opcjonalne).
7. `tagi` są wielowartościowe; w modelu relacyjnym zostaną zastąpione tabelą `TAG` i tabelą łączącą
   `PYTANIE_TAG`.
8. Pola słownikowe (`status`, `typ`, `rok_akademicki`) można w kolejnym etapie rozbudować o tabele
   słownikowe — nie zmienia to jednak struktury przedstawionych modeli.

---

## 7. Uwagi do konwersji na model relacyjny (etap 2)

- Związki 1:N → klucz obcy po stronie „wiele”.
- Związek M:N TEST–PYTANIE → tabela `PYTANIE_W_TESCIE` z kluczem złożonym
  (`id_testu`, `id_pytania`) i atrybutami związku.
- Hierarchia UŻYTKOWNIK → jedna tabela `UŻYTKOWNIK` z dyskryminatorem typu
  (albo dwie tabele 1:1 `NAUCZYCIEL` i `STUDENT` z kluczem obcym do `UŻYTKOWNIK`).
- Atrybut wielowartościowy `tagi` → `TAG(id_tagu, nazwa)` + `PYTANIE_TAG(id_pytania, id_tagu)`.
- Związek unarny KATEGORIA → kolumna `id_nadkategorii` (FK do tej samej tabeli, NULL dla korzenia).
- Klucze sztuczne (`id_*`) można zastąpić kluczami naturalnymi (`kod_przedmiotu`, `kod_testu`,
  `nr_albumu`) — w modelu pozostawiono oba warianty jako atrybuty unikalne.
