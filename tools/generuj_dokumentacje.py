# -*- coding: utf-8 -*-
"""Buduje pelna dokumentacje: DOKUMENTACJA.md -> DOCUMENTACJA.docx -> DOCUMENTACJA.pdf.

Wejscie:
  docs/zrodla/DOKUMENTACJA_etap1.md  (oryginalna dokumentacja etapu 1)
  docs/zrodla/etapy2_6.md            (rozdzialy 14-23 i dodatki A-E z placeholderami)
  docs/generated/*                   (wyniki testow, tabele, raporty)
  diagramy/, docs/screenshots/, raporty/przyklady/podglady/ (obrazy)

Uruchomienie:
  python -X utf8 tools/generuj_dokumentacje.py
"""
from __future__ import annotations

import os
import re
import sys
import time

from docx import Document
from docx.enum.section import WD_ORIENT, WD_SECTION
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Cm, Pt, RGBColor
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
MD_PATH = os.path.join(ROOT, "DOKUMENTACJA.md")
DOCX_PATH = os.path.join(ROOT, "DOKUMENTACJA.docx")
PDF_PATH = os.path.join(ROOT, "DOKUMENTACJA.pdf")

NAVY = RGBColor(0x1E, 0x3A, 0x5F)
SLATE = RGBColor(0x47, 0x55, 0x69)
DARK = RGBColor(0x0F, 0x17, 0x2A)
GRID_HEX = "BEC8D7"
HEADER_HEX = "1E3A5F"
ALT_HEX = "F5F7FA"
CODE_HEX = "F3F4F6"


def read_text(rel_path: str) -> str:
    with open(os.path.join(ROOT, rel_path), "r", encoding="utf-8") as fh:
        return fh.read().lstrip("\ufeff").replace("\r\n", "\n")


def fenced(text: str, lang: str) -> str:
    body = text.replace("\r\n", "\n").replace("\r", "\n").rstrip()
    return f"```{lang}\n{body}\n```\n"


def build_markdown() -> str:
    part1 = read_text(os.path.join("docs", "zrodla", "DOKUMENTACJA_etap1.md")).rstrip() + "\n"
    template = read_text(os.path.join("docs", "zrodla", "etapy2_6.md"))

    template = template.replace(
        "{{TABELE_PODSUMOWANIE}}",
        read_text(os.path.join("docs", "generated", "tabele_podsumowanie.md")).rstrip(),
    )
    template = template.replace(
        "{{TABELE_WSZYSTKIE}}",
        read_text(os.path.join("docs", "generated", "tabele_wszystkie.md")).rstrip(),
    )
    template = re.sub(
        r"\{\{CODE:([^}]+)\}\}",
        lambda m: fenced(read_text(m.group(1).strip()), "sql").rstrip(),
        template,
    )
    template = re.sub(
        r"\{\{TEXT:([^}]+)\}\}",
        lambda m: fenced(read_text(m.group(1).strip()), "text").rstrip(),
        template,
    )

    full = part1 + "\n" + template.strip() + "\n"
    with open(MD_PATH, "w", encoding="utf-8", newline="\n") as fh:
        fh.write(full)
    return full


# ---------------------------------------------------------------------------
# Markdown -> DOCX
# ---------------------------------------------------------------------------
INLINE_TOKEN = re.compile(r"(\*\*.+?\*\*|`[^`]+`|\[[^\]]+\]\([^)]+\))")


def clean_inline(text: str) -> str:
    text = text.replace("<br>", " ").replace("<br/>", " ")
    text = re.sub(r"\[([^\]]+)\]\(([^)]+)\)", r"\1", text)
    text = text.replace("**", "").replace("`", "")
    return text


