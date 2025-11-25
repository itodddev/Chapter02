using Spectre.Console;

Console.WriteLine($"There are {args.Length} arguments.");

foreach (var arg in args)
{
    Console.WriteLine(arg);
}

if (args.Length < 3)
{
    Console.WriteLine("Please provide at least 3 arguments.");
    Console.WriteLine("dotnet run red yellow 50");
    return;
}

/*
Console.ForegroundColor = (ConsoleColor)Enum.Parse(
    enumType: typeof(ConsoleColor),
    value: args[0],
    ignoreCase: true);

Console.BackgroundColor = (ConsoleColor)Enum.Parse(
    enumType: typeof(ConsoleColor),
    value: args[1],
    ignoreCase: true);

Console.CursorSize = int.Parse(args[2]);
*/

AnsiConsole.Markup("[underline red]Hello[/] World!");
Console.WriteLine();

// Create a list of Items
var columns = new List<Text>(){
        new Text("Item 1"),
        new Text("Item 2"),
        new Text("Item 3"),
        new Text("Item 4"),
        new Text("Item 5"),
        new Text("Item 6"),
        new Text("Item 7"),
        new Text("Item 8"),
        new Text("Item 9"),
        new Text("Item 10")
    };

// Render each item in list on separate line
AnsiConsole.Write(new Columns(columns));