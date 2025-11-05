// // See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

using CalculatorApp; // skriver detta för att vi ska kunna använda kod från CalculatorApp
using System;

var calc = new Calculator(); 

Console.WriteLine("Välj vad du vill göra:");
Console.WriteLine("1. Tryck + om du vill addera");
Console.WriteLine("2. Tryck - om du vill subtrahera");
Console.WriteLine("3. Tryck * om du vill multiplicera");
Console.WriteLine("4. Tryck / om du vill dividera");
Console.Write("Ditt val: ");
string? operation = Console.ReadLine();

Console.Write("Skriv första talet: ");
if (!int.TryParse(Console.ReadLine(), out int a))
{
    Console.WriteLine("Ogiltigt tal.");
    return;
}

Console.Write("Skriv andra talet: ");
if (!int.TryParse(Console.ReadLine(), out int b))
{
    Console.WriteLine("Ogiltigt tal.");
    return;
}

try 
{
    double result = operation switch
    {
        "+" => calc.Add(a, b),
        "-" => calc.Sub(a, b),
        "*" => calc.Multiply(a, b),
        "/" => calc.Devide(a, b),
        _ => throw new InvalidOperationException("Ogiltig operation")
    };

    Console.WriteLine($"Resultat: {result}");
}
catch (Exception ex)
{
    Console.WriteLine($"Fel: {ex.Message}");
}