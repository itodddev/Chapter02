using System.Dynamic;
using System.Globalization;

dynamic person = new ExpandoObject();

// Add Properties
person.FirstName = "John";
person.LastName = "Doe";
person.Age = 30;


Console.WriteLine($"Name: {person.FirstName} {person.LastName}, Age: {person.Age}");

// Cast the ExpandoObject into a dictionary
var dictionary = (IDictionary<string, object>)person;

// Each item in the dictionary is a KeyValuePair
foreach (var kvp in dictionary)
{
    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
}

// Default Values of types
Console.WriteLine($"default(int): {default(int)}");
Console.WriteLine($"default(double): {default(double)}");
Console.WriteLine($"default(bool): {default(bool)}");
Console.WriteLine($"default(char): '{default(char)}'");
Console.WriteLine($"default(DateTime): {default(DateTime)}");

string value = (default(string) ?? "<NULL>");
Console.WriteLine($"default(string): {value}");

int number = 13;
Console.WriteLine($"number set to: {number}");
number = default;
Console.WriteLine($"number reset to its default: {number}");

// Formatting using numbered positional args

// set culture to US English
// so all readers see the same output
CultureInfo.CurrentCulture = new CultureInfo("en-US");

int numberOfApples = 12;
decimal pricePerApple = 0.35M;

Console.WriteLine(
    format: "I have {0} apples. Each apple costs {1:C}. Total cost is {2:C}.",
    arg0: numberOfApples,
    arg1: pricePerApple,
    arg2: numberOfApples * pricePerApple);

string formatted = string.Format(
    format: "I have {0} apples. Each apple costs {1:C}. Total cost is {2:C}.",
    arg0: numberOfApples,
    arg1: pricePerApple,
    arg2: numberOfApples * pricePerApple);
Console.WriteLine(formatted);

// Format cane only have (3) named arguments, anything more used unnamed arguments
Console.WriteLine("{0} {1} lived in {2} and worked in the {3} team at {4}.", 
    "Alice", "Smith", "Seattle", "Development", "Contoso");

// Interpolation
Console.WriteLine($"I have {numberOfApples} apples. Each apple costs {pricePerApple:C}. Total cost is {numberOfApples * pricePerApple:C}.");


string applesText = "Apples";
int applesCount = 1234;
string bananasText = "Bananas";
int bananasCount = 56789;
Console.WriteLine();

Console.WriteLine(format: "{0, -10} {1, 6}", arg0: "Name", arg1: "Count");
Console.WriteLine(format: "{0, -10} {1, 6:N0}", arg0: applesText, arg1: applesCount);
Console.WriteLine(format: "{0, -10} {1, 6:N0}", arg0: bananasText, arg1: bananasCount);

decimal dec_value = 0.325M;
Console.WriteLine("Currency: {0:C}, Percentage {0:0.0%}", dec_value);

// Getting input from the user

Console.Write("Type your first name and press ENTER: ");
string? firstName = Console.ReadLine();
Console.Write("Type your age and press ENTER: ");
string age = Console.ReadLine()!;
Console.WriteLine($"Hello {firstName}, you look good for {age}.");

// Getting key input from the user

Console.Write("Press any key combination: ");
ConsoleKeyInfo keyInfo = Console.ReadKey();
Console.WriteLine();
Console.WriteLine($"Key: {keyInfo.Key}, Char: {keyInfo.KeyChar}, Modifiers: {keyInfo.Modifiers}");
