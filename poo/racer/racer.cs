using System.IO;

record class Vehicle
{
    public virtual void Move()
    {
        Console.WriteLine("Move vehicle");
    }
}

record class Ship(string Name, int Speed, string Color) : Vehicle
{
    public override void Move()
    {
        Console.WriteLine("Flying");
    }
}

class ShipClass
{
    private string Name;
    private string Color;
    private int Speed;
    public ShipClass(string name, int speed, string color)
    {
        this.Name = name;
        this.Color = color;
        this.Speed = speed;
    }

    public void Move()
    {
        Console.WriteLine("Move");
    }

    public override int GetHashCode()
    {
        return this.Name.GetHashCode();
    }

    public override bool Equals(object? obj)
    {
        // cast un objet dans un autre type normalement compatible
        return this.Name.Equals(((ShipClass) obj).Name);
    }

    public override string ToString()
    {
        return $"Ship: name={this.Name}, color={this.Color}, speed={this.Speed}";
    }
}

class ShipBoosted : ShipClass
{
    public ShipBoosted(string name, int speed, string color) : base(name, (int) Math.Truncate(speed * 1.1), color)
    {
        
    }
}

class ShipSnail : ShipClass
{
    public ShipSnail(string name, int speed, string color) : base(name, (int) Math.Truncate(speed * 0.9), "blue")
    {
    }
    
}
class Track
{
    private int Distance;
}

class Race
{
    private Track Track;
    private int NbLaps;
    private ISet<Vehicle> Ships;

    public Race(Track track, int nbLaps)
    {
        this.Track = track;
        this.NbLaps = nbLaps;
        this.Ships = new HashSet<Vehicle>();
    }

    public void Subscribe(Vehicle ship)
    {
        this.Ships.Add(ship);
    }

    public Vehicle GetFirst()
    {
        Vehicle result = null;
        if (this.Ships.Count >= 1)
        {
            this.Ships.TryGetValue(new ShipBoosted("", 0, ""), result);
        }
        else
        {   
            return null;            
        }
        
    }

    public override string ToString()
    {
        return $"Race: nbLaps={this.NbLaps}, nbShips={this.Ships.Count}";
    }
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
        var behemoth = new ShipBoosted("behemoth", 10, "blue");
        behemoth.Move();
        var behemoth2 = new ShipSnail("behemoth2", 10, "blue");
        Console.WriteLine(behemoth);
        Console.WriteLine(behemoth.ToString());


    }
}