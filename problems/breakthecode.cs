using System.Threading;

string pin = "1234";

bool checkPin(string user_pin)
{
    if (user_pin.Length != pin.Length)
    {
        return false;
    }
    for (int i = 0 ; i < pin.Length ; i++)
    {
        Thread.Sleep(1000);
        if (pin[i] != user_pin[i])
        {
            return false;
        }
        
    }
    return true;

}
string user_pin = Console.ReadLine();

bool result = checkPin(user_pin);

Console.WriteLine(result);