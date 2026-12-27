# -*- coding: utf-8 -*-
"""Generator deterministycznych danych testowych dla projektu (IBM DB2).

Wynik: sql/02_dane.sql (jawne INSERT-y + restart licznikow identity).

Uruchomienie:
    python -X utf8 tools/generuj_dane.py
"""
from __future__ import annotations

import hashlib
import os
import random
from collections import defaultdict
from datetime import datetime, timedelta

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "sql", "02_dane.sql")
RNG_SEED = 20261227

TAGS = [
    "sql", "select", "zlaczenia", "grupowanie", "podzapytania", "transakcje",
    "indeksy", "normalizacja", "model-er", "klucze", "db2", "null", "widoki",
    "procedury", "wyzwalacze", "oop", "algorytmy", "struktury-danych", "sieci",
    "systemy-operacyjne", "matematyka", "web", "bezpieczenstwo",
    "sztuczna-inteligencja", "testowanie", "projektowanie", "hurtownie-danych",
    "etl", "programowanie", "relacje",
]

SUBJECTS = [
    {
        "kod": "BD1", "nazwa": "Bazy danych I", "semestr": 1, "ects": 6,
        "q": [
            ("JEDNOKROTNY", "Który klucz jednoznacznie identyfikuje każdy wiersz tabeli?", 1, 1,
             ["klucze", "model-er"],
             [("Klucz główny", True), ("Klucz obcy", False), ("Indeks", False), ("Widok", False)]),
            ("WIELOKROTNY", "Które instrukcje należą do języka DML?", 2, 2,
             ["sql", "db2"],
             [("SELECT", True), ("INSERT", True), ("CREATE TABLE", False), ("DROP VIEW", False)]),
            ("OTWARTY", "Wyjaśnij różnicę między kluczem głównym a kluczem obcym.", 2, 3,
             [], []),
        ],
    },
    {
        "kod": "BD2", "nazwa": "Bazy danych II", "semestr": 3, "ects": 6,
        "q": [
            ("JEDNOKROTNY", "Która klauzula służy do grupowania wierszy w zapytaniu SQL?", 2, 1,
             ["sql", "grupowanie"],
             [("GROUP BY", True), ("ORDER BY", False), ("WHERE", False), ("HAVING", False)]),
            ("WIELOKROTNY", "Które zdania o złączeniach są prawdziwe?", 3, 2,
             ["zlaczenia", "select"],
             [("LEFT JOIN zachowuje wszystkie wiersze lewej tabeli", True),
              ("INNER JOIN zwraca wiersze bez pary", False),
              ("FULL OUTER JOIN łączy wyniki LEFT i RIGHT JOIN", True),
              ("CROSS JOIN wymaga warunku ON", False)]),
            ("OTWARTY", "Podaj przykład podzapytania skorelowanego i wyjaśnij, dlaczego wykonuje się ono dla każdego wiersza zapytania głównego.", 4, 4,
             [], []),
        ],
    },
    {
        "kod": "PROG", "nazwa": "Programowanie obiektowe", "semestr": 2, "ects": 5,
        "q": [
            ("JEDNOKROTNY", "Który mechanizm umożliwia wywołanie tej samej metody dla obiektów różnych klas?", 1, 1,
             ["oop", "programowanie"],
             [("Polimorfizm", True), ("Hermetyzacja", False), ("Dziedziczenie", False), ("Kompozycja", False)]),
            ("WIELOKROTNY", "Które cechy są charakterystyczne dla programowania obiektowego?", 2, 2,
             ["oop", "relacje"],
             [("Hermetyzacja", True), ("Polimorfizm", True), ("Programowanie proceduralne", False), ("Brak stanu obiektów", False)]),
            ("OTWARTY", "Wyjaśnij różnicę między klasą a obiektem.", 1, 3, [], []),
        ],
    },
    {
        "kod": "ALG", "nazwa": "Algorytmy i struktury danych", "semestr": 3, "ects": 6,
        "q": [
            ("JEDNOKROTNY", "Jaka jest złożoność wyszukiwania binarnego w posortowanej tablicy?", 2, 1,
             ["algorytmy", "struktury-danych"],
             [("O(log n)", True), ("O(n)", False), ("O(n log n)", False), ("O(1)", False)]),
            ("WIELOKROTNY", "Które struktury danych działają w kolejności LIFO?", 2, 2,
             ["algorytmy", "struktury-danych"],
             [("Stos", True), ("Kolejka", False), ("Sterta", False), ("Stos wywołań", True)]),
            ("OTWARTY", "Opisz działanie sortowania szybkiego (quicksort) i podaj jego średnią złożoność.", 3, 4, [], []),
        ],
    },
    {
        "kod": "SIE", "nazwa": "Sieci komputerowe", "semestr": 4, "ects": 5,
        "q": [
            ("JEDNOKROTNY", "Który protokół warstwy transportowej zapewnia niezawodny, połączeniowy transfer?", 1, 1,
             ["sieci"],
             [("TCP", True), ("UDP", False), ("ICMP", False), ("ARP", False)]),
            ("WIELOKROTNY", "Które adresy są adresami prywatnymi IPv4?", 2, 2,
             ["sieci", "bezpieczenstwo"],
             [("10.0.0.1", True), ("172.32.5.4", False), ("8.8.8.8", False), ("192.168.1.10", True)]),
            ("OTWARTY", "Wyjaśnij różnicę między protokołami TCP i UDP.", 2, 3, [], []),
        ],
    },
    {
        "kod": "SO", "nazwa": "Systemy operacyjne", "semestr": 4, "ects": 5,
        "q": [
            ("JEDNOKROTNY", "Który algorytm szeregowania procesów może prowadzić do zagłodzenia przy bardzo długich procesach?", 3, 1,
             ["systemy-operacyjne", "algorytmy"],
             [("SJF", True), ("FCFS", False), ("Round Robin", False), ("Wielopoziomowy z kwantem czasu", False)]),
            ("WIELOKROTNY", "Które z poniższych są stanami procesu w systemie operacyjnym?", 2, 2,
             ["systemy-operacyjne"],
             [("Gotowy", True), ("Oczekujący", True), ("Uruchomiony", True), ("Skompilowany", False)]),
            ("OTWARTY", "Wyjaśnij pojęcie zakleszczenia (deadlock) i podaj warunki konieczne do jego powstania.", 4, 4, [], []),
        ],
    },
    {
        "kod": "MAT", "nazwa": "Matematyka dyskretna", "semestr": 1, "ects": 6,
        "q": [
            ("JEDNOKROTNY", "Ile krawędzi ma pełny graf dwudzielny K(3,4)?", 2, 1,
             ["matematyka", "relacje"],
             [("12", True), ("7", False), ("9", False), ("16", False)]),
            ("WIELOKROTNY", "Które relacje są zwrotne w zbiorze liczb całkowitych?", 2, 2,
             ["matematyka", "relacje"],
             [("x ≤ x", True), ("x = x", True), ("x < x", False), ("x + 1 = x", False)]),
            ("OTWARTY", "Zdefiniuj relację równoważności i podaj przykład takiej relacji.", 3, 4, [], []),
        ],
    },
    {
        "kod": "PA", "nazwa": "Programowanie aplikacji", "semestr": 5, "ects": 5,
        "q": [
            ("JEDNOKROTNY", "Wzorzec MVVM jest najczęściej kojarzony z jaką technologią interfejsu?", 2, 1,
             ["programowanie", "oop"],
             [("WPF", True), ("HTTP", False), ("SQL", False), ("JSON", False)]),
            ("WIELOKROTNY", "Które elementy są typowe dla warstwy dostępu do danych?", 3, 2,
             ["programowanie", "relacje"],
             [("Repozytorium", True), ("Jednostka pracy (Unit of Work)", True), ("Klucz obcy", False), ("Widok tabeli przestawnej", False)]),
            ("OTWARTY", "Wyjaśnij, czym jest wstrzykiwanie zależności (dependency injection) i jaki przynosi korzyść.", 3, 3, [], []),
        ],
    },
    {
        "kod": "INZ", "nazwa": "Inżynieria oprogramowania", "semestr": 5, "ects": 4,
        "q": [
            ("JEDNOKROTNY", "Który diagram UML przedstawia przepływ sterowania między obiektami w czasie?", 2, 1,
             ["projektowanie", "oop"],
             [("Diagram sekwencji", True), ("Diagram klas", False), ("Diagram przypadków użycia", False), ("Diagram komponentów", False)]),
            ("WIELOKROTNY", "Które elementy należą do cyklu życia oprogramowania?", 1, 2,
             ["projektowanie", "testowanie"],
             [("Analiza wymagań", True), ("Faza księżyca", False), ("Testowanie", True), ("Kolor logo", False)]),
            ("OTWARTY", "Opisz różnicę między metodyką kaskadową a Scrum.", 2, 3, [], []),
        ],
    },
    {
        "kod": "WEB", "nazwa": "Technologie webowe", "semestr": 4, "ects": 4,
        "q": [
            ("JEDNOKROTNY", "Który status HTTP oznacza, że zasób nie został znaleziony?", 1, 1,
             ["web", "sieci"],
             [("404", True), ("200", False), ("301", False), ("500", False)]),
            ("WIELOKROTNY", "Które technologie działają po stronie przeglądarki?", 1, 2,
             ["web", "programowanie"],
             [("HTML", True), ("CSS", True), ("JavaScript", True), ("SQL", False)]),
            ("OTWARTY", "Wyjaśnij różnicę między żądaniem HTTP GET i POST.", 2, 3, [], []),
        ],
    },
    {
        "kod": "BEZ", "nazwa": "Bezpieczeństwo systemów", "semestr": 6, "ects": 4,
        "q": [
            ("JEDNOKROTNY", "Który mechanizm pozwala wykryć modyfikację treści wiadomości?", 3, 1,
             ["bezpieczenstwo"],
             [("Funkcja skrótu (hash)", True), ("Szyfrowanie symetryczne", False), ("Kompresja", False), ("Kodowanie Base64", False)]),
            ("WIELOKROTNY", "Które z poniższych są dobrymi praktykami bezpieczeństwa aplikacji?", 1, 2,
             ["bezpieczenstwo", "sql"],
             [("Walidacja danych wejściowych", True), ("Zasada najmniejszych uprawnień", True), ("Przechowywanie haseł jawnym tekstem", False), ("Wspólne konto administratora dla wszystkich", False)]),
            ("OTWARTY", "Wyjaśnij różnicę między szyfrowaniem symetrycznym a asymetrycznym.", 3, 4, [], []),
        ],
    },
    {
        "kod": "AI", "nazwa": "Sztuczna inteligencja", "semestr": 6, "ects": 5,
        "q": [
            ("JEDNOKROTNY", "Który algorytm jest metodą uczenia nadzorowanego?", 2, 1,
             ["sztuczna-inteligencja", "algorytmy"],
             [("Regresja liniowa", True), ("K-średnich", False), ("PCA", False), ("Apriori", False)]),
            ("WIELOKROTNY", "Które zadania są typowymi zadaniami uczenia maszynowego?", 1, 2,
             ["sztuczna-inteligencja", "algorytmy"],
             [("Klasyfikacja", True), ("Regresja", True), ("Kompilacja kodu", False), ("Sortowanie bąbelkowe", False)]),
            ("OTWARTY", "Wyjaśnij pojęcie przeuczenia (overfittingu) i podaj jeden sposób jego ograniczania.", 4, 4, [], []),
        ],
    },
    {
        "kod": "TST", "nazwa": "Testowanie oprogramowania", "semestr": 5, "ects": 4,
        "q": [
            ("JEDNOKROTNY", "Który rodzaj testów sprawdza pojedynczą funkcję lub klasę w izolacji?", 1, 1,
             ["testowanie", "programowanie"],
             [("Testy jednostkowe", True), ("Testy systemowe", False), ("Testy akceptacyjne", False), ("Testy eksploracyjne", False)]),
            ("WIELOKROTNY", "Które zdania o testach jednostkowych są prawdziwe?", 2, 2,
             ["testowanie", "db2"],
             [("Powinny być szybkie", True), ("Zwykle są zautomatyzowane", True), ("Zawsze wymagają działającej bazy danych", False), ("Zastępują wszystkie testy integracyjne", False)]),
            ("OTWARTY", "Wyjaśnij różnicę między testem jednostkowym a testem integracyjnym.", 2, 3, [], []),
        ],
    },
    {
        "kod": "HUR", "nazwa": "Hurtownie danych", "semestr": 6, "ects": 4,
        "q": [
            ("JEDNOKROTNY", "Który schemat jest typowy dla hurtowni danych?", 3, 1,
             ["hurtownie-danych", "model-er"],
             [("Schemat gwiazdy", True), ("Schemat hierarchiczny", False), ("Schemat relacyjny w 3NF", False), ("Schemat dokumentowy", False)]),
            ("WIELOKROTNY", "Które operacje należą do procesu ETL?", 2, 2,
             ["hurtownie-danych", "etl"],
             [("Ekstrakcja danych", True), ("Transformacja danych", True), ("Ładowanie danych", True), ("Rysowanie wykresów", False)]),
            ("OTWARTY", "Wyjaśnij różnicę między hurtownią danych a bazą operacyjną (OLTP).", 4, 4, [], []),
        ],
    },
    {
        "kod": "PRJ", "nazwa": "Zarządzanie projektami IT", "semestr": 7, "ects": 3,
        "q": [
            ("JEDNOKROTNY", "Co oznacza skrót MVP w zarządzaniu produktem?", 2, 1,
             ["projektowanie", "programowanie"],
             [("Minimalny produkt pozwalający zweryfikować hipotezę", True), ("Największy możliwy produkt", False), ("Modelowanie procesów", False), ("Metryka wydajności", False)]),
            ("WIELOKROTNY", "Które elementy należą do tradycyjnego trójkąta projektowego?", 1, 2,
             ["projektowanie", "relacje"],
             [("Zakres", True), ("Czas", True), ("Koszt", True), ("Kolor interfejsu", False)]),
            ("OTWARTY", "Opisz różnicę między ryzykiem a problemem w projekcie IT.", 2, 3, [], []),
        ],
    },
]

