namespace SystemGenerowaniaTestow;

public sealed class ComboItem
{
    public object? Value { get; init; }
    public string Text { get; init; } = string.Empty;
    public override string ToString() => Text;
}

public sealed class PrzedmiotItem
{
    public string Kod { get; init; } = string.Empty;
    public string Nazwa { get; init; } = string.Empty;
}

public sealed class KategoriaItem
{
    public int Id { get; init; }
    public string KodPrzedmiotu { get; init; } = string.Empty;
    public string Nazwa { get; init; } = string.Empty;
}

public sealed class TagItem
{
    public int Id { get; init; }
    public string Nazwa { get; init; } = string.Empty;
    public override string ToString() => Nazwa;
}

public sealed class PytanieListRow
{
    public int Id { get; init; }
    public string Przedmiot { get; init; } = string.Empty;
    public string Kategoria { get; init; } = string.Empty;
    public string Tresc { get; init; } = string.Empty;
    public string Typ { get; init; } = string.Empty;
    public short Poziom { get; init; }
    public decimal Punktacja { get; init; }
    public string Tagi { get; init; } = string.Empty;
    public int LiczbaOdpowiedzi { get; init; }

    public string TypOpis => Typ switch
    {
        "JEDNOKROTNY" => "Jednokrotny",
        "WIELOKROTNY" => "Wielokrotny",
        "OTWARTY" => "Otwarty",
        _ => Typ
    };
}

public sealed class OdpowiedzRow
{
    public int Id { get; init; }
    public short Kolejnosc { get; init; }
    public string Tresc { get; init; } = string.Empty;
    public bool Poprawna { get; init; }
    public string PoprawnaOpis => Poprawna ? "Tak" : "Nie";
}

public sealed class OdpowiedzEdit
{
    public string Tresc { get; set; } = string.Empty;
    public bool Poprawna { get; set; }
}

public sealed class PytanieEditModel
{
    public int? Id { get; set; }
    public string KodPrzedmiotu { get; set; } = string.Empty;
    public int? IdKategorii { get; set; }
    public string Tresc { get; set; } = string.Empty;
    public string Typ { get; set; } = "JEDNOKROTNY";
    public short Poziom { get; set; } = 2;
    public decimal Punktacja { get; set; } = 1;
    public List<OdpowiedzEdit> Odpowiedzi { get; set; } = new();
    public List<int> TagiIds { get; set; } = new();
}

public sealed class TestListRow
{
    public int Id { get; init; }
    public string Kod { get; init; } = string.Empty;
    public string Nazwa { get; init; } = string.Empty;
    public string Autor { get; init; } = string.Empty;
    public short CzasTrwaniaMin { get; init; }
    public bool Opublikowany { get; init; }
    public int LiczbaPytan { get; init; }
    public decimal SumaPunktow { get; init; }

    public string StatusOpis => Opublikowany ? "Opublikowany" : "Roboczy";
}

public sealed class TestPytanieRow
{
    public short Kolejnosc { get; init; }
    public string Przedmiot { get; init; } = string.Empty;
    public string Tresc { get; init; } = string.Empty;
    public string Typ { get; init; } = string.Empty;
    public short Poziom { get; init; }
    public decimal Punkty { get; init; }
    public int? CzasNaPytanieS { get; init; }

    public string TypOpis => Typ switch
    {
        "JEDNOKROTNY" => "Jednokrotny",
        "WIELOKROTNY" => "Wielokrotny",
        "OTWARTY" => "Otwarty",
        _ => Typ
    };
}

public sealed class PytanieWyborItem
{
    public int Id { get; init; }
    public string Tekst { get; init; } = string.Empty;
    public override string ToString() => Tekst;
}

public sealed class TestEditModel
{
    public int? Id { get; set; }
    public int IdNauczyciela { get; set; }
    public string Kod { get; set; } = string.Empty;
    public string Nazwa { get; set; } = string.Empty;
    public short CzasTrwaniaMin { get; set; } = 45;
    public List<int> PytaniaIds { get; set; } = new();
}

public sealed class NauczycielItem
{
    public int Id { get; init; }
    public string Login { get; init; } = string.Empty;
    public string Tytul { get; init; } = string.Empty;
    public string Tekst => string.IsNullOrWhiteSpace(Tytul) ? Login : $"{Login} ({Tytul})";
    public override string ToString() => Tekst;
}
