# Dokumentacja i ściąga do obrony projektu — Zadanie 1

**Temat:** system generowania testów — baza pytań do wielu przedmiotów.
**Zakres pliku:** model ER (Chen, Barker, UML), opis całego modelu, przejście do modelu relacyjnego
oraz prawdopodobne pytania egzaminacyjne z odpowiedziami.

Pliki z diagramami:

- `diagramy/01_model_er_chen.drawio`
- `diagramy/02_model_er_barker.drawio`
- `diagramy/03_model_er_uml.drawio`

Podglądy: `diagramy/podglad_chen.png`, `podglad_barker.png`, `podglad_uml.png`.

## Podglądy diagramów

**Chen:**

![Model ER w notacji Chena](diagramy/podglad_chen.png)

**Barker:**

![Model ER w notacji Barkera](diagramy/podglad_barker.png)

**UML:**

![Diagram klas UML](diagramy/podglad_uml.png)

---

## 1. Jak czytać ten dokument

1. Najpierw przeczytaj **rozdział 2** (pojęcia) — bez tego trudno odpowiadać.
2. Potem **rozdział 3–5** — co dokładnie jest w modelu i dlaczego.
3. **Rozdział 6** — różnice między notacjami; to najczęstsze pytanie „czym się różni Chen od Barkera”.
4. **Rozdział 7** — co pokazać palcem na każdym diagramie.
5. **Rozdział 8** — przejście do tabel (etap 2).
6. **Rozdział 10** — pytania i odpowiedzi; tego ucz się na pamięć.

---

## 2. Podstawowe pojęcia

| Pojęcie | Definicja i intuicja |
|---|---|
| **Model pojęciowy** | Model świata niezależny od technologii (ER, UML). Odpowiada na pytanie „jakie dane i powiązania istnieją”, a nie „w jakiej tabeli”. |
| **Model relacyjny** | Implementacyjny model danych: tabele (relacje), wiersze (krotki), kolumny (atrybuty), klucze. |
| **Encja** | Zbiór obiektów opisywanych tymi samymi cechami, np. `PYTANIE`, `STUDENT`. Na diagramie: prostokąt (Chen), prostokąt z atrybutami (Barker, UML). |
| **Instancja encji** | Konkretny obiekt, np. pytanie „Co to jest klucz główny?”. |
| **Atrybut** | Cecha encji, np. `treść`, `punktacja`. Ma nazwę, dziedzinę (typ), dopuszczalność NULL i opcjonalną unikalność. |
| **Dziedzina** | Zbiór dozwolonych wartości atrybutu (np. `smallint`, `varchar(100)`, `boolean`). |
| **Identyfikator (klucz)** | Atrybut lub zbiór atrybutów jednoznacznie identyfikujący wystąpienie encji. W Chen podkreślony; w Barkere `#`; w UML `{PK}`. |
| **Deskryptor** | Atrybut niebędący identyfikatorem (opisuje obiekt). |
| **Związek (asocjacja)** | Powiązanie między encjami. Ma nazwę, stopień (binarny, unarny, ternarny), kardynalność i udział. |
| **Stopień związku** | Liczba encji połączonych związkiem: unarny (1 encja), binarny (2), ternarny (3). |
| **Kardynalność** | Ile wystąpień jednej encji może być powiązanych z iloma wystąpieniami drugiej: `1:1`, `1:N`, `M:N`. |
| **Udział (przynależność)** | Czy dana encja **musi** brać udział w związku: obowiązkowy (`1..1`, `1..*`) albo opcjonalny (`0..1`, `0..*`). |
| **Rola** | Znaczenie, jakie instancja encji pełni w związku; szczególnie ważna w związku unarnym (np. `nadrzędna` / `podrzędna`). |
| **Atrybut wielowartościowy** | Atrybut, który może przyjąć wiele wartości dla jednej encji (np. wiele tagów pytania). W Chen: podwójna elipsa; w Barkere: osobna encja; w UML: `[1..*]` + notatka. |
| **Atrybut złożony** | Atrybut zbudowany z podatrybutów, np. adres = kod + ulica + nr domu. W modelu nie występuje, ale warto znać. |
| **Atrybut pochodny** | Wartość wyliczana z innych danych (np. wiek z daty urodzenia). W modelu nie występuje. |
| **Związek z atrybutami** | Związek, który sam ma cechy, np. „pytanie w teście” ma kolejność, punkty i czas. W Chen: atrybuty przy rombie; w Barkere: encja pośrednia; w UML: klasa asocjacji. |
| **Hierarchia encji** | Generalizacja/specjalizacja: nadencja ma wspólne cechy, podencje dziedziczą je i dodają własne. U nas: `UŻYTKOWNIK` → `NAUCZYCIEL`, `STUDENT`. |
| **Generalizacja / specjalizacja** | Generalizacja: łączenie podtypów w nadtyp. Specjalizacja: wyodrębnianie podtypów z nadtypu. |
| **Zupełna / częściowa hierarchia** | Zupełna: każda instancja nadencji jest instancją którejś podencji. Częściowa: mogą istnieć instancje tylko nadencji. |
| **Rozłączna / nakładająca się** | Rozłączna (`d`, disjoint): instancja należy do co najwyżej jednej podencji. Nakładająca się (`o`, overlapping): może należeć do kilku. |
| **Encja słaba** | Encja bez własnego identyfikatora; identyfikują ją związki z innymi encjami. W relacyjnym: klucz złożony z kluczy obcych. |
| **Klucz główny (PK)** | Kolumna/kolumny jednoznacznie identyfikujące wiersz. |
| **Klucz obcy (FK)** | Kolumna wskazująca klucz główny innej tabeli; wymusza integralność referencyjną. |
| **Integralność referencyjna** | FK nie może wskazywać nieistniejącego wiersza (albo musi być NULL, jeśli opcjonalny). |

---

## 3. Opis problemu biznesowego

System obsługuje **bank pytań i generowanie testów**:

1. Nauczyciel tworzy przedmioty, kategorie pytań, pytania i odpowiedzi oraz testy.
2. Pytanie należy do jednego przedmiotu; może (ale nie musi) być przypisane do kategorii.
3. Pytanie ma wiele tagów (np. „SQL”, „trudne”, „egzamin”).
4. Test zawiera wiele pytań. Dla każdego pytania w teście ustalane są: kolejność, liczba punktów
   i czas na odpowiedź — to **atrybuty związku** TEST–PYTANIE.