def add_inline(paragraph, text: str, size_pt: float | None = None, color: RGBColor | None = None, bold: bool = False):
    for token in INLINE_TOKEN.split(text):
        if not token:
            continue
        if token.startswith("**") and token.endswith("**") and len(token) > 4:
            run = paragraph.add_run(token[2:-2])
            run.bold = True
        elif token.startswith("`") and token.endswith("`") and len(token) > 2:
            run = paragraph.add_run(token[1:-1])
            run.font.name = "Consolas"
            run._element.rPr.rFonts.set(qn("w:eastAsia"), "Consolas")
            if size_pt is not None:
                run.font.size = Pt(max(size_pt - 1, 6))
            else:
                run.font.size = Pt(8.5)
            run.font.color.rgb = RGBColor(0x1D, 0x4E, 0xD8)
        elif token.startswith("[") and "](" in token and token.endswith(")"):
            m = re.match(r"\[([^\]]+)\]\(([^)]+)\)", token)
            run = paragraph.add_run(f"{m.group(1)} ({m.group(2)})" if m else token)
        else:
            run = paragraph.add_run(token)
        if bold and not token.startswith("**"):
            run.bold = True
        if size_pt is not None and not (token.startswith("`") and token.endswith("`")):
            run.font.size = Pt(size_pt)
        if color is not None and not (token.startswith("`") and token.endswith("`")):
            run.font.color.rgb = color


def shade_cell(cell, fill_hex: str):
    tc_pr = cell._tc.get_or_add_tcPr()
    shd = OxmlElement("w:shd")
    shd.set(qn("w:val"), "clear")
    shd.set(qn("w:color"), "auto")
    shd.set(qn("w:fill"), fill_hex)
    tc_pr.append(shd)


def set_cell_margins(cell, top=20, start=40, bottom=20, end=40):
    tc = cell._tc
    tc_pr = tc.get_or_add_tcPr()
    tc_mar = OxmlElement("w:tcMar")
    for tag, value in (("top", top), ("start", start), ("bottom", bottom), ("end", end)):
        node = OxmlElement(f"w:{tag}")
        node.set(qn("w:w"), str(value))
        node.set(qn("w:type"), "dxa")
        tc_mar.append(node)
    tc_pr.append(tc_mar)


def set_repeat_table_header(row):
    tr_pr = row._tr.get_or_add_trPr()
    tbl_header = OxmlElement("w:tblHeader")
    tbl_header.set(qn("w:val"), "true")
    tr_pr.append(tbl_header)


def set_row_cant_split(row):
    tr_pr = row._tr.get_or_add_trPr()
    cant = OxmlElement("w:cantSplit")
    cant.set(qn("w:val"), "true")
    tr_pr.append(cant)


def set_paragraph_shading(paragraph, fill_hex: str):
    p_pr = paragraph._p.get_or_add_pPr()
    shd = OxmlElement("w:shd")
    shd.set(qn("w:val"), "clear")
    shd.set(qn("w:color"), "auto")
    shd.set(qn("w:fill"), fill_hex)
    p_pr.append(shd)


def set_paragraph_border(paragraph, color_hex: str = "D1D5DB"):
    p_pr = paragraph._p.get_or_add_pPr()
    borders = OxmlElement("w:pBdr")
    for edge in ("top", "left", "bottom", "right"):
        el = OxmlElement(f"w:{edge}")
        el.set(qn("w:val"), "single")
        el.set(qn("w:sz"), "4")
        el.set(qn("w:space"), "4")
        el.set(qn("w:color"), color_hex)
        borders.append(el)
    p_pr.append(borders)


