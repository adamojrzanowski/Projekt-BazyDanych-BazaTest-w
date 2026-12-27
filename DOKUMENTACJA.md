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

### B.2. Przykładowe wyniki (zrzut działania SqlRunnera)

```text
﻿Plik: 05_zapytania.sql | instrukcji: 12

--- [1] WYNIK 1: SELECT p.id_pytania, p.kod_przedmiotu, pr.nazwa AS przedmiot, COALESCE(k.nazwa, '(brak kategorii)') ...
ID_PYTANIA | KOD_PRZEDMIOTU | PRZEDMIOT | KATEGORIA | TYP | POZIOM_TRUDNOSCI | PUNKTACJA | LICZBA_ODPOWIEDZI | FRAGMENT_TRESCI
-----------+----------------+-----------+-----------+------+------------------+-----------+-------------------+----------------
1 | BD1 | Bazy danych I | Podstawy | JEDNOKROTNY | 1 | 1 | 4 | Kt├│ry klucz jednoznacznie identyfikuje ka┼╝dy wiersz t
2 | BD1 | Bazy danych I | Zadania praktyczne | WIELOKROTNY | 2 | 2 | 4 | Kt├│re instrukcje nale┼╝─à do j─Özyka DML?             
3 | BD1 | Bazy danych I | (brak kategorii) | OTWARTY | 2 | 3 | 0 | Wyja┼ønij r├│┼╝nic─Ö mi─Ödzy kluczem g┼é├│wnym a klucze
4 | BD2 | Bazy danych II | Podstawy | JEDNOKROTNY | 2 | 1 | 4 | Kt├│ra klauzula s┼éu┼╝y do grupowania wierszy w zapytan
5 | BD2 | Bazy danych II | Zadania praktyczne | WIELOKROTNY | 3 | 2 | 4 | Kt├│re zdania o z┼é─àczeniach s─à prawdziwe?           
6 | BD2 | Bazy danych II | (brak kategorii) | OTWARTY | 4 | 4 | 0 | Podaj przyk┼éad podzapytania skorelowanego i wyja┼ønij,
31 | BEZ | Bezpiecze┼ästwo system├│w | Podstawy | JEDNOKROTNY | 3 | 1 | 4 | Kt├│ry mechanizm pozwala wykry─ç modyfikacj─Ö tre┼øci w
32 | BEZ | Bezpiecze┼ästwo system├│w | Zadania praktyczne | WIELOKROTNY | 1 | 2 | 4 | Kt├│re z poni┼╝szych s─à dobrymi praktykami bezpiecze┼ä
33 | BEZ | Bezpiecze┼ästwo system├│w | (brak kategorii) | OTWARTY | 3 | 4 | 0 | Wyja┼ønij r├│┼╝nic─Ö mi─Ödzy szyfrowaniem symetrycznym 
(9 wierszy)

--- [2] WYNIK 1: SELECT p.id_pytania, SUBSTR(p.tresc, 1, 55) AS fragment_tresci, x.liczba_tagow, x.tagi FROM PYTANIE ...
ID_PYTANIA | FRAGMENT_TRESCI | LICZBA_TAGOW | TAGI
-----------+-----------------+--------------+-----
1 | Kt├│ry klucz jednoznacznie identyfikuje ka┼╝dy wiersz t | 2 | klucze, model-er
2 | Kt├│re instrukcje nale┼╝─à do j─Özyka DML?              | 2 | db2, sql
4 | Kt├│ra klauzula s┼éu┼╝y do grupowania wierszy w zapytan | 2 | grupowanie, sql
5 | Kt├│re zdania o z┼é─àczeniach s─à prawdziwe?            | 2 | select, zlaczenia
7 | Kt├│ry mechanizm umo┼╝liwia wywo┼éanie tej samej metody | 2 | oop, programowanie
8 | Kt├│re cechy s─à charakterystyczne dla programowania ob | 2 | oop, relacje
10 | Jaka jest z┼éo┼╝ono┼ø─ç wyszukiwania binarnego w posort | 2 | algorytmy, struktury-danych
11 | Kt├│re struktury danych dzia┼éaj─à w kolejno┼øci LIFO?  | 2 | algorytmy, struktury-danych
14 | Kt├│re adresy s─à adresami prywatnymi IPv4?             | 2 | bezpieczenstwo, sieci
16 | Kt├│ry algorytm szeregowania proces├│w mo┼╝e prowadzi─ç | 2 | algorytmy, systemy-operacyjne
19 | Ile kraw─Ödzi ma pe┼ény graf dwudzielny K(3,4)?         | 2 | matematyka, relacje
20 | Kt├│re relacje s─à zwrotne w zbiorze liczb ca┼ékowitych | 2 | matematyka, relacje
(12 wierszy)

--- [3] WYNIK 1: SELECT t.kod, t.nazwa, u.login AS autor, COUNT(w.id_pytania) AS liczba_pytan, SUM(w.punkty) AS suma_...
KOD | NAZWA | AUTOR | LICZBA_PYTAN | SUMA_PUNKTOW | SREDNI_POZIOM
-----+-------+-------+--------------+--------------+--------------
ALG-KOL | Kolokwium ÔÇö Algorytmy i struktury danych | nauczyciel04 | 5 | 12 | 2.4
BD2-KOL1 | Kolokwium 1 ÔÇö Bazy danych II | nauczyciel02 | 5 | 12 | 3.2
HUR-KOL | Kolokwium ÔÇö Hurtownie danych | nauczyciel04 | 5 | 12 | 3
MAT-KOL | Kolokwium ÔÇö Matematyka dyskretna | nauczyciel07 | 5 | 12 | 2.4
BD1-KOL1 | Kolokwium 1 ÔÇö Bazy danych I | nauczyciel02 | 5 | 11 | 2.2
BEZ-KOL | Kolokwium ÔÇö Bezpiecze┼ästwo system├│w | nauczyciel09 | 5 | 11 | 2
SQL-02 | Zaawansowany SQL i podzapytania | nauczyciel01 | 5 | 11 | 2.6
AI-KOL | Kolokwium ÔÇö Sztuczna inteligencja | nauczyciel10 | 5 | 10 | 2.2
PRJ-KOL | Kolokwium ÔÇö Zarz─àdzanie projektami IT | nauczyciel05 | 5 | 10 | 1.8
PROG-KOL | Kolokwium ÔÇö Programowanie obiektowe | nauczyciel03 | 5 | 10 | 1.8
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
AI-KOL | Kolokwium ÔÇö Sztuczna inteligencja | 1 | nauczyciel10
HUR-KOL | Kolokwium ÔÇö Hurtownie danych | 0 | nauczyciel04
MIX-01 | Test przekrojowy ÔÇö informatyka stosowana | 1 | nauczyciel06
MIX-02 | Test przekrojowy ÔÇö programowanie i bazy | 1 | nauczyciel07
MIX-03 | Test przekrojowy ÔÇö systemy i bezpiecze┼ästwo | 0 | nauczyciel08
PRJ-KOL | Kolokwium ÔÇö Zarz─àdzanie projektami IT | 0 | nauczyciel05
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
6 | BD2 | 4 | Podaj przyk┼éad podzapytania skorelowanego i wyja┼ønij, dlac
12 | ALG | 3 | Opisz dzia┼éanie sortowania szybkiego (quicksort) i podaj je
5 | BD2 | 3 | Kt├│re zdania o z┼é─àczeniach s─à prawdziwe?                
21 | MAT | 3 | Zdefiniuj relacj─Ö r├│wnowa┼╝no┼øci i podaj przyk┼éad takiej
10 | ALG | 2 | Jaka jest z┼éo┼╝ono┼ø─ç wyszukiwania binarnego w posortowane
11 | ALG | 2 | Kt├│re struktury danych dzia┼éaj─à w kolejno┼øci LIFO?      
2 | BD1 | 2 | Kt├│re instrukcje nale┼╝─à do j─Özyka DML?                  
3 | BD1 | 2 | Wyja┼ønij r├│┼╝nic─Ö mi─Ödzy kluczem g┼é├│wnym a kluczem obc
4 | BD2 | 2 | Kt├│ra klauzula s┼éu┼╝y do grupowania wierszy w zapytaniu SQ
19 | MAT | 2 | Ile kraw─Ödzi ma pe┼ény graf dwudzielny K(3,4)?             
20 | MAT | 2 | Kt├│re relacje s─à zwrotne w zbiorze liczb ca┼ékowitych?    
8 | PROG | 2 | Kt├│re cechy s─à charakterystyczne dla programowania obiekto
(12 wierszy)

--- [9] WYNIK 1: SELECT p.id_pytania, p.kod_przedmiotu, p.poziom_trudnosci, SUBSTR(p.tresc, 1, 60) AS fragment_tresci...
ID_PYTANIA | KOD_PRZEDMIOTU | POZIOM_TRUDNOSCI | FRAGMENT_TRESCI
-----------+----------------+------------------+----------------
6 | BD2 | 4 | Podaj przyk┼éad podzapytania skorelowanego i wyja┼ønij, dlac
18 | SO | 4 | Wyja┼ønij poj─Öcie zakleszczenia (deadlock) i podaj warunki 
36 | AI | 4 | Wyja┼ønij poj─Öcie przeuczenia (overfittingu) i podaj jeden 
42 | HUR | 4 | Wyja┼ønij r├│┼╝nic─Ö mi─Ödzy hurtowni─à danych a baz─à opera
5 | BD2 | 3 | Kt├│re zdania o z┼é─àczeniach s─à prawdziwe?                
12 | ALG | 3 | Opisz dzia┼éanie sortowania szybkiego (quicksort) i podaj je
16 | SO | 3 | Kt├│ry algorytm szeregowania proces├│w mo┼╝e prowadzi─ç do z
21 | MAT | 3 | Zdefiniuj relacj─Ö r├│wnowa┼╝no┼øci i podaj przyk┼éad takiej
23 | PA | 3 | Kt├│re elementy s─à typowe dla warstwy dost─Öpu do danych?  
24 | PA | 3 | Wyja┼ønij, czym jest wstrzykiwanie zale┼╝no┼øci (dependency 
31 | BEZ | 3 | Kt├│ry mechanizm pozwala wykry─ç modyfikacj─Ö tre┼øci wiadom
33 | BEZ | 3 | Wyja┼ønij r├│┼╝nic─Ö mi─Ödzy szyfrowaniem symetrycznym a asy
40 | HUR | 3 | Kt├│ry schemat jest typowy dla hurtowni danych?             
(13 wierszy)

--- [10] WYNIK 1: SELECT u.login, n.tytul, COUNT(t.id_testu) AS liczba_testow, COALESCE(SUM(CASE WHEN t.czy_opublikowa...
LOGIN | TYTUL | LICZBA_TESTOW | OPUBLIKOWANE
------+-------+---------------+-------------
nauczyciel01 | mgr | 2 | 2
nauczyciel02 | mgr in┼╝. | 2 | 2
nauczyciel04 | dr hab. | 2 | 1
nauczyciel06 | mgr | 2 | 2
nauczyciel08 | dr | 2 | 1
nauczyciel09 | dr hab. | 1 | 1
nauczyciel10 | prof. dr hab. | 1 | 1
nauczyciel11 | mgr | 0 | 0
nauczyciel12 | mgr in┼╝. | 0 | 0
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
﻿Plik: 03_sekwencje_dodawanie.sql | instrukcji: 21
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
﻿Plik: 04_sekwencje_modyfikacje_usuwanie.sql | instrukcji: 23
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
23 | 3 | 3 | Kt├│re elementy s─à typowe dla warstwy dost─Öpu do danych? (wersja dem | 4 | 3
(1 wierszy)
[10] OK (1 wierszy): UPDATE TEST SET czy_opublikowany = 1, czas_trwania_min = 50 WHERE kod = 'HUR-KOL'

--- [11] WYNIK 1: SELECT kod, nazwa, czas_trwania_min, czy_opublikowany FROM TEST WHERE kod = 'HUR-KOL'
KOD | NAZWA | CZAS_TRWANIA_MIN | CZY_OPUBLIKOWANY
-----+-------+------------------+-----------------
HUR-KOL | Kolokwium ÔÇö Hurtownie danych | 50 | 1
(1 wierszy)
[12] OK (1 wierszy): UPDATE PYTANIE_W_TESCIE SET kolejnosc = 99 WHERE id_testu = 15 AND id_pytania = 43
[13] OK (1 wierszy): UPDATE PYTANIE_W_TESCIE SET kolejnosc = 1, punkty = 3 WHERE id_testu = 15 AND id_pytania = 44
[14] OK (1 wierszy): UPDATE PYTANIE_W_TESCIE SET kolejnosc = 2, punkty = 2 WHERE id_testu = 15 AND id_pytania = 43

--- [15] WYNIK 1: SELECT w.kolejnosc, w.id_pytania, w.punkty, SUBSTR(p.tresc, 1, 50) AS fragment_tresci FROM PYTANIE_W...
KOLEJNOSC | ID_PYTANIA | PUNKTY | FRAGMENT_TRESCI
----------+------------+--------+----------------
1 | 44 | 3 | Kt├│re elementy nale┼╝─à do tradycyjnego tr├│jk─àt
2 | 43 | 2 | Co oznacza skr├│t MVP w zarz─àdzaniu produktem?   
3 | 45 | 3 | Opisz r├│┼╝nic─Ö mi─Ödzy ryzykiem a problemem w pr
4 | 25 | 1 | Kt├│ry diagram UML przedstawia przep┼éyw sterowani
5 | 27 | 3 | Opisz r├│┼╝nic─Ö mi─Ödzy metodyk─à kaskadow─à a Sc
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

### D.2. Demonstracja poprawna (wywołania procedur, poprawne operacje wyzwalaczy)

```text
﻿Plik: 08_demo_4b.sql | instrukcji: 8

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
1 | JEDNOKROTNY | Kt├│ry klucz jednoznacznie identyfikuje ka┼╝dy wiersz tabeli | 1 | 0 | 81
2 | WIELOKROTNY | Kt├│re instrukcje nale┼╝─à do j─Özyka DML?                   | 2 | 0 | 36
3 | OTWARTY | Wyja┼ønij r├│┼╝nic─Ö mi─Ödzy kluczem g┼é├│wnym a kluczem obc | 3 | 2 | 120
4 | JEDNOKROTNY | Kt├│ra klauzula s┼éu┼╝y do grupowania wierszy w zapytaniu SQ | 1 | 1 | 40
5 | OTWARTY | Podaj przyk┼éad podzapytania skorelowanego i wyja┼ønij, dlac | 4 | 0 | NULL
(5 wierszy)
Transakcja: ROLLBACK.