5. Student należy do grupy i przystępuje do testów. System zapisuje podejścia (próby) oraz odpowiedzi
   studenta. Dla pytań zamkniętych wskazywana jest odpowiedź; dla otwartych — brak wskazania.
6. Użytkownik systemu jest nauczycielem albo studentem (wspólne konto, login, hasło, e-mail).

**Najważniejsze reguły biznesowe:**

- pytanie zawsze ma przedmiot i co najmniej jedną odpowiedź (w pytaniach zamkniętych);
- test ma co najmniej jedno pytanie i dokładnie jednego autora;
- student ma dokładnie jedną grupę; grupa ma co najmniej jednego studenta;
- podejście należy do jednego studenta i jednego testu;
- odpowiedź studenta należy do jednego podejścia i jednego pytania;
- pytanie otwarte nie ma wskazanej odpowiedzi (pole opcjonalne).

---

## 4. Encje i atrybuty — pełna lista

| Encja | Atrybuty | Znaczenie / uwagi |
|---|---|---|
| **UŻYTKOWNIK** | `id_użytkownika` (PK), `login`, `hasło_hash`, `email`, `data_rejestracji`, `czy_aktywny` | konto wspólne dla nauczycieli i studentów; nadencja hierarchii |
| **NAUCZYCIEL** | `id_użytkownika` (PK/FK), `tytuł`, `specjalizacja` | podtyp użytkownika; dziedziczy login/e-mail |
| **STUDENT** | `id_użytkownika` (PK/FK), `nr_albumu` (U), `rok_studiów` | podtyp użytkownika |
| **GRUPA** | `id_grupy` (PK), `kod_grupy`, `rok_akademicki`, `semestr` | grupa studencka |
| **PRZEDMIOT** | `kod_przedmiotu` (PK), `nazwa`, `semestr`, `ECTS` | przedmiot, do którego należą pytania |
| **KATEGORIA** | `id_kategorii` (PK), `nazwa`, `kolejność` | kategoria w obrębie przedmiotu; może mieć nadkategorię |
| **PYTANIE** | `id_pytania` (PK), `treść`, `typ`, `poziom_trudności`, `punktacja`, `tagi` | `tagi` — atrybut wielowartościowy; `typ`: jednokrotny/wielokrotny/otwarty |
| **ODPOWIEDŹ** | `id_odpowiedzi` (PK), `treść`, `czy_poprawna`, `kolejność` | wariant odpowiedzi do pytania |
| **TEST** | `id_testu` (PK), `kod` (U), `nazwa`, `czas_trwania_min`, `czy_opublikowany` | test egzaminacyjny |
| **PODEJŚCIE** | `id_podejścia` (PK), `data_rozpoczęcia`, `data_zakończenia`, `status`, `wynik_procent` | jedna próba studenta |
| **ODPOWIEDŹ_STUDENTA** | `id_odp_studenta` (PK), `czy_zaznaczona`, `punkty_uzyskane`, `czas_odpowiedzi_s` | odpowiedź w ramach jednego podejścia |
| **PYTANIE_W_TESCIE** | `id_testu` (PK/FK), `id_pytania` (PK/FK), `kolejność`, `punkty`, `czas_na_pytanie_s` | encja pośrednia dla M:N TEST–PYTANIE; jej identyfikator to para FK |
| **TAG** | `id_tagu` (PK), `nazwa` | tylko w notacji Barkera; odpowiednik atrybutu wielowartościowego `tagi` |

**Dlaczego tyle encji?** Wymagane jest minimum 10 encji połączonych związkami. Model ma 11 encji
podstawowych; w Barkere dochodzą `PYTANIE_W_TESCIE` i `TAG` (bo Barker nie pozwala na atrybuty
przy związku ani na atrybuty wielowartościowe), a w UML 12 klas (z klasą asocjacji `PYTANIE_W_TESCIE`).

---

## 5. Związki — kardynalność, udział, uzasadnienie

| Związek | Encje | Kardynalność | Udział | Dlaczego tak |
|---|---|---|---|---|
| **TWORZY** | NAUCZYCIEL – TEST | 1 : N | nauczyciel `0..*`, test `1..1` | każdy test ma dokładnie jednego autora; nauczyciel może nie mieć testów |
| **ZAWIERA** | PRZEDMIOT – PYTANIE | 1 : N | oba `1..*` | pytanie musi mieć przedmiot; przedmiot ma co najmniej jedno pytanie (założenie) |
| **MA_KATEGORIE** | PRZEDMIOT – KATEGORIA | 1 : N | oba `1..*` | kategoria należy do jednego przedmiotu; przedmiot ma co najmniej jedną kategorię (założenie) |
| **PRZYPISANE** | KATEGORIA – PYTANIE | 1 : N | oba opcjonalne (`0..*`, `0..1`) | pytanie może nie mieć kategorii; kategoria może nie mieć pytań |
| **PODKATEGORIA** | KATEGORIA – KATEGORIA | 1 : N (unarny) | oba opcjonalne (`0..1`, `0..*`) | korzeń nie ma nadkategorii; kategoria może nie mieć podkategorii |
| **POSIADA** | PYTANIE – ODPOWIEDŹ | 1 : N | oba `1..*` | pytanie ma co najmniej jedną odpowiedź; odpowiedź należy do jednego pytania |
| **ZAWIERA_PYTANIA** | TEST – PYTANIE | M : N | test `1..*`, pytanie `0..*` | test ma co najmniej jedno pytanie; pytanie może nie być w żadnym teście; związek ma atrybuty |
| **NALEŻY** | GRUPA – STUDENT | 1 : N | oba `1..*` | student ma dokładnie jedną grupę; grupa ma co najmniej jednego studenta |
| **PRZYSTĘPUJE** | STUDENT – PODEJŚCIE | 1 : N | student `0..*`, podejście `1..1` | student może nie mieć prób; każda próba ma jednego studenta |
| **DOTYCZY** | TEST – PODEJŚCIE | 1 : N | test `0..*`, podejście `1..1` | test może nie mieć prób; każda próba dotyczy jednego testu |
| **UDZIELA** | PODEJŚCIE – ODPOWIEDŹ_STUDENTA | 1 : N | oba `1..*` | próba ma co najmniej jedną odpowiedź; odpowiedź należy do jednej próby |
| **ODNOSI_SIĘ** | PYTANIE – ODPOWIEDŹ_STUDENTA | 1 : N | pytanie `0..*`, odpowiedź `1..1` | pytanie może nie mieć odpowiedzi studentów; odpowiedź dotyczy jednego pytania |
| **WYBIERA** | ODPOWIEDŹ – ODPOWIEDŹ_STUDENTA | 0..1 : N | oba opcjonalne | pytanie otwarte nie ma wskazanej odpowiedzi; odpowiedź może nie być nigdy wybrana |
| **OPISUJE** (Barker) | PYTANIE – TAG | M : N | oba `0..*` | pytanie może mieć 0..N tagów; tag może opisywać 0..N pytań |

