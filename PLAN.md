# Plan realizacji projektu — ściąga etapów i Git

**Temat:** system generowania testów — baza pytań do kilku przedmiotów.
**Baza danych:** IBM DB2 12.1 zainstalowany w `E:\IBM DB2` (instancja `DB2`, copy `DB2COPY1`).
**Aplikacja:** C# / .NET 10 / WinForms + `Net.IBM.Data.Db2`.
**Raporty:** FastReport Open Source + wykres OxyPlot osadzany w raporcie.
**Repozytorium:** <https://github.com/adamojrzanowski/Projekt-BazyDanych-BazaTest-w.git>

> Ten plik jest aktualizowany po każdym zakończonym etapie. Status etapu oznaczamy w tabeli
> i dopisujemy hash commita po jego wykonaniu.

---

## 1. Zasady pracy

1. Każdy etap = osobny commit (lub kilka mniejszych commitów roboczych) + tag.
2. Przed commitem etap musi przejść testy opisane w danym etapie.
3. Nie usuwamy istniejących materiałów: `założenia.txt`, wykładu PDF, diagramów ani
   dotychczasowej treści `DOKUMENTACJA.md`. Rozszerzamy je i poprawiamy tylko realne błędy.
4. Do repozytorium nie trafiają: pobrane narzędzia, pliki bazy DB2, logi, `bin/`, `obj/`,
   pliki tymczasowe, hasła i tokeny.
5. Implementacja jest możliwie prosta, ale każdy punkt `założenia.txt` jest spełniony
   i ma dowód w dokumentacji.
6. Po każdym etapie aktualizujemy ten plik i wypychamy commit na GitHub, jeśli dostęp
   do repozytorium jest skonfigurowany.

### Przydatne komendy Git

```powershell
git status
git log --oneline --decorate --graph --all
git show --stat <tag>
git diff <tag1> <tag2> --stat
git tag
git push origin main --tags
```

### Konwencja commitów

- `chore:` — konfiguracja repozytorium i narzędzi,
- `docs:` — dokumentacja i diagramy,
- `feat(db):` — schemat, dane, SQL, procedury, wyzwalacze,
- `feat(app):` — aplikacja,
- `feat(reports):` — raporty,
- `test:` — testy i weryfikacja,
- `release:` — paczka końcowa.

---

## 2. Etapy i kamienie milowe

| Etap | Tag | Zakres | Główny commit |
|---|---|---|---|
| 0 | `start` | Inicjalizacja Git, `.gitignore`, `.gitattributes`, pierwszy commit obecnych plików, `PLAN.md` | `chore: inicjalizacja repozytorium i planu` |
| 1 | `etap-1` | Audyt trzech modeli ER i opisu z etapu 1; ewentualne poprawki; zachowanie treści | `docs(etap-1): audyt i korekta modeli ER` |
| 2 | `etap-2` | Model relacyjny 14 tabel, skrypt DDL dla DB2, diagram relacyjny, test utworzenia od zera | `feat(db): schemat relacyjny DB2 i diagram` |
| 3 | `etap-3` | Deterministyczne dane: co najmniej 15 wierszy w każdej z 14 tabel, kontrola spójności | `feat(db): dane testowe dla wszystkich tabel` |
| 4a | `etap-4a` | 5 sekwencji dopisujących, 5 sekwencji modyfikujących/usuwających, 10 zapytań odczytujących, wyniki przykładowe | `feat(db): sekwencje DML i zapytania SQL` |
| 4b | `etap-4b` | 2 procedury i 2 wyzwalacze z wymaganymi konstrukcjami, scenariusze i dowody działania | `feat(db): procedury, wyzwalacze i dowody` |
| 5a | `etap-5a` | Aplikacja WinForms: baza pytań i testy (master-detail, wyszukiwanie, dodawanie, usuwanie, ukryte klucze) | `feat(app): baza pytań i testy` |
| 5b | `etap-5b` | 4 raporty FastReport z kryteriami, grupowaniem, wykresem i formularzem; eksport PDF | `feat(reports): integracja FastReport i 4 raporty` |
| 6 | `testy` | Testy końcowe, zrzuty ekranu, weryfikacja wszystkich wymagań | `test: weryfikacja końcowa i zrzuty ekranu` |
| 7 | `etap-6` | Pełna dokumentacja: `DOKUMENTACJA.md`, `.docx`, `.pdf`; README | `docs(etap-6): pełna dokumentacja projektu` |
| 8 | `v1.0.0` | Paczka ZIP z dokumentacją, SQL-em, kodem, raportami i zrzutami | `release: wersja 1.0.0` |

