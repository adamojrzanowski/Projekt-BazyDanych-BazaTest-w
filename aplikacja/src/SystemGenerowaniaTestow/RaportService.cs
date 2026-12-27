using System.Data;
using System.Drawing.Imaging;
using FastReport;
using FastReport.Export.PdfSimple;
using FastReport.Utils;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using OxyPlot.WindowsForms;

namespace SystemGenerowaniaTestow;

public enum RodzajRaportu
{
    KatalogPytan,
    PytaniaWKategoriach,
    WynikiWedlugGrup,
    KartaTestu
}

public sealed class KryteriaRaportu
{
    public RodzajRaportu Rodzaj { get; set; }
    public string KodPrzedmiotu { get; set; } = string.Empty;
    public string? TypPytania { get; set; }
    public short MinimalnyPoziom { get; set; } = 1;
    public int IdTestu { get; set; }
    public int? IdGrupy { get; set; }
    public string? TypPytanKarta { get; set; }
}

public sealed class RaportService
{
    private const float ContentWidthMm = 190f;
    private static readonly Color Navy = Color.FromArgb(30, 58, 95);
    private static readonly Color Slate = Color.FromArgb(71, 85, 105);
    private static readonly Color Dark = Color.FromArgb(15, 23, 42);
    private static readonly Color LightBlue = Color.FromArgb(219, 234, 254);
    private static readonly Color LightGray = Color.FromArgb(241, 245, 249);
    private static readonly Color GridColor = Color.FromArgb(190, 200, 215);

    private readonly RaportyRepository _repository;

    public RaportService(RaportyRepository repository)
    {
        _repository = repository;
    }

    public static string NazwaRodzaju(RodzajRaportu rodzaj) => rodzaj switch
    {
        RodzajRaportu.KatalogPytan => "Katalog pytań",
        RodzajRaportu.PytaniaWKategoriach => "Pytania według kategorii",
        RodzajRaportu.WynikiWedlugGrup => "Wyniki według grup (wykres)",
        RodzajRaportu.KartaTestu => "Karta testu (formularz)",
        _ => rodzaj.ToString()
    };

    public static string OpisTypu(string? typ) => typ switch
    {
        "JEDNOKROTNY" => "jednokrotnego wyboru",
        "WIELOKROTNY" => "wielokrotnego wyboru",
        "OTWARTY" => "otwarte",
        _ => "wszystkie"
    };

    public void GenerujPdf(KryteriaRaportu kryteria, string sciezkaPdf)
    {
        var katalog = Path.GetDirectoryName(Path.GetFullPath(sciezkaPdf));
        if (!string.IsNullOrWhiteSpace(katalog))
        {
            Directory.CreateDirectory(katalog);
        }

        Report report = kryteria.Rodzaj switch
        {
            RodzajRaportu.KatalogPytan => BuildKatalog(kryteria),
            RodzajRaportu.PytaniaWKategoriach => BuildKategorie(kryteria),
            RodzajRaportu.WynikiWedlugGrup => BuildWyniki(kryteria),
            RodzajRaportu.KartaTestu => BuildKartaTestu(kryteria),
            _ => throw new InvalidOperationException("Nieznany rodzaj raportu.")
        };

        report.Prepare();
        using var pdf = new PDFSimpleExport();
        report.Export(pdf, sciezkaPdf);
    }

