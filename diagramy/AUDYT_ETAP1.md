# Audyt etapu 1 — modele ER

Data audytu: 2026-12-27.

Sprawdzone pliki:

- `diagramy/01_model_er_chen.drawio` + `podglad_chen.png`
- `diagramy/02_model_er_barker.drawio` + `podglad_barker.png`
- `diagramy/03_model_er_uml.drawio` + `podglad_uml.png`
- `diagramy/README.md`
- `DOKUMENTACJA.md` (rozdziały 1–12)

## Zgodność z wymaganiami etapu 1

| Wymaganie | Chen | Barker | UML | Wynik |
|---|---|---|---|---|
| Atrybut wielowartościowy | `tagi` — podwójna elipsa | `TAG` + związek M:N `OPISUJE` | `tagi : String [1..*]` + notatka | OK |
| Hierarchia encji | `UŻYTKOWNIK` → koło `d` → `NAUCZYCIEL`, `STUDENT` | podtypy zagnieżdżone w `UŻYTKOWNIK` | generalizacja z pustym trójkątem | OK |
| Udział opcjonalny | linie pojedyncze, np. `NAUCZYCIEL–TEST`, `KATEGORIA–PYTANIE` | linie przerywane | `0..1` / `0..*` | OK |
| Udział obowiązkowy | linie podwójne, np. `PRZEDMIOT–PYTANIE`, `PYTANIE–ODPOWIEDŹ` | linie ciągłe | `1..1` / `1..*` | OK |
| Związek unarny | `PODKATEGORIA` z rolami `nadrzędna` / `podrzędne` | pętla z rolami | pętla z rolami | OK |
| Związek z atrybutami | `ZAWIERA_PYTANIA` z atrybutami `kolejność`, `punkty`, `czas_na_pytanie_s` | encja pośrednia `PYTANIE_W_TESCIE` | klasa asocjacji `PYTANIE_W_TESCIE` | OK |
| Minimum 10 encji połączonych związkami | 11 encji podstawowych | 13 encji | 12 klas | OK |

## Opis modelu

Opis encji, atrybutów, związków, kardynalności, udziałów i założeń znajduje się w
`DOKUMENTACJA.md` (rozdziały 4, 5 i 9) oraz w `diagramy/README.md` (rozdziały 2, 3 i 6).

## Decyzja

Materiały etapu 1 są kompletne i spójne z `założenia.txt`. Nie usuwano ani nie
przerabiano istniejących diagramów. Dalsze prace (etap 2) korzystają z modelu
`UŻYTKOWNIK → NAUCZYCIEL/STUDENT`, tabeli `PYTANIE_W_TESCIE` oraz tabel
`TAG`/`PYTANIE_TAG`.
