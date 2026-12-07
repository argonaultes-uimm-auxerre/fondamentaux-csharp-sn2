Console.WriteLine("Hello Auxerre");

string city = "Auxerre";
string weather = "rainy";

// Concaténation
Console.WriteLine("Hello " + city);

Console.WriteLine("Hello " + city + ", the weather is " + weather);


Console.WriteLine("Hello " + city.ToUpper());


// Interpolation de chaines de caractères
Console.WriteLine($"Hello {city}, the weather is {weather}");

Console.WriteLine($"Hello {city.ToUpper()}");

//A partir d'une chaine de caractère obtenue par interpolation
//$"Hello {city}, the weather is {weather}" à stocker dans une variable
string msg = $"Hello {city}, the weather is {weather}";

bool msgContainsSomeTxt = msg.Contains("wea");
//Utiliser la méthode Contains pour afficher si la chaine construire contient la suite de caractères `wea`
Console.WriteLine($"The msg contains: {msgContainsSomeTxt}");