    // ---------------------------------------------------------------------
    // RAPORT 1 — KATALOG PYTAŃ (tabelaryczny)
    // Kryteria: przedmiot, typ pytania
    // ---------------------------------------------------------------------
    private Report BuildKatalog(KryteriaRaportu k)
    {
        var przedmiot = _repository.GetPrzedmiotNazwa(k.KodPrzedmiotu);
        var table = _repository.KatalogPytan(k.KodPrzedmiotu, k.TypPytania);

        var report = new Report();
        report.RegisterData(table, "Katalog");
        report.GetDataSource("Katalog")!.Enabled = true;

        var page = NewPage(report, landscape: false);
        var teraz = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        AddReportTitle(page, "Katalog pytań",
            $"Przedmiot: {przedmiot} ({k.KodPrzedmiotu})   |   Typ pytań: {OpisTypu(k.TypPytania)}   |   " +
            $"Liczba pytań: {table.Rows.Count}   |   Wygenerowano: {teraz}", 25);
        AddFooter(page, "System generowania testów — katalog pytań (IBM DB2)");

        // Kolumny: 26 + 26 + 48 + 22 + 15 + 11 + 10 + 32 = 190 mm
        float[] widths = { 26, 26, 48, 22, 15, 11, 10, 32 };
        string[] headers = { "Kategoria", "Przedmiot", "Treść pytania", "Typ", "Poziom", "Pkt", "Odp.", "Tagi" };
        AddColumnHeader(page, headers, widths);

        const float rowHeight = 12f;
        var data = new DataBand
        {
            Height = Mm(rowHeight),
            Width = Mm(ContentWidthMm),
            CanGrow = true,
            DataSource = report.GetDataSource("Katalog")
        };
        page.Bands.Add(data);
        float x = 0;
        AddCell(data, x, widths[0], "[Katalog.Kategoria]", 7.5f, rowHeight); x += widths[0];
        AddCell(data, x, widths[1], "[Katalog.Przedmiot]", 7.5f, rowHeight); x += widths[1];
        AddCell(data, x, widths[2], "[Katalog.Tresc]", 8f, rowHeight, grow: true); x += widths[2];
        AddCell(data, x, widths[3], "[Katalog.TypOpis]", 7.5f, rowHeight, center: true); x += widths[3];
        AddCell(data, x, widths[4], "[Katalog.Poziom]", 7.5f, rowHeight, center: true); x += widths[4];
        AddCell(data, x, widths[5], "[Katalog.Punkty]", 7.5f, rowHeight, center: true); x += widths[5];
        AddCell(data, x, widths[6], "[Katalog.LiczbaOdpowiedzi]", 7.5f, rowHeight, center: true); x += widths[6];
        AddCell(data, x, widths[7], "[Katalog.Tagi]", 7.5f, rowHeight);
        return report;
    }

    // ---------------------------------------------------------------------
    // RAPORT 2 — PYTANIA WEDŁUG KATEGORII (z grupowaniem)
    // Kryteria: przedmiot, minimalny poziom trudności
    // ---------------------------------------------------------------------
    private Report BuildKategorie(KryteriaRaportu k)
    {
        var przedmiot = _repository.GetPrzedmiotNazwa(k.KodPrzedmiotu);
        var table = _repository.PytaniaWKategoriach(k.KodPrzedmiotu, k.MinimalnyPoziom);

        var report = new Report();
        report.RegisterData(table, "Kategorie");
        report.GetDataSource("Kategorie")!.Enabled = true;

        var page = NewPage(report, landscape: false);
        var teraz = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        AddReportTitle(page, "Pytania według kategorii",
            $"Przedmiot: {przedmiot} ({k.KodPrzedmiotu})   |   Minimalny poziom trudności: {k.MinimalnyPoziom}   |   " +
            $"Liczba pytań: {table.Rows.Count}   |   Wygenerowano: {teraz}", 25);
        AddFooter(page, "System generowania testów — pytania według kategorii (IBM DB2)");

        // Kolumny: 9 + 87 + 25 + 15 + 12 + 42 = 190 mm
        float[] widths = { 9, 87, 25, 15, 12, 42 };
        AddColumnHeader(page, new[] { "Lp", "Treść pytania", "Typ", "Poziom", "Pkt", "Tagi" }, widths);

        var groupHeader = new GroupHeaderBand
        {
            Height = Mm(10),
            Width = Mm(ContentWidthMm),
            Condition = "[Kategorie.Kategoria]",
            FillColor = LightBlue
        };
        page.Bands.Add(groupHeader);
        groupHeader.Objects.Add(Text(2, 1, ContentWidthMm - 4, 8,
            "Kategoria: [Kategorie.Kategoria]", 9.5f, bold: true, color: Navy));

        const float rowHeight = 11f;
        var data = new DataBand
        {
            Height = Mm(rowHeight),
            Width = Mm(ContentWidthMm),
            CanGrow = true,
            DataSource = report.GetDataSource("Kategorie")
        };
        groupHeader.Data = data;

        float x = 0;
        AddCell(data, x, widths[0], "[Kategorie.Lp]", 8f, rowHeight, center: true); x += widths[0];
        AddCell(data, x, widths[1], "[Kategorie.Tresc]", 8f, rowHeight, grow: true); x += widths[1];
        AddCell(data, x, widths[2], "[Kategorie.TypOpis]", 8f, rowHeight, center: true); x += widths[2];
        AddCell(data, x, widths[3], "[Kategorie.Poziom]", 8f, rowHeight, center: true); x += widths[3];
        AddCell(data, x, widths[4], "[Kategorie.Punkty]", 8f, rowHeight, center: true); x += widths[4];
        AddCell(data, x, widths[5], "[Kategorie.Tagi]", 8f, rowHeight);
        return report;
    }