### Jak czytać kardynalność (najważniejsze!)

- `1 : N` między A i B: **jedno** A ma **wiele** B; każde B ma **jedno** A. Przykład: `PRZEDMIOT 1 : N PYTANIE`.
- `M : N`: wiele A ma wiele B; wymaga tabeli pośredniej. Przykład: `TEST M : N PYTANIE`.
- `0..*` przy encji = ta encja może mieć 0, 1 lub wiele wystąpień w związku.
- `1..1` przy encji = dokładnie jedno wystąpienie (np. test ma dokładnie jednego autora).
- `0..1` = zero albo jedno (np. pytanie ma zero albo jedną kategorię).
- `1..*` = co najmniej jedno (np. test ma co najmniej jedno pytanie).

**Udział a kardynalność:** kardynalność mówi „ile”, udział mówi „czy musi”. W Chen udział
obowiązkowy rysujemy linią podwójną, opcjonalny pojedynczą. W Barkere: linia ciągła = obowiązkowy,
przerywana = opcjonalny. W UML: liczność `0..*`/`0..1` = opcjonalny, `1..*`/`1..1` = obowiązkowy.

> **Uwaga z wykładu:** związek M:N obowiązkowy z obu stron w praktyce nie występuje. U nas
> TEST–PYTANIE jest obowiązkowy tylko po stronie testu, a po stronie pytania opcjonalny.

---

## 6. Trzy notacje — co je łączy, a co różni

### 6.1. Notacja Chena

```
[ENCJA]  --  <ROMB>  --  [ENCJA]
   |             |
 (ELIPSA)     (ELIPSA)
 atrybut      atrybut związku
```

- **Encja** — prostokąt (w naszym diagramie zielony).
- **Związek** — romb (u nas fioletowy).
- **Atrybut** — elipsa (u nas żółta).
- **Atrybut kluczowy** — nazwa **podkreślona**.
- **Atrybut wielowartościowy** — **podwójna elipsa** (`tagi`).
- **Udział obowiązkowy** — **linia podwójna**; opcjonalny — pojedyncza.
- **Kardynalność** — `1`, `N`, `M` przy końcach linii (przy encjach).
- **Związek unarny** — romb połączony dwiema liniami z tą samą encją; **trzeba opisać role**
  (`nadrzędna` / `podrzędne`).
- **Związek z atrybutami** — elipsy podłączone bezpośrednio do rombu (np. `kolejność`, `punkty`,
  `czas_na_pytanie_s` przy `ZAWIERA_PYTANIA`).
- **Hierarchia encji** — wg wykładu: **podwójna linia** od nadencji (hierarchia zupełna) do
  **koła `d`** (`d` = disjoint/rozłączna; `o` = overlapping/nakładająca się), a od koła linie
  ze strzałkami do podencji. U nas: `UŻYTKOWNIK` → koło `d` → `NAUCZYCIEL`, `STUDENT`.

**Dlaczego koło `d`, a nie trójkąt ISA?** W wykładzie hierarchia jest pokazana właśnie kołem `d`/`o`
i podwójną linią (zupełna). Trójkąt `Isa` to inny wariant notacji Chena; aby być zgodnym
z prezentacją, użyliśmy wersji z kołem `d`.

### 6.2. Notacja Barkera

- Encja to prostokąt z **nazwą w nagłówku** i listą atrybutów w środku.
- `#` — identyfikator, `*` — atrybut obowiązkowy, `o` — atrybut opcjonalny.
- Związek to linia; **crow's foot** (rozwidlona linia) oznacza stronę „wiele”.
- **Udział opcjonalny** — linia **przerywana** przy tej encji; obowiązkowy — ciągła.
- **Barker nie pozwala wiązać atrybutów ze związkiem** → dla `TEST–PYTANIE` tworzymy **encję
  pośrednią** `PYTANIE_W_TESCIE` z atrybutami związku.
- **Atrybut wielowartościowy** nie jest dozwolony → `tagi` zamieniamy na encję `TAG` i związek M:N.
- **Hierarchia** — podtypy rysuje się **zagnieżdżone w prostokącie nadencji**; podtypy dziedziczą
  identyfikator, dlatego nie mają własnego `#`.
- **Związek unarny** — pętla z jednej strony encji, z rolami (u nas `nadrzędna` / `podrzędne`).

### 6.3. Notacja UML

- Klasa = encja; w środku atrybuty z typami (`int`, `varchar`, `date`, `boolean`).
- `{PK}` — klucz główny, `{FK}` — klucz obcy, `{U}` — wartość unikalna.
- **Liczności** przy końcach asocjacji w zapisie z wykładu: `1..1`, `0..1`, `0..*`, `1..*`.
- **Generalizacja** — pusty trójkąt wskazujący nadklasę (u nas `UŻYTKOWNIK`).
- **Kompozycja** — czarny romb po stronie „całości” (u nas `PYTANIE–ODPOWIEDŹ` oraz
  `PODEJŚCIE–ODPOWIEDŹ_STUDENTA`).
- **Klasa asocjacji** — klasa `PYTANIE_W_TESCIE` połączona **linią przerywaną** z asocjacją
  `TEST–PYTANIE`; to odpowiednik atrybutów związku.
