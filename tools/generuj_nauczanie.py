# -*- coding: utf-8 -*-
"""Generuje NAUKA.docx i NAUKA.pdf na podstawie NAUKA.md (pomocnik do obrony)."""
from __future__ import annotations

import os
import sys
import time

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import generuj_dokumentacje as gd  # noqa: E402

ROOT = gd.ROOT
MD_PATH = os.path.join(ROOT, "NAUKA.md")
DOCX_PATH = os.path.join(ROOT, "NAUKA.docx")
PDF_PATH = os.path.join(ROOT, "NAUKA.pdf")

TITLE_CONFIG = {
    "main_title": "NAUKA DO OBRONY\nSystem generowania testów\n(IBM DB2)",
    "subtitle": "Ściąga do nauki przed obroną projektu:\nmodel danych, SQL, procedury, wyzwalacze, aplikacja i raporty",
    "meta": [
        "Autor projektu: Adam Ojrzanowski",
        "Dokument pomocniczy do DOKUMENTACJA_PROJEKTOWA.pdf",
        "Wersja 1.0  ·  27 grudnia 2026",
        "Repozytorium: https://github.com/adamojrzanowski/Projekt-BazyDanych-BazaTest-w",
    ],
    "footer": "NAUKA DO OBRONY — System generowania testów (IBM DB2)",
}


def main() -> int:
    start = time.time()
    markdown = gd.read_text("NAUKA.md")
    print("1/3 Budowanie NAUKA.docx...")
    gd.build_docx(markdown, DOCX_PATH, TITLE_CONFIG, include_toc=False)
    print(f"    {os.path.getsize(DOCX_PATH)} B")
    print("2/3 Eksport NAUKA.docx -> NAUKA.pdf...")
    gd.convert_docx_to_pdf(DOCX_PATH, PDF_PATH, update_toc=False)
    print(f"    {os.path.getsize(PDF_PATH)} B")
    print("3/3 Weryfikacja...")
    gd.verify_outputs(
        pdf_path=PDF_PATH,
        summary_path=os.path.join("docs", "generated", "nauka_podsumowanie.txt"),
        md_path=MD_PATH,
        docx_path=DOCX_PATH,
        checks=["Winda", "SP_DODAJ_PYTANIE", "SP_ZAKONCZ_PODEJSCIE", "75210", "Karta testu", "FastReport"],
    )
    print(f"Gotowe w {time.time() - start:.1f} s.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
