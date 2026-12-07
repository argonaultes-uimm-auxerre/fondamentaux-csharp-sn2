string city = "Auxerre";
string weather = "rainy";

string msg = $"Hello {city}, the weather is {weather}";

bool msgContainsSomeTxt = msg.Contains("wea");

int msgLength = msg.Length;

//or => ||

if (msgContainsSomeTxt && msgLength > 4)
{
    Console.WriteLine("msg contains wea");
}
else
{
    Console.WriteLine("msg does not contain wea");
}

string cityUser = Console.ReadLine();

if (cityUser.ToUpper() == city.ToUpper())
{
    Console.WriteLine("Congratulations");
}