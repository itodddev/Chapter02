// An unsigned integer is a positive whole number or 0
uint naturaNumber = 23;

// An integer is a negative or positive whole number or 0
int integerNumber = -23;

// A float is a single-precision floating-point number.
// The F or f suffix makes the value a float literal
float realNumber = 2.3F;

// A double is a double-precision floating-point number.
// double is the default for a number value with a decimal point
double anotherRealNumber = 2.3; // A double literl value

int decimalNotation = 2_000_000;
int binaryNotation = 0b_0001_1110_1000_0100_1000_0000;
int hexadecimalNotation = 0x_001E_8480;

// Check the three variables have the same value
Console.WriteLine($"{decimalNotation} = {binaryNotation} = {hexadecimalNotation}");
Console.WriteLine($"{decimalNotation == binaryNotation && binaryNotation == hexadecimalNotation}");

// Output the variable values in decimal
Console.WriteLine($"Decimal Notation: {decimalNotation:N0}");
Console.WriteLine($"Binary Notation: {binaryNotation:N0}");
Console.WriteLine($"Hexadecimal Notation: {hexadecimalNotation:N0}");

// Output the variable values in Hexadecimal
Console.WriteLine($"Decimal Notation: {decimalNotation:X}");
Console.WriteLine($"Binary Notation: {binaryNotation:X}");
Console.WriteLine($"Hexadecimal Notation: {hexadecimalNotation:X}");

Console.WriteLine($"int uses {sizeof(int)} bytes and can store values in the range {int.MinValue:N0} to {int.MaxValue:N0}");
Console.WriteLine($"double uses {sizeof(double)} bytes and can store values in the range {double.MinValue:N0}                  to                 {double.MaxValue:N0}");
Console.WriteLine($"decimal uses {sizeof(decimal)} bytes and can store values in the range {decimal.MinValue:N0} to {decimal.MaxValue:N0}");

Console.WriteLine("\n\nUsing Doubles:");

double a = 0.1;
double b = 0.2;

if (a + b == 0.3)
{
    Console.WriteLine($"{a} + {b} equals 0.3");
}
else
{
    Console.WriteLine($"{a} + {b} does NOT equal 0.3");
    Console.WriteLine($"Actually, {a} + {b} equals {a + b}");
}

Console.WriteLine("\n\nUsing Decimals:");


decimal c = 0.1M;
decimal d = 0.2M;

if (c + d == 0.3M)
{
    Console.WriteLine($"{c} + {d} equals 0.3");
}
else
{
    Console.WriteLine($"{c} + {d} does NOT equal 0.3");
    Console.WriteLine($"Actually, {c} + {d} equals {c + d}");
}

#region Special float and double values
Console.WriteLine($"\n\ndouble.Epsilon: {double.Epsilon}");
Console.WriteLine($"double.Epsilon to 324 decimal places: {double.Epsilon:N324}");
Console.WriteLine($"double.Epsilon to 330 decimal places: {double.Epsilon:N330}");

const int col1 = 37;  // First column width
const int col2 = 6;   // Second column width

string line = new string('-', col1 + col2 + 3);
Console.WriteLine(line);
Console.WriteLine($"{"Expression",-col1} | {"Value",col2}");
Console.WriteLine(line);
Console.WriteLine($"{"double.NaN",-col1} | {double.NaN,col2}");
Console.WriteLine($"{"double.PositiveInfinity",-col1} | {double.PositiveInfinity,col2}");
Console.WriteLine(line);
Console.WriteLine($"{"0.0 / 0.0",-col1} | {0.0 / 0.0,col2}");
Console.WriteLine($"{"3.0 / 0.0",-col1} | {3.0 / 0.0,col2}");
Console.WriteLine($"{"-3.0 / 0.0",-col1} | {-3.0 / 0.0,col2}");
Console.WriteLine($"{"3.0 / 0.0 == double.PositiveInfinity",-col1} | {3.0 / 0.0 == double.PositiveInfinity,col2}");
Console.WriteLine($"{"-3.0 / 0.0 == double.NegativeInfinity",-col1} | {-3.0 / 0.0 == double.NegativeInfinity,col2}");
Console.WriteLine($"{"0.0 / 3.0",-col1} | {0.0 / 3.0,col2}");
Console.WriteLine($"{"0.0 / -3.0",-col1} | {0.0 / -3.0,col2}");
#endregion

unsafe
{
    Console.WriteLine($"Half uses {sizeof(Half)} bytes and can store numbers in the range {Half.MinValue:N0} to {Half.MaxValue:N0}");
    Console.WriteLine($"Int128 uses {sizeof(Int128)} bytes and can store numbers in the range {Int128.MinValue:N0} to {Int128.MaxValue:N0}");
}

dynamic something;

// Storing an array of int values in a dynamic object
// An array of any type has a length property
something = new[] { 3, 5, 7 };

// storing an int in a dynamic object
// int does not have a length property
// something = 12;

// Storing a string in a dynamic object
// String has a length property
// something = "Todd";

// This compiles but might throw an exception at runtime
Console.WriteLine($"The length of something is {something.Length}");

// Output the type of the something variable
Console.WriteLine($"something is a {something.GetType()}");