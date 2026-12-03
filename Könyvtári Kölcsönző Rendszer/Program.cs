using Könyvtári_Kölcsönző_Rendszer;
using System.Diagnostics.Tracing;

List<Konyv> adatok = new List<Konyv>();

if (File.Exists("konyvek.txt"))
{
    foreach(string sor in File.ReadAllLines("konyvek.txt"))
    {
        if (!string.IsNullOrWhiteSpace(sor))
        {
            Konyv adat = new Konyv(sor);
            adatok.Add(adat);
            Console.WriteLine(adat);

        }
    }

}
else Console.WriteLine("A .txt nemmtalálható");