---

## 3. Szczegóły etapów

### Etap 0 — repozytorium

- `git init -b main`, podłączenie `origin`.
- `.gitignore`: `bin/`, `obj/`, `.vs/`, pliki tymczasowe, logi, lokalne konfiguracje haseł.
- `.gitattributes`: spójne końce linii dla SQL, Markdown i kodu.
- Pierwszy commit obejmuje obecną zawartość projektu bez zmian merytorycznych.
- Ustalenie dostępu do DB2 i GitHuba (patrz sekcja 5).

### Etap 1 — audyt modeli ER

- Sprawdzenie, czy modele Chen, Barker i UML zawierają: atrybut wielowartościowy,
  hierarchię encji, udział opcjonalny i obowiązkowy, związek unarny, związek z atrybutami
  oraz co najmniej 10 encji połączonych związkami.
- Zgodność z notacjami z wykładu.
- Opis związków, warunków i założeń w dokumentacji.
- Brak ingerencji w elementy, które są poprawne.

### Etap 2 — model relacyjny i schemat DB2

- 14 tabel: `UZYTKOWNIK`, `NAUCZYCIEL`, `STUDENT`, `GRUPA`, `PRZEDMIOT`, `KATEGORIA`,
  `PYTANIE`, `ODPOWIEDZ`, `TAG`, `PYTANIE_TAG`, `TEST`, `PYTANIE_W_TESCIE`, `PODEJSCIE`,
  `ODPOWIEDZ_STUDENTA`.
- Klucze główne, obce, `UNIQUE`, `CHECK`, `NOT NULL`, polityki `ON DELETE`, indeksy.
- Skrypt `sql/01_schemat.sql` w składni DB2 SQL.
- Diagram relacyjny: `diagramy/04_model_relacyjny.drawio` + PNG.
- Test: skrypt tworzy bazę/schemat od zera i kończy się bez błędów.

### Etap 3 — dane testowe

- Skrypt `sql/02_dane.sql` (DB2).
- Co najmniej 15 wierszy w każdej tabeli, w tym w tabelach łączących.
- Deterministyczne dane pokrywające przypadki brzegowe potrzebne w zapytaniach i raportach.
- Automatyczna kontrola liczby wierszy i integralności.

### Etap 4a — sekwencje i zapytania

- `sql/03_sekwencje_dodawanie.sql` — minimum 5 sekwencji dodających dane.
- `sql/04_sekwencje_modyfikacje_usuwanie.sql` — minimum 5 sekwencji modyfikujących/usuwających.
- `sql/05_zapytania.sql` — minimum 10 zapytań odczytujących.
- Wymagane elementy: złączenia wewnętrzne i zewnętrzne, grupowanie, sortowanie,
  podzapytania skorelowane i nieskorelowane, `HAVING`, `IN`, `ANY`, `ALL`, `EXISTS`, `LIKE`.
- Każde zapytanie i sekwencja: nagłówek z celem biznesowym, kod SQL, przykładowy wynik.
- Sekwencje demonstracyjne nie zostawiają śmieci w danych bazowych.

### Etap 4b — procedury i wyzwalacze

- Minimum 2 procedury i 2 wyzwalacze.
- Wymagane konstrukcje: pętla `FOR` po wyniku zapytania (lub odpowiednik w DB2 SQL PL),
  `IF`, obsługa wyjątków, zgłaszanie własnych wyjątków (`SIGNAL`), zwracanie wielu
  wierszy/kolumn (procedury — `DYNAMIC RESULT SETS` / kursory).
