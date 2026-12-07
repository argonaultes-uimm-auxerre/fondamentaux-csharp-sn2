using System.Threading;
using System.Diagnostics;
using System.Timers;

string pin = "4567";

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

int getPinLength()
{
    Stopwatch stopWatch = new Stopwatch();
    string pin = "";
    int maxLength = 20;
    int elapsedSeconds = 0;
    while (elapsedSeconds < 1 && pin.Length < maxLength)
    {
        stopWatch.Start();
        checkPin(pin);
        stopWatch.Stop();
        TimeSpan elapsed = stopWatch.Elapsed;
        elapsedSeconds = elapsed.Seconds;
        pin += "0";
    }
    return pin.Length - 1;
}

void breakTheCode()
{
    int pinLength = getPinLength();
    int[] input = new char[pinLength];
    for (int i = 0 ; i < pinLength ; i++)
    {
        input[i] = '0';
    }
    

    Console.WriteLine(string.Join("", input));
}
breakTheCode();
// string user_pin = Console.ReadLine();

// bool result = checkPin(user_pin);

// Console.WriteLine(result);
