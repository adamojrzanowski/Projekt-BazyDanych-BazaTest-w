using SystemGenerowaniaTestow;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var config = AppConfig.Load();
var db = new Db(config.ConnectionString);
var pytania = new PytaniaRepository(db);
var testy = new TestyRepository(db);

int passed = 0;
void Check(bool condition, string message)
{
    if (!condition)
    {
        throw new Exception("NIEUDANY TEST: " + message);
    }
    passed++;
    Console.WriteLine("OK: " + message);
}

Console.WriteLine("Testy repozytoriow aplikacji (DB2)");

// Odczyt i wyszukiwanie
var przedmioty = pytania.GetPrzedmioty();
Check(przedmioty.Count == 15, "lista przedmiotow ma 15 pozycji");
var wszyscy = pytania.SzukajPytan(null, null, null, null, null, null);
Check(wszyscy.Count == 45, "wyszukiwanie bez filtrow zwraca 45 pytan");
var bd1 = pytania.SzukajPytan("BD1", null, null, null, null, null);
Check(bd1.Count == 3, "filtr przedmiotu BD1 zwraca 3 pytania");
var fraza = pytania.SzukajPytan(null, null, null, null, null, "klucz");
Check(fraza.Count >= 2 && fraza.All(p => p.Tresc.Contains("klucz", StringComparison.OrdinalIgnoreCase)), "wyszukiwanie LIKE po tresci dziala");
var otwarte = pytania.SzukajPytan(null, null, "OTWARTY", null, null, null);
Check(otwarte.Count == 15 && otwarte.All(p => p.LiczbaOdpowiedzi == 0), "filtr typu OTWARTY zwraca 15 pytan bez odpowiedzi");

// Dodanie pytania (parametr CLOB) i jego pelna edycja
var znacznik = "TEST-APP-" + DateTime.Now.ToString("HHmmssfff");
var nowe = new PytanieEditModel
{
    KodPrzedmiotu = "BD1",
    IdKategorii = pytania.GetKategorie("BD1").First().Id,
    Tresc = znacznik + ": ktory element jest kluczem glownym?",
    Typ = "JEDNOKROTNY",
    Poziom = 2,
    Punktacja = 2,
    Odpowiedzi = new List<OdpowiedzEdit>
    {
        new() { Tresc = "Klucz glowny", Poprawna = true },
        new() { Tresc = "Klucz obcy", Poprawna = false },
        new() { Tresc = "Indeks", Poprawna = false },
        new() { Tresc = "Widok", Poprawna = false }
    },
    TagiIds = pytania.GetTagi().Where(t => t.Nazwa is "klucze" or "db2").Select(t => t.Id).ToList()
};
int noweId = 0;
try
{
    noweId = pytania.DodajPytanie(nowe);
    Check(noweId > 0, "DodajPytanie zwraca identyfikator nowego pytania");
    var znalezione = pytania.SzukajPytan(null, null, null, null, null, znacznik);
    Check(znalezione.Count == 1 && znalezione[0].LiczbaOdpowiedzi == 4, "nowe pytanie widoczne w wyszukiwaniu z 4 odpowiedziami");
    var zapisane = pytania.GetPytanie(noweId);
    Check(zapisane is not null && zapisane.TagiIds.Count == 2, "nowe pytanie ma zapisane 2 tagi");

    zapisane!.Tresc = znacznik + ": zmieniona tresc pytania";
    zapisane.Punktacja = 3;
    pytania.EdytujPytanie(zapisane);
    var poEdycji = pytania.GetPytanie(noweId);
    Check(poEdycji!.Tresc.EndsWith("zmieniona tresc pytania") && poEdycji.Punktacja == 3 && poEdycji.Odpowiedzi.Count == 4,
        "edycja pytania i odpowiedzi dziala");

    pytania.UsunPytanie(noweId);
    Check(pytania.GetPytanie(noweId) is null, "usuniecie nowego pytania dziala");
    noweId = 0;
}
finally
{
    if (noweId > 0)
    {
        try { pytania.UsunPytanie(noweId); } catch { }
    }
}