def add_code_block(doc, text: str, language: str = "text"):
    lines = text.replace("\r\n", "\n").replace("\r", "\n").split("\n")
    # Word ma ograniczenia na dlugosc akapitu; dzielimy bardzo duze bloki na czesci
    chunks: list[list[str]] = []
    current: list[str] = []
    current_len = 0
    max_lines = 220
    max_chars = 18000
    for line in lines:
        if len(current) >= max_lines or current_len + len(line) + 1 > max_chars:
            chunks.append(current)
            current = []
            current_len = 0
        current.append(line)
        current_len += len(line) + 1
    if current:
        chunks.append(current)
    for ci, chunk in enumerate(chunks):
        p = doc.add_paragraph()
        p.paragraph_format.space_before = Pt(2)
        p.paragraph_format.space_after = Pt(4 if ci == len(chunks) - 1 else 0)
        p.paragraph_format.left_indent = Cm(0.15)
        p.paragraph_format.right_indent = Cm(0.1)
        p.paragraph_format.line_spacing = 1.0
        p.paragraph_format.keep_together = False
        set_paragraph_shading(p, CODE_HEX)
        set_paragraph_border(p)
        for li, line in enumerate(chunk):
            if li > 0:
                p.add_run().add_break()
            run = p.add_run(line if line else " ")
            run.font.name = "Consolas"
            run._element.rPr.rFonts.set(qn("w:eastAsia"), "Consolas")
            run.font.size = Pt(7.2)
            run.font.color.rgb = RGBColor(0x11, 0x18, 0x27)


def split_table_row(line: str) -> list[str]:
    s = line.strip()
    if s.startswith("|"):
        s = s[1:]
    if s.endswith("|") and not s.endswith("\\|"):
        s = s[:-1]
    # podzial po | z pominieciem \|
    cells: list[str] = []
    cur = []
    i = 0
    while i < len(s):
        ch = s[i]
        if ch == "\\" and i + 1 < len(s) and s[i + 1] == "|":
            cur.append("|")
            i += 2
            continue
        if ch == "|":
            cells.append("".join(cur).strip())
            cur = []
        else:
            cur.append(ch)
        i += 1
    cells.append("".join(cur).strip())
    return cells


def is_table_separator(line: str) -> bool:
    s = line.strip()
    if "|" not in s or "-" not in s:
        return False
    cells = split_table_row(s)
    return len(cells) > 0 and all(re.fullmatch(r":?-{2,}:?", c.strip()) for c in cells)


def add_table(doc, rows_md: list[list[str]]):
    if not rows_md:
        return
    ncols = max(len(r) for r in rows_md)
    if ncols == 0:
        return
    for r in rows_md:
        if len(r) < ncols:
            r.extend([""] * (ncols - len(r)))
        elif len(r) > ncols:
            r[ncols - 1] = " | ".join(r[ncols - 1 :])
            del r[ncols:]
    if ncols <= 2:
        fsize = 8.4
    elif ncols <= 4:
        fsize = 8.0
    elif ncols <= 6:
        fsize = 7.2
    elif ncols <= 8:
        fsize = 6.3
    else:
        fsize = 5.7

    table = doc.add_table(rows=len(rows_md), cols=ncols)
    table.style = "Table Grid"
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    table.autofit = True

    for ri, row in enumerate(rows_md):
        table_row = table.rows[ri]
        set_row_cant_split(table_row)
        if ri == 0:
            set_repeat_table_header(table_row)
        for ci, val in enumerate(row):
            cell = table.cell(ri, ci)
            set_cell_margins(cell)
            p = cell.paragraphs[0]
            p.paragraph_format.space_before = Pt(0)
            p.paragraph_format.space_after = Pt(0)
            p.paragraph_format.line_spacing = 1.0
            if ri == 0:
                shade_cell(cell, HEADER_HEX)
                run = p.add_run(clean_inline(val))
                run.bold = True
                run.font.size = Pt(fsize)
                run.font.color.rgb = RGBColor(0xFF, 0xFF, 0xFF)
            else:
                if ri % 2 == 0:
                    shade_cell(cell, ALT_HEX)
                add_inline(p, val, size_pt=fsize, color=DARK)
    doc.add_paragraph().paragraph_format.space_after = Pt(2)