- **Atrybut wielowartościowy** — `tagi : String [1..*]` + notatka (w UML nie ma osobnego symbolu).

### 6.4. Tabela porównawcza wymaganych elementów

| Element | Chen | Barker | UML |
|---|---|---|---|
| Atrybut wielowartościowy | podwójna elipsa `tagi` | encja `TAG` + M:N | `tagi : String [1..*]` + notatka |
| Hierarchia encji | koło `d`, podwójna linia, strzałki | podtypy zagnieżdżone w nadencji | generalizacja, pusty trójkąt |
| Udział opcjonalny | linia pojedyncza | linia przerywana | `0..1` / `0..*` |
| Udział obowiązkowy | linia podwójna | linia ciągła | `1..1` / `1..*` |
| Związek unarny | romb + 2 linie + role | pętla + role | pętla + role + `0..1`/`0..*` |
| Związek z atrybutami | atrybuty przy rombie | encja pośrednia `PYTANIE_W_TESCIE` | klasa asocjacji |
| Min. 10 encji | 11 encji | 13 encji (z PWT i TAG) | 12 klas (z PWT) |

---

## 7. Przewodnik po diagramach — co pokazać i co powiedzieć

### 7.1. Chen (`podglad_chen.png`)

1. **UŻYTKOWNIK** — zielony prostokąt u góry; atrybuty `id_użytkownika` (podkreślony), `login`,
   `hasło_hash`, `email`, `data_rejestracji`, `czy_aktywny`.
2. **Hierarchia** — od `UŻYTKOWNIK` podwójna linia do koła `d`; od koła strzałki do
   `NAUCZYCIEL` i `STUDENT`. Powiedz: „d = rozłączna, podwójna linia = zupełna; każdy użytkownik
   jest nauczycielem albo studentem”.
3. **PRZEDMIOT–PYTANIE** — romb `ZAWIERA`, kardynalność `1` przy przedmiocie, `N` przy pytaniu,
   linie podwójne (udział obowiązkowy).
4. **KATEGORIA–KATEGORIA** — romb `PODKATEGORIA`; dwie linie do tej samej encji; role
   `nadrzędna` / `podrzędne`; `1` i `N`.
5. **PYTANIE–ODPOWIEDŹ** — `POSIADA`, `1:N`, obowiązkowy.
6. **TEST–PYTANIE** — romb `ZAWIERA_PYTANIA` z atrybutami `kolejność`, `punkty`,
   `czas_na_pytanie_s`; `M` i `N`; obowiązkowy od strony testu.
7. **PYTANIE `tagi`** — podwójna elipsa (atrybut wielowartościowy).
8. **STUDENT–GRUPA** — `NALEŻY`, `1:N`, obowiązkowy.
9. **STUDENT–PODEJŚCIE** — `PRZYSTĘPUJE`, opcjonalny od strony studenta (linia pojedyncza),
   obowiązkowy od strony podejścia (podwójna).
10. **PODEJŚCIE–ODPOWIEDŹ_STUDENTA** — `UDZIELA`, obowiązkowy.
11. **WYBIERA** — opcjonalny (pytania otwarte nie mają wskazanej odpowiedzi).

### 7.2. Barker (`podglad_barker.png`)

1. **UŻYTKOWNIK** — duży prostokąt; w środku na górze atrybuty z `#`, `*`, `o`;
   **w tym samym prostokącie zagnieżdżone** `NAUCZYCIEL` i `STUDENT` — to hierarchia.
2. **`#` / `*` / `o`** — identyfikator / obowiązkowy / opcjonalny.
3. **Linia przerywana** — udział opcjonalny (np. `NAUCZYCIEL–TEST` po stronie nauczyciela,
   `STUDENT–PODEJŚCIE` po stronie studenta).
4. **Crow's foot** — strona „wiele” (np. przy `TEST`, `PYTANIE`, `ODPOWIEDŹ_STUDENTA`).
5. **`PYTANIE_W_TESCIE`** — encja pośrednia z `# id_testu`, `# id_pytania`, `kolejność`, `punkty`,
   `czas_na_pytanie_s`; dwa związki z crow's foot od strony PWT.
6. **`TAG`** — encja zamiast atrybutu wielowartościowego `tagi`; związek M:N z `PYTANIE`.
7. **`PODKATEGORIA`** — pętla po lewej stronie `KATEGORIA`, role `nadrzędna` / `podrzędne`.

### 7.3. UML (`podglad_uml.png`)

1. **`UŻYTKOWNIK`** — klasa z atrybutami i `{PK}`; **pusty trójkąt** generalizacji do
   `NAUCZYCIEL` i `STUDENT`.
2. **`{PK, FK}`** w podklasach — klucz nadklasy jest jednocześnie kluczem obcym.
3. **Liczności** — `1..1`, `0..1`, `0..*`, `1..*` przy końcach asocjacji; wskaż przykład
   `TEST 1..* — 0..* PYTANIE` (test ma ≥1 pytanie; pytanie może być w 0 testach).
4. **Kompozycja** — czarny romb przy `PYTANIE` (Q–O) i przy `PODEJŚCIE` (PD–OS); części nie
   istnieją bez całości.
5. **Klasa asocjacji** — `PYTANIE_W_TESCIE` połączona przerywaną linią z asocjacją `TEST–PYTANIE`.
6. **`tagi : String [1..*]`** — atrybut wielowartościowy + notatka.

---

## 8. Przejście do modelu relacyjnego (etap 2)

To warto umieć, bo na obronie często pada „a jak to będzie w tabelach?”.

### 8.1. Reguły

1. **Encja → tabela.** Klucz główny encji → `PRIMARY KEY`.
2. **Związek 1:N → klucz obcy po stronie „wiele”.**
   - `PRZEDMIOT 1:N PYTANIE` → `PYTANIE.kod_przedmiotu` (FK, NOT NULL).
   - `NAUCZYCIEL 1:N TEST` → `TEST.id_nauczyciela` (FK, NOT NULL).
   - `GRUPA 1:N STUDENT` → `STUDENT.id_grupy` (FK, NOT NULL).
3. **Związek M:N → tabela pośrednia.**
   - `TEST M:N PYTANIE` → `PYTANIE_W_TESCIE(id_testu, id_pytania, kolejność, punkty, czas_na_pytanie_s)`,
     PK złożony `(id_testu, id_pytania)`, dwa FK.
