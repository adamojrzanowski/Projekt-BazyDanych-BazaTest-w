# -*- coding: utf-8 -*-
"""Generuje wydruki zawartosci wszystkich 14 tabel do dokumentacji.

Wynik:
  docs/generated/tabele/<TABELA>.txt  — surowy wynik SqlRunner
  docs/generated/tabele/<TABELA>.md   — tabela Markdown
  docs/generated/tabele_wszystkie.md  — wszystkie tabele razem (Dodatek A)
  docs/generated/tabele_podsumowanie.md — liczba wierszy w kazdej tabeli
"""
from __future__ import annotations

import os
import subprocess
import sys
import tempfile

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT_DIR = os.path.join(ROOT, "docs", "generated", "tabele")
RUNNER = os.path.join(ROOT, "tools", "SqlRunner", "SqlRunner.csproj")

TABLES = [
    ("UZYTKOWNIK", "id_uzytkownika", "Konta wspolne dla nauczycieli i studentow (nadencja hierarchii)"),
    ("NAUCZYCIEL", "id_uzytkownika", "Podtyp uzytkownika: tytul i specjalizacja"),
    ("GRUPA", "id_grupy", "Grupy studenckie"),
    ("STUDENT", "id_uzytkownika", "Podtyp uzytkownika: album, rok studiow i grupa"),
    ("PRZEDMIOT", "kod_przedmiotu", "Przedmioty (kody, semestry, punkty ECTS)"),
    ("KATEGORIA", "id_kategorii", "Kategorie pytan w obrebie przedmiotu (z nadkategoria)"),
    ("TAG", "id_tagu", "Slowa kluczowe (atrybut wielowartosciowy tagi)"),
    ("PYTANIE", "id_pytania", "Pytania banku pytan"),
    ("ODPOWIEDZ", "id_odpowiedzi", "Warianty odpowiedzi dla pytan zamknietych"),
    ("PYTANIE_TAG", "id_pytania, id_tagu", "Zwiazek M:N PYTANIE - TAG"),
    ("TEST", "id_testu", "Testy tworzone przez nauczycieli"),
    ("PYTANIE_W_TESCIE", "id_testu, kolejnosc", "Pytania w tescie z punktacja i czasem (zwiazek z atrybutami)"),
    ("PODEJSCIE", "id_podejscia", "Podejscia studentow do testow"),
    ("ODPOWIEDZ_STUDENTA", "id_odp_studenta", "Odpowiedzi studentow w ramach podejsc"),
]


def run_query(table: str, order_by: str) -> tuple[str, int]:
    sql = f"SELECT * FROM {table} ORDER BY {order_by};"
    with tempfile.NamedTemporaryFile("w", suffix=".sql", delete=False, encoding="utf-8") as fh:
        fh.write(sql)
        temp_path = fh.name
    try:
        proc = subprocess.run(
            ["dotnet", "run", "--project", RUNNER, "-c", "Release", "--no-build", "--", "--file", temp_path],
            cwd=ROOT,
            stdout=subprocess.PIPE,
            stderr=subprocess.STDOUT,
            timeout=120,
        )
        output = proc.stdout.decode("utf-8", errors="replace")
        if proc.returncode != 0:
            raise RuntimeError(f"SqlRunner error for {table}: {output}")
        return output, proc.returncode
    finally:
        try:
            os.unlink(temp_path)
        except OSError:
            pass


def parse_runner_output(output: str) -> tuple[list[str], list[list[str]], int]:
    lines = output.replace("\r\n", "\n").replace("\r", "\n").split("\n")
    header: list[str] | None = None
    rows: list[list[str]] = []
    count = 0
    i = 0
    while i < len(lines):
        line = lines[i].strip()
        if line.startswith("--- [") and "WYNIK" in line:
            i += 1
            while i < len(lines) and not lines[i].strip():
                i += 1
            if i >= len(lines):
                break
            header = [c.strip() for c in lines[i].split(" | ")]
            i += 2  # skip separator
            while i < len(lines):
                row_line = lines[i]
                stripped = row_line.strip()
                if stripped.startswith("(") and stripped.endswith("wierszy)"):
                    count = int(stripped.split()[0][1:])
                    break
                if stripped == "":
                    i += 1
                    continue
                rows.append([c.strip() for c in row_line.split(" | ")])
                i += 1
            break
        i += 1
    if header is None:
        raise RuntimeError("Nie znaleziono wyniku w wyjsciu SqlRunnera:\n" + output[:1500])
    return header, rows, count


def md_escape(value: str) -> str:
    return value.replace("|", "\\|").replace("\n", " ").strip()


def to_markdown(header: list[str], rows: list[list[str]]) -> str:
    out = []
    out.append("| " + " | ".join(md_escape(h) for h in header) + " |")
    out.append("|" + "|".join("---" for _ in header) + "|")
    for row in rows:
        # Niektore wartości moga zawierac znak podzialu kolumn — dopelnij/obetnij do liczby kolumn
        if len(row) < len(header):
            row = row + [""] * (len(header) - len(row))
        elif len(row) > len(header):
            row = row[: len(header) - 1] + [" | ".join(row[len(header) - 1 :])]
        out.append("| " + " | ".join(md_escape(v) for v in row) + " |")
    return "\n".join(out)


def main() -> int:
    os.makedirs(OUT_DIR, exist_ok=True)
    all_parts: list[str] = []
    summary: list[str] = [
        "| Tabela | Liczba wierszy | Klucz główny | Opis |",
        "|---|---:|---|---|",
    ]
    total = 0
    for table, order_by, description in TABLES:
        print(f"Pobieranie tabeli {table}...", flush=True)
        output, _ = run_query(table, order_by)
        header, rows, count = parse_runner_output(output)
        if count != len(rows):
            print(f"UWAGA: {table}: zadeklarowano {count}, sparsowano {len(rows)}", file=sys.stderr)
        with open(os.path.join(OUT_DIR, f"{table}.txt"), "w", encoding="utf-8", newline="\n") as fh:
            fh.write(output)
        md = to_markdown(header, rows)
        with open(os.path.join(OUT_DIR, f"{table}.md"), "w", encoding="utf-8", newline="\n") as fh:
            fh.write(md + "\n")
        all_parts.append(f"### Tabela {table} ({len(rows)} wierszy)\n\n{md}\n")
        total += len(rows)
        summary.append(f"| `{table}` | {len(rows)} | `{order_by}` | {description} |")

    with open(os.path.join(ROOT, "docs", "generated", "tabele_wszystkie.md"), "w", encoding="utf-8", newline="\n") as fh:
        fh.write("\n".join(all_parts))
    with open(os.path.join(ROOT, "docs", "generated", "tabele_podsumowanie.md"), "w", encoding="utf-8", newline="\n") as fh:
        fh.write("\n".join(summary) + "\n")
    print(f"Gotowe: {len(TABLES)} tabel, lacznie {total} wierszy.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
