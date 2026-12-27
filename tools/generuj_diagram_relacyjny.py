# -*- coding: utf-8 -*-
"""Generator diagramu modelu relacyjnego: PNG (matplotlib) + drawio (XML).

Uruchomienie:
    python -X utf8 tools/generuj_diagram_relacyjny.py
"""
from __future__ import annotations

import html
import os
from dataclasses import dataclass, field

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import FancyBboxPatch

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT_DIR = os.path.join(ROOT, "diagramy")
PNG_PATH = os.path.join(OUT_DIR, "podglad_relacyjny.png")
DRAWIO_PATH = os.path.join(OUT_DIR, "04_model_relacyjny.drawio")

W, H = 2400, 1400
COL_X = [40, 660, 1280, 1900]
ROW_Y = [40, 410, 800, 1220]
BOX_W = 400
HEADER_H = 44
ROW_H = 22
PAD_B = 10


@dataclass
class Table:
    name: str
    title: str
    col: int
    row: int
    cols: list[tuple[str, str]]  # (nazwa, znaczniki)
    rows: int | None = None

    @property
    def x(self) -> int:
        return COL_X[self.col]

    @property
    def y(self) -> int:
        return ROW_Y[self.row]

    @property
    def nrows(self) -> int:
        return self.rows if self.rows is not None else len(self.cols)

    @property
    def h(self) -> int:
        return HEADER_H + self.nrows * ROW_H + PAD_B

    @property
    def w(self) -> int:
        return BOX_W

    @property
    def cx(self) -> int:
        return self.x + self.w // 2

    @property
    def bottom(self) -> int:
        return self.y + self.h


TABLES: list[Table] = [
    Table("UZYTKOWNIK", "UZYTKOWNIK", 0, 0, [
        ("id_uzytkownika", "PK"), ("login", "UQ"), ("haslo_hash", ""), ("email", "UQ"),
        ("data_rejestracji", ""), ("czy_aktywny", ""),
    ]),
    Table("NAUCZYCIEL", "NAUCZYCIEL", 1, 0, [
        ("id_uzytkownika", "PK,FK"), ("tytul", ""), ("specjalizacja", ""),
    ]),
    Table("TEST", "TEST", 2, 0, [
        ("id_testu", "PK"), ("id_nauczyciela", "FK"), ("kod", "UQ"), ("nazwa", ""),
        ("czas_trwania_min", ""), ("czy_opublikowany", ""),
    ]),
    Table("PODEJSCIE", "PODEJSCIE", 3, 0, [
        ("id_podejscia", "PK"), ("id_studenta", "FK"), ("id_testu", "FK"),
        ("data_rozpoczecia", ""), ("data_zakonczenia", ""), ("status", ""), ("wynik_procent", ""),
    ]),
    Table("STUDENT", "STUDENT", 0, 1, [
        ("id_uzytkownika", "PK,FK"), ("id_grupy", "FK"), ("nr_albumu", "UQ"), ("rok_studiow", ""),
    ]),
    Table("PRZEDMIOT", "PRZEDMIOT", 1, 1, [
        ("kod_przedmiotu", "PK"), ("nazwa", "UQ"), ("semestr", ""), ("ects", ""),
    ]),
    Table("PYTANIE_W_TESCIE", "PYTANIE_W_TESCIE", 2, 1, [
        ("id_testu", "PK,FK"), ("id_pytania", "PK,FK"), ("kolejnosc", ""), ("punkty", ""),
        ("czas_na_pytanie_s", ""),
    ]),
    Table("ODPOWIEDZ_STUDENTA", "ODPOWIEDZ_STUDENTA", 3, 1, [
        ("id_odp_studenta", "PK"), ("id_podejscia", "FK"), ("id_pytania", "FK"),
        ("id_odpowiedzi", "FK"), ("czy_zaznaczona", ""), ("punkty_uzyskane", ""),
        ("czas_odpowiedzi_s", ""),
    ]),
    Table("GRUPA", "GRUPA", 0, 2, [
        ("id_grupy", "PK"), ("kod_grupy", "UQ"), ("rok_akademicki", ""), ("semestr", ""),
    ]),
    Table("KATEGORIA", "KATEGORIA", 1, 2, [
        ("id_kategorii", "PK"), ("kod_przedmiotu", "FK"), ("id_nadkategorii", "FK"),
        ("nazwa", ""), ("kolejnosc", ""),
    ]),
    Table("PYTANIE", "PYTANIE", 2, 2, [
        ("id_pytania", "PK"), ("kod_przedmiotu", "FK"), ("id_kategorii", "FK"),
        ("tresc", ""), ("typ", ""), ("poziom_trudnosci", ""), ("punktacja", ""),
    ]),
    Table("ODPOWIEDZ", "ODPOWIEDZ", 3, 2, [
        ("id_odpowiedzi", "PK"), ("id_pytania", "FK"), ("tresc", ""),
        ("czy_poprawna", ""), ("kolejnosc", ""),
    ]),
    Table("TAG", "TAG", 0, 3, [("id_tagu", "PK"), ("nazwa", "UQ")]),
    Table("PYTANIE_TAG", "PYTANIE_TAG", 1, 3, [("id_pytania", "PK,FK"), ("id_tagu", "PK,FK")]),
]
BY = {t.name: t for t in TABLES}


