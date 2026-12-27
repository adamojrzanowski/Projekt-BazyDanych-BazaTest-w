# Raporty — FastReport Open Source + OxyPlot

Raporty są generowane z aplikacji (zakładka **Raporty**) na podstawie danych z IBM DB2.

| Nr | Raport | Kryteria (2) | Grupowanie | Wykres | Formularz |
|---|---|---|---|---|---|
| 1 | Katalog pytań | przedmiot, typ pytania | — | — | — |
| 2 | Pytania według kategorii | przedmiot, minimalny poziom trudności | tak | — | — |
| 3 | Wyniki według grup | test, grupa | — | tak (OxyPlot) | — |
| 4 | Karta testu | test, typ pytań | — | — | tak |

## Pliki przykładowe

Katalog `przyklady/` zawiera po dwa warianty każdego raportu (różne kryteria):

- `01_katalog_BD1_wszystkie.pdf`, `01_katalog_BD1_otwarte.pdf`
- `02_kategorie_BD1_poziom1.pdf`, `02_kategorie_AI_poziom3.pdf`
- `03_wyniki_SQL-01_wszystkie_grupy.pdf`, `03_wyniki_SQL-01_INF-4A.pdf`
- `04_karta_SQL-01_wszystkie.pdf`, `04_karta_BD1-KOL1_otwarte.pdf`

Podglądy stron w PNG: `przyklady/podglady/`.

## Ponowne wygenerowanie

```powershell
dotnet run --project tools/GeneratorRaportow/GeneratorRaportow.csproj -c Release
```

Narzędzie korzysta z tych samych klas `RaportyRepository` i `RaportService`, co aplikacja.

## Integracja

- **FastReport Open Source** — budowa raportów w kodzie (`Report`, `ReportPage`, `DataBand`,
  `GroupHeaderBand`, `PictureObject`), eksport PDF przez `PDFSimpleExport`.
- **OxyPlot** (`OxyPlot.WindowsForms`) — generowanie wykresu słupkowego średnich wyników grup
  do PNG, który jest osadzany w raporcie nr 3.
- Kryteria raportów są przekazywane z interfejsu użytkownika do zapytań DB2.
