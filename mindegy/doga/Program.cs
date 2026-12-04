using doga;
using System.Security.Cryptography.X509Certificates;
using System.Linq;

List<Videogames> videogames = new List<Videogames>();
FileStream fs = new FileStream("videogames.csv", FileMode.Open);
StreamReader sr = new StreamReader(fs);
sr.ReadLine();
while (!sr.EndOfStream)
{
    Videogames Videogame = new Videogames(sr.ReadLine());
    videogames.Add(Videogame);
}
int elso = videogames.Count(j => j.Ertekeles > 4.5);
Console.WriteLine($"{elso} ertekeles van ami nagyobb mint 4.5\n");

int max = videogames.Max(j => j.AktivJatekosok);
Console.WriteLine($"{max} max jatekos\n");

bool vane = videogames.Exists(j => j.KiadasDatum.Year < 2020-01-01);
Console.WriteLine($"van?: {vane}\n");

double avg = videogames.Average(j => j.Ertekeles);
Console.WriteLine($"atlag ertekeles: {Math.Round(avg, 2)}\n");

var jatek = videogames.First(j => j.Cim == "Cyber City 2077").ToString();
Console.WriteLine($"{jatek}\n");

var rpg = videogames.FindAll(j => j.Mufaj == "RPG");
foreach(var r in rpg.OrderByDescending(j => j.KiadasDatum))
{
    Console.WriteLine(r + "\n");
}

var legjobb3 = videogames.OrderBy(j => j.Ertekeles).Take(3);
foreach(var l in legjobb3)
{
    Console.WriteLine(l + "\n");
}

var atlag22utan = videogames.Where(j => j.KiadasDatum.Year > 2022);
Console.WriteLine($"{atlag22utan.Average(j => j.AktivJatekosok)}");

Dictionary<string, int> v = new();
foreach(var vi in videogames)
{
    if(v.ContainsKey(vi.Mufaj)) v[vi.Mufaj]++;
    else v.Add(vi.Mufaj, 1);
}
//Console.WriteLine($"{videogames.Max(j => j.GroupBy(j => j.Mufaj).ToList())}");




