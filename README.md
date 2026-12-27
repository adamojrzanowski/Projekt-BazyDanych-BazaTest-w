# System generowania testów — bank pytań do kilku przedmiotów (IBM DB2)

Projekt zaliczeniowy z podstaw baz danych zrealizowany w **IBM DB2 12.1** (baza `BANKTEST`)
z aplikacją desktopową **C# / .NET 10 / WinForms** oraz raportami **FastReport Open Source + OxyPlot**.

- **Dokumentacja dla prowadzącego:** [`DOKUMENTACJA_PROJEKTOWA.pdf`](DOKUMENTACJA_PROJEKTOWA.pdf),
  [`DOKUMENTACJA_PROJEKTOWA.docx`](DOKUMENTACJA_PROJEKTOWA.docx),
  [`DOKUMENTACJA_PROJEKTOWA.md`](DOKUMENTACJA_PROJEKTOWA.md) — 75 stron, strona tytułowa, spis treści,
  pełne wydruki tabel, kod SQL, dowody działania procedur i wyzwalaczy, zrzuty ekranu i raporty.
- **Materiały do nauki przed obroną:** [`NAUKA.pdf`](NAUKA.pdf), [`NAUKA.docx`](NAUKA.docx),
  [`NAUKA.md`](NAUKA.md) — najważniejsze informacje, liczby, pytania prowadzącego i plan demo.
- Pełna dokumentacja wewnętrzna z logami: [`DOKUMENTACJA.pdf`](DOKUMENTACJA.pdf),
  [`DOKUMENTACJA.docx`](DOKUMENTACJA.docx), [`DOKUMENTACJA.md`](DOKUMENTACJA.md) — 81 stron.
- Plan etapów i tagi Git: [`PLAN.md`](PLAN.md)
- Repozytorium: <https://github.com/adamojrzanowski/Projekt-BazyDanych-BazaTest-w>

## Zawartość

| Katalog | Opis |
|---|---|
| `sql/` | skrypty DB2: reset, schemat, dane, sekwencje DML, zapytania, procedury, wyzwalacze, demo |
| `aplikacja/` | solution i projekt WinForms (`src/SystemGenerowaniaTestow/`) + README aplikacji |
| `raporty/przyklady/` | 8 przykładowych raportów PDF (4 raporty × 2 warianty kryteriów) + podglądy PNG |
| `diagramy/` | modele ER Chen/Barker/UML, model relacyjny (draw.io + PNG), audyt etapu 1 |
| `docs/` | źródła dokumentacji, logi testów, zrzuty ekranu, tabele |
| `tests/` | testy SQL, testy repozytoriów C#, skrypt `run_all.ps1` |
| `tools/` | SqlRunner, GeneratorRaportow, generatory danych, diagramów, tabel i dokumentacji |
| `dist/` | końcowa paczka ZIP z dokumentacją, kodem, SQL-em i raportami |

## Wymagania

- Windows 10/11 x64
- IBM DB2 12.1 z uruchomioną usługą `DB2-0` i bazą `BANKTEST` (port TCP 25000, użytkownik `admin`)
- .NET SDK 10
- Python 3.13 z bibliotekami `python-docx`, `Pillow`, `PyMuPDF`, `win32com` (tylko do ponownego generowania dokumentacji)
- Microsoft Word (tylko do eksportu DOCX → PDF)

Połączenie aplikacji znajduje się w `aplikacja/src/SystemGenerowaniaTestow/appsettings.json` i może być
nadpisane zmienną środowiskową `DB2_CONNECTION`.

## Szybki start

```powershell
# 1. Pełny test: odtworzenie bazy, danych, procedur, wyzwalaczy, testy, raporty przykładowe
powershell -ExecutionPolicy Bypass -File tests\run_all.ps1

# 2. Uruchomienie aplikacji
dotnet run --project aplikacja\src\SystemGenerowaniaTestow\SystemGenerowaniaTestow.csproj -c Release

# 3. Ponowne wygenerowanie raportów przykładowych
dotnet run --project tools\GeneratorRaportow\GeneratorRaportow.csproj -c Release

# 4. Ponowne wygenerowanie tabel i dokumentacji (opcjonalnie)
python -X utf8 tools\generuj_tabele.py
python -X utf8 tools\generuj_dokumentacje.py
```

## Etapy projektu (Git)

| Tag | Zakres |
|---|---|
| `start` | inicjalizacja repozytorium, plan, materiały wejściowe |
| `etap-1` | audyt modeli ER i dokumentacji etapu 1 |
| `etap-2` | schemat relacyjny DB2, diagram relacyjny, runner SQL |
| `etap-3` | deterministyczne dane testowe (14 tabel, 715 wierszy) |
| `etap-4a` | 5 + 5 sekwencji DML, 12 zapytań SQL, wyniki |
| `etap-4b` | 2 procedury, 2 wyzwalacze, demo i testy negatywne |
| `etap-5a` | aplikacja WinForms: baza pytań i testy |
| `etap-5b` | integracja FastReport + OxyPlot, 4 raporty PDF |
| `testy` | testy końcowe, logi, zrzuty ekranu |
| `etap-6` | pełna dokumentacja MD/DOCX/PDF i README |
| `v1.0.0` | końcowa paczka ZIP |
| `v1.1.0` | dokumentacja profesjonalna dla prowadzącego, materiały NAUKA, czyste logi testów |

## Środowisko DB2 — ważna uwaga

DB2 12.1 nie obsługuje włączonej w Windows opcji **Beta: Use Unicode UTF-8** (`ACP = 65001`).
W systemie wyłączono tę opcję (`ACP=1252`, `OEMCP=850`, `MACCP=10000`), ustawiono
`DB2CODEPAGE=1252` i zrestartowano komputer. Baza `BANKTEST` działa na porcie 25000.
`db2cmd.exe` jest zawodne przy ścieżce instalacji ze spacją (`E:\IBM DB2`), dlatego skrypty są
wykonywane przez `tools/SqlRunner` (`Net.IBM.Data.Db2`) lub `db2.exe`.

## Wyniki końcowe

- 14 tabel, 18 kluczy obcych, 23 ograniczenia CHECK, 38 indeksów;
- 715 wierszy danych (każda tabela ≥ 15 wierszy);
- 12 zapytań SQL pokrywających wymaganą składnię;
- 2 procedury (`SP_DODAJ_PYTANIE`, `SP_ZAKONCZ_PODEJSCIE`) i 2 wyzwalacze
  (`TRG_PWT_WALIDACJA`, `TRG_ODPOWIEDZ_STUDENTA_WALIDACJA`);
- 24 testy repozytoriów aplikacji i 16 testów negatywnych SQLSTATE;
- 4 raporty (8 przykładowych PDF): tabela, grupowanie, wykres, formularz;
- dokumentacja profesjonalna PDF/DOCX (75 stron) oraz pełna dokumentacja z logami (81 stron),
  z pełnymi wydrukami tabel, kodem SQL i dowodami działania obiektów;
- materiały do nauki przed obroną: `NAUKA.pdf` / `NAUKA.docx` / `NAUKA.md` (10 stron).