- Dla każdego obiektu: opis, kod, przykładowe wywołanie, odpowiedź, scenariusz poprawny
  i błędny oraz dowód działania.
- Testy w `tests/`.

### Etap 5a — aplikacja kliencka

- C# / .NET 10 / WinForms, provider `Net.IBM.Data.Db2`.
- Widok **Baza pytań**: wyszukiwanie z kryteriami, przeglądanie, dodawanie, edycja, usuwanie;
  master-detail: pytanie → odpowiedzi.
- Widok **Testy**: przeglądanie, wyszukiwanie, dodawanie, usuwanie, publikacja;
  master-detail: test → pytania w teście.
- Klucze główne i obce ukryte: wybór po nazwach, identyfikatory generowane w bazie.
- Aplikacja korzysta z co najmniej 5 sekwencji z etapu 4a/4b.
- Obsługa błędów w czytelnych komunikatach.

### Etap 5b — raporty

Każdy raport ma co najmniej 2 kryteria ustawiane w aplikacji:

1. **Katalog pytań** — tabelaryczny; kryteria: przedmiot, typ pytania.
2. **Pytania według kategorii** — z grupowaniem; kryteria: przedmiot, minimalny poziom trudności.
3. **Wyniki według grup** — z wykresem; kryteria: test, grupa.
4. **Karta testu** — formularz; kryteria: test, typ pytań (+ opcjonalny klucz odpowiedzi).

- Podgląd w aplikacji i eksport PDF.
- Przykładowe PDF-y w co najmniej dwóch wariantach kryteriów.

### Etap 6 — testy końcowe

- Odtworzenie bazy od zera i wykonanie wszystkich skryptów.
- Weryfikacja liczby wierszy, ograniczeń, procedur, wyzwalaczy i wymaganych konstrukcji SQL.
- Testy operacji aplikacji oraz eksportu raportów.
- Zrzuty ekranu interfejsu i raportów.

### Etap 7 — dokumentacja

- `DOKUMENTACJA.md`, `DOKUMENTACJA.docx`, `DOKUMENTACJA.pdf`.
- Wszystkie punkty 6a–6i z `założenia.txt`.
- README: wymagania, uruchomienie DB2, bazy, aplikacji, testów, raportów i generowania dokumentacji.
- Checklista wymagań z odnośnikami do plików i stron.

### Etap 8 — paczka końcowa

- `dist/SystemGenerowaniaTestow_v1.0.zip`.
- Zawartość: dokumentacja, diagramy, SQL, kod źródłowy, raporty przykładowe, zrzuty ekranu, README.
- Bez plików bazy, pobranych narzędzi, `bin/`, `obj/`, `.git`.
- Test kompletności paczki.

---

## 4. Macierz wymagań

| Wymaganie z `założenia.txt` | Etap | Dowód |
|---|---|---|
| 1. Trzy diagramy ER z wymaganymi elementami, min. 10 encji | 1 | diagramy + opis w dokumentacji |
| 2. Konwersja do modelu relacyjnego i schemat w DB2 | 2 | `sql/01_schemat.sql`, diagram relacyjny |
| 3. Min. 15 wierszy w każdej tabeli | 3 | `sql/02_dane.sql`, raport liczników |
| 4a. Min. 5 sekwencji dopisujących | 4a | `sql/03_sekwencje_dodawanie.sql` |
| 4b. Min. 5 sekwencji modyfikujących/usuwających | 4a | `sql/04_sekwencje_modyfikacje_usuwanie.sql` |
| 4c. Min. 10 zapytań odczytujących i wymagana składnia | 4a | `sql/05_zapytania.sql` + macierz pokrycia |
| 4d. Min. 2 procedury i 2 wyzwalacze z konstrukcjami | 4b | `sql/06_procedury.sql`, `sql/07_wyzwalacze.sql`, testy |
| 5a. Aplikacja kliencka, min. 6 tabel, master-detail, ukryte klucze | 5a | kod + zrzuty ekranu + opis |
| 5a. Użycie min. 5 sekwencji z pkt 4 | 5a | mapowanie w README i dokumentacji |
| 5b. Min. 4 raporty, po 2 kryteria, grupowanie, wykres, formularz | 5b | kod + PDF-y + zrzuty |
| 6a–6i. Dokumentacja i paczka ZIP | 7–8 | DOCX/PDF/MD, ZIP, checklista |