    // ---------------------------------------------------------------------
    // RAPORT 3 — WYNIKI WEDŁUG GRUP (wykres + tabela)
    // Kryteria: test, grupa (wszystkie lub konkretna)
    // ---------------------------------------------------------------------
    private Report BuildWyniki(KryteriaRaportu k)
    {
        var naglowek = _repository.GetTestNaglowek(k.IdTestu);
        var grupaOpis = "wszystkie grupy";
        if (k.IdGrupy.HasValue)
        {
            grupaOpis = _repository.GetGrupy().FirstOrDefault(g => g.Id == k.IdGrupy.Value)?.Opis ?? $"grupa {k.IdGrupy}";
        }
        var table = _repository.WynikiGrup(k.IdTestu, k.IdGrupy);
        var chartPng = table.Rows.Count == 0
            ? CreateEmptyChartPng("Brak ukończonych podejść dla wybranych kryteriów")
            : CreateChartPng(table);

        var report = new Report();
        report.RegisterData(table, "Wyniki");
        report.GetDataSource("Wyniki")!.Enabled = true;

        var page = NewPage(report, landscape: false);
        var teraz = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        page.ReportTitle = new ReportTitleBand { Height = Mm(142), Width = Mm(ContentWidthMm) };
        page.ReportTitle.Objects.Add(Text(0, 0, ContentWidthMm, 11, "Wyniki według grup", 16, bold: true, color: Navy, align: HorzAlign.Center));
        page.ReportTitle.Objects.Add(Text(0, 11, ContentWidthMm, 8,
            $"Test: {naglowek.Kod} — {naglowek.Nazwa}   |   Grupa: {grupaOpis}", 9, color: Slate, align: HorzAlign.Center));
        page.ReportTitle.Objects.Add(Text(0, 19, ContentWidthMm, 7,
            $"Kryteria: test = {naglowek.Kod}, grupa = {grupaOpis}   |   Grupy z podejściami: {table.Rows.Count}   |   Wygenerowano: {teraz}",
            8, color: Slate, align: HorzAlign.Center));
        page.ReportTitle.Objects.Add(new PictureObject
        {
            Bounds = new RectangleF(0, Mm(29), Mm(ContentWidthMm), Mm(100)),
            Image = BytesToImage(chartPng),
            SizeMode = PictureBoxSizeMode.Zoom
        });
        page.ReportTitle.Objects.Add(Text(0, 131, ContentWidthMm, 8,
            "Wykres: średni wynik procentowy ukończonych podejść w podziale na grupy. Próg zdania w tabeli: 50%.",
            7.5f, color: Slate, align: HorzAlign.Center));
        AddFooter(page, "System generowania testów — wyniki według grup (IBM DB2)");

        // Kolumny: 46 + 22 + 30 + 22 + 22 + 22 + 26 = 190 mm
        float[] widths = { 46, 22, 30, 22, 22, 22, 26 };
        var headers = new[] { "Grupa", "Podejścia", "Średni wynik", "Min", "Max", "Zdane", "Zdawalność" };
        AddColumnHeader(page, headers, widths, Sum(widths));

        const float rowHeight = 9f;
        var data = new DataBand
        {
            Height = Mm(rowHeight),
            Width = Mm(ContentWidthMm),
            DataSource = report.GetDataSource("Wyniki")
        };
        page.Bands.Add(data);
        float x = 0;
        AddCell(data, x, widths[0], "[Wyniki.Grupa]", 8.5f, rowHeight); x += widths[0];
        AddCell(data, x, widths[1], "[Wyniki.Podejscia]", 8.5f, rowHeight, center: true); x += widths[1];
        AddCell(data, x, widths[2], "[Wyniki.SredniWynik]", 8.5f, rowHeight, center: true); x += widths[2];
        AddCell(data, x, widths[3], "[Wyniki.MinWynik]", 8.5f, rowHeight, center: true); x += widths[3];
        AddCell(data, x, widths[4], "[Wyniki.MaxWynik]", 8.5f, rowHeight, center: true); x += widths[4];
        AddCell(data, x, widths[5], "[Wyniki.Zdane]", 8.5f, rowHeight, center: true); x += widths[5];
        AddCell(data, x, widths[6], "[Wyniki.Zdawalnosc]", 8.5f, rowHeight, center: true);
        return report;
    }

