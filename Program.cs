using ToltoApp;

List<Toltoallomas> toltok = new List<Toltoallomas>();
foreach(var line in File.ReadAllLines("toltok.txt").Skip(1))
{
    string[] data = line.Split('|');
    toltok.Add(new Toltoallomas(data[0], data[1], data[2], int.Parse(data[3]), int.Parse(data[4]), int.Parse(data[5]), bool.Parse(data[6])));
}
Console.WriteLine($"Beolvasott töltőállomások száma: {toltok.Count} db");

Console.WriteLine("\n1. Szűrés és egyedi értékek:");
Console.WriteLine($"Üzemelő, legalább 150 kW-os töltők: {toltok.Count(x => x.Uzemel == true && x.TeljesitmenyKW >= 150)} db");
var types = toltok.Select(x => x.Tipus).Distinct();
Console.WriteLine($"Előforduló töltőtípusok: {string.Join(", ", types)}");

Console.WriteLine("\n2. Top 3 legtöbbet használt töltőállomás:");
var top3 = toltok.OrderByDescending(x => x.NapiToltesDb).Take(3);
foreach(var tolto in top3)
{
    Console.WriteLine(tolto);
}

Console.WriteLine("\n3. Aggregációs statisztikák");
Console.WriteLine($"Összes napi töltés a hálózatban: {toltok.Sum(x => x.NapiToltesDb)} db");
Console.WriteLine($"Átlagos töltési ár: {Math.Round(toltok.Average(x => x.ArFtKWh),1)} Ft/kWh");
Console.WriteLine($"Legnagyobb teljesítmény: {toltok.Max(x => x.TeljesitmenyKW)} kW");
Console.WriteLine($"Legkisebb teljesítmény: {toltok.Min(x => x.TeljesitmenyKW)} kW");

Console.WriteLine("\n4. Elemkeresés és szélsőértékek:");
var legdragabb = toltok.MaxBy(x => x.ArFtKWh);
Console.WriteLine($"Legdrágább töltő: {legdragabb.Azonosito} - {legdragabb.Varos} ({legdragabb.ArFtKWh} Ft/kWh)");
var legkevesebb = toltok.MinBy(x => x.NapiToltesDb);
Console.WriteLine($"Legkevesebb napi töltés: {legkevesebb.Azonosito} - {legkevesebb.Varos} ({legkevesebb.NapiToltesDb} db)");
var ch107 = toltok.FirstOrDefault(x => x.Azonosito == "CH-107");
Console.WriteLine($"CH-107 azonosítójú töltő: {ch107.Azonosito} - {ch107.Varos} ({ch107.NapiToltesDb} db)");

Console.WriteLine("\n5. Logikai vizsgálatok:");
string van350 = toltok.Any(x => x.TeljesitmenyKW == 350) ? "Igen" : "Nem";
Console.WriteLine($"Van 350 kW-os töltőállomés: {van350}");
string mind150 = toltok.All(x => x.ArFtKWh > 150) ? "Igen" : "Nem";
Console.WriteLine($"Minden töltő ára 150 Ft/kWh feletti: {mind150}");
string szolnok = toltok.Any(x => x.Varos == "Szolnok") ? "Igen" : "Nem";
Console.WriteLine($"Szerepel Szolnok a városok között: {szolnok}");

Console.WriteLine("\nVárosonkénti összesítés:");
var varosok = toltok.GroupBy(x => x.Varos);
foreach(var varos in varosok)
{
    Console.WriteLine($"{varos.Key}: {varos.Count()} db állomás | Összes napi töltés: {varos.Sum(x=> x.NapiToltesDb)} db");
}
var uzemelok = toltok.Where(x => x.Uzemel == true);
var formazott = uzemelok.Select(x =>
    $"{x.Azonosito}|{x.Varos}|{x.Tipus}|{x.TeljesitmenyKW}|{x.ArFtKWh}");
File.WriteAllLines("uzemelo_toltok.txt", formazott);

Console.WriteLine("Az uzemelo_toltok.txt fájl sikeresen elkészült.");

