# -*- coding: utf-8 -*-
"""Generuje profesjonalna dokumentacje projektowa dla prowadzacego.

Wejscie:  docs/zrodla/dokumentacja_projektowa.md + docs/generated/* + diagramy/ + docs/screenshots/ + raporty/przyklady/
Wynik:    DOKUMENTACJA_PROJEKTOWA.md, DOKUMENTACJA_PROJEKTOWA.docx, DOKUMENTACJA_PROJEKTOWA.pdf
Uruchomienie: python -X utf8 tools/generuj_dokumentacje_profesjonalna.py
"""
from __future__ import annotations

import os
import re
import sys
import time

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import generuj_dokumentacje as gd  # noqa: E402

ROOT = gd.ROOT
MD_PATH = os.path.join(ROOT, "DOKUMENTACJA_PROJEKTOWA.md")
DOCX_PATH = os.path.join(ROOT, "DOKUMENTACJA_PROJEKTOWA.docx")
PDF_PATH = os.path.join(ROOT, "DOKUMENTACJA_PROJEKTOWA.pdf")

TITLE_CONFIG = {
    "main_title": "Dokumentacja projektowa\nSystem generowania testów\n— bank pytań do kilku przedmiotów",
    "subtitle": "Projekt zaliczeniowy z przedmiotu Podstawy baz danych\nInformatyka Stosowana — studia stacjonarne",
    "meta": [
        "Autor: Adam Ojrzanowski",
        "Nr albumu: …………………………      Grupa: …………………………",
        "Prowadzący: ………………………………………………",
        "Rok akademicki: 2026/2027",
        "Technologie: IBM DB2 12.1  ·  C# / .NET 10  ·  FastReport Open Source  ·  OxyPlot",
        "Wersja 1.0  ·  27 grudnia 2026",
        "Repozytorium: https://github.com/adamojrzanowski/Projekt-BazyDanych-BazaTest-w",
    ],
    "footer": "Dokumentacja projektowa — System generowania testów (IBM DB2)",
}


def build_markdown() -> str:
    template = gd.read_text(os.path.join("docs", "zrodla", "dokumentacja_projektowa.md"))
    template = template.replace(
        "{{TABELE_PODSUMOWANIE}}",
        gd.read_text(os.path.join("docs", "generated", "tabele_podsumowanie.md")).rstrip(),
    )
    template = template.replace(
        "{{TABELE_WSZYSTKIE}}",
        gd.read_text(os.path.join("docs", "generated", "tabele_wszystkie.md")).rstrip(),
    )
    template = re.sub(
        r"\{\{CODE:([^}]+)\}\}",
        lambda m: gd.fenced(gd.read_text(m.group(1).strip()), "sql").rstrip(),
        template,
    )
    template = re.sub(
        r"\{\{TEXT:([^}]+)\}\}",
        lambda m: gd.fenced(gd.read_text(m.group(1).strip()), "text").rstrip(),
        template,
    )
    full = template.strip() + "\n"
    with open(MD_PATH, "w", encoding="utf-8", newline="\n") as fh:
        fh.write(full)
    return full


def main() -> int:
    start = time.time()
    print("1/4 Budowanie DOKUMENTACJA_PROJEKTOWA.md...")
    markdown = build_markdown()
    print(f"    {len(markdown)} znakow, {len(markdown.splitlines())} linii")
    print("2/4 Budowanie DOKUMENTACJA_PROJEKTOWA.docx (strona tytulowa + spis tresci)...")
    gd.build_docx(markdown, DOCX_PATH, TITLE_CONFIG, include_toc=True)
    print(f"    {os.path.getsize(DOCX_PATH)} B")
    print("3/4 Eksport DOCX -> PDF przez Microsoft Word (aktualizacja spisu tresci)...")
    gd.convert_docx_to_pdf(DOCX_PATH, PDF_PATH, update_toc=True)
    print(f"    {os.path.getsize(PDF_PATH)} B")
    print("4/4 Weryfikacja PDF...")
    gd.verify_outputs(
        pdf_path=PDF_PATH,
        summary_path=os.path.join("docs", "generated", "dokumentacja_projektowa_podsumowanie.txt"),
        md_path=MD_PATH,
        docx_path=DOCX_PATH,
        extra_checks=["Spis treści", "Dokumentacja projektowa", "Adam Ojrzanowski", "DODAJ_PYTANIE"],
    )
    print(f"Gotowe w {time.time() - start:.1f} s.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