    // ---------------------------------------------------------------------
    // RAPORT 4 — KARTA TESTU (formularz)
    // Kryteria: test, typ pytań
    // ---------------------------------------------------------------------
    private Report BuildKartaTestu(KryteriaRaportu k)
    {
        var naglowek = _repository.GetTestNaglowek(k.IdTestu);
        var table = _repository.KartaTestuPytania(k.IdTestu, k.TypPytanKarta);

        var report = new Report();
        report.RegisterData(table, "Karta");
        report.GetDataSource("Karta")!.Enabled = true;

        var page = NewPage(report, landscape: false);
        var titleBand = new ReportTitleBand { Height = Mm(80), Width = Mm(ContentWidthMm) };
        page.ReportTitle = titleBand;

        titleBand.Objects.Add(Text(0, 0, ContentWidthMm, 13, "KARTA TESTU", 18, bold: true, color: Navy, align: HorzAlign.Center));
        titleBand.Objects.Add(Text(0, 13, ContentWidthMm, 8, $"{naglowek.Kod} — {naglowek.Nazwa}", 11, bold: true, color: Dark, align: HorzAlign.Center));

        // Pola formularza — dwa bloki w wierszu: etykieta + wartość
        void Field(float y, string l1, string v1, string l2, string v2)
        {
            titleBand.Objects.Add(Text(0, y, 29, 8, l1, 8, bold: true, color: Navy, fill: LightGray, border: true));
            titleBand.Objects.Add(Text(29, y, 61, 8, v1, 8, color: Dark, border: true));
            titleBand.Objects.Add(Text(100, y, 29, 8, l2, 8, bold: true, color: Navy, fill: LightGray, border: true));
            titleBand.Objects.Add(Text(129, y, 61, 8, v2, 8, color: Dark, border: true));
        }

        Field(26, "Kod testu:", naglowek.Kod, "Status:", naglowek.Status);
        Field(36, "Nazwa testu:", naglowek.Nazwa, "Autor:", naglowek.Autor);
        Field(46, "Czas trwania:", $"{naglowek.CzasTrwaniaMin} min", "Liczba pytań:", $"{naglowek.LiczbaPytan}");
        Field(56, "Suma punktów:", $"{naglowek.SumaPunktow:0.##}", "Typ pytań:", OpisTypu(k.TypPytanKarta));
        titleBand.Objects.Add(Text(0, 67, ContentWidthMm, 7,
            $"Kryteria raportu: test = {naglowek.Kod}, typ pytań = {OpisTypu(k.TypPytanKarta)}   |   " +
            $"Po filtrze pytań: {table.Rows.Count}   |   Wygenerowano: {DateTime.Now:yyyy-MM-dd HH:mm}",
            7.5f, color: Slate, align: HorzAlign.Center));
        AddFooter(page, "System generowania testów — karta testu (formularz, IBM DB2)");

        // Kolumny: 10 + 128 + 25 + 14 + 13 = 190 mm
        float[] widths = { 10, 128, 25, 14, 13 };
        AddColumnHeader(page, new[] { "Lp", "Pytanie i warianty odpowiedzi", "Typ", "Punkty", "Czas" }, widths);

        const float rowHeight = 23f;
        var data = new DataBand
        {
            Height = Mm(rowHeight),
            Width = Mm(ContentWidthMm),
            CanGrow = true,
            DataSource = report.GetDataSource("Karta")
        };
        page.Bands.Add(data);
        float x = 0;
        AddCell(data, x, widths[0], "[Karta.Lp]", 8.5f, rowHeight, center: true, valignTop: true); x += widths[0];
        AddCell(data, x, widths[1], "[Karta.Pytanie]", 8.5f, rowHeight, grow: true, valignTop: true); x += widths[1];
        AddCell(data, x, widths[2], "[Karta.TypOpis]", 8.5f, rowHeight, center: true, valignTop: true); x += widths[2];
        AddCell(data, x, widths[3], "[Karta.Punkty]", 8.5f, rowHeight, center: true, valignTop: true); x += widths[3];
        AddCell(data, x, widths[4], "[Karta.Czas]", 8.5f, rowHeight, center: true, valignTop: true);
        return report;
    }