# Testy: (kod, nazwa, id_nauczyciela, czas_min, czy_opublikowany, [id_pytania...])
TESTS = [
    ("SQL-01", "Podstawy SQL", 1, 45, 1, [1, 2, 3, 4, 5]),
    ("SQL-02", "Zaawansowany SQL i podzapytania", 1, 60, 1, [4, 5, 6, 2, 41]),
    ("BD1-KOL1", "Kolokwium 1 — Bazy danych I", 2, 50, 1, [1, 2, 3, 4, 6]),
    ("BD2-KOL1", "Kolokwium 1 — Bazy danych II", 2, 50, 1, [4, 5, 6, 40, 42]),
    ("PROG-KOL", "Kolokwium — Programowanie obiektowe", 3, 45, 1, [7, 8, 9, 22, 24]),
    ("ALG-KOL", "Kolokwium — Algorytmy i struktury danych", 4, 45, 1, [10, 11, 12, 19, 21]),
    ("SIE-KOL", "Kolokwium — Sieci komputerowe", 5, 45, 1, [13, 14, 15, 28, 30]),
    ("SO-KOL", "Kolokwium — Systemy operacyjne", 6, 45, 1, [16, 17, 18, 10, 11]),
    ("MAT-KOL", "Kolokwium — Matematyka dyskretna", 7, 40, 1, [19, 20, 21, 10, 12]),
    ("WEB-KOL", "Kolokwium — Technologie webowe", 8, 45, 1, [28, 29, 30, 13, 14]),
    ("BEZ-KOL", "Kolokwium — Bezpieczeństwo systemów", 9, 45, 1, [31, 32, 33, 13, 15]),
    ("AI-KOL", "Kolokwium — Sztuczna inteligencja", 10, 50, 1, [34, 35, 36, 10, 11]),
    ("TST-KOL", "Kolokwium — Testowanie oprogramowania", 3, 40, 1, [37, 38, 39, 7, 9]),
    ("HUR-KOL", "Kolokwium — Hurtownie danych", 4, 45, 0, [40, 41, 42, 4, 6]),
    ("PRJ-KOL", "Kolokwium — Zarządzanie projektami IT", 5, 40, 0, [43, 44, 45, 25, 27]),
    ("MIX-01", "Test przekrojowy — informatyka stosowana", 6, 70, 1, [1, 4, 10, 13, 16]),
    ("MIX-02", "Test przekrojowy — programowanie i bazy", 7, 60, 1, [7, 8, 22, 23, 28]),
    ("MIX-03", "Test przekrojowy — systemy i bezpieczeństwo", 8, 60, 0, [31, 32, 34, 35, 40]),
]

