//Step1. Implement a function to check if the user supplied value is equal to the hard coded value.
using System.Net;
using System.Text.RegularExpressions;

Random r = new Random();

int numberToGuess = r.Next(10);
int nbTries = 0;
Console.WriteLine(numberToGuess);

bool userGuessed(int userNumber)
{
    return userNumber == numberToGuess;
}

bool userHasGuessed = false;

//Step2. Do not exit while the user did not guess the number
while (!userHasGuessed)
{
    nbTries++;
    Console.Write("Your try: ");

    string input = Console.ReadLine();
    var regex = new Regex(@"^\d{1,10}$");
    Match match = regex.Match(input);
    if (match.Success)
    {
        int userNumber = int.Parse(input);
        userHasGuessed = userGuessed(userNumber);
        Console.WriteLine($"Number guessed: {userHasGuessed}");
    }


}
Console.WriteLine($"You guessed in {nbTries} tries.");

// class TestNumber
// {
//     private int number;
//     public TestNumber(int number)
//     {
//         this.number = number;
//     }


// }

//Step3. Generate a random number instead of hard coding a number

//Step4. Add a statistic which counts the number of tries