4. **Związek z atrybutami** → atrybuty trafiają do tabeli pośredniej (jak wyżej).
5. **Atrybut wielowartościowy** → osobna tabela + tabela łącząca:
   - `TAG(id_tagu, nazwa)`, `PYTANIE_TAG(id_pytania, id_tagu)`, PK złożony.
6. **Związek unarny 1:N** → FK do tej samej tabeli:
   - `KATEGORIA.id_nadkategorii` (FK → `KATEGORIA.id_kategorii`, NULL dla korzenia).
7. **Hierarchia encji** — dwa warianty:
   - **jedna tabela** `UŻYTKOWNIK` z kolumną `typ` (`NAUCZYCIEL`/`STUDENT`) i wszystkimi
     atrybutami (prostsze, ale więcej NULL-i);
   - **dwie tabele 1:1** `NAUCZYCIEL` i `STUDENT` z PK = FK do `UŻYTKOWNIK` (bliższe modelowi;
     tak pokazano `{PK, FK}` w UML).
8. **Udział opcjonalny** → FK może być `NULL` (`KATEGORIA.id_nadkategorii`,
   `PYTANIE.id_kategorii`, `ODPOWIEDŹ_STUDENTA.id_odpowiedzi`).
9. **Udział obowiązkowy** → FK `NOT NULL`.
10. **Encja słaba / pośrednia** → PK złożony z kluczy obcych (PWT).

### 8.2. Szkic tabel (wybrane)

| Tabela | Klucz | Najważniejsze kolumny |
|---|---|---|
| `UZYTKOWNIK` | `id_uzytkownika` | login, haslo_hash, email, data_rejestracji, czy_aktywny |
| `NAUCZYCIEL` | `id_uzytkownika` (PK/FK) | tytul, specjalizacja |
| `STUDENT` | `id_uzytkownika` (PK/FK) | nr_albumu (U), rok_studiow |
| `GRUPA` | `id_grupy` | kod_grupy, rok_akademicki, semestr |
| `PRZEDMIOT` | `kod_przedmiotu` | nazwa, semestr, ects |
| `KATEGORIA` | `id_kategorii` | nazwa, kolejnosc, id_nadkategorii (FK, NULL) |
| `PYTANIE` | `id_pytania` | kod_przedmiotu (FK), id_kategorii (FK, NULL), tresc, typ, poziom_trudnosci, punktacja |
| `ODPOWIEDZ` | `id_odpowiedzi` | id_pytania (FK), tresc, czy_poprawna, kolejnosc |
| `TEST` | `id_testu` | id_nauczyciela (FK), kod (U), nazwa, czas_trwania_min, czy_opublikowany |
| `PYTANIE_W_TESCIE` | `(id_testu, id_pytania)` | kolejnosc, punkty, czas_na_pytanie_s |
| `PODEJSCIE` | `id_podejscia` | id_studenta (FK), id_testu (FK), daty, status, wynik_procent |
| `ODPOWIEDZ_STUDENTA` | `id_odp_studenta` | id_podejscia (FK), id_pytania (FK), id_odpowiedzi (FK, NULL), czy_zaznaczona, punkty_uzyskane, czas_odpowiedzi_s |
| `TAG` | `id_tagu` | nazwa |
| `PYTANIE_TAG` | `(id_pytania, id_tagu)` | — |

### 8.3. Przykładowe DDL (fragment)

```sql
CREATE TABLE PYTANIE (
    id_pytania        INT PRIMARY KEY,
    kod_przedmiotu    VARCHAR(12) NOT NULL REFERENCES PRZEDMIOT(kod_przedmiotu),
    id_kategorii      INT NULL REFERENCES KATEGORIA(id_kategorii),
    tresc             TEXT NOT NULL,
    typ               VARCHAR(20) NOT NULL,
    poziom_trudnosci  SMALLINT NOT NULL,
    punktacja         NUMERIC(5,2) NOT NULL
);

CREATE TABLE PYTANIE_W_TESCIE (
    id_testu              INT NOT NULL REFERENCES TEST(id_testu),
    id_pytania            INT NOT NULL REFERENCES PYTANIE(id_pytania),
    kolejnosc             SMALLINT NOT NULL,
    punkty                NUMERIC(5,2) NOT NULL,
    czas_na_pytanie_s     INT NULL,
    PRIMARY KEY (id_testu, id_pytania)
);

CREATE TABLE PYTANIE_TAG (
    id_pytania INT NOT NULL REFERENCES PYTANIE(id_pytania),
    id_tagu    INT NOT NULL REFERENCES TAG(id_tagu),
    PRIMARY KEY (id_pytania, id_tagu)
);
```

---

## 9. Decyzje projektowe i założenia (do obrony)

1. **Hierarchia UŻYTKOWNIK → NAUCZYCIEL/STUDENT jest zupełna i rozłączna.**
   Każde konto jest albo nauczycielem, albo studentem; nie ma konta pełniącego obie role.
   Konto administracyjne świadomie pominięto (można je dodać jako trzeci podtyp).
2. **Pytanie zawsze ma przedmiot, ale nie musi mieć kategorii.**
   Dzięki temu kategorie są wygodnym dodatkiem, a nie obowiązkowym grupowaniem.
3. **Test ma co najmniej jedno pytanie, a przedmiot co najmniej jedno pytanie/kategorię.**
   To założenie biznesowe; w praktyce można zmienić na `0..*`, jeśli dopuszczamy pusty test.
4. **`tagi` są wielowartościowe.** W relacyjnym modelu wymagają tabeli `TAG` i tabeli łączącej.
5. **`PYTANIE_W_TESCIE` jest encją pośrednią (asocjacyjną).**
   Ma klucz złożony z `id_testu` i `id_pytania`; przechowuje atrybuty związku.
6. **`ODPOWIEDŹ_STUDENTA.id_odpowiedzi` jest opcjonalne.**
   Pytania otwarte nie mają wskazanej odpowiedzi.
7. **W Barkerze nie ma atrybutów przy związku** — stąd `PYTANIE_W_TESCIE` i `TAG`.
8. **Kardynalność `M:N` unikamy z obowiązkiem po obu stronach** — zgodnie z wykładem taki
   związek w praktyce nie występuje.