GROUPS = []
for idx in range(15):
    sem = [1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6, 6, 7, 7, 7][idx]
    year = "2026/2027" if sem <= 2 else "2025/2026" if sem <= 4 else "2024/2025" if sem <= 6 else "2023/2024"
    GROUPS.append((f"INF-{sem}{chr(ord('A') + (idx % 2))}" if sem < 7 else f"INF-7{chr(ord('A') + idx - 12)}", year, sem))


def sql_str(value: str | None) -> str:
    if value is None:
        return "NULL"
    return "'" + value.replace("'", "''") + "'"


def sql_num(value) -> str:
    if value is None:
        return "NULL"
    return str(value)


def build() -> str:
    lines: list[str] = []
    add = lines.append

    add("-- ============================================================================")
    add("-- System generowania testow — bank pytan")
    add("-- Etap 3: deterministyczne dane testowe (kazda tabela >= 15 wierszy)")
    add("-- Plik wygenerowany przez tools/generuj_dane.py (seed = 20261227).")
    add("-- Uruchomienie: dotnet run --project tools/SqlRunner -c Release -- --file sql/02_dane.sql")
    add("-- ============================================================================")
    add("")

    # --- UZYTKOWNICY ---
    add("-- 1. UZYTKOWNIK: 15 nauczycieli (ID 1-15) + 20 studentow (ID 16-35)")
    users = []
    for tid in range(1, 16):
        login = f"nauczyciel{tid:02d}"
        email = f"{login}@uczelnia.pl"
        reg = "2025-09-01" if tid <= 10 else "2026-02-15"
        active = 0 if tid == 15 else 1
        users.append((tid, login, email, reg, active))
    for sid in range(1, 21):
        uid = 15 + sid
        login = f"student{sid:02d}"
        email = f"{login}@student.uczelnia.pl"
        reg = "2026-09-15" if sid <= 15 else "2026-10-01"
        active = 0 if sid in (19, 20) else 1
        users.append((uid, login, email, reg, active))
    for uid, login, email, reg, active in users:
        h = "$2a$12$" + hashlib.sha256(f"projekt-db2-demo-{uid}".encode()).hexdigest()[:53]
        add("INSERT INTO UZYTKOWNIK (id_uzytkownika, login, haslo_hash, email, data_rejestracji, czy_aktywny) VALUES "
            f"({uid}, {sql_str(login)}, {sql_str(h)}, {sql_str(email)}, {sql_str(reg)}, {active});")
    add("")

    # --- NAUCZYCIELE ---
    add("-- 2. NAUCZYCIEL (15)")
    titles = ["mgr", "mgr inż.", "dr", "dr hab.", "prof. dr hab."]
    specs = [
        "Bazy danych i systemy informacyjne", "Inżynieria oprogramowania", "Programowanie obiektowe",
        "Algorytmy i struktury danych", "Sieci komputerowe", "Systemy operacyjne", "Matematyka dyskretna",
        "Architektura aplikacji", "Inżynieria wymagań", "Technologie webowe", "Bezpieczeństwo IT",
        "Sztuczna inteligencja", "Testowanie oprogramowania", "Hurtownie danych", "Zarządzanie projektami",
    ]
    for tid in range(1, 16):
        add("INSERT INTO NAUCZYCIEL (id_uzytkownika, tytul, specjalizacja) VALUES "
            f"({tid}, {sql_str(titles[(tid - 1) % len(titles)])}, {sql_str(specs[tid - 1])});")
    add("")

    # --- GRUPY ---
    add("-- 3. GRUPA (15)")
    for gid, (kod, year, sem) in enumerate(GROUPS, start=1):
        add(f"INSERT INTO GRUPA (id_grupy, kod_grupy, rok_akademicki, semestr) VALUES "
            f"({gid}, {sql_str(kod)}, {sql_str(year)}, {sem});")
    add("")

    # --- STUDENCI ---
    add("-- 4. STUDENT (20) — kazdy student w dokladnie jednej grupie")
    student_group: dict[int, int] = {}
    for sid in range(1, 21):
        uid = 15 + sid
        gid = ((sid - 1) % 15) + 1
        student_group[uid] = gid
        nr = f"S{10000 + sid}"
        rok = 1 if GROUPS[gid - 1][2] <= 2 else 2 if GROUPS[gid - 1][2] <= 4 else 3 if GROUPS[gid - 1][2] <= 6 else 4
        add("INSERT INTO STUDENT (id_uzytkownika, id_grupy, nr_albumu, rok_studiow) VALUES "
            f"({uid}, {gid}, {sql_str(nr)}, {rok});")
    add("")

    # --- PRZEDMIOTY ---
    add("-- 5. PRZEDMIOT (15)")
    for subj in SUBJECTS:
        add("INSERT INTO PRZEDMIOT (kod_przedmiotu, nazwa, semestr, ects) VALUES "
            f"({sql_str(subj['kod'])}, {sql_str(subj['nazwa'])}, {subj['semestr']}, {subj['ects']});")
    add("")

    # --- KATEGORIE ---
    add("-- 6. KATEGORIA (35): 2 bazowe na przedmiot + 5 podkategorii (zwiazek unarny)")
    cat_ids: dict[tuple[str, str], int] = {}
    next_cat = 1
    for subj in SUBJECTS:
        kod = subj["kod"]
        for nazwa, kol in [("Podstawy", 1), ("Zadania praktyczne", 2)]:
            cid = next_cat
            next_cat += 1
            cat_ids[(kod, nazwa)] = cid
            add("INSERT INTO KATEGORIA (id_kategorii, kod_przedmiotu, id_nadkategorii, nazwa, kolejnosc) VALUES "
                f"({cid}, {sql_str(kod)}, NULL, {sql_str(nazwa)}, {kol});")
    for subj in SUBJECTS[:5]:
        kod = subj["kod"]
        parent = cat_ids[(kod, "Podstawy")]
        cid = next_cat
        next_cat += 1
        cat_ids[(kod, "Zagadnienia zaawansowane")] = cid
        add("INSERT INTO KATEGORIA (id_kategorii, kod_przedmiotu, id_nadkategorii, nazwa, kolejnosc) VALUES "
            f"({cid}, {sql_str(kod)}, {parent}, {sql_str('Zagadnienia zaawansowane')}, 3);")
    add("")

    # --- TAGI ---
    add("-- 7. TAG (30)")
    tag_ids: dict[str, int] = {}
    for tid, nazwa in enumerate(TAGS, start=1):
        tag_ids[nazwa] = tid
        add(f"INSERT INTO TAG (id_tagu, nazwa) VALUES ({tid}, {sql_str(nazwa)});")
    add("")

    # --- PYTANIA / ODPOWIEDZI / PYTANIE_TAG ---
    add("-- 8. PYTANIE (45: 15 jednokrotnego wyboru, 15 wielokrotnego, 15 otwartych)")
    questions: dict[int, dict] = {}
    answer_rows: list[tuple] = []
    qtag_rows: list[tuple[int, int]] = []
    qid = 0
    aid = 0
    for si, subj in enumerate(SUBJECTS, start=1):
        kod = subj["kod"]
        for qi, (typ, tresc, poziom, punkty, tags, answers) in enumerate(subj["q"]):
            qid += 1
            # Q1 -> Podstawy, Q2 -> Zadania praktyczne, Q3 (otwarte) -> brak kategorii
            if qi == 0:
                cid = cat_ids[(kod, "Podstawy")]
            elif qi == 1:
                cid = cat_ids[(kod, "Zadania praktyczne")]
            else:
                cid = None
            if cid is None:
                cid_sql = "NULL"
            else:
                cid_sql = str(cid)
            add("INSERT INTO PYTANIE (id_pytania, kod_przedmiotu, id_kategorii, tresc, typ, poziom_trudnosci, punktacja) VALUES "
                f"({qid}, {sql_str(kod)}, {cid_sql}, {sql_str(tresc)}, {sql_str(typ)}, {poziom}, {punkty});")
            ans_list = []
            for ai, (txt, correct) in enumerate(answers, start=1):
                aid += 1
                ans_list.append((aid, txt, 1 if correct else 0, ai))
                answer_rows.append((aid, qid, txt, 1 if correct else 0, ai))
            for tag in tags:
                qtag_rows.append((qid, tag_ids[tag]))
            questions[qid] = {
                "id": qid, "subject": kod, "typ": typ, "poziom": poziom, "punkty": punkty,
                "answers": ans_list,
            }
    add("")

    add("-- 9. ODPOWIEDZ (120: po 4 warianty dla 30 pytan zamknietych; pytania otwarte bez wariantow)")
    for a in answer_rows:
        add("INSERT INTO ODPOWIEDZ (id_odpowiedzi, id_pytania, tresc, czy_poprawna, kolejnosc) VALUES "
            f"({a[0]}, {a[1]}, {sql_str(a[2])}, {a[3]}, {a[4]});")
    add("")

    add("-- 10. PYTANIE_TAG (60: po 2 tagi dla kazdego pytania zamknietego)")
    for pid, tid in qtag_rows:
        add(f"INSERT INTO PYTANIE_TAG (id_pytania, id_tagu) VALUES ({pid}, {tid});")
    add("")

    # --- TESTY ---
    add("-- 11. TEST (18: 15 opublikowanych, 3 nieopublikowane; 5 nauczycieli bez testow)")
    for test_id, (kod, nazwa, tid, czas, pub, _) in enumerate(TESTS, start=1):
        add("INSERT INTO TEST (id_testu, id_nauczyciela, kod, nazwa, czas_trwania_min, czy_opublikowany) VALUES "
            f"({test_id}, {tid}, {sql_str(kod)}, {sql_str(nazwa)}, {czas}, {pub});")
    add("")

    add("-- 12. PYTANIE_W_TESCIE (90: po 5 pytan w kazdym tescie)")
    pwt: dict[int, list[dict]] = {}
    for test_id, (_, _, _, _, _, pytania) in enumerate(TESTS, start=1):
        pwt[test_id] = []
        for order, q in enumerate(pytania, start=1):
            info = questions[q]
            t_czas = 300 if order <= 2 else 360 if order <= 4 else 420
            add("INSERT INTO PYTANIE_W_TESCIE (id_testu, id_pytania, kolejnosc, punkty, czas_na_pytanie_s) VALUES "
                f"({test_id}, {q}, {order}, {info['punkty']}, {t_czas});")
            pwt[test_id].append({"q": q, "order": order, "punkty": info["punkty"], "czas": t_czas})
    add("")

    # --- PODEJSCIA I ODPOWIEDZI STUDENTOW ---
    add("-- 13. PODEJSCIE (40) i ODPOWIEDZ_STUDENTA (180)")
    rnd = random.Random(RNG_SEED)
    attempt_counts = {t: (4 if t <= 4 else 3) for t in list(range(1, 12)) + [13]}
    status_plan = {
        3: "ROZPOCZETE", 6: "ROZPOCZETE", 9: "ROZPOCZETE", 11: "ROZPOCZETE",
        4: "PRZERWANE", 8: "PRZERWANE", 10: "PRZERWANE", 13: "PRZERWANE",
    }
    student_pool = list(range(16, 32))  # 16 studentow z podejsciami; ID 32-35 bez podejsc

    def ability(uid: int) -> float:
        gid = student_group[uid]
        base = 0.78 if gid <= 5 else 0.52 if gid <= 10 else 0.30
        return base + (0.03 if uid % 2 == 0 else -0.03)

    attempt_id = 0
    ora_id = 0
    base_day = datetime(2026, 11, 2, 9, 0, 0)
    attempt_rows: list[tuple] = []
    ora_rows: list[tuple] = []

    for test_id in list(range(1, 12)) + [13]:
        cnt = attempt_counts[test_id]
        status_for_test = status_plan.get(test_id)
        # student dla kazdej proby: rotacja po puli, bez powtorki w tym samym tescie
        picks = []
        cursor = (test_id * 3) % len(student_pool)
        while len(picks) < cnt:
            uid = student_pool[cursor % len(student_pool)]
            if uid not in picks:
                picks.append(uid)
            cursor += 1
        for pos, uid in enumerate(picks):
            attempt_id += 1
            status = "ZAKONCZONE"
            if status_for_test and pos == cnt - 1:
                status = status_for_test
            start = base_day + timedelta(days=(test_id - 1) * 2 + pos, hours=pos % 2, minutes=15 * pos)
            test_duration = TESTS[test_id - 1][3]
            ability_val = ability(uid)

            # odpowiedzi: dla ZAKONCZONE 5, ROZPOCZETE 2, PRZERWANE 3
            answered = 5 if status == "ZAKONCZONE" else 2 if status == "ROZPOCZETE" else 3
            total = 0.0
            row_buffer = []
            for idx_q, item in enumerate(pwt[test_id]):
                q = questions[item["q"]]
                if idx_q >= answered:
                    continue
                ora_id += 1
                if q["typ"] == "OTWARTY":
                    if status == "ZAKONCZONE":
                        roll = rnd.random()
                        if roll < ability_val:
                            pts = float(item["punkty"])
                        elif roll < ability_val + 0.30:
                            pts = round(item["punkty"] / 2.0, 2)
                        else:
                            pts = 0.0
                    else:
                        pts = 0.0
                    row_buffer.append((ora_id, attempt_id, q["id"], None, 0, pts, rnd.randint(90, 300)))
                    total += pts
                else:
                    correct = [a for a in q["answers"] if a[2] == 1]
                    wrong = [a for a in q["answers"] if a[2] == 0]
                    p = max(0.08, min(0.94, ability_val - 0.04 * (q["poziom"] - 2)))
                    if rnd.random() < p:
                        chosen = rnd.choice(correct)
                    else:
                        chosen = rnd.choice(wrong)
                    pts = float(item["punkty"]) if chosen[2] == 1 else 0.0
                    row_buffer.append((ora_id, attempt_id, q["id"], chosen[0], 1, pts, rnd.randint(25, 140)))
                    total += pts

            max_points = sum(item["punkty"] for item in pwt[test_id])
            if status == "ZAKONCZONE":
                end = start + timedelta(minutes=rnd.randint(20, min(40, test_duration - 5)))
                wynik = round(total / max_points * 100.0, 2)
                end_sql = sql_str(end.strftime("%Y-%m-%d %H:%M:%S"))
                wynik_sql = sql_num(wynik)
            elif status == "PRZERWANE":
                end = start + timedelta(minutes=rnd.randint(8, min(20, test_duration - 5)))
                end_sql = sql_str(end.strftime("%Y-%m-%d %H:%M:%S"))
                wynik_sql = "NULL"
            else:
                end_sql = "NULL"
                wynik_sql = "NULL"
            attempt_rows.append((
                attempt_id, uid, test_id, start.strftime("%Y-%m-%d %H:%M:%S"), end_sql,
                status, wynik_sql,
            ))
            ora_rows.extend(row_buffer)

    for a in attempt_rows:
        end_part = a[4]
        add("INSERT INTO PODEJSCIE (id_podejscia, id_studenta, id_testu, data_rozpoczecia, data_zakonczenia, status, wynik_procent) VALUES "
            f"({a[0]}, {a[1]}, {a[2]}, {sql_str(a[3])}, {end_part}, {sql_str(a[5])}, {a[6]});")
    add("")
    for r in ora_rows:
        id_odp = "NULL" if r[3] is None else str(r[3])
        add("INSERT INTO ODPOWIEDZ_STUDENTA (id_odp_studenta, id_podejscia, id_pytania, id_odpowiedzi, czy_zaznaczona, punkty_uzyskane, czas_odpowiedzi_s) VALUES "
            f"({r[0]}, {r[1]}, {r[2]}, {id_odp}, {r[4]}, {sql_num(r[5])}, {r[6]});")
    add("")

    # --- restart licznikow identity ---
    add("-- 14. Restart licznikow identity, aby kolejne wstawiane wiersze nie kolidowaly z danymi demo")
    restarts = [
        ("UZYTKOWNIK", "id_uzytkownika", len(users) + 1),
        ("GRUPA", "id_grupy", len(GROUPS) + 1),
        ("KATEGORIA", "id_kategorii", next_cat),
        ("TAG", "id_tagu", len(TAGS) + 1),
        ("PYTANIE", "id_pytania", qid + 1),
        ("ODPOWIEDZ", "id_odpowiedzi", aid + 1),
        ("TEST", "id_testu", len(TESTS) + 1),
        ("PODEJSCIE", "id_podejscia", attempt_id + 1),
        ("ODPOWIEDZ_STUDENTA", "id_odp_studenta", ora_id + 1),
    ]
    for table, column, value in restarts:
        add(f"ALTER TABLE {table} ALTER COLUMN {column} RESTART WITH {value};")
    add("")

    return "\n".join(lines) + "\n"


if __name__ == "__main__":
    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    content = build()
    with open(OUT, "w", encoding="utf-8", newline="\n") as fh:
        fh.write(content)
    print("Zapisano:", OUT)
    print("Rozmiar:", len(content), "znakow")
    print("Wiersze INSERT:", content.count("INSERT INTO"))
