using System.IO;
record class Ship(string Name, int Speed, string Color);

class Track
{
    private int Distance;
}

class Race
{
    private Track Track;
    private int NbLaps;
    private HashSet<Ship> Ships;
}

class Test
{
    public static void Main(string[] args)
    {
        var lines = File.ReadAllLines("/home/gael/Projects/argonaultes/2026-2027/fondamentaux-csharp-sn2/poo/circuit.csv");
        for (int i = 1 ; i < lines.Length ; i++)
        {
            Console.WriteLine($"{i}: {lines[i]}");
        }
    }
}