def add_footer(section, title_text: str):
    footer = section.footer
    p = footer.paragraphs[0]
    p.alignment = WD_ALIGN_PARAGRAPH.LEFT
    r = p.add_run(title_text + "   |   Strona ")
    r.font.size = Pt(7.5)
    r.font.color.rgb = SLATE
    fld_begin = OxmlElement("w:fldChar")
    fld_begin.set(qn("w:fldCharType"), "begin")
    instr = OxmlElement("w:instrText")
    instr.set(qn("xml:space"), "preserve")
    instr.text = " PAGE "
    fld_end = OxmlElement("w:fldChar")
    fld_end.set(qn("w:fldCharType"), "end")
    r2 = p.add_run()
    r2.font.size = Pt(7.5)
    r2.font.color.rgb = SLATE
    r2._r.append(fld_begin)
    r2._r.append(instr)
    r2._r.append(fld_end)


def configure_styles(doc):
    styles = doc.styles
    normal = styles["Normal"]
    normal.font.name = "Calibri"
    normal._element.rPr.rFonts.set(qn("w:eastAsia"), "Calibri")
    normal.font.size = Pt(9.6)
    normal.paragraph_format.space_after = Pt(4)
    normal.paragraph_format.line_spacing = 1.08

    for name, size, color, before, after in [
        ("Heading 1", 19, NAVY, 0, 10),
        ("Heading 2", 14, NAVY, 12, 6),
        ("Heading 3", 11.5, NAVY, 9, 4),
        ("Heading 4", 10.2, SLATE, 6, 3),
    ]:
        st = styles[name]
        st.font.name = "Calibri"
        st._element.rPr.rFonts.set(qn("w:eastAsia"), "Calibri")
        st.font.size = Pt(size)
        st.font.bold = True
        st.font.color.rgb = color
        st.paragraph_format.space_before = Pt(before)
        st.paragraph_format.space_after = Pt(after)
        st.paragraph_format.keep_with_next = True

    for lname in ("List Bullet", "List Bullet 2", "List Number"):
        if lname in styles:
            st = styles[lname]
            st.font.name = "Calibri"
            st.font.size = Pt(9.6)
            st.paragraph_format.space_after = Pt(2)


def add_toc_field(doc):
    p = doc.add_paragraph()
    run = p.add_run()
    fld_begin = OxmlElement("w:fldChar")
    fld_begin.set(qn("w:fldCharType"), "begin")
    instr = OxmlElement("w:instrText")
    instr.set(qn("xml:space"), "preserve")
    instr.text = ' TOC \\o "1-3" \\h \\z \\u '
    fld_sep = OxmlElement("w:fldChar")
    fld_sep.set(qn("w:fldCharType"), "separate")
    fld_end = OxmlElement("w:fldChar")
    fld_end.set(qn("w:fldCharType"), "end")
    run._r.append(fld_begin)
    run._r.append(instr)
    run._r.append(fld_sep)
    placeholder = p.add_run("Spis treści zostanie zaktualizowany automatycznie podczas otwarcia dokumentu.")
    placeholder.font.color.rgb = SLATE
    placeholder.font.size = Pt(9)
    p.add_run()._r.append(fld_end)


