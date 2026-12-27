# -*- coding: utf-8 -*-
"""Buduje koncowa paczke ZIP z dokumentacja, SQL, kodem, raportami i zrzutami.

Wynik: dist/SystemGenerowaniaTestow_v1.0.zip
Uruchomienie: python -X utf8 tools/zbuduj_paczke.py
"""
from __future__ import annotations

import hashlib
import os
import sys
import zipfile

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DIST = os.path.join(ROOT, "dist")
ZIP_PATH = os.path.join(DIST, "SystemGenerowaniaTestow_v1.0.zip")

INCLUDE_FILES = [
    "README.md",
    "PLAN.md",
    "DOKUMENTACJA.md",
    "DOKUMENTACJA.docx",
    "DOKUMENTACJA.pdf",
    "DOKUMENTACJA_PROJEKTOWA.md",
    "DOKUMENTACJA_PROJEKTOWA.docx",
    "DOKUMENTACJA_PROJEKTOWA.pdf",
    "NAUKA.md",
    "NAUKA.docx",
    "NAUKA.pdf",
    "założenia.txt",
]
INCLUDE_DIRS = ["sql", "aplikacja", "raporty", "diagramy", "docs", "tests", "tools"]

EXCLUDE_DIR_NAMES = {".git", ".vs", ".idea", "bin", "obj", "__pycache__", ".tools", "node_modules", "dist"}
EXCLUDE_REL_FILES = {
    "docs/generated/ui_01_baza_pytan.png",
    "docs/generated/ui_02_testy.png",
    "docs/generated/ui_03_dodaj_pytanie.png",
    "docs/generated/ui_04_dodaj_test.png",
    "docs/generated/ui_05_raporty.png",
    "docs/generated/ui_06_raporty_wyniki.png",
}

REQUIRED_IN_ZIP = [
    "README.md",
    "PLAN.md",
    "DOKUMENTACJA.pdf",
    "DOKUMENTACJA.docx",
    "DOKUMENTACJA.md",
    "DOKUMENTACJA_PROJEKTOWA.pdf",
    "DOKUMENTACJA_PROJEKTOWA.docx",
    "DOKUMENTACJA_PROJEKTOWA.md",
    "NAUKA.pdf",
    "NAUKA.docx",
    "NAUKA.md",
    "sql/01_schemat.sql",
    "sql/02_dane.sql",
    "sql/03_sekwencje_dodawanie.sql",
    "sql/04_sekwencje_modyfikacje_usuwanie.sql",
    "sql/05_zapytania.sql",
    "sql/06_procedury.sql",
    "sql/07_wyzwalacze.sql",
    "sql/08_demo_4b.sql",
    "aplikacja/src/SystemGenerowaniaTestow/SystemGenerowaniaTestow.csproj",
    "aplikacja/src/SystemGenerowaniaTestow/MainForm.cs",
    "aplikacja/src/SystemGenerowaniaTestow/RaportService.cs",
    "raporty/przyklady/01_katalog_BD1_wszystkie.pdf",
    "raporty/przyklady/02_kategorie_BD1_poziom1.pdf",
    "raporty/przyklady/03_wyniki_SQL-01_wszystkie_grupy.pdf",
    "raporty/przyklady/04_karta_SQL-01_wszystkie.pdf",
    "docs/screenshots/01_baza_pytan.png",
    "docs/screenshots/06_raporty_wyniki.png",
    "tests/run_all.ps1",
    "diagramy/04_model_relacyjny.drawio",
]


def iter_files():
    for rel in INCLUDE_FILES:
        full = os.path.join(ROOT, rel)
        if not os.path.isfile(full):
            raise FileNotFoundError(f"Brak wymaganego pliku: {rel}")
        yield rel, full
    for dirname in INCLUDE_DIRS:
        base = os.path.join(ROOT, dirname)
        for current, dirs, files in os.walk(base):
            dirs[:] = sorted(d for d in dirs if d not in EXCLUDE_DIR_NAMES)
            for name in sorted(files):
                full = os.path.join(current, name)
                rel = os.path.relpath(full, ROOT).replace(os.sep, "/")
                if rel in EXCLUDE_REL_FILES:
                    continue
                yield rel, full


def main() -> int:
    os.makedirs(DIST, exist_ok=True)
    if os.path.exists(ZIP_PATH):
        os.remove(ZIP_PATH)

    count = 0
    with zipfile.ZipFile(ZIP_PATH, "w", compression=zipfile.ZIP_DEFLATED, compresslevel=9) as zf:
        for rel, full in iter_files():
            zf.write(full, rel)
            count += 1

    with zipfile.ZipFile(ZIP_PATH, "r") as zf:
        names = zf.namelist()
        bad = zf.testzip()
        if bad is not None:
            print("Uszkodzony wpis w ZIP:", bad, file=sys.stderr)
            return 1
        missing = [r for r in REQUIRED_IN_ZIP if r not in names]
        forbidden = [
            n for n in names
            if any(part in EXCLUDE_DIR_NAMES for part in n.split("/")[:-1])
        ]
        if missing:
            print("BRAK WYMAGANYCH PLIKOW W ZIP:", missing, file=sys.stderr)
            return 1
        if forbidden:
            print("ZABRONIONE SCIEZKI W ZIP:", forbidden[:10], file=sys.stderr)
            return 1

        print(f"Zapisano: {ZIP_PATH}")
        print(f"Plikow: {len(names)}, rozmiar ZIP: {os.path.getsize(ZIP_PATH):,} B".replace(",", " "))
        print("Wymagane pliki: OK")
        print("Brak bin/obj/.git: OK")

    sha = hashlib.sha256(open(ZIP_PATH, "rb").read()).hexdigest()
    with open(ZIP_PATH + ".sha256", "w", encoding="ascii", newline="\n") as fh:
        fh.write(f"{sha}  {os.path.basename(ZIP_PATH)}\n")
    print("SHA-256:", sha)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