    // ---------------------------------------------------------------------
    // POMOCNIKI FASTREPORT
    // ---------------------------------------------------------------------
    private static float Mm(float value) => Units.Millimeters * value;

    private static float Sum(IEnumerable<float> values)
    {
        float total = 0;
        foreach (var value in values) total += value;
        return total;
    }

    private static Font Font(float size, bool bold = false, bool italic = false)
    {
        var style = FontStyle.Regular;
        if (bold) style |= FontStyle.Bold;
        if (italic) style |= FontStyle.Italic;
        return new Font("Segoe UI", size, style, GraphicsUnit.Point);
    }

    private static TextObject Text(
        float xMm, float yMm, float wMm, float hMm, string text,
        float fontSize = 9, bool bold = false, bool italic = false, Color? color = null,
        HorzAlign align = HorzAlign.Left, VertAlign valign = VertAlign.Center,
        bool border = false, bool canGrow = false, Color? fill = null)
    {
        var obj = new TextObject
        {
            Bounds = new RectangleF(Mm(xMm), Mm(yMm), Mm(wMm), Mm(hMm)),
            Text = text,
            Font = Font(fontSize, bold, italic),
            TextColor = color ?? Dark,
            HorzAlign = align,
            VertAlign = valign,
            CanGrow = canGrow,
            GrowToBottom = canGrow,
            Padding = new Padding(4, 2, 4, 2)
        };
        if (border)
        {
            obj.Border = new Border { Lines = BorderLines.All, Color = GridColor, Width = 0.5f };
        }
        if (fill.HasValue)
        {
            obj.FillColor = fill.Value;
        }
        return obj;
    }

    private static ReportPage NewPage(Report report, bool landscape)
    {
        var page = new ReportPage();
        report.Pages.Add(page);
        page.PaperWidth = 210;
        page.PaperHeight = 297;
        page.Landscape = landscape;
        page.Left = 0;
        page.Top = 0;
        return page;
    }

    private static void AddReportTitle(ReportPage page, string title, string subtitle, float heightMm)
    {
        page.ReportTitle = new ReportTitleBand { Height = Mm(heightMm), Width = Mm(ContentWidthMm) };
        page.ReportTitle.Objects.Add(Text(0, 0, ContentWidthMm, 12, title, 16, bold: true, color: Navy, align: HorzAlign.Center));
        var subtitleObject = Text(0, 12, ContentWidthMm, 11, subtitle, 8.2f, color: Slate, align: HorzAlign.Center);
        subtitleObject.CanGrow = true;
        page.ReportTitle.Objects.Add(subtitleObject);
    }

    private static void AddFooter(ReportPage page, string leftText)
    {
        page.PageFooter = new PageFooterBand { Height = Mm(10), Width = Mm(ContentWidthMm) };
        page.PageFooter.Objects.Add(Text(0, 2, 142, 6, leftText, 7.3f, color: Slate));
        page.PageFooter.Objects.Add(Text(142, 2, 48, 6, "Strona [Page]", 7.3f, color: Slate, align: HorzAlign.Right));
    }

    private static void AddColumnHeader(ReportPage page, string[] headers, float[] widths, float totalWidthMm = ContentWidthMm)
    {
        page.PageHeader = new PageHeaderBand { Height = Mm(9.5f), Width = Mm(totalWidthMm) };
        float x = 0;
        for (int i = 0; i < headers.Length; i++)
        {
            page.PageHeader.Objects.Add(Text(x, 0, widths[i], 9.5f, headers[i], 8f, bold: true, color: Color.White,
                align: HorzAlign.Center, fill: Navy, border: false));
            x += widths[i];
        }
    }

