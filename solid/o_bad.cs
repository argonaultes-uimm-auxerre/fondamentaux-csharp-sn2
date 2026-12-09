public class People
{
    private string name;

    public People(string name)
    {
        this.name = name;
    }

    override public string? ToString()
    {
        return this.name;
    }
}

public class PeoplePersistance
{
    public static void saveXML(People p)
    {
        Console.WriteLine($"{p} as XML");
    }
    public static void saveCSV(People p)
    {
        Console.WriteLine($"{p} as CSV");
    }
    
}


class Test
{
    public static void Main(String[] args)
    {
        People john = new People("John Doe");
        PeoplePersistance.saveXML(john);
        PeoplePersistance.saveCSV(john);
        //How to add a new format like JSON (inheritance)
    }
}

