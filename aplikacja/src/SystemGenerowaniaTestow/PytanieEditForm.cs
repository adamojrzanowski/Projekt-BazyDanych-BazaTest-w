using System.ComponentModel;

namespace SystemGenerowaniaTestow;

public sealed class PytanieEditForm : Form
{
    private readonly PytaniaRepository _repository;
    private readonly int? _questionId;
    private readonly BindingList<OdpowiedzEdit> _answers = new();
    private readonly List<TagItem> _tags;

    private readonly ComboBox _cbPrzedmiot = new();
    private readonly ComboBox _cbKategoria = new();
    private readonly ComboBox _cbTyp = new();
    private readonly NumericUpDown _nudPoziom = new();
    private readonly NumericUpDown _nudPunktacja = new();
    private readonly TextBox _txtTresc = new();
    private readonly DataGridView _dgvOdpowiedzi = new();
    private readonly CheckedListBox _clbTagi = new();
    private readonly GroupBox _grpOdpowiedzi = new();
    private bool _loading;

    public PytanieEditForm(PytaniaRepository repository, int? questionId)
    {
        _repository = repository;
        _questionId = questionId;
        _tags = repository.GetTagi();

        Text = questionId.HasValue ? "Edycja pytania" : "Dodawanie pytania";
        ClientSize = new Size(900, 760);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        Font = new Font("Segoe UI", 9F);

        BuildControls();
        LoadLookups();
        if (questionId.HasValue)
        {
            LoadQuestion(questionId.Value);
        }
        else
        {
            SelectDefaultType();
            EnsureClosedAnswerRows();
        }
        UpdateAnswerArea();
    }

