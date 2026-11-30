using EsportApp2;
using System.Runtime.CompilerServices;

List<Jatekos> jatekosok = new List<Jatekos>();

foreach(string sor in File.ReadLines("jatekosok.txt").Skip(1))
{
    string[] adatok = sor.Split('|');
    string azonosito = adatok[0];
    string jatekosnev = adatok[1];
    string csapat = adatok[2];
    string jatek = adatok[3];
    int pontszam = int.Parse(adatok[4]);
    int gyozelmek = int.Parse(adatok[5]);
    bool aktiv = adatok[6]=="true";
    Jatekos jatekos = new Jatekos(azonosito, jatekosnev, csapat, jatek, pontszam, gyozelmek, aktiv);
    jatekosok.Add(jatekos);
}
int osszesJatekos = jatekosok.Count;
int aktivJatekosokSzama = jatekosok.Where(j => j.Aktiv && j.Pontszam >= 2500).Count();
Console.WriteLine("1.szures es egyedi ertek");
Console.WriteLine($"aktiv,legalabb 2500 pontos jatekosok:{aktivJatekosokSzama}fo");

List<string> egyediJatek = jatekosok.Select(j => j.Jatek).Distinct().ToList();
Console.WriteLine($"egyedi jatekook: {string.Join(",",egyediJatek)}");

Console.WriteLine("\n2.Top 3 ranglista(pontszam szerint)");
var top3jatekosok = jatekosok.OrderByDescending(j => j.Pontszam).Take(3);
foreach(var jatekos in top3jatekosok)
{
    Console.WriteLine(jatekos);
}