@dataclass
class Edge:
    src: str
    dst: str
    src_card: str
    dst_card: str
    # punkty: start (x,y), opcjonalne waypointy, koniec (x,y)
    points: list[tuple[float, float]]
    label_pos: tuple[float, float] | None = None
    name: str = ""


def pt(table: str, side: str, frac: float) -> tuple[float, float]:
    t = BY[table]
    if side == "left":
        return (t.x, t.y + frac * t.h)
    if side == "right":
        return (t.x + t.w, t.y + frac * t.h)
    if side == "top":
        return (t.x + frac * t.w, t.y)
    if side == "bottom":
        return (t.x + frac * t.w, t.bottom)
    raise ValueError(side)


def build_edges() -> list[Edge]:
    edges: list[Edge] = []
    # Hierarchia uzytkownikow
    edges.append(Edge("UZYTKOWNIK", "NAUCZYCIEL", "1", "0..1",
                      [pt("UZYTKOWNIK", "right", 0.40), pt("NAUCZYCIEL", "left", 0.45)],
                      (565, 115), "podtyp"))
    edges.append(Edge("UZYTKOWNIK", "STUDENT", "1", "0..1",
                      [pt("UZYTKOWNIK", "bottom", 0.30), pt("STUDENT", "top", 0.30)],
                      (230, 320), "podtyp"))
    # Grupa - student
    edges.append(Edge("GRUPA", "STUDENT", "1", "0..N",
                      [pt("GRUPA", "top", 0.30), pt("STUDENT", "bottom", 0.30)],
                      (230, 675), "id_grupy"))
    # Nauczyciel - test - podejscie
    edges.append(Edge("NAUCZYCIEL", "TEST", "1", "0..N",
                      [pt("NAUCZYCIEL", "right", 0.55), pt("TEST", "left", 0.40)],
                      (1170, 115), "id_nauczyciela"))
    edges.append(Edge("TEST", "PODEJSCIE", "1", "0..N",
                      [pt("TEST", "right", 0.45), pt("PODEJSCIE", "left", 0.38)],
                      (1790, 125), "id_testu"))
    # Student - podejscie (dluga linia w piasku miedzy rzedami)
    s = pt("STUDENT", "top", 0.78)
    e = pt("PODEJSCIE", "bottom", 0.40)
    edges.append(Edge("STUDENT", "PODEJSCIE", "1", "0..N",
                      [s, (s[0], 372), (e[0], 372), e], (1450, 360), "id_studenta"))
    # Test - PWT - Pytanie
    edges.append(Edge("TEST", "PYTANIE_W_TESCIE", "1", "1..N",
                      [pt("TEST", "bottom", 0.38), pt("PYTANIE_W_TESCIE", "top", 0.33)],
                      (1452, 315), "id_testu"))
    edges.append(Edge("PYTANIE_W_TESCIE", "PYTANIE", "N", "1",
                      [pt("PYTANIE_W_TESCIE", "bottom", 0.30), pt("PYTANIE", "top", 0.33)],
                      (1380, 700), "id_pytania"))
    # Przedmiot - kategoria - pytanie
    edges.append(Edge("PRZEDMIOT", "KATEGORIA", "1", "1..N",
                      [pt("PRZEDMIOT", "bottom", 0.28), pt("KATEGORIA", "top", 0.28)],
                      (775, 680), "kod_przedmiotu"))
    edges.append(Edge("KATEGORIA", "PYTANIE", "0..1", "0..N",
                      [pt("KATEGORIA", "right", 0.30), pt("PYTANIE", "left", 0.28)],
                      (1170, 866), "id_kategorii"))
    # Przedmiot - pytanie (linia w pionowym piasku miedzy kolumnami 1 i 2)
    edges.append(Edge("PRZEDMIOT", "PYTANIE", "1", "1..N",
                      [pt("PRZEDMIOT", "right", 0.72), (1180, 514), (1180, 915), pt("PYTANIE", "left", 0.50)],
                      (1190, 770), "kod_przedmiotu"))
    # Kategoria - kategoria (petla unarna)
    k = BY["KATEGORIA"]
    edges.append(Edge("KATEGORIA", "KATEGORIA", "0..1", "0..N",
                      [(k.x, k.y + 55), (610, k.y + 55), (610, k.y + 130), (k.x, k.y + 130)],
                      (540, k.y + 45), "nadrzedna / podrzedne"))
    # Pytanie - odpowiedz
    edges.append(Edge("PYTANIE", "ODPOWIEDZ", "1", "1..N",
                      [pt("PYTANIE", "right", 0.30), pt("ODPOWIEDZ", "left", 0.35)],
                      (1790, 870), "id_pytania"))
    # Pytanie - PYTANIE_TAG - TAG
    edges.append(Edge("TAG", "PYTANIE_TAG", "1", "0..N",
                      [pt("TAG", "right", 0.50), pt("PYTANIE_TAG", "left", 0.50)],
                      (550, 1272), "id_tagu"))
    q = BY["PYTANIE"]
    qt = BY["PYTANIE_TAG"]
    edges.append(Edge("PYTANIE", "PYTANIE_TAG", "1", "0..N",
                      [(q.x + 45, q.bottom), (q.x + 45, 1090), (qt.x + 300, 1090), pt("PYTANIE_TAG", "top", 0.75)],
                      (1120, 1102), "id_pytania"))
    # Podejscie - ODPOWIEDZ_STUDENTA
    edges.append(Edge("PODEJSCIE", "ODPOWIEDZ_STUDENTA", "1", "1..N",
                      [pt("PODEJSCIE", "bottom", 0.40), pt("ODPOWIEDZ_STUDENTA", "top", 0.40)],
                      (2070, 325), "id_podejscia"))
    # Pytanie - ODPOWIEDZ_STUDENTA (pionowy piasek miedzy kolumnami 2 i 3)
    edges.append(Edge("PYTANIE", "ODPOWIEDZ_STUDENTA", "1", "0..N",
                      [pt("PYTANIE", "right", 0.16), (1735, 837), (1735, 535), pt("ODPOWIEDZ_STUDENTA", "left", 0.50)],
                      (1660, 760), "id_pytania"))
    # Odpowiedz - ODPOWIEDZ_STUDENTA
    edges.append(Edge("ODPOWIEDZ", "ODPOWIEDZ_STUDENTA", "0..1", "0..N",
                      [pt("ODPOWIEDZ", "top", 0.40), pt("ODPOWIEDZ_STUDENTA", "bottom", 0.40)],
                      (2070, 700), "id_odpowiedzi"))
    return edges


