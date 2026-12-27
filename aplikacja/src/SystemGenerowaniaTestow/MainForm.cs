using System.Diagnostics;
using System.Globalization;

namespace SystemGenerowaniaTestow;

public sealed class MainForm : Form
{
    private readonly PytaniaRepository _pytaniaRepo;
    private readonly TestyRepository _testyRepo;
    private readonly RaportyRepository _raportyRepo;
    private readonly RaportService _raportService;

    private readonly TabControl _tabs = new();
    private readonly StatusStrip _statusStrip = new();
    private readonly ToolStripStatusLabel _statusLabel = new();

    // Baza pytań
    private readonly ComboBox _cbPrzedmiot = new();
    private readonly ComboBox _cbKategoria = new();
    private readonly ComboBox _cbTyp = new();
    private readonly ComboBox _cbPoziom = new();
    private readonly ComboBox _cbTag = new();
    private readonly TextBox _txtSzukajPytania = new();
    private readonly DataGridView _dgvPytania = CreateGrid();
    private readonly DataGridView _dgvOdpowiedzi = CreateGrid();
    private readonly Label _lblWybranePytanie = new();
    private readonly Button _btnEdytujPytanie = new();
    private readonly Button _btnUsunPytanie = new();
    private List<PytanieListRow> _pytania = new();
    private bool _loadingFilters;

    // Testy
    private readonly ComboBox _cbAutor = new();
    private readonly ComboBox _cbStatus = new();
    private readonly TextBox _txtSzukajTest = new();
    private readonly DataGridView _dgvTesty = CreateGrid();
    private readonly DataGridView _dgvPytaniaTestu = CreateGrid();
    private readonly Label _lblWybranyTest = new();
    private readonly Button _btnEdytujTest = new();
    private readonly Button _btnUsunTest = new();
    private readonly Button _btnPublikuj = new();
    private List<TestListRow> _testy = new();

    private SplitContainer? _splitPytania;
    private SplitContainer? _splitTesty;

    // Raporty
    private readonly ComboBox _cbRaport = new();
    private readonly Label _lblRaportOpis = new();
    private readonly Panel _pnlKrytKatalog = new();
    private readonly Panel _pnlKrytKategorie = new();
    private readonly Panel _pnlKrytWyniki = new();
    private readonly Panel _pnlKrytKarta = new();
    private readonly ComboBox _cbRapPrzedmiotKatalog = new();
    private readonly ComboBox _cbRapTypKatalog = new();
    private readonly ComboBox _cbRapPrzedmiotKategorie = new();
    private readonly NumericUpDown _nudRapPoziom = new();
    private readonly ComboBox _cbRapTestWyniki = new();
    private readonly ComboBox _cbRapGrupa = new();
    private readonly ComboBox _cbRapTestKarta = new();
    private readonly ComboBox _cbRapTypKarta = new();
    private readonly Label _lblRaportStatus = new();
    private readonly Button _btnOtworzOstatniRaport = new();
    private string? _ostatniRaport;

    public MainForm()
    {
        var config = AppConfig.Load();
        var db = new Db(config.ConnectionString);
        _pytaniaRepo = new PytaniaRepository(db);
        _testyRepo = new TestyRepository(db);
        _raportyRepo = new RaportyRepository(db);
        _raportService = new RaportService(_raportyRepo);

        Text = "System generowania testów — bank pytań (IBM DB2)";
        ClientSize = new Size(1400, 880);
        MinimumSize = new Size(1120, 720);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9F);

