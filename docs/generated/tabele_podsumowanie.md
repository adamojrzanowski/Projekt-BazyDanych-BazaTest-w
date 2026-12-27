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
