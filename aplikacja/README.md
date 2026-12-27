# Aplikacja kliencka — System generowania testów (WinForms + IBM DB2)

Projekt: `src/SystemGenerowaniaTestow/SystemGenerowaniaTestow.csproj`  
Solution: `SystemGenerowaniaTestow.slnx`  
Testy repozytoriów: `../tests/aplikacja/SystemGenerowaniaTestow.Testy/`

## Wymagania

- Windows 10/11 x64
- .NET SDK 10
- IBM DB2 12.1 (usługa `DB2-0` uruchomiona, baza `BANKTEST` z obiektami z katalogu `sql/`)
- Połączenie TCP/IP do DB2: `127.0.0.1:25000`

## Konfiguracja połączenia

Domyślne połączenie znajduje się w `src/SystemGenerowaniaTestow/appsettings.json`:

```json
{
  "ConnectionString": "Server=127.0.0.1:25000;Database=BANKTEST;UID=admin;PWD=admin;"
}
```

Można je nadpisać zmienną środowiskową `DB2_CONNECTION`.

## Uruchomienie

```powershell
dotnet run --project aplikacja/src/SystemGenerowaniaTestow/SystemGenerowaniaTestow.csproj -c Release
```

lub zbudowany plik:

```powershell
aplikacja\src\SystemGenerowaniaTestow\bin\Release\net10.0-windows\SystemGenerowaniaTestow.exe
```

## Funkcjonalności

### 1. Baza pytań

- lista pytań z nazwami przedmiotu, kategorii i tagów (bez technicznych identyfikatorów),
- wyszukiwanie po: przedmiocie, kategorii, typie, poziomie trudności, tagu i fragmencie treści,
- panel szczegółów (master-detail): wybrane pytanie → wszystkie jego warianty odpowiedzi,
- dodawanie, edycja i usuwanie pytań (z walidacją typów pytań, poprawnych odpowiedzi i tagów),
- ukryte klucze: użytkownik wybiera przedmiot, kategorię i tagi po nazwach; identyfikatory generuje DB2.

### 2. Testy

- lista testów z autorem, czasem, statusem, liczbą pytań i sumą punktów,
- filtrowanie po autorze, statusie (opublikowany/roboczy) i kodzie/nazwie,
- panel szczegółów (master-detail): wybrany test → pytania w teście z kolejnością, punktami i czasem,
- dodawanie, edycja i usuwanie testów (tylko roboczych lub bez podejść),
- publikacja i cofnięcie publikacji (cofnięcie możliwe tylko bez podejść studentów),
- ukryte klucze: autor wybierany z listy nauczycieli, pytania zaznaczane na liście opisowej.

### 3. Użyte sekwencje SQL z etapu 4

| Operacja w aplikacji | Odpowiadająca sekwencja SQL |
|---|---|
| Dodanie pytania z odpowiedziami i tagami | A1 (`sql/03_sekwencje_dodawanie.sql`) |
| Dodanie testu z pytaniami | A2 (`sql/03_sekwencje_dodawanie.sql`) |
| Edycja pytania (treść, punktacja, odpowiedzi, tagi) | B1 (`sql/04_sekwencje_modyfikacje_usuwanie.sql`) |
| Edycja testu (dane + zestaw pytań) | B3 — analogiczna sekwencja modyfikująca |
| Usunięcie pytania z zabezpieczeniem danych historycznych | B4 (`sql/04_sekwencje_modyfikacje_usuwanie.sql`) |
| Usunięcie testu tylko bez podejść | B5 (`sql/04_sekwencje_modyfikacje_usuwanie.sql`) |
| Publikacja / cofnięcie publikacji testu | B2 (`sql/04_sekwencje_modyfikacje_usuwanie.sql`) |

Wszystkie operacje modyfikujące korzystają z transakcji (`BeginTransaction` / `Commit` / `Rollback`).

### 4. Raporty (FastReport Open Source + OxyPlot)

Zakładka **Raporty** pozwala wybrać jeden z czterech raportów, ustawić dwa kryteria,
wygenerować PDF i otworzyć go w systemowej przeglądarce:

| Raport | Kryteria | Charakterystyka |
|---|---|---|
| Katalog pytań | przedmiot, typ pytania | raport tabelaryczny |
| Pytania według kategorii | przedmiot, minimalny poziom trudności | raport z grupowaniem po kategoriach |
| Wyniki według grup | test, grupa (wszystkie lub konkretna) | wykres słupkowy OxyPlot + tabela statystyk |
| Karta testu | test, typ pytań | raport w formie formularza |

Wykres jest generowany przez OxyPlot do PNG i osadzany w raporcie FastReport jako obiekt
graficzny. Eksport PDF realizuje `FastReport.OpenSource.Export.PdfSimple`.

Przykładowe raporty (po dwa warianty kryteriów dla każdego z czterech raportów) znajdują się
w katalogu `raporty/przyklady/` i można je wygenerować ponownie:

```powershell
dotnet run --project tools/GeneratorRaportow/GeneratorRaportow.csproj -c Release
```

### 5. Tabele wykorzystywane w aplikacji

`UZYTKOWNIK`, `NAUCZYCIEL`, `PRZEDMIOT`, `KATEGORIA`, `PYTANIE`, `ODPOWIEDZ`, `TAG`,
`PYTANIE_TAG`, `TEST`, `PYTANIE_W_TESCIE` — łącznie 10 tabel (wymagane minimum: 6).
Raporty korzystają dodatkowo z `STUDENT`, `GRUPA`, `PODEJSCIE`, `ODPOWIEDZ_STUDENTA`
(czyli łącznie wszystkich 14 tabel).

## Testy repozytoriów

```powershell
dotnet run --project tests/aplikacja/SystemGenerowaniaTestow.Testy/SystemGenerowaniaTestow.Testy.csproj -c Release
```

Test obejmuje wyszukiwanie, dodawanie/edycję/usuwanie pytań i testów, publikację oraz próby
naruszenia reguł biznesowych (usunięcie pytania z odpowiedziami studentów, usunięcie testu
z podejściami).