    private void BuildControls()
    {
        var lblPrzedmiot = new Label { Text = "Przedmiot:", Location = new Point(20, 22), AutoSize = true };
        _cbPrzedmiot.Location = new Point(130, 18);
        _cbPrzedmiot.Size = new Size(320, 28);
        _cbPrzedmiot.DropDownStyle = ComboBoxStyle.DropDownList;
        _cbPrzedmiot.SelectedIndexChanged += (_, _) => OnSubjectChanged();

        var lblKategoria = new Label { Text = "Kategoria:", Location = new Point(20, 58), AutoSize = true };
        _cbKategoria.Location = new Point(130, 54);
        _cbKategoria.Size = new Size(320, 28);
        _cbKategoria.DropDownStyle = ComboBoxStyle.DropDownList;

        var lblTyp = new Label { Text = "Typ:", Location = new Point(500, 22), AutoSize = true };
        _cbTyp.Location = new Point(610, 18);
        _cbTyp.Size = new Size(180, 28);
        _cbTyp.DropDownStyle = ComboBoxStyle.DropDownList;
        _cbTyp.Items.AddRange(new object[]
        {
            new ComboItem { Value = "JEDNOKROTNY", Text = "Jednokrotnego wyboru" },
            new ComboItem { Value = "WIELOKROTNY", Text = "Wielokrotnego wyboru" },
            new ComboItem { Value = "OTWARTY", Text = "Otwarte" }
        });
        _cbTyp.SelectedIndexChanged += (_, _) => OnTypeChanged();

        var lblPoziom = new Label { Text = "Poziom 1-5:", Location = new Point(500, 58), AutoSize = true };
        _nudPoziom.Location = new Point(610, 54);
        _nudPoziom.Size = new Size(70, 27);
        _nudPoziom.Minimum = 1;
        _nudPoziom.Maximum = 5;
        _nudPoziom.Value = 2;

        var lblPunktacja = new Label { Text = "Punktacja:", Location = new Point(695, 58), AutoSize = true };
        _nudPunktacja.Location = new Point(780, 54);
        _nudPunktacja.Size = new Size(90, 27);
        _nudPunktacja.DecimalPlaces = 2;
        _nudPunktacja.Increment = 0.5M;
        _nudPunktacja.Minimum = 0.5M;
        _nudPunktacja.Maximum = 50M;
        _nudPunktacja.Value = 1M;

        var lblTresc = new Label { Text = "Treść pytania:", Location = new Point(20, 98), AutoSize = true };
        _txtTresc.Location = new Point(130, 94);
        _txtTresc.Size = new Size(740, 92);
        _txtTresc.Multiline = true;
        _txtTresc.ScrollBars = ScrollBars.Vertical;

        _grpOdpowiedzi.Text = "Warianty odpowiedzi (dla pytań zamkniętych; zaznacz poprawne)";
        _grpOdpowiedzi.Location = new Point(20, 200);
        _grpOdpowiedzi.Size = new Size(850, 255);

        _dgvOdpowiedzi.Location = new Point(12, 24);
        _dgvOdpowiedzi.Size = new Size(826, 219);
        _dgvOdpowiedzi.AutoGenerateColumns = false;
        _dgvOdpowiedzi.AllowUserToAddRows = true;
        _dgvOdpowiedzi.AllowUserToDeleteRows = true;
        _dgvOdpowiedzi.AllowUserToResizeRows = false;
        _dgvOdpowiedzi.RowHeadersWidth = 28;
        _dgvOdpowiedzi.SelectionMode = DataGridViewSelectionMode.CellSelect;
        _dgvOdpowiedzi.EditMode = DataGridViewEditMode.EditOnEnter;
        _dgvOdpowiedzi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        var colTresc = new DataGridViewTextBoxColumn
        {
            HeaderText = "Treść odpowiedzi",
            DataPropertyName = nameof(OdpowiedzEdit.Tresc),
            Width = 700
        };
        var colPoprawna = new DataGridViewCheckBoxColumn
        {
            HeaderText = "Poprawna",
            DataPropertyName = nameof(OdpowiedzEdit.Poprawna),
            Width = 90
        };
        _dgvOdpowiedzi.Columns.AddRange(colTresc, colPoprawna);
        _dgvOdpowiedzi.DataSource = _answers;
        _grpOdpowiedzi.Controls.Add(_dgvOdpowiedzi);

        var grpTagi = new GroupBox
        {
            Text = "Tagi (opcjonalnie, można zaznaczyć wiele)",
            Location = new Point(20, 465),
            Size = new Size(850, 150)
        };
        _clbTagi.Location = new Point(12, 24);
        _clbTagi.Size = new Size(826, 114);
        _clbTagi.CheckOnClick = true;
        _clbTagi.MultiColumn = true;
        _clbTagi.ColumnWidth = 137;
        _clbTagi.HorizontalScrollbar = false;
        _clbTagi.IntegralHeight = false;
        _clbTagi.Font = new Font("Segoe UI", 8.25F);
        foreach (var tag in _tags)
        {
            _clbTagi.Items.Add(tag);
        }
        grpTagi.Controls.Add(_clbTagi);

        var btnZapisz = new Button
        {
            Text = "Zapisz",
            Location = new Point(660, 705),
            Size = new Size(100, 36),
            BackColor = Color.FromArgb(30, 58, 95),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnZapisz.Click += (_, _) => SaveQuestion();
        var btnAnuluj = new Button
        {
            Text = "Anuluj",
            Location = new Point(770, 705),
            Size = new Size(100, 36),
            DialogResult = DialogResult.Cancel
        };

        Controls.AddRange(new Control[]
        {
            lblPrzedmiot, _cbPrzedmiot, lblKategoria, _cbKategoria,
            lblTyp, _cbTyp, lblPoziom, _nudPoziom, lblPunktacja, _nudPunktacja,
            lblTresc, _txtTresc, _grpOdpowiedzi, grpTagi, btnZapisz, btnAnuluj
        });
        AcceptButton = btnZapisz;
        CancelButton = btnAnuluj;
    }

    private void LoadLookups()
    {
        _loading = true;
        try
        {
            _cbPrzedmiot.Items.Clear();
            foreach (var subject in _repository.GetPrzedmioty())
            {
                _cbPrzedmiot.Items.Add(new ComboItem
                {
                    Value = subject.Kod,
                    Text = $"{subject.Kod} — {subject.Nazwa}"
                });
            }
        }
        finally
        {
            _loading = false;
        }
    }

    private ComboItem? SelectedItem(ComboBox combo) => combo.SelectedItem as ComboItem;

    private void SelectComboByValue(ComboBox combo, object? value)
    {
        for (int i = 0; i < combo.Items.Count; i++)
        {
            if (combo.Items[i] is ComboItem item && Equals(item.Value, value))
            {
                combo.SelectedIndex = i;
                return;
            }
        }
        if (combo.Items.Count > 0)
        {
            combo.SelectedIndex = 0;
        }
    }

    private void LoadCategories(int? selectId)
    {
        _loading = true;
        try
        {
            _cbKategoria.Items.Clear();
            _cbKategoria.Items.Add(new ComboItem { Value = null, Text = "— brak kategorii —" });
            var subject = SelectedItem(_cbPrzedmiot);
            if (subject?.Value is string kod)
            {
                foreach (var category in _repository.GetKategorie(kod))
                {
                    _cbKategoria.Items.Add(new ComboItem
                    {
                        Value = category.Id,
                        Text = category.Nazwa
                    });
                }
            }
            SelectComboByValue(_cbKategoria, selectId);
        }
        finally
        {
            _loading = false;
        }
    }

    private void OnSubjectChanged()
    {
        if (_loading)
        {
            return;
        }
        LoadCategories(null);
    }

    private void SelectDefaultType()
    {
        _loading = true;
        _cbTyp.SelectedIndex = 0;
        _loading = false;
        _cbPrzedmiot.SelectedIndex = 0;
        LoadCategories(null);
    }

    private void OnTypeChanged()
    {
        if (_loading)
        {
            return;
        }
        if (SelectedType() != "OTWARTY" && _answers.Count == 0)
        {
            AddBlankAnswers(4);
        }
        UpdateAnswerArea();
    }

    private string SelectedType()
        => SelectedItem(_cbTyp)?.Value as string ?? "JEDNOKROTNY";

    private void UpdateAnswerArea()
    {
        bool isOpen = SelectedType() == "OTWARTY";
        _dgvOdpowiedzi.Enabled = !isOpen;
        _grpOdpowiedzi.Text = isOpen
            ? "Warianty odpowiedzi — pytanie otwarte nie ma wariantów odpowiedzi"
            : "Warianty odpowiedzi (dla pytań zamkniętych; zaznacz poprawne)";
    }

    private void AddBlankAnswers(int count)
    {
        for (int i = 0; i < count; i++)
        {
            _answers.Add(new OdpowiedzEdit { Tresc = string.Empty, Poprawna = false });
        }
    }

    private void EnsureClosedAnswerRows()
    {
        if (SelectedType() != "OTWARTY" && _answers.Count == 0)
        {
            AddBlankAnswers(4);
        }
    }

    private void LoadQuestion(int id)
    {
        var model = _repository.GetPytanie(id);
        if (model is null)
        {
            MessageBox.Show(this, "Nie znaleziono pytania do edycji.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _loading = true;
        try
        {
            SelectComboByValue(_cbPrzedmiot, model.KodPrzedmiotu);
            LoadCategories(model.IdKategorii);
            SelectComboByValue(_cbTyp, model.Typ);
            _nudPoziom.Value = Math.Clamp((int)model.Poziom, (int)_nudPoziom.Minimum, (int)_nudPoziom.Maximum);
            _nudPunktacja.Value = Math.Clamp(model.Punktacja, _nudPunktacja.Minimum, _nudPunktacja.Maximum);
            _txtTresc.Text = model.Tresc;

            _answers.Clear();
            if (model.Typ != "OTWARTY")
            {
                foreach (var answer in model.Odpowiedzi)
                {
                    _answers.Add(new OdpowiedzEdit { Tresc = answer.Tresc, Poprawna = answer.Poprawna });
                }
                if (_answers.Count == 0)
                {
                    AddBlankAnswers(4);
                }
            }
            else
            {
                foreach (var answer in model.Odpowiedzi)
                {
                    _answers.Add(new OdpowiedzEdit { Tresc = answer.Tresc, Poprawna = answer.Poprawna });
                }
            }

            for (int i = 0; i < _clbTagi.Items.Count; i++)
            {
                if (_clbTagi.Items[i] is TagItem tag && model.TagiIds.Contains(tag.Id))
                {
                    _clbTagi.SetItemChecked(i, true);
                }
            }
        }
        finally
        {
            _loading = false;
        }
    }

    private void SaveQuestion()
    {
        _dgvOdpowiedzi.EndEdit();
        _dgvOdpowiedzi.CurrentCell = null;

        var subject = SelectedItem(_cbPrzedmiot);
        if (subject?.Value is not string kodPrzedmiotu || string.IsNullOrWhiteSpace(kodPrzedmiotu))
        {
            MessageBox.Show(this, "Wybierz przedmiot.", "Walidacja", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var tresc = _txtTresc.Text.Trim();
        if (tresc.Length == 0)
        {
            MessageBox.Show(this, "Podaj treść pytania.", "Walidacja", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtTresc.Focus();
            return;
        }

        var typ = SelectedType();
        var answers = _answers
            .Where(a => !string.IsNullOrWhiteSpace(a.Tresc))
            .Select(a => new OdpowiedzEdit { Tresc = a.Tresc.Trim(), Poprawna = a.Poprawna })
            .ToList();

        if (typ != "OTWARTY")
        {
            if (answers.Count < 2)
            {
                MessageBox.Show(this, "Pytanie zamknięte musi mieć co najmniej dwa warianty odpowiedzi.",
                    "Walidacja", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int correct = answers.Count(a => a.Poprawna);
            if (correct == 0)
            {
                MessageBox.Show(this, "Zaznacz co najmniej jedną poprawną odpowiedź.",
                    "Walidacja", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (typ == "JEDNOKROTNY" && correct != 1)
            {
                MessageBox.Show(this, "Pytanie jednokrotnego wyboru musi mieć dokładnie jedną poprawną odpowiedź.",
                    "Walidacja", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
        else
        {
            answers.Clear();
        }

        var model = new PytanieEditModel
        {
            Id = _questionId,
            KodPrzedmiotu = kodPrzedmiotu,
            IdKategorii = SelectedItem(_cbKategoria)?.Value as int?,
            Tresc = tresc,
            Typ = typ,
            Poziom = (short)_nudPoziom.Value,
            Punktacja = _nudPunktacja.Value,
            Odpowiedzi = answers,
            TagiIds = _clbTagi.CheckedItems.OfType<TagItem>().Select(t => t.Id).ToList()
        };

        try
        {
            if (_questionId.HasValue)
            {
                _repository.EdytujPytanie(model);
            }
            else
            {
                _repository.DodajPytanie(model);
            }
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Błąd zapisu pytania", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