EDGES = build_edges()


def render_png() -> None:
    fig, ax = plt.subplots(figsize=(W / 100, (H + 105) / 100), dpi=100)
    ax.set_xlim(0, W)
    ax.set_ylim(H + 10, -95)
    ax.axis("off")
    fig.patch.set_facecolor("white")

    ax.text(30, -78, "Model relacyjny — system generowania testów (IBM DB2)", fontsize=16,
            fontweight="bold", color="#0f172a", va="top")
    ax.text(30, -44, "14 tabel | PK — klucz główny, FK — klucz obcy, UQ — wartość unikalna | "
                     "relacje: 1 : N oraz podtypy 1 : 0..1", fontsize=9.5, color="#475569", va="top")

    # Linie relacji
    for edge in EDGES:
        xs = [p[0] for p in edge.points]
        ys = [p[1] for p in edge.points]
        ax.plot(xs, ys, color="#334155", linewidth=1.6, solid_capstyle="round", zorder=1)
        # grot strzalki przy encji nadrzednej (zrodle)
        x0, y0 = edge.points[0]
        x1, y1 = edge.points[1]
        dx, dy = x0 - x1, y0 - y1
        length = max((dx * dx + dy * dy) ** 0.5, 1)
        ux, uy = dx / length, dy / length
        px, py = -uy, ux
        tip = (x0, y0)
        base_x, base_y = x0 - ux * 13, y0 - uy * 13
        ax.fill([tip[0], base_x + px * 5, base_x - px * 5],
                [tip[1], base_y + py * 5, base_y - py * 5], color="#334155", zorder=2)
        if edge.src_card:
            sx, sy = edge.points[0]
            ax.text(sx + (10 if sx <= edge.points[1][0] else -10), sy - 10, edge.src_card,
                    fontsize=8, color="#0f172a", fontweight="bold",
                    ha="left" if sx <= edge.points[1][0] else "right", va="bottom",
                    bbox=dict(boxstyle="round,pad=0.15", fc="white", ec="none", alpha=0.85), zorder=4)
        if edge.dst_card:
            ex, ey = edge.points[-1]
            ox, oy = edge.points[-2]
            ax.text(ex + (8 if ex >= ox else -8), ey - 9, edge.dst_card,
                    fontsize=8, color="#0f172a", fontweight="bold",
                    ha="left" if ex >= ox else "right", va="bottom",
                    bbox=dict(boxstyle="round,pad=0.15", fc="white", ec="none", alpha=0.85), zorder=4)
        if edge.label_pos and edge.name:
            ax.text(edge.label_pos[0], edge.label_pos[1], edge.name, fontsize=6.8,
                    color="#475569", style="italic", ha="center", va="center",
                    bbox=dict(boxstyle="round,pad=0.18", fc="white", ec="#e2e8f0", lw=0.5, alpha=0.95),
                    zorder=5)

    # Tabele
    for t in TABLES:
        shadow = FancyBboxPatch((t.x + 4, t.y + 5), t.w, t.h, boxstyle="round,pad=0,rounding_size=8",
                                linewidth=0, facecolor="#cbd5e1", zorder=3)
        ax.add_patch(shadow)
        body = FancyBboxPatch((t.x, t.y), t.w, t.h, boxstyle="round,pad=0,rounding_size=8",
                              linewidth=1.5, edgecolor="#1e3a5f", facecolor="white", zorder=4)
        ax.add_patch(body)
        header = FancyBboxPatch((t.x, t.y), t.w, HEADER_H, boxstyle="round,pad=0,rounding_size=8",
                                linewidth=0, facecolor="#1e3a5f", zorder=5)
        ax.add_patch(header)
        ax.add_patch(plt.Rectangle((t.x, t.y + HEADER_H - 8), t.w, 8, linewidth=0, facecolor="#1e3a5f", zorder=5))
        ax.text(t.x + t.w / 2, t.y + HEADER_H / 2 + 1, t.title, color="white", fontsize=10.2,
                fontweight="bold", ha="center", va="center", family="DejaVu Sans Mono", zorder=6)
        for i, (col_name, marker) in enumerate(t.cols):
            yy = t.y + HEADER_H + i * ROW_H + 12
            color = "#0f172a" if "PK" in marker else "#334155"
            weight = "bold" if "PK" in marker else "normal"
            ax.text(t.x + 10, yy, col_name, fontsize=8.2, family="DejaVu Sans Mono",
                    color=color, fontweight=weight, va="center", zorder=6)
            if marker:
                ax.text(t.x + t.w - 10, yy, marker, fontsize=7.4, family="DejaVu Sans Mono",
                        color="#b91c1c" if "FK" in marker else "#1d4ed8", fontweight="bold",
                        ha="right", va="center", zorder=6)

    # Legenda
    ly = 1362
    ax.add_patch(FancyBboxPatch((40, ly - 22), 2310, 40, boxstyle="round,pad=0,rounding_size=6",
                                linewidth=1, edgecolor="#cbd5e1", facecolor="#f8fafc", zorder=3))
    ax.text(60, ly, "PK — klucz główny   •   FK — klucz obcy   •   UQ — wartość unikalna   •   "
                    "strzałka wskazuje stronę „1” związku   •   podtypy: UZYTKOWNIK → NAUCZYCIEL / STUDENT",
            fontsize=8.6, color="#334155", va="center", zorder=4)

    fig.subplots_adjust(left=0, right=1, top=1, bottom=0)
    fig.savefig(PNG_PATH, dpi=100, facecolor="white")
    plt.close(fig)