Zakonczono: 8 instrukcji.
```

### D.3. Testy negatywne (16 błędów z oczekiwanymi kodami SQLSTATE)

```text
﻿Plik: 03_testy_4b_negatywne.sql | instrukcji: 16
dotnet.exe : 
At E:\StudiaLab\BazyDanych projekt\tests\run_all.ps1:27 char:15
+     $output = & dotnet @argsList 2>&1
+               ~~~~~~~~~~~~~~~~~~~~~~~
    + CategoryInfo          : NotSpecified: (:String) [], RemoteException
    + FullyQualifiedErrorId : NativeCommandError
 
!!! BLAD w instrukcji [1]: CALL SP_DODAJ_PYTANIE('NIE_ISTNIEJE', 'Podstawy', 'DEMO-BLEDNE P1', 'JEDNOKROTNY', 2, 2, 
'A', 'B', '...
ERROR [75006] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Przedmiot o podanym 
kodzie nie istnieje".

!!! BLAD w instrukcji [2]: CALL SP_DODAJ_PYTANIE('BD1', 'Podstawy', 'DEMO-BLEDNE P2', 'ABC', 2, 2, 'A', 'B', 'C', 'D', 
'A', CAS...
ERROR [75002] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Nieznany typ 
pytania".

!!! BLAD w instrukcji [3]: CALL SP_DODAJ_PYTANIE('BD1', 'Podstawy', 'DEMO-BLEDNE P3', 'JEDNOKROTNY', 2, 2, 'A', 'B', 
'C', 'D', ...
ERROR [75008] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Pytanie zamkniete 
wymaga czterech odpowiedzi i wskazania poprawnej (A-".

!!! BLAD w instrukcji [4]: CALL SP_ZAKONCZ_PODEJSCIE(9999)
ERROR [75021] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Podejscie o podanym 
identyfikatorze nie istnieje".

!!! BLAD w instrukcji [5]: CALL SP_ZAKONCZ_PODEJSCIE(1)
ERROR [75022] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Podejscie jest juz 
zakonczone".

!!! BLAD w instrukcji [6]: CALL SP_ZAKONCZ_PODEJSCIE(16)
ERROR [75023] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Zakonczyc mozna 
tylko podejscie o statusie ROZPOCZETE".

!!! BLAD w instrukcji [7]: UPDATE PYTANIE_W_TESCIE SET czas_na_pytanie_s = 400 WHERE id_testu = 1 AND id_pytania = 1
ERROR [75102] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Nie mozna dodawac 
ani zmieniac pytan w opublikowanym tescie".

!!! BLAD w instrukcji [8]: UPDATE PYTANIE_W_TESCIE SET czas_na_pytanie_s = 9999 WHERE id_testu = 15 AND id_pytania = 43
ERROR [75103] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Czas na pytanie 
przekracza czas trwania calego testu".

!!! BLAD w instrukcji [9]: UPDATE PYTANIE_W_TESCIE SET czas_na_pytanie_s = 1500 WHERE id_testu = 15 AND id_pytania = 43
ERROR [75104] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Suma czasow pytan 
przekracza czas trwania testu".

!!! BLAD w instrukcji [10]: INSERT INTO ODPOWIEDZ_STUDENTA (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, 
punkty_uzys...
ERROR [75202] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Odpowiedzi mozna 
zapisywac tylko w podejsciu o statusie ROZPOCZETE".

!!! BLAD w instrukcji [11]: INSERT INTO ODPOWIEDZ_STUDENTA (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, 
punkty_uzys...
ERROR [75205] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Pytanie zamkniete 
wymaga wskazania odpowiedzi".

!!! BLAD w instrukcji [12]: INSERT INTO ODPOWIEDZ_STUDENTA (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, 
punkty_uzys...
ERROR [75204] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Pytanie otwarte nie 
moze miec wskazanej odpowiedzi".

!!! BLAD w instrukcji [13]: INSERT INTO ODPOWIEDZ_STUDENTA (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, 
punkty_uzys...
ERROR [75207] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Wskazana odpowiedz 
nie nalezy do tego pytania".

!!! BLAD w instrukcji [14]: INSERT INTO ODPOWIEDZ_STUDENTA (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, 
punkty_uzys...
ERROR [75208] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Niepoprawna 
odpowiedz nie moze miec punktow".

!!! BLAD w instrukcji [15]: INSERT INTO ODPOWIEDZ_STUDENTA (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, 
punkty_uzys...
ERROR [75209] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Poprawna odpowiedz 
musi miec dodatnie punkty".

!!! BLAD w instrukcji [16]: INSERT INTO ODPOWIEDZ_STUDENTA (id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, 
punkty_uzys...
ERROR [75210] [IBM][DB2/NT64] SQL0438N  Application raised error or warning with diagnostic text: "Punkty uzyskane 
przekraczaja maksymalna punktacje pytania".

Zakonczono: 16 instrukcji.
```

### D.4. Weryfikacja obiektów po demonstracjach

```text
﻿Plik: 04_weryfikacja_4b.sql | instrukcji: 3

--- [1] WYNIK 1: SELECT ROUTINENAME AS procedura, ROUTINETYPE AS typ, CREATE_TIME AS utworzono FROM SYSCAT.ROUTINES W...
PROCEDURA | TYP | UTWORZONO
----------+------+----------
SP_DODAJ_PYTANIE | P | 2026-12-27 10:20:07
SP_ZAKONCZ_PODEJSCIE | P | 2026-12-27 10:20:07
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

## Dodatek E. Logi testów końcowych

### E.1. Testy repozytoriów aplikacji (24 testy)

```text
﻿Testy repozytoriow aplikacji (DB2)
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
﻿OK  01_katalog_BD1_wszystkie.pdf  (317433 B)
OK  01_katalog_BD1_otwarte.pdf  (246097 B)
OK  02_kategorie_BD1_poziom1.pdf  (340333 B)
OK  02_kategorie_AI_poziom3.pdf  (269300 B)
OK  03_wyniki_SQL-01_wszystkie_grupy.pdf  (397918 B)
OK  03_wyniki_SQL-01_INF-4A.pdf  (324363 B)
OK  04_karta_SQL-01_wszystkie.pdf  (578320 B)
OK  04_karta_BD1-KOL1_otwarte.pdf  (411321 B)
Wygenerowano 8/8 raportow w katalogu: E:\StudiaLab\BazyDanych projekt\raporty\przyklady
```

### E.3. Weryfikacja liczby wierszy i reguł danych

```text
﻿Plik: 02_weryfikacja_danych.sql | instrukcji: 2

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
﻿Plik: 01_weryfikacja_schematu.sql | instrukcji: 5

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