9. **Klucze sztuczne (`id_*`)** wybrano dla wygody; `kod_przedmiotu`, `kod_testu`, `nr_albumu`
   są dodatkowo unikalne.

---

## 10. Pytania egzaminacyjne i odpowiedzi

### 10.1. Podstawy modelu ER

**P: Czym jest encja?**
O: Zbiór obiektów opisanych tymi samymi atrybutami. Np. encja `PYTANIE` obejmuje wszystkie pytania
w bazie; pojedyncze pytanie to instancja encji.

**P: Czym różni się atrybut od encji?**
O: Encja to „rzecz” (zbiór obiektów), atrybut to jej cecha. `PYTANIE` jest encją, `treść` i
`punktacja` są atrybutami.

**P: Co to jest klucz główny?**
O: Atrybut lub zbiór atrybutów jednoznacznie identyfikujący wystąpienie encji. W Chen podkreślony,
w Barkere `#`, w UML `{PK}`. U nas np. `id_pytania`, a w `PYTANIE_W_TESCIE` klucz złożony
`(id_testu, id_pytania)`.

**P: Co to jest klucz obcy?**
O: Atrybut wskazujący klucz główny innej tabeli; zapewnia integralność referencyjną. Np.
`PYTANIE.kod_przedmiotu` wskazuje `PRZEDMIOT.kod_przedmiotu`.

**P: Jakie typy atrybutów wyróżniamy?**
O: Proste/złożone, kluczowe/deskryptory, jednowartościowe/wielowartościowe, opcjonalne/obowiązkowe,
ewentualnie pochodne. U nas: kluczowe (`id_*`), wielowartościowy (`tagi`), opcjonalne
(`wynik_procent`, `czas_odpowiedzi_s`).

**P: Co to jest dziedzina atrybutu?**
O: Zbiór dozwolonych wartości, np. `smallint`, `varchar(20)`, `boolean`, `date`.

### 10.2. Związki i kardynalność

**P: Co oznacza związek 1:N?**
O: Jedna instancja encji po stronie „1” może być powiązana z wieloma instancjami po stronie „N”,
ale każda instancja po stronie „N” jest powiązana z dokładnie jedną po stronie „1”.
Np. `PRZEDMIOT 1:N PYTANIE`.

**P: Co oznacza M:N?**
O: Wiele instancji po obu stronach. Wymaga tabeli pośredniej. Np. `TEST M:N PYTANIE` przez
`PYTANIE_W_TESCIE`.

**P: Co to jest udział obowiązkowy/opcjonalny?**
O: Obowiązkowy = każda instancja encji musi brać udział w związku (`1..1`/`1..*`, linia podwójna
w Chen, ciągła w Barkere). Opcjonalny = może nie brać (`0..1`/`0..*`, linia pojedyncza/przerywana).

**P: Czym różni się kardynalność od udziału?**
O: Kardynalność mówi „ile” (1, N, M), udział mówi „czy musi” (min = 0 lub 1). W UML zapis
`0..*` łączy oba: minimum 0 (opcjonalny), maksimum wiele.

**P: Dlaczego przy `TEST` w związku z `NAUCZYCIEL` jest `1..1`, a przy nauczycielu `0..*`?**
O: Każdy test ma dokładnie jednego autora (`1..1`), a nauczyciel może mieć zero lub wiele testów
(`0..*`).

**P: Dlaczego związek `TEST–PYTANIE` jest `M:N`, a nie `1:N`?**
O: Jedno pytanie może być użyte w wielu testach, a jeden test zawiera wiele pytań. Gdyby pytanie
miało należeć tylko do jednego testu, byłoby `1:N` — ale w systemie bank pytań jest współdzielony.

**P: Czy związek M:N może być obowiązkowy z obu stron?**
O: W praktyce nie — wykład mówi, że taki związek nie występuje. U nas obowiązkowy jest tylko po
stronie testu (`1..*`), a po stronie pytania opcjonalny (`0..*`).

### 10.3. Atrybuty specjalne i związki specjalne

**P: Co to jest atrybut wielowartościowy?**
O: Atrybut, który dla jednej encji może przyjąć wiele wartości, np. `tagi` pytania.
W Chen: podwójna elipsa; w Barkere: osobna encja `TAG`; w UML: `String [1..*]` + notatka.

**P: Dlaczego w Barkere `tagi` jest encją, a w Chen atrybutem?**
O: Barker nie dopuszcza atrybutów wielowartościowych — każdy atrybut musi być atomowy. Dlatego
`tagi` rozbijamy na encję `TAG` i związek M:N `OPISUJE`.

**P: Co to jest związek unarny?**
O: Związek encji z samą sobą, np. kategoria nadrzędna–podrzędna. Trzeba określić role, bo obie
strony to ta sama encja. U nas `PODKATEGORIA`: `nadrzędna` (0..1) i `podrzędne` (0..*).

**P: Jak pokazać związek unarny w trzech notacjach?**
O: Chen — romb z dwiema liniami do tej samej encji + role. Barker — pętla z boku encji + role.
UML — pętla (self-association) z licznościami `0..1` i `0..*` + role.

**P: Co to jest związek z atrybutami?**
O: Związek, który ma własne cechy. Np. `TEST–PYTANIE` ma `kolejność`, `punkty`, `czas_na_pytanie_s`.
Chen: atrybuty przy rombie. Barker: encja pośrednia. UML: klasa asocjacji.

**P: Dlaczego w Barkere nie można przypisać atrybutów do związku?**
O: Notacja Barkera tego nie przewiduje; rozwiązaniem jest encja pośrednia (asocjacyjna), która
reprezentuje wystąpienie związku i przechowuje jego atrybuty.

**P: Czym jest klasa asocjacji?**
O: W UML klasa, która jednocześnie reprezentuje związek i ma własne atrybuty. U nas
`PYTANIE_W_TESCIE` jest połączona przerywaną linią z asocjacją `TEST–PYTANIE`.

