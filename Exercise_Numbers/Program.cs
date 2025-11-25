// See https://aka.ms/new-console-template for more information
using System.Data.SqlTypes;

Console.WriteLine("{0, -10} {1, -10} {2, -40} {3, -40}", "Type", "Bytes", "Min", "Max");
Console.WriteLine("{0, -10} {1, -10} {2, -40} {3, -40}", "sbyte", sizeof(sbyte), sbyte.MinValue, sbyte.MaxValue);
Console.WriteLine("{0, -10} {1, -10} {2, -40} {3, -40}", "byte", sizeof(byte), byte.MinValue, byte.MaxValue);
Console.WriteLine("{0, -10} {1, -10} {2, -40} {3, -40}", "short", sizeof(short), short.MinValue, short.MaxValue);
Console.WriteLine("{0, -10} {1, -10} {2, -40} {3, -40}", "ushort", sizeof(ushort), ushort.MinValue, ushort.MaxValue);
Console.WriteLine("{0, -10} {1, -10} {2, -40} {3, -40}", "sbyte", sizeof(sbyte), sbyte.MinValue, sbyte.MaxValue);