---

## 5. Dostępność narzędzi i dostępy

### Dostępne

- Git 2.52, Python 3.13 z bibliotekami do PDF/DOCX/obrazów, Node.js 24, npm 11.
- .NET SDK 10.0.301 i środowisko uruchomieniowe Windows Desktop 10.0.9.
- Microsoft Word 2016/365 (`WINWORD.EXE`) do wygenerowania PDF z DOCX.
- IBM DB2 12.1 w `E:\IBM DB2` (DB2COPY1), serwer, klient CLI, JDBC oraz sterownik ODBC 64-bit.
- Pakiet NuGet `Net.IBM.Data.Db2` 10.0.0.400 dla .NET 10.
- Pakiety NuGet FastReport Open Source i OxyPlot są dostępne.

### DB2 — stan po naprawie środowiska

1. Przyczyną problemów było włączone w Windows **Beta: Use Unicode UTF-8** (`ACP=65001`).
   Wyłączono tę opcję (przywrócono `ACP=1252`, `OEMCP=850`, `MACCP=10000`) i zrestartowano
   system. Po restarcie usługa `DB2-0` działa, a `CREATE DATABASE`, `CONNECT` i `SELECT` działają.
2. Ustawiono `DB2CODEPAGE=1252` (globalnie i dla instancji `DB2`).
3. Testowa baza `OC_PING` została utworzona, sprawdzona i usunięta. Nie istnieje jeszcze
   docelowa baza projektu — zostanie utworzona w etapie 2 jako `BANKTEST`.
4. Połączenie TCP/IP: host `127.0.0.1`, port `25000`, baza `BANKTEST`, użytkownik `admin`.
   Poświadczenia nie są commitowane do repozytorium.
5. `db2cmd.exe` jest zawodne przy ścieżce instalacji ze spacją (`E:\IBM DB2`). Skrypty DB2
   uruchamiamy przez `db2.exe` (CLP) lub przez runner .NET korzystający z `Net.IBM.Data.Db2`.
6. Konto `Adam` ma nadane uprawnienie modyfikacji profilu instancji DB2.

### Brakuje / wymaga działania użytkownika

1. **Uwierzytelnienie GitHub do `git push`.** Repozytorium
   `https://github.com/adamojrzanowski/Projekt-BazyDanych-BazaTest-w.git` jest publiczne
   (odczyt działa), ale wypychanie wymaga zalogowania Git Credential Manager do GitHuba
   albo tokenu z uprawnieniem zapisu. Do tego czasu commity i tagi są tworzone lokalnie.

---

## 6. Status

| Etap | Status | Commit | Data |
|---|---|---|---|
| 0 | ukończony (`start`) | 4a96f81 | 2026-12-27 |
| 1 | ukończony (`etap-1`) | — | 2026-12-27 |
| 2 | ukończony (`etap-2`) | — | 2026-12-27 |
| 3 | ukończony (`etap-3`) | — | 2026-12-27 |
| 4a | ukończony (`etap-4a`) | — | 2026-12-27 |
| 4b | ukończony (`etap-4b`) | — | 2026-12-27 |
| 5a | ukończony (`etap-5a`) | — | 2026-12-27 |
| 5b | ukończony (`etap-5b`) | — | 2026-12-27 |
| 6 | ukończony (`testy`) | — | 2026-12-27 |
| 7 | ukończony (`etap-6`) | — | 2026-12-27 |
| 8 | ukończony (`v1.0.0`) | — | 2026-12-27 |
