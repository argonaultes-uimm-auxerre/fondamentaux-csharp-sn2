public class People
{
    private string Name;

    public People(string name)
    {
        this.Name = name;
    }

    public static void Save(People p)
    {
        Console.WriteLine($"Saving people {{{p}}}");
    }
    override public string? ToString()
    {
        return this.Name;
    }
}

class Test
{
    public static void Main(String[] args)
    {
        People john = new People("John Doe");
        john.ToString();
        People.Save(john);        
    }
}