    private static void AddCell(
        DataBand band, float xMm, float wMm, string expression, float fontSize, float heightMm,
        bool center = false, bool grow = false, bool valignTop = false)
    {
        var obj = Text(xMm, 0, wMm, heightMm, expression, fontSize,
            color: Dark,
            align: center ? HorzAlign.Center : HorzAlign.Left,
            valign: valignTop ? VertAlign.Top : VertAlign.Center,
            border: true, canGrow: grow);
        band.Objects.Add(obj);
    }

    // ---------------------------------------------------------------------
    // WYKRES OXYPLOT
    // ---------------------------------------------------------------------
    private static byte[] CreateChartPng(DataTable table)
    {
        var model = new PlotModel
        {
            Title = "Średni wynik podejść według grup (%)",
            TitleFont = "Segoe UI",
            TitleFontSize = 16,
            TitleFontWeight = FontWeights.Bold,
            PlotAreaBorderColor = OxyColor.FromRgb(203, 213, 225),
            TextColor = OxyColor.FromRgb(15, 23, 42),
            Background = OxyColors.White,
            PlotAreaBackground = OxyColors.White,
            DefaultFont = "Segoe UI"
        };

        var labels = new List<string>();
        var series = new BarSeries
        {
            FillColor = OxyColor.FromRgb(37, 99, 235),
            StrokeColor = OxyColor.FromRgb(30, 58, 138),
            StrokeThickness = 0.5,
            LabelPlacement = LabelPlacement.Outside,
            LabelFormatString = "{0:0.0}",
            TextColor = OxyColor.FromRgb(15, 23, 42),
            FontSize = 11,
            TrackerFormatString = "{1}: {2:0.0}%"
        };

        foreach (DataRow row in table.Rows)
        {
            labels.Add(Convert.ToString(row["Grupa"]) ?? string.Empty);
            var value = Convert.ToDouble(row["SredniWynik"]);
            series.Items.Add(new BarItem(Math.Clamp(value, 0, 100)));
        }

        // BarSeries w OxyPlot rysuje poziome słupki: CategoryAxis musi być na osi Y,
        // a wartości liczbowe na osi X.
        model.Axes.Add(new CategoryAxis
        {
            Position = AxisPosition.Left,
            ItemsSource = labels,
            Title = "Grupa",
            TitleFontSize = 12,
            FontSize = 11,
            TextColor = OxyColor.FromRgb(15, 23, 42),
            TicklineColor = OxyColor.FromRgb(148, 163, 184),
            AxislineColor = OxyColor.FromRgb(100, 116, 139)
        });
        model.Axes.Add(new LinearAxis
        {
            Position = AxisPosition.Bottom,
            Minimum = 0,
            Maximum = 100,
            MajorStep = 20,
            MinorStep = 10,
            Title = "Średni wynik (%)",
            TitleFontSize = 12,
            FontSize = 11,
            TextColor = OxyColor.FromRgb(15, 23, 42),
            TicklineColor = OxyColor.FromRgb(148, 163, 184),
            AxislineColor = OxyColor.FromRgb(100, 116, 139),
            MajorGridlineStyle = OxyPlot.LineStyle.Solid,
            MajorGridlineColor = OxyColor.FromArgb(60, 148, 163, 184),
            MinorGridlineStyle = OxyPlot.LineStyle.Dot,
            MinorGridlineColor = OxyColor.FromArgb(35, 148, 163, 184)
        });
        model.Series.Add(series);

        var exporter = new PngExporter { Width = 1500, Height = 760 };
        using var stream = new MemoryStream();
        exporter.Export(model, stream);
        return stream.ToArray();
    }

    private static byte[] CreateEmptyChartPng(string message)
    {
        using var bitmap = new Bitmap(1500, 640);
        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.Clear(Color.White);
            using var borderPen = new Pen(Color.FromArgb(203, 213, 225), 2);
            graphics.DrawRectangle(borderPen, 20, 20, bitmap.Width - 40, bitmap.Height - 40);
            using var font = new Font("Segoe UI", 22, FontStyle.Regular, GraphicsUnit.Point);
            using var brush = new SolidBrush(Color.FromArgb(71, 85, 105));
            var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            graphics.DrawString(message, font, brush, new RectangleF(0, 0, bitmap.Width, bitmap.Height), format);
        }
        using var stream = new MemoryStream();
        bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
        return stream.ToArray();
    }

    private static Image BytesToImage(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        using var image = Image.FromStream(stream);
        return new Bitmap(image);
    }
}