// Testy: dodanie, wyszukiwanie, edycja, publikacja, usuniecie
var nauczyciele = testy.GetNauczyciele();
Check(nauczyciele.Count == 15, "lista nauczycieli ma 15 pozycji");
var dostepnePytania = testy.GetPytaniaDoWyboru();
Check(dostepnePytania.Count == 45, "lista pytan do wyboru ma 45 pozycji");
var wszystkieTesty = testy.SzukajTestow(null, null, null);
Check(wszystkieTesty.Count == 18, "wyszukiwanie testow zwraca 18 pozycji");

var kodTestu = "APP-" + DateTime.Now.ToString("HHmmss");
var nowyTest = new TestEditModel
{
    IdNauczyciela = nauczyciele.First().Id,
    Kod = kodTestu,
    Nazwa = "Test aplikacyjny",
    CzasTrwaniaMin = 30,
    PytaniaIds = dostepnePytania.Take(3).Select(p => p.Id).ToList()
};
int idTestu = 0;
try
{
    idTestu = testy.DodajTest(nowyTest);
    Check(idTestu > 0, "DodajTest zwraca identyfikator testu");
    var znaleziony = testy.SzukajTestow(null, null, kodTestu);
    Check(znaleziony.Count == 1 && znaleziony[0].LiczbaPytan == 3 && !znaleziony[0].Opublikowany, "nowy test jest roboczy i ma 3 pytania");
    Check(testy.GetPytaniaTestu(idTestu).Count == 3, "szczegoly testu zwracaja 3 pytania");

    var edycja = testy.GetTest(idTestu)!;
    edycja.Nazwa = "Test aplikacyjny — po edycji";
    edycja.PytaniaIds = dostepnePytania.Take(4).Select(p => p.Id).ToList();
    testy.EdytujTest(edycja);
    var poEdycjiTestu = testy.SzukajTestow(null, null, kodTestu);
    Check(poEdycjiTestu[0].Nazwa.EndsWith("po edycji") && poEdycjiTestu[0].LiczbaPytan == 4, "edycja testu dziala");

    testy.PrzelaczPublikacje(idTestu);
    var opublikowany = testy.SzukajTestow(null, null, kodTestu)[0];
    Check(opublikowany.Opublikowany, "publikacja testu dziala");
    bool zablokowanaEdycja = false;
    try { testy.EdytujTest(edycja); } catch (InvalidOperationException) { zablokowanaEdycja = true; }
    Check(zablokowanaEdycja, "edycja opublikowanego testu jest zablokowana");

    testy.PrzelaczPublikacje(idTestu);
    Check(!testy.SzukajTestow(null, null, kodTestu)[0].Opublikowany, "cofniecie publikacji testu bez podejsc dziala");
    testy.UsunTest(idTestu);
    Check(testy.SzukajTestow(null, null, kodTestu).Count == 0, "usuniecie testu bez podejsc dziala");
    idTestu = 0;
}
finally
{
    if (idTestu > 0)
    {
        try
        {
            var current = testy.SzukajTestow(null, null, kodTestu).FirstOrDefault();
            if (current is not null && current.Opublikowany)
            {
                testy.PrzelaczPublikacje(idTestu);
            }
            testy.UsunTest(idTestu);
        }
        catch { }
    }
}

// Ochrona danych historycznych
bool zablokowaneUsuniecie = false;
try
{
    pytania.UsunPytanie(1);
}
catch (InvalidOperationException)
{
    zablokowaneUsuniecie = true;
}
Check(zablokowaneUsuniecie, "nie mozna usunac pytania z odpowiedziami studentow (ID 1)");
Check(pytania.GetPytanie(1) is not null, "pytanie 1 nadal istnieje po nieudanej probie usuniecia");

bool zablokowaneUsuniecieTestu = false;
try
{
    testy.UsunTest(1);
}
catch (InvalidOperationException)
{
    zablokowaneUsuniecieTestu = true;
}
Check(zablokowaneUsuniecieTestu, "nie mozna usunac testu z podejsciami (ID 1)");

Console.WriteLine();
Console.WriteLine($"ZAKONCZONO TESTOW: {passed}");
