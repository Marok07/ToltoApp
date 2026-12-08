using ToltoApp;

List<Toltoallomas> toltok = new List<Toltoallomas>();
foreach(var line in File.ReadAllLines("toltok.txt").Skip(1))
{
    string[] data = line.Split('|');
    toltok.Add(new Toltoallomas(data[0], data[1], data[2], int.Parse(data[3]), int.Parse(data[4]), int.Parse(data[5]), bool.Parse(data[6])));
}
Console.WriteLine($"Beolvasott töltőállomások száma: {toltok.Count} db");
