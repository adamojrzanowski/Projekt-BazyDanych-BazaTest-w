using SystemGenerowaniaTestow;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var outputDir = Path.GetFullPath(args.Length > 0 ? args[0] : Path.Combine("raporty", "przyklady"));
Directory.CreateDirectory(outputDir);

var config = AppConfig.Load();
var db = new Db(config.ConnectionString);
var repository = new RaportyRepository(db);
var service = new RaportService(repository);

var tests = repository.GetTesty();
var grupy = repository.GetGrupy();
int testSql01 = tests.First(t => t.Kod == "SQL-01").Id;
int testBd1Kol = tests.First(t => t.Kod == "BD1-KOL1").Id;
int grupaInf4A = grupy.First(g => g.Kod.StartsWith("INF-4A")).Id;

var zadania = new List<(string Plik, KryteriaRaportu Kryteria)>
{
    ("01_katalog_BD1_wszystkie.pdf", new KryteriaRaportu
    {
        Rodzaj = RodzajRaportu.KatalogPytan, KodPrzedmiotu = "BD1", TypPytania = null
    }),
    ("01_katalog_BD1_otwarte.pdf", new KryteriaRaportu
    {
        Rodzaj = RodzajRaportu.KatalogPytan, KodPrzedmiotu = "BD1", TypPytania = "OTWARTY"
    }),
    ("02_kategorie_BD1_poziom1.pdf", new KryteriaRaportu
    {
        Rodzaj = RodzajRaportu.PytaniaWKategoriach, KodPrzedmiotu = "BD1", MinimalnyPoziom = 1
    }),
    ("02_kategorie_AI_poziom3.pdf", new KryteriaRaportu
    {
        Rodzaj = RodzajRaportu.PytaniaWKategoriach, KodPrzedmiotu = "AI", MinimalnyPoziom = 3
    }),
    ("03_wyniki_SQL-01_wszystkie_grupy.pdf", new KryteriaRaportu
    {
        Rodzaj = RodzajRaportu.WynikiWedlugGrup, IdTestu = testSql01, IdGrupy = null
    }),
    ("03_wyniki_SQL-01_INF-4A.pdf", new KryteriaRaportu
    {
        Rodzaj = RodzajRaportu.WynikiWedlugGrup, IdTestu = testSql01, IdGrupy = grupaInf4A
    }),
    ("04_karta_SQL-01_wszystkie.pdf", new KryteriaRaportu
    {
        Rodzaj = RodzajRaportu.KartaTestu, IdTestu = testSql01, TypPytanKarta = null
    }),
    ("04_karta_BD1-KOL1_otwarte.pdf", new KryteriaRaportu
    {
        Rodzaj = RodzajRaportu.KartaTestu, IdTestu = testBd1Kol, TypPytanKarta = "OTWARTY"
    }),
};

int ok = 0;
foreach (var (plik, kryteria) in zadania)
{
    var sciezka = Path.Combine(outputDir, plik);
    try
    {
        service.GenerujPdf(kryteria, sciezka);
        Console.WriteLine($"OK  {plik}  ({new FileInfo(sciezka).Length} B)");
        ok++;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"BLAD {plik}: {ex.GetType().Name}: {ex.Message}");
        if (ex.InnerException is not null)
        {
            Console.WriteLine("   " + ex.InnerException.Message);
        }
    }
}
Console.WriteLine($"Wygenerowano {ok}/{zadania.Count} raportow w katalogu: {outputDir}");
return ok == zadania.Count ? 0 : 1;
