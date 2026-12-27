namespace SystemGenerowaniaTestow;

public sealed class TestEditForm : Form
{
    private readonly TestyRepository _repository;
    private readonly int? _testId;

    private readonly ComboBox _cbNauczyciel = new();
    private readonly TextBox _txtKod = new();
    private readonly TextBox _txtNazwa = new();
    private readonly NumericUpDown _nudCzas = new();
    private readonly CheckedListBox _clbPytania = new();

    public TestEditForm(TestyRepository repository, int? testId)
    {
        _repository = repository;
        _testId = testId;

        Text = testId.HasValue ? "Edycja testu" : "Dodawanie testu";
        ClientSize = new Size(900, 730);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        Font = new Font("Segoe UI", 9F);

        BuildControls();
        LoadLookups();
        if (testId.HasValue)
        {
            LoadTest(testId.Value);
        }
    }

    private void BuildControls()
    {
        var lblNauczyciel = new Label { Text = "Autor (nauczyciel):", Location = new Point(20, 22), AutoSize = true };
        _cbNauczyciel.Location = new Point(160, 18);
        _cbNauczyciel.Size = new Size(300, 28);
        _cbNauczyciel.DropDownStyle = ComboBoxStyle.DropDownList;

        var lblKod = new Label { Text = "Kod testu:", Location = new Point(490, 22), AutoSize = true };
        _txtKod.Location = new Point(590, 18);
        _txtKod.Size = new Size(150, 27);
        _txtKod.MaxLength = 20;

        var lblNazwa = new Label { Text = "Nazwa testu:", Location = new Point(20, 60), AutoSize = true };
        _txtNazwa.Location = new Point(160, 56);
        _txtNazwa.Size = new Size(580, 27);
        _txtNazwa.MaxLength = 150;

        var lblCzas = new Label { Text = "Czas (min):", Location = new Point(20, 98), AutoSize = true };
        _nudCzas.Location = new Point(160, 94);
        _nudCzas.Size = new Size(80, 27);
        _nudCzas.Minimum = 5;
        _nudCzas.Maximum = 300;
        _nudCzas.Value = 45;

        var lblInfo = new Label
        {
            Text = "Nowy test zapisuje się jako roboczy. Punkty i czas 300 s pochodzą z banku pytań.",
            Location = new Point(260, 98),
            AutoSize = true,
            ForeColor = Color.DimGray
        };

        var grpPytania = new GroupBox
        {
            Text = "Pytania w teście (zaznacz co najmniej jedno; kolejność według listy)",
            Location = new Point(20, 135),
            Size = new Size(860, 515)
        };
        _clbPytania.Location = new Point(12, 24);
        _clbPytania.Size = new Size(836, 478);
        _clbPytania.CheckOnClick = true;
        _clbPytania.IntegralHeight = false;
        _clbPytania.Font = new Font("Consolas", 9F);
        grpPytania.Controls.Add(_clbPytania);

        var btnZapisz = new Button
        {
            Text = "Zapisz",
            Location = new Point(660, 675),
            Size = new Size(100, 36),
            BackColor = Color.FromArgb(30, 58, 95),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnZapisz.Click += (_, _) => SaveTest();
        var btnAnuluj = new Button
        {
            Text = "Anuluj",
            Location = new Point(770, 675),
            Size = new Size(100, 36),
            DialogResult = DialogResult.Cancel
        };

        Controls.AddRange(new Control[]
        {
            lblNauczyciel, _cbNauczyciel, lblKod, _txtKod, lblNazwa, _txtNazwa, lblCzas, _nudCzas,
            lblInfo, grpPytania, btnZapisz, btnAnuluj
        });
        AcceptButton = btnZapisz;
        CancelButton = btnAnuluj;
    }

    private void LoadLookups()
    {
        _cbNauczyciel.Items.Clear();
        foreach (var teacher in _repository.GetNauczyciele())
        {
            _cbNauczyciel.Items.Add(teacher);
        }
        if (_cbNauczyciel.Items.Count > 0)
        {
            _cbNauczyciel.SelectedIndex = 0;
        }

        _clbPytania.Items.Clear();
        foreach (var question in _repository.GetPytaniaDoWyboru())
        {
            _clbPytania.Items.Add(question);
        }
    }

    private void LoadTest(int id)
    {
        var model = _repository.GetTest(id);
        if (model is null)
        {
            MessageBox.Show(this, "Nie znaleziono testu do edycji.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        for (int i = 0; i < _cbNauczyciel.Items.Count; i++)
        {
            if (_cbNauczyciel.Items[i] is NauczycielItem teacher && teacher.Id == model.IdNauczyciela)
            {
                _cbNauczyciel.SelectedIndex = i;
                break;
            }
        }
        _txtKod.Text = model.Kod;
        _txtNazwa.Text = model.Nazwa;
        _nudCzas.Value = Math.Clamp((int)model.CzasTrwaniaMin, (int)_nudCzas.Minimum, (int)_nudCzas.Maximum);

        for (int i = 0; i < _clbPytania.Items.Count; i++)
        {
            if (_clbPytania.Items[i] is PytanieWyborItem item && model.PytaniaIds.Contains(item.Id))
            {
                _clbPytania.SetItemChecked(i, true);
            }
        }
    }

    private void SaveTest()
    {
        if (_cbNauczyciel.SelectedItem is not NauczycielItem teacher)
        {
            MessageBox.Show(this, "Wybierz autora testu.", "Walidacja", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var kod = _txtKod.Text.Trim();
        var nazwa = _txtNazwa.Text.Trim();
        if (kod.Length == 0 || nazwa.Length == 0)
        {
            MessageBox.Show(this, "Podaj kod i nazwę testu.", "Walidacja", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var selected = _clbPytania.CheckedItems.OfType<PytanieWyborItem>().Select(p => p.Id).ToList();
        if (selected.Count == 0)
        {
            MessageBox.Show(this, "Zaznacz co najmniej jedno pytanie.", "Walidacja", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var model = new TestEditModel
        {
            Id = _testId,
            IdNauczyciela = teacher.Id,
            Kod = kod,
            Nazwa = nazwa,
            CzasTrwaniaMin = (short)_nudCzas.Value,
            PytaniaIds = selected
        };

        try
        {
            if (_testId.HasValue)
            {
                _repository.EdytujTest(model);
            }
            else
            {
                _repository.DodajTest(model);
            }
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Błąd zapisu testu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
