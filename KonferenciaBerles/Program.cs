using KonferenciaBerles;

List<Teremberles> Teremberlesek = new List<Teremberles>();

string[] sorok = File.ReadAllLines("berlesek.txt");

for (int i = 1; i < sorok.Length; i++)
{
    if (!string.IsNullOrWhiteSpace(sorok[i]))
    {
        Teremberlesek.Add(new Teremberles(sorok[i]));

    }
}

Console.WriteLine("osszes rogzitett teremberles:");
foreach (Teremberles t in Teremberlesek)
{
    Console.WriteLine(t);
}

int teljesbevetel = Teremberlesek.Sum(t => t.Fizetendo());
int legrovidebb = Teremberlesek.Min(t => t.BereltOrak);
int leghosszabb = Teremberlesek.Max(t => t.Fizetendo);
double atlagberles = Teremberlesek.Sum(t => t.Fizetendo);
int teljesbevetel = Teremberlesek.Sum(t => t.Fizetendo);