        BuildUi();
        Load += (_, _) => InitializeData();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        SetSplitter(_splitPytania, 0.45);
        SetSplitter(_splitTesty, 0.45);
    }

    private static void SetSplitter(SplitContainer? split, double ratio)
    {
        if (split is null || split.Height <= split.Panel1MinSize + split.Panel2MinSize + split.SplitterWidth)
        {
            return;
        }
        int desired = (int)(split.Height * ratio);
        int min = split.Panel1MinSize;
        int max = split.Height - split.Panel2MinSize - split.SplitterWidth;
        split.SplitterDistance = Math.Clamp(desired, min, max);
    }

    private static DataGridView CreateGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            ColumnHeadersHeight = 32,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            EnableHeadersVisualStyles = false,
            MultiSelect = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowTemplate = { Height = 26 }
        };
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 95);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        return grid;
    }

    private static DataGridViewTextBoxColumn Column(string header, string property, int width, string? format = null)
    {
        var column = new DataGridViewTextBoxColumn
        {
            HeaderText = header,
            DataPropertyName = property,
            Width = width,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        if (format is not null)
        {
            column.DefaultCellStyle.Format = format;
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        return column;
    }

    private static Button ActionButton(string text, EventHandler onClick)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            Height = 32,
            Margin = new Padding(0, 4, 8, 4),
            Padding = new Padding(8, 0, 8, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(241, 245, 249)
        };
        button.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        button.Click += onClick;
        return button;
    }

    private static Label FilterLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Margin = new Padding(0, 9, 4, 0)
    };

    private static ComboBox FilterCombo(int width) => new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = width,
        Margin = new Padding(0, 4, 14, 4)
    };

    private void BuildUi()
    {
        _tabs.Dock = DockStyle.Fill;
        _tabs.Font = new Font("Segoe UI", 9.5F);
        _tabs.TabPages.Add(BuildPytaniaTab());
        _tabs.TabPages.Add(BuildTestyTab());
        _tabs.TabPages.Add(BuildRaportyTab());

        _statusStrip.Items.Add(_statusLabel);
        _statusLabel.Text = "Baza: BANKTEST (IBM DB2) — gotowe";

        Controls.Add(_tabs);
        Controls.Add(_statusStrip);
    }

    private TabPage BuildPytaniaTab()
    {
        var page = new TabPage("Baza pytań") { BackColor = Color.FromArgb(248, 250, 252), Padding = new Padding(8) };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.FromArgb(248, 250, 252)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 126));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var filters = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = true,
            AutoScroll = false,
            BackColor = Color.White,
            Padding = new Padding(8, 6, 8, 4),
            Margin = new Padding(0)
        };

        _cbPrzedmiot.Width = 200;
        _cbKategoria.Width = 170;
        _cbTyp.Width = 160;
        _cbPoziom.Width = 80;
        _cbTag.Width = 140;
        _txtSzukajPytania.Width = 220;
        _txtSzukajPytania.Margin = new Padding(0, 4, 14, 4);
        _txtSzukajPytania.PlaceholderText = "fragment treści...";
        foreach (var combo in new[] { _cbPrzedmiot, _cbKategoria, _cbTyp, _cbPoziom, _cbTag })
        {
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Margin = new Padding(0, 4, 14, 4);
        }

        _cbPrzedmiot.SelectedIndexChanged += (_, _) => OnPrzedmiotChanged();

        var btnSzukaj = new Button
        {
            Text = "Szukaj",
            Width = 90,
            Height = 29,
            Margin = new Padding(0, 4, 8, 4),
            BackColor = Color.FromArgb(30, 58, 95),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnSzukaj.Click += (_, _) => LoadPytania();
        var btnWyczysc = new Button
        {
            Text = "Wyczyść filtry",
            AutoSize = true,
            Height = 29,
            Margin = new Padding(0, 4, 8, 4)
        };
        btnWyczysc.Click += (_, _) => ClearPytaniaFilters();

        filters.Controls.AddRange(new Control[]
        {
            FilterLabel("Przedmiot:"), _cbPrzedmiot,
            FilterLabel("Kategoria:"), _cbKategoria,
            FilterLabel("Typ:"), _cbTyp,
            FilterLabel("Poziom:"), _cbPoziom,
            FilterLabel("Tag:"), _cbTag,
            FilterLabel("Szukaj:"), _txtSzukajPytania,
            btnSzukaj, btnWyczysc
        });
        filters.SetFlowBreak(_cbTag, true);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 40,
            BackColor = Color.White,
            Padding = new Padding(8, 2, 8, 2),
            Margin = new Padding(0)
        };
        var btnDodaj = ActionButton("Dodaj pytanie", (_, _) => AddQuestion());
        _btnEdytujPytanie.Text = "Edytuj pytanie";
        ConfigureActionButton(_btnEdytujPytanie, (_, _) => EditQuestion());
        _btnUsunPytanie.Text = "Usuń pytanie";
        ConfigureActionButton(_btnUsunPytanie, (_, _) => DeleteQuestion());
        var btnOdswiez = ActionButton("Odśwież", (_, _) => LoadPytania());
        actions.Controls.AddRange(new Control[] { btnDodaj, _btnEdytujPytanie, _btnUsunPytanie, btnOdswiez });

        var filterHost = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
        filterHost.Controls.Add(filters);
        filterHost.Controls.Add(actions);

        // Grid pytań (master)
        _dgvPytania.Columns.AddRange(
            Column("Przedmiot", nameof(PytanieListRow.Przedmiot), 190),
            Column("Kategoria", nameof(PytanieListRow.Kategoria), 155),
            Column("Treść pytania", nameof(PytanieListRow.Tresc), 420),
            Column("Typ", nameof(PytanieListRow.TypOpis), 140),
            Column("Poziom", nameof(PytanieListRow.Poziom), 65),
            Column("Pkt", nameof(PytanieListRow.Punktacja), 55, "0.##"),
            Column("Tagi", nameof(PytanieListRow.Tagi), 165),
            Column("Odp.", nameof(PytanieListRow.LiczbaOdpowiedzi), 55)
        );
        _dgvPytania.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        _dgvPytania.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        _dgvPytania.SelectionChanged += (_, _) => OnPytanieSelected();
        _dgvPytania.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0) EditQuestion();
        };

        // Grid odpowiedzi (detail)
        _lblWybranePytanie.Dock = DockStyle.Top;
        _lblWybranePytanie.Height = 30;
        _lblWybranePytanie.TextAlign = ContentAlignment.MiddleLeft;
        _lblWybranePytanie.Padding = new Padding(6, 0, 0, 0);
        _lblWybranePytanie.BackColor = Color.FromArgb(226, 232, 240);
        _lblWybranePytanie.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _lblWybranePytanie.Text = "Odpowiedzi wybranego pytania";

        _dgvOdpowiedzi.Columns.AddRange(
            Column("Lp.", nameof(OdpowiedzRow.Kolejnosc), 55),
            Column("Treść odpowiedzi", nameof(OdpowiedzRow.Tresc), 700),
            Column("Poprawna", nameof(OdpowiedzRow.PoprawnaOpis), 90)
        );
        _dgvOdpowiedzi.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        _dgvOdpowiedzi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterWidth = 6,
            Margin = new Padding(0, 6, 0, 0),
            Panel1MinSize = 180,
            Panel2MinSize = 130
        };
        split.Panel1.Controls.Add(_dgvPytania);
        split.Panel2.Controls.Add(_dgvOdpowiedzi);
        split.Panel2.Controls.Add(_lblWybranePytanie);
        _splitPytania = split;

        layout.Controls.Add(filterHost, 0, 0);
        layout.Controls.Add(split, 0, 1);
        page.Controls.Add(layout);
        return page;
    }

    private static void ConfigureActionButton(Button button, EventHandler onClick)
    {
        button.AutoSize = true;
        button.Height = 32;
        button.Margin = new Padding(0, 4, 8, 4);
        button.Padding = new Padding(8, 0, 8, 0);
        button.FlatStyle = FlatStyle.Flat;
        button.BackColor = Color.FromArgb(241, 245, 249);
        button.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        button.Click += onClick;
    }

    private TabPage BuildTestyTab()
    {
        var page = new TabPage("Testy") { BackColor = Color.FromArgb(248, 250, 252), Padding = new Padding(8) };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.FromArgb(248, 250, 252)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var filters = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = true,
            AutoScroll = false,
            BackColor = Color.White,
            Padding = new Padding(8, 6, 8, 4),
            Margin = new Padding(0)
        };

        _cbAutor.Width = 230;
        _cbStatus.Width = 160;
        _txtSzukajTest.Width = 240;
        _txtSzukajTest.Margin = new Padding(0, 4, 14, 4);
        _txtSzukajTest.PlaceholderText = "kod lub nazwa testu...";
        _cbAutor.DropDownStyle = ComboBoxStyle.DropDownList;
        _cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        _cbAutor.Margin = new Padding(0, 4, 14, 4);
        _cbStatus.Margin = new Padding(0, 4, 14, 4);

        var btnSzukaj = new Button
        {
            Text = "Szukaj",
            Width = 90,
            Height = 29,
            Margin = new Padding(0, 4, 8, 4),
            BackColor = Color.FromArgb(30, 58, 95),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnSzukaj.Click += (_, _) => LoadTesty();
        var btnWyczysc = new Button
        {
            Text = "Wyczyść filtry",
            AutoSize = true,
            Height = 29,
            Margin = new Padding(0, 4, 8, 4)
        };
        btnWyczysc.Click += (_, _) => ClearTestyFilters();

        filters.Controls.AddRange(new Control[]
        {
            FilterLabel("Autor:"), _cbAutor,
            FilterLabel("Status:"), _cbStatus,
            FilterLabel("Szukaj:"), _txtSzukajTest,
            btnSzukaj, btnWyczysc
        });

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 40,
            BackColor = Color.White,
            Padding = new Padding(8, 2, 8, 2),
            Margin = new Padding(0)
        };
        var btnDodaj = ActionButton("Dodaj test", (_, _) => AddTest());
        _btnEdytujTest.Text = "Edytuj test";
        ConfigureActionButton(_btnEdytujTest, (_, _) => EditTest());
        _btnUsunTest.Text = "Usuń test";
        ConfigureActionButton(_btnUsunTest, (_, _) => DeleteTest());
        _btnPublikuj.Text = "Publikuj / cofnij publikację";
        ConfigureActionButton(_btnPublikuj, (_, _) => TogglePublication());
        var btnOdswiez = ActionButton("Odśwież", (_, _) => LoadTesty());
        actions.Controls.AddRange(new Control[] { btnDodaj, _btnEdytujTest, _btnUsunTest, _btnPublikuj, btnOdswiez });

        var filterHost = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
        filterHost.Controls.Add(filters);
        filterHost.Controls.Add(actions);

        _dgvTesty.Columns.AddRange(
            Column("Kod", nameof(TestListRow.Kod), 130),
            Column("Nazwa testu", nameof(TestListRow.Nazwa), 480),
            Column("Autor", nameof(TestListRow.Autor), 140),
            Column("Czas (min)", nameof(TestListRow.CzasTrwaniaMin), 90),
            Column("Status", nameof(TestListRow.StatusOpis), 115),
            Column("Pytania", nameof(TestListRow.LiczbaPytan), 75),
            Column("Suma pkt", nameof(TestListRow.SumaPunktow), 85, "0.##")
        );
        _dgvTesty.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        _dgvTesty.SelectionChanged += (_, _) => OnTestSelected();
        _dgvTesty.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0) EditTest();
        };

        _lblWybranyTest.Dock = DockStyle.Top;
        _lblWybranyTest.Height = 30;
        _lblWybranyTest.TextAlign = ContentAlignment.MiddleLeft;
        _lblWybranyTest.Padding = new Padding(6, 0, 0, 0);
        _lblWybranyTest.BackColor = Color.FromArgb(226, 232, 240);
        _lblWybranyTest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _lblWybranyTest.Text = "Pytania w wybranym teście";

        _dgvPytaniaTestu.Columns.AddRange(
            Column("Lp.", nameof(TestPytanieRow.Kolejnosc), 55),
            Column("Przedmiot", nameof(TestPytanieRow.Przedmiot), 180),
            Column("Treść pytania", nameof(TestPytanieRow.Tresc), 620),
            Column("Typ", nameof(TestPytanieRow.TypOpis), 120),
            Column("Poziom", nameof(TestPytanieRow.Poziom), 70),
            Column("Punkty", nameof(TestPytanieRow.Punkty), 70, "0.##"),
            Column("Czas (s)", nameof(TestPytanieRow.CzasNaPytanieS), 80)
        );
        _dgvPytaniaTestu.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterWidth = 6,
            Margin = new Padding(0, 6, 0, 0),
            Panel1MinSize = 180,
            Panel2MinSize = 130
        };
        split.Panel1.Controls.Add(_dgvTesty);
        split.Panel2.Controls.Add(_dgvPytaniaTestu);
        split.Panel2.Controls.Add(_lblWybranyTest);
        _splitTesty = split;

        layout.Controls.Add(filterHost, 0, 0);
        layout.Controls.Add(split, 0, 1);
        page.Controls.Add(layout);
        return page;
    }

    private void InitializeData()
    {
        try
        {
            LoadPytaniaLookups();
            LoadTestyLookups();
            LoadRaportyLookups();
            LoadPytania();
            LoadTesty();
            _statusLabel.Text = "Połączono z IBM DB2 (BANKTEST) — dane gotowe";
        }
        catch (Exception ex)
        {
            _statusLabel.Text = "Brak połączenia z bazą DB2";
            MessageBox.Show(this,
                "Nie udało się połączyć z bazą danych IBM DB2.\n\n" + ex.Message +
                "\n\nSprawdź, czy usługa DB2 działa i czy plik appsettings.json zawiera poprawny connection string.",
                "Błąd bazy danych", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ---------------------------------------------------------------------
    // BAZA PYTAŃ
    // ---------------------------------------------------------------------
    private void LoadPytaniaLookups()
    {
        _loadingFilters = true;
        try
        {
            _cbPrzedmiot.Items.Clear();
            _cbPrzedmiot.Items.Add(new ComboItem { Value = null, Text = "(wszystkie)" });
            foreach (var subject in _pytaniaRepo.GetPrzedmioty())
            {
                _cbPrzedmiot.Items.Add(new ComboItem
                {
                    Value = subject.Kod,
                    Text = $"{subject.Kod} — {subject.Nazwa}"
                });
            }
            _cbPrzedmiot.SelectedIndex = 0;

            _cbTyp.Items.Clear();
            _cbTyp.Items.Add(new ComboItem { Value = null, Text = "(wszystkie)" });
            _cbTyp.Items.Add(new ComboItem { Value = "JEDNOKROTNY", Text = "Jednokrotny" });
            _cbTyp.Items.Add(new ComboItem { Value = "WIELOKROTNY", Text = "Wielokrotny" });
            _cbTyp.Items.Add(new ComboItem { Value = "OTWARTY", Text = "Otwarty" });
            _cbTyp.SelectedIndex = 0;

            _cbPoziom.Items.Clear();
            _cbPoziom.Items.Add(new ComboItem { Value = null, Text = "(wszystkie)" });
            for (short level = 1; level <= 5; level++)
            {
                _cbPoziom.Items.Add(new ComboItem { Value = level, Text = level.ToString(CultureInfo.InvariantCulture) });
            }
            _cbPoziom.SelectedIndex = 0;

            _cbTag.Items.Clear();
            _cbTag.Items.Add(new ComboItem { Value = null, Text = "(wszystkie)" });
            foreach (var tag in _pytaniaRepo.GetTagi())
            {
                _cbTag.Items.Add(new ComboItem { Value = tag.Id, Text = tag.Nazwa });
            }
            _cbTag.SelectedIndex = 0;

            PopulateKategorieCombo(null);
        }
        finally
        {
            _loadingFilters = false;
        }
    }

    private void PopulateKategorieCombo(string? kodPrzedmiotu)
    {
        var previous = SelectedInt(_cbKategoria);
        _cbKategoria.Items.Clear();
        _cbKategoria.Items.Add(new ComboItem { Value = null, Text = "(wszystkie)" });
        foreach (var category in _pytaniaRepo.GetKategorie(kodPrzedmiotu))
        {
            _cbKategoria.Items.Add(new ComboItem
            {
                Value = category.Id,
                Text = kodPrzedmiotu is null ? $"{category.KodPrzedmiotu}: {category.Nazwa}" : category.Nazwa
            });
        }
        _cbKategoria.SelectedIndex = 0;
        if (previous.HasValue)
        {
            for (int i = 1; i < _cbKategoria.Items.Count; i++)
            {
                if (_cbKategoria.Items[i] is ComboItem item && Equals(item.Value, previous))
                {
                    _cbKategoria.SelectedIndex = i;
                    break;
                }
            }
        }
    }

    private void OnPrzedmiotChanged()
    {
        if (_loadingFilters)
        {
            return;
        }
        PopulateKategorieCombo(SelectedString(_cbPrzedmiot));
    }

    private static string? SelectedString(ComboBox combo) => (combo.SelectedItem as ComboItem)?.Value as string;
    private static int? SelectedInt(ComboBox combo) => (combo.SelectedItem as ComboItem)?.Value as int?;
    private static short? SelectedShort(ComboBox combo) => (combo.SelectedItem as ComboItem)?.Value as short?;

    private void ClearPytaniaFilters()
    {
        _loadingFilters = true;
        try
        {
            _cbPrzedmiot.SelectedIndex = 0;
            PopulateKategorieCombo(null);
            _cbTyp.SelectedIndex = 0;
            _cbPoziom.SelectedIndex = 0;
            _cbTag.SelectedIndex = 0;
            _txtSzukajPytania.Text = string.Empty;
        }
        finally
        {
            _loadingFilters = false;
        }
        LoadPytania();
    }

    private void LoadPytania()
    {
        try
        {
            _pytania = _pytaniaRepo.SzukajPytan(
                SelectedString(_cbPrzedmiot),
                SelectedInt(_cbKategoria),
                SelectedString(_cbTyp),
                SelectedShort(_cbPoziom),
                SelectedInt(_cbTag),
                _txtSzukajPytania.Text);

            _dgvPytania.DataSource = null;
            _dgvPytania.DataSource = _pytania;
            _statusLabel.Text = $"Baza pytań: {_pytania.Count} pytań spełnia kryteria";
            if (_pytania.Count == 0)
            {
                ShowNoQuestionSelected();
            }
            else
            {
                _dgvPytania.ClearSelection();
                _dgvPytania.CurrentCell = _dgvPytania.Rows[0].Cells[0];
                _dgvPytania.Rows[0].Selected = true;
                OnPytanieSelected();
            }
        }
        catch (Exception ex)
        {
            ShowError("Błąd wyszukiwania pytań", ex);
        }
    }

    private PytanieListRow? SelectedPytanie()
        => _dgvPytania.CurrentRow?.DataBoundItem as PytanieListRow;

    private void ShowNoQuestionSelected()
    {
        _dgvOdpowiedzi.DataSource = null;
        _lblWybranePytanie.Text = "Brak pytań dla podanych kryteriów";
        _btnEdytujPytanie.Enabled = false;
        _btnUsunPytanie.Enabled = false;
    }

    private void OnPytanieSelected()
    {
        var row = SelectedPytanie();
        if (row is null)
        {
            ShowNoQuestionSelected();
            return;
        }
        _btnEdytujPytanie.Enabled = true;
        _btnUsunPytanie.Enabled = true;
        try
        {
            var answers = _pytaniaRepo.GetOdpowiedzi(row.Id);
            _dgvOdpowiedzi.DataSource = null;
            _dgvOdpowiedzi.DataSource = answers;
            var text = row.Tresc.Length > 95 ? row.Tresc[..95] + "..." : row.Tresc;
            _lblWybranePytanie.Text = answers.Count == 0
                ? $"Odpowiedzi pytania: {text}  —  pytanie otwarte (brak wariantów odpowiedzi)"
                : $"Odpowiedzi pytania: {text}  —  wariantów: {answers.Count}";
        }
        catch (Exception ex)
        {
            ShowError("Błąd ładowania odpowiedzi", ex);
        }
    }

    private void AddQuestion()
    {
        using var form = new PytanieEditForm(_pytaniaRepo, null);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            LoadPytania();
        }
    }

    private void EditQuestion()
    {
        var row = SelectedPytanie();
        if (row is null)
        {
            MessageBox.Show(this, "Wybierz pytanie do edycji.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var form = new PytanieEditForm(_pytaniaRepo, row.Id);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            LoadPytania();
            SelectQuestionById(row.Id);
        }
    }

    private void SelectQuestionById(int id)
    {
        foreach (DataGridViewRow gridRow in _dgvPytania.Rows)
        {
            if (gridRow.DataBoundItem is PytanieListRow item && item.Id == id)
            {
                gridRow.Selected = true;
                _dgvPytania.CurrentCell = gridRow.Cells[0];
                OnPytanieSelected();
                return;
            }
        }
    }

    private void DeleteQuestion()
    {
        var row = SelectedPytanie();
        if (row is null)
        {
            MessageBox.Show(this, "Wybierz pytanie do usunięcia.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        var confirm = MessageBox.Show(this,
            $"Czy usunąć pytanie?\n\n{row.Przedmiot} / {row.Kategoria}\n{row.Tresc}",
            "Potwierdzenie usunięcia", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (confirm != DialogResult.Yes)
        {
            return;
        }
        try
        {
            _pytaniaRepo.UsunPytanie(row.Id);
            _statusLabel.Text = "Pytanie zostało usunięte";
            LoadPytania();
        }
        catch (Exception ex)
        {
            ShowError("Nie można usunąć pytania", ex);
        }
    }

    // ---------------------------------------------------------------------
    // TESTY
    // ---------------------------------------------------------------------
    private void LoadTestyLookups()
    {
        _cbAutor.Items.Clear();
        _cbAutor.Items.Add(new ComboItem { Value = null, Text = "(wszyscy)" });
        foreach (var teacher in _testyRepo.GetNauczyciele())
        {
            _cbAutor.Items.Add(new ComboItem { Value = teacher.Id, Text = teacher.Tekst });
        }
        _cbAutor.SelectedIndex = 0;

        _cbStatus.Items.Clear();
        _cbStatus.Items.Add(new ComboItem { Value = null, Text = "(wszystkie)" });
        _cbStatus.Items.Add(new ComboItem { Value = 1, Text = "Opublikowane" });
        _cbStatus.Items.Add(new ComboItem { Value = 0, Text = "Robocze" });
        _cbStatus.SelectedIndex = 0;
    }

    private void ClearTestyFilters()
    {
        _cbAutor.SelectedIndex = 0;
        _cbStatus.SelectedIndex = 0;
        _txtSzukajTest.Text = string.Empty;
        LoadTesty();
    }

    private void LoadTesty()
    {
        try
        {
            _testy = _testyRepo.SzukajTestow(
                SelectedInt(_cbAutor),
                SelectedInt(_cbStatus),
                _txtSzukajTest.Text);
            _dgvTesty.DataSource = null;
            _dgvTesty.DataSource = _testy;
            if (_testy.Count == 0)
            {
                _dgvPytaniaTestu.DataSource = null;
                _lblWybranyTest.Text = "Brak testów dla podanych kryteriów";
                _btnEdytujTest.Enabled = false;
                _btnUsunTest.Enabled = false;
                _btnPublikuj.Enabled = false;
            }
            else
            {
                _dgvTesty.ClearSelection();
                _dgvTesty.CurrentCell = _dgvTesty.Rows[0].Cells[0];
                _dgvTesty.Rows[0].Selected = true;
                OnTestSelected();
            }
            _statusLabel.Text = $"Testy: {_testy.Count} pozycji spełnia kryteria";
        }
        catch (Exception ex)
        {
            ShowError("Błąd wyszukiwania testów", ex);
        }
    }

    private TestListRow? SelectedTest()
        => _dgvTesty.CurrentRow?.DataBoundItem as TestListRow;

    private void OnTestSelected()
    {
        var row = SelectedTest();
        if (row is null)
        {
            _dgvPytaniaTestu.DataSource = null;
            _lblWybranyTest.Text = "Brak wybranego testu";
            _btnEdytujTest.Enabled = false;
            _btnUsunTest.Enabled = false;
            _btnPublikuj.Enabled = false;
            return;
        }

        _btnEdytujTest.Enabled = !row.Opublikowany;
        _btnUsunTest.Enabled = true;
        _btnPublikuj.Enabled = true;
        _btnPublikuj.Text = row.Opublikowany ? "Cofnij publikację" : "Opublikuj test";

        try
        {
            var questions = _testyRepo.GetPytaniaTestu(row.Id);
            _dgvPytaniaTestu.DataSource = null;
            _dgvPytaniaTestu.DataSource = questions;
            _lblWybranyTest.Text =
                $"Pytania w teście: {row.Kod} — {row.Nazwa}  |  pytań: {row.LiczbaPytan}, suma punktów: {row.SumaPunktow:0.##}, status: {row.StatusOpis}";
        }
        catch (Exception ex)
        {
            ShowError("Błąd ładowania pytań testu", ex);
        }
    }

    private void AddTest()
    {
        using var form = new TestEditForm(_testyRepo, null);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            LoadTesty();
        }
    }

    private void EditTest()
    {
        var row = SelectedTest();
        if (row is null)
        {
            MessageBox.Show(this, "Wybierz test do edycji.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (row.Opublikowany)
        {
            MessageBox.Show(this,
                "Opublikowanego testu nie można edytować. Najpierw cofnij publikację (możliwe, gdy test nie ma podejść studentów).",
                "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var form = new TestEditForm(_testyRepo, row.Id);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            LoadTesty();
            SelectTestById(row.Id);
        }
    }

    private void SelectTestById(int id)
    {
        foreach (DataGridViewRow gridRow in _dgvTesty.Rows)
        {
            if (gridRow.DataBoundItem is TestListRow item && item.Id == id)
            {
                gridRow.Selected = true;
                _dgvTesty.CurrentCell = gridRow.Cells[0];
                OnTestSelected();
                return;
            }
        }
    }

    private void DeleteTest()
    {
        var row = SelectedTest();
        if (row is null)
        {
            MessageBox.Show(this, "Wybierz test do usunięcia.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        var confirm = MessageBox.Show(this,
            $"Czy usunąć test {row.Kod} — {row.Nazwa}?\n\nDozwolone tylko dla testu bez podejść studentów.",
            "Potwierdzenie usunięcia", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (confirm != DialogResult.Yes)
        {
            return;
        }
        try
        {
            _testyRepo.UsunTest(row.Id);
            _statusLabel.Text = "Test został usunięty";
            LoadTesty();
        }
        catch (Exception ex)
        {
            ShowError("Nie można usunąć testu", ex);
        }
    }

    private void TogglePublication()
    {
        var row = SelectedTest();
        if (row is null)
        {
            return;
        }
        try
        {
            _testyRepo.PrzelaczPublikacje(row.Id);
            _statusLabel.Text = row.Opublikowany ? "Cofnięto publikację testu" : "Test został opublikowany";
            LoadTesty();
            SelectTestById(row.Id);
        }
        catch (Exception ex)
        {
            ShowError("Nie można zmienić statusu publikacji", ex);
        }
    }

    // ---------------------------------------------------------------------
    // RAPORTY (FastReport Open Source + OxyPlot)
    // ---------------------------------------------------------------------
    private TabPage BuildRaportyTab()
    {
        var page = new TabPage("Raporty") { BackColor = Color.FromArgb(248, 250, 252), Padding = new Padding(12) };
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, AutoScroll = true };

        var lblTytul = new Label
        {
            Text = "Raporty FastReport Open Source",
            Location = new Point(24, 18),
            AutoSize = true,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 58, 95)
        };
        var lblWstep = new Label
        {
            Text = "Wybierz raport, ustaw dwa kryteria i wygeneruj plik PDF. Raport z wykresem używa OxyPlot (PNG osadzany w raporcie FastReport).",
            Location = new Point(24, 50),
            AutoSize = true,
            ForeColor = Color.FromArgb(71, 85, 105)
        };

        var lblRaport = new Label { Text = "Raport:", Location = new Point(24, 92), AutoSize = true };
        _cbRaport.Location = new Point(110, 88);
        _cbRaport.Size = new Size(430, 28);
        _cbRaport.DropDownStyle = ComboBoxStyle.DropDownList;
        _cbRaport.Items.AddRange(new object[]
        {
            new ComboItem { Value = RodzajRaportu.KatalogPytan, Text = "1. Katalog pytań (tabela)" },
            new ComboItem { Value = RodzajRaportu.PytaniaWKategoriach, Text = "2. Pytania według kategorii (grupowanie)" },
            new ComboItem { Value = RodzajRaportu.WynikiWedlugGrup, Text = "3. Wyniki według grup (wykres + tabela)" },
            new ComboItem { Value = RodzajRaportu.KartaTestu, Text = "4. Karta testu (formularz)" }
        });
        _cbRaport.SelectedIndexChanged += (_, _) => SwitchRaport();

        _lblRaportOpis.Location = new Point(24, 126);
        _lblRaportOpis.Size = new Size(1260, 24);
        _lblRaportOpis.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _lblRaportOpis.ForeColor = Color.FromArgb(30, 58, 95);
        _lblRaportOpis.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        var grpKryteria = new GroupBox
        {
            Text = "Kryteria raportu (ustawiane z poziomu aplikacji)",
            Location = new Point(24, 158),
            Size = new Size(960, 180),
            Anchor = AnchorStyles.Top | AnchorStyles.Left
        };

        _pnlKrytKatalog.Location = new Point(16, 28);
        _pnlKrytKatalog.Size = new Size(920, 130);
        _pnlKrytKatalog.Controls.AddRange(new Control[]
        {
            new Label { Text = "Przedmiot:", Location = new Point(0, 14), AutoSize = true },
            LayoutCombo(_cbRapPrzedmiotKatalog, new Point(120, 9), 340),
            new Label { Text = "Typ pytań:", Location = new Point(490, 14), AutoSize = true },
            LayoutCombo(_cbRapTypKatalog, new Point(610, 9), 230),
            new Label { Location = new Point(0, 56), Size = new Size(900, 40), ForeColor = Color.DimGray,
                Text = "Kryterium 1: przedmiot. Kryterium 2: typ pytania (wszystkie / jednokrotny / wielokrotny / otwarty).\nRaport tabelaryczny: kategoria, przedmiot, treść, typ, poziom, punktacja, liczba odpowiedzi i tagi." }
        });

        _pnlKrytKategorie.Location = new Point(16, 28);
        _pnlKrytKategorie.Size = new Size(920, 130);
        _nudRapPoziom.Location = new Point(660, 9);
        _nudRapPoziom.Size = new Size(70, 27);
        _nudRapPoziom.Minimum = 1;
        _nudRapPoziom.Maximum = 5;
        _nudRapPoziom.Value = 1;
        _pnlKrytKategorie.Controls.AddRange(new Control[]
        {
            new Label { Text = "Przedmiot:", Location = new Point(0, 14), AutoSize = true },
            LayoutCombo(_cbRapPrzedmiotKategorie, new Point(120, 9), 340),
            new Label { Text = "Minimalny poziom:", Location = new Point(490, 14), AutoSize = true },
            _nudRapPoziom,
            new Label { Location = new Point(0, 56), Size = new Size(900, 40), ForeColor = Color.DimGray,
                Text = "Kryterium 1: przedmiot. Kryterium 2: minimalny poziom trudności (1–5).\nRaport z grupowaniem: pytania są dzielone na kategorie (nagłówki grup), z liczbą pytań w nagłówku raportu." }
        });

        _pnlKrytWyniki.Location = new Point(16, 28);
        _pnlKrytWyniki.Size = new Size(920, 130);
        _pnlKrytWyniki.Controls.AddRange(new Control[]
        {
            new Label { Text = "Test:", Location = new Point(0, 14), AutoSize = true },
            LayoutCombo(_cbRapTestWyniki, new Point(55, 9), 470),
            new Label { Text = "Grupa:", Location = new Point(545, 14), AutoSize = true },
            LayoutCombo(_cbRapGrupa, new Point(610, 9), 290),
            new Label { Location = new Point(0, 56), Size = new Size(900, 40), ForeColor = Color.DimGray,
                Text = "Kryterium 1: test. Kryterium 2: grupa (wszystkie lub konkretna grupa).\nRaport z wykresem: poziomy wykres słupkowy OxyPlot (średni wynik %) oraz tabela statystyk (podejścia, średnia, min, max, zdane, zdawalność; próg 50%)." }
        });

        _pnlKrytKarta.Location = new Point(16, 28);
        _pnlKrytKarta.Size = new Size(920, 130);
        _pnlKrytKarta.Controls.AddRange(new Control[]
        {
            new Label { Text = "Test:", Location = new Point(0, 14), AutoSize = true },
            LayoutCombo(_cbRapTestKarta, new Point(55, 9), 470),
            new Label { Text = "Typ pytań:", Location = new Point(545, 14), AutoSize = true },
            LayoutCombo(_cbRapTypKarta, new Point(665, 9), 225),
            new Label { Location = new Point(0, 56), Size = new Size(900, 40), ForeColor = Color.DimGray,
                Text = "Kryterium 1: test. Kryterium 2: typ pytań (wszystkie / jednokrotny / wielokrotny / otwarty).\nRaport w formie formularza: pola nagłówka testu, a poniżej lista pytań z wariantami odpowiedzi." }
        });

        grpKryteria.Controls.AddRange(new Control[] { _pnlKrytKatalog, _pnlKrytKategorie, _pnlKrytWyniki, _pnlKrytKarta });

        var btnGeneruj = new Button
        {
            Text = "Generuj PDF...",
            Location = new Point(24, 354),
            Size = new Size(170, 40),
            BackColor = Color.FromArgb(30, 58, 95),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
        };
        btnGeneruj.Click += (_, _) => GenerateReport();

        _btnOtworzOstatniRaport.Text = "Otwórz ostatni raport";
        _btnOtworzOstatniRaport.Location = new Point(204, 354);
        _btnOtworzOstatniRaport.Size = new Size(180, 40);
        _btnOtworzOstatniRaport.Enabled = false;
        _btnOtworzOstatniRaport.Click += (_, _) => OpenLastReport();

        _lblRaportStatus.Location = new Point(404, 364);
        _lblRaportStatus.Size = new Size(900, 22);
        _lblRaportStatus.AutoEllipsis = true;
        _lblRaportStatus.ForeColor = Color.FromArgb(71, 85, 105);
        _lblRaportStatus.Text = "Nie wygenerowano jeszcze raportu w tej sesji.";

        var grpInfo = new GroupBox
        {
            Text = "Informacje o raportach i integracji",
            Location = new Point(24, 414),
            Size = new Size(960, 230),
            Anchor = AnchorStyles.Top | AnchorStyles.Left
        };
        var lblInfo = new Label
        {
            Location = new Point(16, 26),
            Size = new Size(928, 190),
            ForeColor = Color.FromArgb(51, 65, 85),
            Text =
                "Raport 1 — Katalog pytań: tabela pytań wybranego przedmiotu (kryteria: przedmiot, typ pytań).\r\n" +
                "Raport 2 — Pytania według kategorii: raport z grupowaniem po kategoriach (kryteria: przedmiot, minimalny poziom trudności).\r\n" +
                "Raport 3 — Wyniki według grup: wykres słupkowy OxyPlot + tabela statystyk (kryteria: test, grupa).\r\n" +
                "Raport 4 — Karta testu: formularz z danymi testu i listą pytań (kryteria: test, typ pytań).\r\n\r\n" +
                "Integracja: aplikacja pobiera dane z IBM DB2, buduje raport w FastReport Open Source, generuje wykres PNG przez OxyPlot " +
                "i eksportuje całość do PDF (FastReport.OpenSource.Export.PdfSimple). Po wygenerowaniu raport można od razu otworzyć w systemowej przeglądarce PDF.\r\n\r\n" +
                "Przykładowe raporty (po dwa warianty kryteriów dla każdego raportu) znajdują się w katalogu raporty/przyklady."
        };
        grpInfo.Controls.Add(lblInfo);

        panel.Controls.AddRange(new Control[]
        {
            lblTytul, lblWstep, lblRaport, _cbRaport, _lblRaportOpis, grpKryteria,
            btnGeneruj, _btnOtworzOstatniRaport, _lblRaportStatus, grpInfo
        });
        page.Controls.Add(panel);
        return page;
    }

    private static ComboBox LayoutCombo(ComboBox combo, Point location, int width)
    {
        combo.Location = location;
        combo.Size = new Size(width, 28);
        combo.DropDownStyle = ComboBoxStyle.DropDownList;
        return combo;
    }

    private void LoadRaportyLookups()
    {
        var przedmioty = _pytaniaRepo.GetPrzedmioty();

        void FillPrzedmioty(ComboBox combo)
        {
            combo.Items.Clear();
            foreach (var subject in przedmioty)
            {
                combo.Items.Add(new ComboItem { Value = subject.Kod, Text = $"{subject.Kod} — {subject.Nazwa}" });
            }
            int index = 0;
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (combo.Items[i] is ComboItem item && Equals(item.Value, "BD1"))
                {
                    index = i;
                    break;
                }
            }
            if (combo.Items.Count > 0)
            {
                combo.SelectedIndex = index;
            }
        }

        static void FillTypy(ComboBox combo)
        {
            combo.Items.Clear();
            combo.Items.Add(new ComboItem { Value = null, Text = "(wszystkie)" });
            combo.Items.Add(new ComboItem { Value = "JEDNOKROTNY", Text = "Jednokrotnego wyboru" });
            combo.Items.Add(new ComboItem { Value = "WIELOKROTNY", Text = "Wielokrotnego wyboru" });
            combo.Items.Add(new ComboItem { Value = "OTWARTY", Text = "Otwarte" });
            combo.SelectedIndex = 0;
        }

        FillPrzedmioty(_cbRapPrzedmiotKatalog);
        FillPrzedmioty(_cbRapPrzedmiotKategorie);
        FillTypy(_cbRapTypKatalog);
        FillTypy(_cbRapTypKarta);

        var testy = _raportyRepo.GetTesty();
        void FillTesty(ComboBox combo)
        {
            combo.Items.Clear();
            foreach (var test in testy)
            {
                combo.Items.Add(new ComboItem { Value = test.Id, Text = test.Opis });
            }
            int index = 0;
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (combo.Items[i] is ComboItem item && item.Text.StartsWith("SQL-01", StringComparison.Ordinal))
                {
                    index = i;
                    break;
                }
            }
            if (combo.Items.Count > 0)
            {
                combo.SelectedIndex = index;
            }
        }

        FillTesty(_cbRapTestWyniki);
        FillTesty(_cbRapTestKarta);

        _cbRapGrupa.Items.Clear();
        _cbRapGrupa.Items.Add(new ComboItem { Value = null, Text = "(wszystkie grupy)" });
        foreach (var grupa in _raportyRepo.GetGrupy())
        {
            _cbRapGrupa.Items.Add(new ComboItem { Value = grupa.Id, Text = grupa.Opis });
        }
        _cbRapGrupa.SelectedIndex = 0;

        if (_cbRaport.Items.Count > 0)
        {
            _cbRaport.SelectedIndex = 0;
        }
        SwitchRaport();
    }

    private RodzajRaportu SelectedReportKind()
        => (_cbRaport.SelectedItem as ComboItem)?.Value is RodzajRaportu kind ? kind : RodzajRaportu.KatalogPytan;

    private void SwitchRaport()
    {
        if (_cbRaport.SelectedItem is not ComboItem)
        {
            return;
        }
        var kind = SelectedReportKind();
        _pnlKrytKatalog.Visible = kind == RodzajRaportu.KatalogPytan;
        _pnlKrytKategorie.Visible = kind == RodzajRaportu.PytaniaWKategoriach;
        _pnlKrytWyniki.Visible = kind == RodzajRaportu.WynikiWedlugGrup;
        _pnlKrytKarta.Visible = kind == RodzajRaportu.KartaTestu;
        _lblRaportOpis.Text = kind switch
        {
            RodzajRaportu.KatalogPytan => "Katalog pytań — tabelaryczny wykaz pytań. Kryteria: przedmiot i typ pytania.",
            RodzajRaportu.PytaniaWKategoriach => "Pytania według kategorii — raport z grupowaniem. Kryteria: przedmiot i minimalny poziom trudności.",
            RodzajRaportu.WynikiWedlugGrup => "Wyniki według grup — wykres OxyPlot + tabela. Kryteria: test i grupa.",
            RodzajRaportu.KartaTestu => "Karta testu — formularz z nagłówkiem testu i listą pytań. Kryteria: test i typ pytań.",
            _ => string.Empty
        };
    }

    private void GenerateReport()
    {
        try
        {
            var kind = SelectedReportKind();
            var kryteria = new KryteriaRaportu { Rodzaj = kind };
            string baseName;

            switch (kind)
            {
                case RodzajRaportu.KatalogPytan:
                {
                    var kod = SelectedString(_cbRapPrzedmiotKatalog);
                    if (string.IsNullOrWhiteSpace(kod))
                    {
                        MessageBox.Show(this, "Wybierz przedmiot.", "Kryteria raportu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    var typ = SelectedString(_cbRapTypKatalog);
                    kryteria.KodPrzedmiotu = kod;
                    kryteria.TypPytania = typ;
                    baseName = $"raport_katalog_{kod}_{(typ ?? "wszystkie").ToLowerInvariant()}";
                    break;
                }
                case RodzajRaportu.PytaniaWKategoriach:
                {
                    var kod = SelectedString(_cbRapPrzedmiotKategorie);
                    if (string.IsNullOrWhiteSpace(kod))
                    {
                        MessageBox.Show(this, "Wybierz przedmiot.", "Kryteria raportu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    kryteria.KodPrzedmiotu = kod;
                    kryteria.MinimalnyPoziom = (short)_nudRapPoziom.Value;
                    baseName = $"raport_kategorie_{kod}_poziom{(int)_nudRapPoziom.Value}";
                    break;
                }
                case RodzajRaportu.WynikiWedlugGrup:
                {
                    if (SelectedInt(_cbRapTestWyniki) is not int idTestu)
                    {
                        MessageBox.Show(this, "Wybierz test.", "Kryteria raportu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    var idGrupy = SelectedInt(_cbRapGrupa);
                    kryteria.IdTestu = idTestu;
                    kryteria.IdGrupy = idGrupy;
                    var testKod = ((ComboItem)_cbRapTestWyniki.SelectedItem!).Text.Split(' ')[0];
                    var grupaKod = idGrupy.HasValue ? ((ComboItem)_cbRapGrupa.SelectedItem!).Text.Split(' ')[0] : "wszystkie_grupy";
                    baseName = $"raport_wyniki_{testKod}_{grupaKod}";
                    break;
                }
                case RodzajRaportu.KartaTestu:
                {
                    if (SelectedInt(_cbRapTestKarta) is not int idTestu)
                    {
                        MessageBox.Show(this, "Wybierz test.", "Kryteria raportu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    var typ = SelectedString(_cbRapTypKarta);
                    kryteria.IdTestu = idTestu;
                    kryteria.TypPytanKarta = typ;
                    var testKod = ((ComboItem)_cbRapTestKarta.SelectedItem!).Text.Split(' ')[0];
                    baseName = $"raport_karta_{testKod}_{(typ ?? "wszystkie").ToLowerInvariant()}";
                    break;
                }
                default:
                    return;
            }

            var katalogRaportow = Path.Combine(Environment.CurrentDirectory, "raporty");
            using var dialog = new SaveFileDialog
            {
                Title = "Zapisz raport PDF",
                Filter = "Dokument PDF (*.pdf)|*.pdf",
                DefaultExt = "pdf",
                AddExtension = true,
                OverwritePrompt = true,
                FileName = baseName + ".pdf",
                InitialDirectory = Directory.Exists(katalogRaportow) ? katalogRaportow : Environment.CurrentDirectory
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            UseWaitCursor = true;
            _lblRaportStatus.Text = "Generowanie raportu...";
            Application.DoEvents();
            _raportService.GenerujPdf(kryteria, dialog.FileName);
            _ostatniRaport = dialog.FileName;
            _btnOtworzOstatniRaport.Enabled = true;
            _lblRaportStatus.Text = $"Zapisano raport: {dialog.FileName}";
            _statusLabel.Text = "Raport PDF został wygenerowany";
            UseWaitCursor = false;

            var answer = MessageBox.Show(this,
                $"Raport PDF został wygenerowany:\n{dialog.FileName}\n\nCzy otworzyć plik?",
                "Raport gotowy", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (answer == DialogResult.Yes)
            {
                OpenLastReport();
            }
        }
        catch (Exception ex)
        {
            UseWaitCursor = false;
            ShowError("Błąd generowania raportu", ex);
        }
    }

    private void OpenLastReport()
    {
        if (string.IsNullOrWhiteSpace(_ostatniRaport) || !File.Exists(_ostatniRaport))
        {
            MessageBox.Show(this, "Brak wygenerowanego raportu do otwarcia.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        try
        {
            Process.Start(new ProcessStartInfo { FileName = _ostatniRaport, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            ShowError("Nie można otworzyć pliku PDF", ex);
        }
    }

    private void ShowError(string title, Exception ex)
    {
        MessageBox.Show(this, ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        _statusLabel.Text = title;
    }
}