**P: Czym różni się agregacja od kompozycji?**
O: Agregacja to słabsza relacja „całość–część”: część może istnieć bez całości. Kompozycja jest
silniejsza: część nie istnieje bez całości. W modelu użyto kompozycji dla `PYTANIE–ODPOWIEDŹ`
(odpowiedź nie ma sensu bez pytania) oraz `PODEJŚCIE–ODPOWIEDŹ_STUDENTA` (odpowiedź studenta
nie istnieje bez podejścia).

**P: Czym jest encja słaba?**
O: Encja bez własnego identyfikatora, identyfikowana przez związki z innymi encjami. Przykład
koncepcyjny: `PYTANIE_W_TESCIE`, którego klucz to para `id_testu` + `id_pytania`. W Barkere
związki identyfikujące oznacza się krótką prostopadłą linią. W naszym modelu `PYTANIE_W_TESCIE`
potraktowano jako **encję asocjacyjną** z kluczem złożonym — to równoważny zapis, dlatego nie
dodawaliśmy symbolu encji słabej.

### 10.4. Hierarchia

**P: Czym jest hierarchia encji?**
O: Generalizacja/specjalizacja: nadencja zawiera wspólne atrybuty, podencje dziedziczą je i dodają
własne. U nas `UŻYTKOWNIK` → `NAUCZYCIEL`/`STUDENT`.

**P: Jak pokazać hierarchię w Chen?**
O: Podwójna linia od nadencji do koła `d` (hierarchia zupełna; `d` = rozłączna, `o` = nakładająca
się), a od koła strzałki do podencji. U nas dokładnie tak.

**P: Jak pokazać hierarchię w Barkere?**
O: Podtypy rysuje się **zagnieżdżone w prostokącie nadencji**. Podtypy dziedziczą identyfikator,
więc nie mają własnego `#`.

**P: Jak pokazać hierarchię w UML?**
O: Generalizacja — linia z pustym trójkątem wskazującym nadklasę. U nas `NAUCZYCIEL` i `STUDENT`
wskazują na `UŻYTKOWNIK`.

**P: Co oznacza `d` i `o`?**
O: `d` = disjoint/rozłączna (instancja należy do co najwyżej jednej podencji); `o` = overlapping/
nakładająca się (może należeć do kilku). U nas `d`.

**P: Co to jest hierarchia zupełna/częściowa?**
O: Zupełna — każda instancja nadencji jest instancją którejś podencji. Częściowa — mogą istnieć
instancje tylko nadencji. U nas zupełna (każdy użytkownik jest nauczycielem albo studentem).

**P: Dlaczego `UŻYTKOWNIK` jest nadencją, a nie dwiema osobnymi encjami?**
O: Wspólne dane logowania (login, hasło, e-mail) występują u obu typów; hierarchia unika duplikacji
i pozwala traktować oba typy jak użytkowników.

**P: Dlaczego podtypy nie mają własnego identyfikatora (np. `id_nauczyciela`)?**
O: Zgodnie z hierarchią encji podtyp dziedziczy identyfikator nadencji. W Chen nie powtarzamy
`id_użytkownika` w podtypach (nie ma tam podkreślonego klucza); w Barkere podtypy nie mają `#`;
w UML mają `id_użytkownika {PK, FK}`. `nr_albumu` jest unikalnym deskryptorem studenta, a nie
kluczem głównym.

**P: Gdzie w Chen jest klucz `NAUCZYCIELA` i `STUDENTA`?**
O: Nie jest rysowany osobno — wynika z hierarchii: podtyp „jest” użytkownikiem i dziedziczy
`id_użytkownika`. W modelu relacyjnym pojawi się jako PK/FK w tabelach podtypów.

### 10.5. Model relacyjny

**P: Jak przejść z ER do tabel?**
O: Encja → tabela; 1:N → FK po stronie „wiele”; M:N → tabela pośrednia; atrybut wielowartościowy →
tabela + tabela łącząca; unarny 1:N → FK do tej samej tabeli; hierarchia → jedna tabela z
dyskryminatorem albo tabele 1:1.

**P: Jak będzie wyglądać tabela dla `PYTANIE_W_TESCIE`?**
O: `(id_testu, id_pytania, kolejność, punkty, czas_na_pytanie_s)`, PK złożony z dwóch FK.

**P: Jak przechować `tagi`?**
O: `TAG(id_tagu, nazwa)` + `PYTANIE_TAG(id_pytania, id_tagu)`; związek M:N.

**P: Jak przechować hierarchię użytkowników?**
O: Albo jedna tabela `UZYTKOWNIK` z kolumną `typ`, albo `NAUCZYCIEL` i `STUDENT` z PK = FK do
`UZYTKOWNIK` (1:1). W UML pokazano `{PK, FK}` — to wariant drugi.

**P: Jak przechować kategorię nadrzędną?**
O: `KATEGORIA.id_nadkategorii` jako FK do `KATEGORIA.id_kategorii`, `NULL` dla korzenia.

**P: Które FK mogą być NULL?**
O: `KATEGORIA.id_nadkategorii` (korzeń), `PYTANIE.id_kategorii` (pytanie bez kategorii),
`ODPOWIEDŹ_STUDENTA.id_odpowiedzi` (pytanie otwarte). Pozostałe FK są `NOT NULL`.

**P: Co się stanie po usunięciu przedmiotu?**
O: W bazie trzeba zdecydować o polityce `ON DELETE` (RESTRICT/CASCADE). W modelu logicznym
`PYTANIE.kod_przedmiotu` jest obowiązkowe, więc nie można usunąć przedmiotu z pytaniami bez
wcześniejszego usunięcia/zmiany pytań.

**P: Co to jest integralność referencyjna?**
O: FK nie może wskazywać nieistniejącego klucza. Np. nie można dodać pytania z nieistniejącym
`kodem przedmiotu`.

### 10.6. Pytania „a dlaczego tak?”

**P: Dlaczego `tagi` nie są w tabeli `PYTANIE` jako kolumna?**
O: Bo pytanie może mieć wiele tagów; jedna kolumna przechowałaby listę, co łamie 1NF. Potrzebna
jest tabela `TAG` + tabela łącząca.

**P: Dlaczego `PYTANIE_W_TESCIE` nie ma własnego `id`?**
O: Para `(id_testu, id_pytania)` już jednoznacznie identyfikuje przypisanie pytania do testu.
Można dodać sztuczne `id`, ale nie jest konieczne; klucz złożony jest naturalny.