def render_drawio() -> None:
    cells: list[str] = []
    next_id = 2

    def esc(s: str) -> str:
        return html.escape(s, quote=True)

    table_ids: dict[str, str] = {}
    for t in TABLES:
        cell_id = f"t{next_id}"
        next_id += 1
        table_ids[t.name] = cell_id
        rows_html = "".join(
            f"<div style='display:flex;justify-content:space-between;font-family:Consolas,monospace;font-size:11px;'>"
            f"<span style='{'font-weight:bold;' if 'PK' in m else ''}'>{esc(c)}</span>"
            f"<span style='color:{'#b91c1c' if 'FK' in m else '#1d4ed8'};font-weight:bold;'>{esc(m)}</span></div>"
            for c, m in t.cols
        )
        label = (
            "<div style='width:100%;'>"
            f"<div style='background:#1e3a5f;color:#ffffff;font-weight:bold;text-align:center;"
            f"font-family:Consolas,monospace;font-size:12px;padding:6px 4px;border-radius:6px 6px 0 0;'>{esc(t.title)}</div>"
            f"<div style='padding:6px 8px 4px 8px;line-height:18px;'>{rows_html}</div>"
            "</div>"
        )
        cells.append(
            f'<mxCell id="{cell_id}" value="{esc(label)}" '
            f'style="rounded=1;whiteSpace=wrap;html=1;verticalAlign=top;align=left;spacing=0;'
            f'fillColor=#ffffff;strokeColor=#1e3a5f;strokeWidth=1.5;arcSize=4;shadow=1;overflow=hidden;" '
            f'vertex="1" parent="1">'
            f'<mxGeometry x="{t.x}" y="{t.y}" width="{t.w}" height="{t.h}" as="geometry"/></mxCell>'
        )

    for idx, edge in enumerate(EDGES):
        cell_id = f"e{next_id}"
        next_id += 1
        sid = table_ids[edge.src]
        tid = table_ids[edge.dst]
        pts = edge.points
        src = BY[edge.src]

        # exit/entry w stylu drawio: wspolrzedne wzgledne wzgledem bounding boxa encji
        def rel(table: Table, p: tuple[float, float]) -> tuple[float, float]:
            return ((p[0] - table.x) / table.w, (p[1] - table.y) / table.h)

        ex, ey = rel(src, pts[0])
        dst = BY[edge.dst]
        nx, ny = rel(dst, pts[-1])
        style = (
            f"edgeStyle=orthogonalEdgeStyle;rounded=0;orthogonalLoop=1;jettySize=auto;html=1;"
            f"strokeColor=#334155;strokeWidth=1.5;endArrow=block;endFill=1;"
            f"exitX={ex:.4f};exitY={ey:.4f};exitDx=0;exitDy=0;"
            f"entryX={nx:.4f};entryY={ny:.4f};entryDx=0;entryDy=0;"
        )
        value = esc(edge.name)
        if edge.src == edge.dst:
            style += "loop=1;"
        inner = f'<mxCell id="{cell_id}" value="{value}" style="{style}" edge="1" parent="1" source="{sid}" target="{tid}">'
        geom = '<mxGeometry relative="1" as="geometry">'
        if edge.label_pos:
            # etykieta przy linii; drawio i tak wyswietli ja w polowie krawedzi
            pass
        if len(pts) > 2:
            geom += '<Array as="points">' + "".join(
                f'<mxPoint x="{p[0]}" y="{p[1]}"/>' for p in pts[1:-1]
            ) + "</Array>"
        geom += "</mxGeometry></mxCell>"
        cells.append(inner + geom)

    xml = (
        '<?xml version="1.0" encoding="UTF-8"?>\n'
        '<mxfile host="app.diagrams.net" modified="2026-12-27T00:00:00.000Z" agent="OpenCode" version="24.0.0">\n'
        '  <diagram id="model-relacyjny" name="Model relacyjny">\n'
        f'    <mxGraphModel dx="1600" dy="1000" grid="1" gridSize="10" guides="1" tooltips="1" connect="1" arrows="1" fold="1" page="1" pageScale="1" pageWidth="{W}" pageHeight="{H+80}" math="0" shadow="0">\n'
        '      <root>\n'
        '        <mxCell id="0"/>\n'
        '        <mxCell id="1" parent="0"/>\n'
        + "\n".join("        " + c for c in cells)
        + "\n      </root>\n    </mxGraphModel>\n  </diagram>\n</mxfile>\n"
    )
    with open(DRAWIO_PATH, "w", encoding="utf-8", newline="\n") as fh:
        fh.write(xml)


if __name__ == "__main__":
    os.makedirs(OUT_DIR, exist_ok=True)
    render_png()
    render_drawio()
    print("Zapisano:", PNG_PATH)
    print("Zapisano:", DRAWIO_PATH)