def build_docx(
    markdown: str,
    docx_path: str = DOCX_PATH,
    title_config: dict | None = None,
    include_toc: bool = False,
):
    if title_config is None:
        title_config = {
            "main_title": "System generowania testów\n— bank pytań do kilku przedmiotów",
            "subtitle": "Pełna dokumentacja projektowa — IBM DB2 12.1, SQL, aplikacja C# WinForms, raporty FastReport + OxyPlot",
            "meta": [
                "Przedmiot: Podstawy baz danych — projekt (Informatyka Stosowana, stacjonarne)",
                "System bazodanowy: IBM DB2 12.1 (baza BANKTEST, instancja DB2)",
                "Aplikacja: C# / .NET 10 / WinForms + FastReport Open Source + OxyPlot",
                "Repozytorium: https://github.com/adamojrzanowski/Projekt-BazyDanych-BazaTest-w",
                "Wersja: 1.0.0   |   Data: 2026-12-27",
            ],
            "footer": "Dokumentacja projektu — System generowania testów (IBM DB2)",
        }

    doc = Document()
    configure_styles(doc)

    section = doc.sections[0]
    section.orientation = WD_ORIENT.PORTRAIT
    section.page_width = Cm(21.0)
    section.page_height = Cm(29.7)
    section.left_margin = Cm(1.9)
    section.right_margin = Cm(1.9)
    section.top_margin = Cm(1.7)
    section.bottom_margin = Cm(1.6)
    section.different_first_page_header_footer = True
    add_footer(section, title_config.get("footer", "Dokumentacja projektu"))

    # Strona tytulowa
    for _ in range(4):
        doc.add_paragraph()
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = p.add_run(title_config["main_title"])
    r.bold = True
    r.font.size = Pt(26)
    r.font.color.rgb = NAVY
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = p.add_run(title_config["subtitle"])
    r.font.size = Pt(12.5)
    r.font.color.rgb = SLATE
    for _ in range(2):
        doc.add_paragraph()
    for text in title_config["meta"]:
        p = doc.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        r = p.add_run(text)
        r.font.size = Pt(10.5)
        r.font.color.rgb = SLATE
    doc.add_page_break()

    if include_toc:
        p_toc_title = doc.add_paragraph()
        p_toc_title.paragraph_format.space_after = Pt(12)
        r_toc_title = p_toc_title.add_run("Spis treści")
        r_toc_title.bold = True
        r_toc_title.font.size = Pt(19)
        r_toc_title.font.color.rgb = NAVY
        add_toc_field(doc)
        doc.add_page_break()

    landscape = False
    lines = markdown.replace("\r\n", "\n").replace("\r", "\n").split("\n")
    n = len(lines)
    i = 0
    number_counter = 0

    def available_width_cm() -> float:
        return 25.7 if landscape else 17.2

    while i < n:
        line = lines[i]
        stripped = line.strip()

        if not stripped:
            i += 1
            continue

        # Licznik listy numerowanej jest resetowany przy kazdym bloku, ktory nie jest
        # elementem listy numerowanej (aby kazda lista zaczynala sie od 1).
        if not re.match(r"^\s*\d+\.\s+", line):
            number_counter = 0

        if stripped == "<!-- LANDSCAPE -->":
            if not landscape:
                new_sec = doc.add_section(WD_SECTION.NEW_PAGE)
                new_sec.orientation = WD_ORIENT.LANDSCAPE
                new_sec.page_width = Cm(29.7)
                new_sec.page_height = Cm(21.0)
                new_sec.left_margin = Cm(1.5)
                new_sec.right_margin = Cm(1.5)
                new_sec.top_margin = Cm(1.4)
                new_sec.bottom_margin = Cm(1.3)
                landscape = True
            i += 1
            continue

        # Blok kodu
        if stripped.startswith("```"):
            fence = stripped[: len(stripped) - len(stripped.lstrip("`"))]
            language = stripped[len(fence) :].strip()
            i += 1
            code_lines: list[str] = []
            while i < n and not lines[i].strip().startswith(fence):
                code_lines.append(lines[i])
                i += 1
            if i < n:
                i += 1
            add_code_block(doc, "\n".join(code_lines), language)
            continue

        # Naglowki
        m = re.match(r"^(#{1,4})\s+(.*)$", line)
        if m:
            level = len(m.group(1))
            text = clean_inline(m.group(2).strip())
            if level == 2 and text.startswith("Dodatek"):
                doc.add_page_break()
            h = doc.add_heading(level=level)
            run = h.add_run(text)
            if level == 1:
                run.font.color.rgb = NAVY
            i += 1
            continue

        # Obraz
        m = re.match(r"^!\[(.*?)\]\((.*?)\)\s*$", stripped)
        if m:
            caption, rel_path = m.group(1), m.group(2)
            img_path = os.path.join(ROOT, rel_path.replace("/", os.sep))
            if os.path.exists(img_path):
                try:
                    with Image.open(img_path) as im:
                        w_px, h_px = im.size
                    width_cm = available_width_cm()
                    height_cm = width_cm * h_px / max(w_px, 1)
                    max_h = 20.5 if not landscape else 15.5
                    if height_cm > max_h:
                        width_cm = width_cm * max_h / height_cm
                    p = doc.add_paragraph()
                    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
                    p.paragraph_format.space_before = Pt(4)
                    p.paragraph_format.space_after = Pt(2)
                    p.add_run().add_picture(img_path, width=Cm(width_cm))
                    if caption:
                        cp = doc.add_paragraph()
                        cp.alignment = WD_ALIGN_PARAGRAPH.CENTER
                        cp.paragraph_format.space_after = Pt(8)
                        cr = cp.add_run(caption)
                        cr.italic = True
                        cr.font.size = Pt(8.2)
                        cr.font.color.rgb = SLATE
                except Exception as ex:
                    p = doc.add_paragraph(f"[Nie udało się osadzić obrazu {rel_path}: {ex}]")
            else:
                doc.add_paragraph(f"[Brak obrazu: {rel_path}]")
            i += 1
            continue

        # Tabela
        if stripped.startswith("|") and i + 1 < n and is_table_separator(lines[i + 1]):
            rows_md: list[list[str]] = [split_table_row(lines[i])]
            i += 2
            while i < n and lines[i].strip().startswith("|"):
                rows_md.append(split_table_row(lines[i]))
                i += 1
            add_table(doc, rows_md)
            continue

        # Linia pozioma
        if stripped == "---":
            i += 1
            continue

        # Cytat
        if stripped.startswith(">"):
            parts = []
            while i < n and lines[i].strip().startswith(">"):
                parts.append(lines[i].strip().lstrip(">").strip())
                i += 1
            p = doc.add_paragraph()
            p.paragraph_format.left_indent = Cm(0.5)
            p.paragraph_format.space_after = Pt(5)
            r = p.add_run(" ".join(x for x in parts if x))
            r.italic = True
            r.font.size = Pt(9.2)
            r.font.color.rgb = SLATE
            continue

        # Lista punktowana / numerowana
        lm = re.match(r"^(\s*)([-*]|\d+\.)\s+(.*)$", line)
        if lm:
            indent = len(lm.group(1))
            marker = lm.group(2)
            item_text = lm.group(3).strip()
            i += 1
            # kontynuacja wcieta, ale nie nowy punkt
            while i < n and lines[i].strip() and lines[i].startswith("  ") and not re.match(r"^\s*([-*]|\d+\.)\s+", lines[i]) and not lines[i].strip().startswith(("|", "```", "#", "![")):
                item_text += " " + lines[i].strip()
                i += 1
            if marker[0].isdigit():
                # Reczne numerowanie z licznikiem resetowanym dla kazdej listy
                number_counter += 1
                p = doc.add_paragraph()
                p.paragraph_format.left_indent = Cm(0.55 + (0.45 if indent >= 2 else 0.0))
                p.paragraph_format.first_line_indent = Cm(-0.5)
                p.paragraph_format.space_after = Pt(2)
                nr = p.add_run(f"{number_counter}. ")
                nr.bold = True
                nr.font.color.rgb = NAVY
                add_inline(p, item_text)
            else:
                style_name = "List Bullet 2" if indent >= 2 else "List Bullet"
                try:
                    p = doc.add_paragraph(style=style_name)
                except KeyError:
                    p = doc.add_paragraph(style="List Bullet")
                add_inline(p, item_text)
            continue

        # Zwykly akapit (zbieraj kolejne linie do bloku)
        parts = [stripped]
        i += 1
        while i < n:
            nxt = lines[i]
            ns = nxt.strip()
            if not ns:
                break
            if ns.startswith(("#", "```", "|", "![", ">")) or ns == "---" or re.match(r"^([-*]|\d+\.)\s+", ns):
                break
            if lines[i].startswith("  "):
                parts.append(ns)
                i += 1
                continue
            parts.append(ns)
            i += 1
        text = " ".join(parts)
        p = doc.add_paragraph()
        add_inline(p, text)

    doc.save(docx_path)
    return len(lines)