**P: Dlaczego w UML są `1..1`, a nie `1`?**
O: Zapis `1..1` jest zgodny z prezentacją i jednoznacznie mówi „dokładnie jeden” (min = max = 1).

**P: Dlaczego w Chen są strzałki przy hierarchii?**
O: W notacji z wykładu linie od koła `d` do podencji kończą się strzałkami; pokazują kierunek
specjalizacji (podencja „jest” nadencją).

**P: Dlaczego w Barkere podtypy są w jednym prostokącie?**
O: To sposób Barkera na pokazanie hierarchii — podtypy są zagnieżdżone w nadencji i dziedziczą
jej identyfikator.

**P: Dlaczego w Chen `PRZYSTĘPUJE` jest linią łamaną?**
O: To kwestia czytelności — romb `PRZYSTĘPUJE` został umieszczony między studentem a podejściem,
a linia omija inne elementy. Semantyka się nie zmienia; to nadal jeden związek.

**P: Czy `ODPOWIEDŹ_STUDENTA` może nie mieć `id_odpowiedzi`?**
O: Tak — dla pytań otwartych student nie wybiera żadnej odpowiedzi; dlatego FK jest opcjonalny.

**P: Czy student może należeć do wielu grup?**
O: W modelu nie — `NALEŻY` jest 1:N, student ma dokładnie jedną grupę. Gdyby były zajęcia
międzygrupowe, trzeba by zmienić na M:N.

**P: Czy nauczyciel może prowadzić wiele przedmiotów?**
O: W modelu nie ma związku nauczyciel–przedmiot; nauczyciel jest autorem testów. Można go dodać
jako `KOORDYNUJE` (1:N lub M:N) w rozszerzeniu.

**P: Ile jest encji i czy spełnia to minimum?**
O: 11 encji podstawowych (Chen), 13 w Barkere (z PWT i TAG), 12 klas w UML (z PWT). Minimum to 10.

**P: Gdzie jest związek z atrybutami w każdej notacji?**
O: Chen — romb `ZAWIERA_PYTANIA` z elipsami; Barker — encja `PYTANIE_W_TESCIE`; UML — klasa
asocjacji `PYTANIE_W_TESCIE`.

**P: Gdzie jest udział opcjonalny?**
O: Np. `NAUCZYCIEL–TEST` (nauczyciel `0..*`), `KATEGORIA–PYTANIE`, `PODKATEGORIA`,
`STUDENT–PODEJŚCIE` (student `0..*`), `TEST–PODEJŚCIE` (test `0..*`).

**P: Gdzie jest udział obowiązkowy?**
O: Np. `PRZEDMIOT–PYTANIE`, `PYTANIE–ODPOWIEDŹ`, `GRUPA–STUDENT`, `PODEJŚCIE–ODPOWIEDŹ_STUDENTA`,
`TEST–PYTANIE` po stronie testu.

---

## 11. Checklista wymagań (zadanie 1)

- [x] diagram ER w notacji **Chena**;
- [x] diagram ER w notacji **Barkera**;
- [x] diagram **UML**;
- [x] **atrybut wielowartościowy** — `tagi` (Chen: podwójna elipsa; Barker: `TAG`; UML: `String[1..*]`);
- [x] **hierarchia encji** — `UŻYTKOWNIK` → `NAUCZYCIEL`, `STUDENT` (Chen: koło `d` + podwójna linia;
      Barker: podtypy zagnieżdżone; UML: generalizacja);
- [x] **udział opcjonalny** — np. `NAUCZYCIEL–TEST`, `KATEGORIA–PYTANIE`, `PODKATEGORIA`;
- [x] **udział obowiązkowy** — np. `PRZEDMIOT–PYTANIE`, `PYTANIE–ODPOWIEDŹ`;
- [x] **związek unarny** — `PODKATEGORIA` (KATEGORIA–KATEGORIA) z rolami;
- [x] **związek z atrybutami** — `TEST–PYTANIE` (`kolejność`, `punkty`, `czas_na_pytanie_s`);
- [x] **min. 10 encji** — 11 encji podstawowych (+ PWT/TAG w Barkere).

---

## 12. Jak otworzyć i edytować diagramy

1. W VS Code zainstaluj rozszerzenie **Draw.io Integration** (`hediet.vscode-drawio`).
2. Otwórz plik `.drawio` dwuklikiem — uruchomi się edytor graficzny.
3. Jeśli chcesz wydrukować: w draw.io `File → Export as → PDF/PNG`; ustaw format A3 poziomo
   (diagramy są duże, ale czytelne).
4. Podglądy `podglad_*.png` są tylko pomocnicze; źródłem prawdy są pliki `.drawio`.

---

## 13. Ściąga „jednym zdaniem” na każde pytanie

- **Cel:** baza pytań i generowanie testów dla wielu przedmiotów.
- **Encje:** użytkownik (nauczyciel/student), grupa, przedmiot, kategoria, pytanie, odpowiedź,
  test, podejście, odpowiedź studenta.
- **Hierarchia:** użytkownik → nauczyciel/student; zupełna, rozłączna.
- **Wielowartościowy:** tagi pytania.
- **Unarny:** kategoria nadrzędna/podrzędna.
- **Z atrybutami:** test–pytanie (kolejność, punkty, czas).
- **M:N:** test–pytanie → `PYTANIE_W_TESCIE`; pytanie–tag → `PYTANIE_TAG`.
- **1:N:** przedmiot–pytanie, pytanie–odpowiedź, grupa–student, student–podejście, test–podejście.
- **Opcjonalne:** nauczyciel–test, kategoria–pytanie, podkategoria, student–podejście, test–podejście.
- **Obowiązkowe:** przedmiot–pytanie, pytanie–odpowiedź, grupa–student, podejście–odpowiedź studenta.
- **Chen:** prostokąt, romb, elipsa, podwójna elipsa, podwójna linia, koło `d`.
- **Barker:** `#`, `*`, `o`, linia przerywana, crow's foot, podtypy zagnieżdżone.
- **UML:** klasa, `{PK}`, `{FK}`, `1..1`, `0..1`, `0..*`, `1..*`, pusty trójkąt, czarny romb,
  klasa asocjacji.
```
