void doSomeCalculations(int a, int b)
{
    int c;
    c = a + b;
    Console.WriteLine($"La somme de {{a}} et {{b}} est : {c}");
    Console.WriteLine($"La somme de {{{a}}} et {{{b}}} est : {a + b}");

    c = a * b;
    Console.WriteLine($"Le produit de {{{a}}} et {{{b}}} est : {c}");
    Console.WriteLine($"Le produit de {{{a}}} et {{{b}}} est : {a * b}");

    
}

Console.Write("a: ");
string inputUser = Console.ReadLine();
int a = int.Parse(inputUser);
Console.Write("b: ");
inputUser = Console.ReadLine();
int b = int.Parse(inputUser);

doSomeCalculations(a, b);

void displayMinAndMaxInt()
{
    Console.WriteLine($"Lowest int value: {int.MinValue}, Highest int value: {int.MaxValue}");
    Console.WriteLine($"Lowest unsigned int value: {uint.MinValue}, Highest unsigned int value: {uint.MaxValue}");    
}

displayMinAndMaxInt();

void displayMinAndMaxDecimal()
{
    Console.WriteLine($"Lowest decimal value: {decimal.MinValue}, Highest decimal value: {decimal.MaxValue}");    
}

displayMinAndMaxDecimal();