def convert_docx_to_pdf(docx_path: str = DOCX_PATH, pdf_path: str = PDF_PATH, update_toc: bool = False):
    import pythoncom
    import win32com.client

    pythoncom.CoInitialize()
    word = None
    try:
        word = win32com.client.DispatchEx("Word.Application")
        word.Visible = False
        word.DisplayAlerts = 0
        doc = word.Documents.Open(os.path.abspath(docx_path), ReadOnly=False, Visible=False)
        if update_toc:
            try:
                doc.Fields.Update()
                for idx in range(1, doc.TablesOfContents.Count + 1):
                    doc.TablesOfContents(idx).Update()
            except Exception as ex:
                print("UWAGA: nie udalo sie zaktualizowac pol spisu tresci:", ex)
        # 17 = wdFormatPDF
        doc.ExportAsFixedFormat(
            OutputFileName=os.path.abspath(pdf_path),
            ExportFormat=17,
            OpenAfterExport=False,
            OptimizeFor=0,
            CreateBookmarks=1,
        )
        doc.Close(False)
    finally:
        if word is not None:
            try:
                word.Quit()
            except Exception:
                pass
        pythoncom.CoUninitialize()


def verify_outputs(
    pdf_path: str = PDF_PATH,
    summary_path: str = os.path.join("docs", "generated", "dokumentacja_podsumowanie.txt"),
    md_path: str = MD_PATH,
    docx_path: str = DOCX_PATH,
    extra_checks: list[str] | None = None,
    checks: list[str] | None = None,
):
    import pymupdf

    doc = pymupdf.open(pdf_path)
    pages = len(doc)
    text = "\n".join(page.get_text() for page in doc)
    if checks is None:
        checks = [
            "Rozszerzona specyfikacja problemu",
            "Model relacyjny",
            "Dodatek A",
            "Dodatek B",
            "Dodatek C",
            "Dodatek D",
            "Dodatek E",
            "ODPOWIEDZ_STUDENTA",
            "SP_ZAKONCZ_PODEJSCIE",
            "FastReport",
            "Karta testu",
        ]
    if extra_checks:
        checks.extend(extra_checks)
    missing = [c for c in checks if c not in text]
    images = sum(len(page.get_images(full=True)) for page in doc)
    doc.close()
    summary_lines = []
    if md_path and os.path.exists(md_path):
        summary_lines.append(f"{os.path.basename(md_path)}: {os.path.getsize(md_path)} B")
    if docx_path and os.path.exists(docx_path):
        summary_lines.append(f"{os.path.basename(docx_path)}: {os.path.getsize(docx_path)} B")
    summary_lines.append(f"{os.path.basename(pdf_path)}: {os.path.getsize(pdf_path)} B, stron: {pages}, obrazow: {images}")
    summary_lines.append(f"Brakujace frazy w PDF: {missing if missing else 'brak'}")
    summary = "\n".join(summary_lines) + "\n"
    full_summary_path = summary_path if os.path.isabs(summary_path) else os.path.join(ROOT, summary_path)
    os.makedirs(os.path.dirname(full_summary_path), exist_ok=True)
    with open(full_summary_path, "w", encoding="utf-8", newline="\n") as fh:
        fh.write(summary)
    print(summary)
    if missing:
        raise RuntimeError("W PDF brakuje wymaganych fraz: " + ", ".join(missing))


def main() -> int:
    start = time.time()
    print("1/4 Budowanie DOKUMENTACJA.md...")
    markdown = build_markdown()
    print(f"    {len(markdown)} znakow, {len(markdown.splitlines())} linii")
    print("2/4 Budowanie DOKUMENTACJA.docx...")
    build_docx(markdown)
    print(f"    {os.path.getsize(DOCX_PATH)} B")
    print("3/4 Eksport DOCX -> PDF przez Microsoft Word...")
    convert_docx_to_pdf()
    print(f"    {os.path.getsize(PDF_PATH)} B")
    print("4/4 Weryfikacja PDF...")
    verify_outputs()
    print(f"Gotowe w {time.time() - start:.1f} s.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
