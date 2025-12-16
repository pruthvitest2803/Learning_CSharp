//Value Types:
//Min and Max value properties for each signed integral type

//Signed Integral Types
Console.WriteLine ("Signed Integral types");

Console.WriteLine ($"sbyte : {sbyte.MinValue} to {sbyte.MaxValue}");
Console.WriteLine ($"short : {short.MinValue} to {short.MaxValue}");
Console.WriteLine ($"int : {int.MinValue} to {int.MaxValue}");
Console.WriteLine ($"long : {long.MinValue} to {long.MaxValue}");

//Unsigned Integral Types
Console.WriteLine ("Unsigned Integral types");

Console.WriteLine ($"byte : {byte.MinValue} to {sbyte.MaxValue}");
Console.WriteLine ($"ushort : {ushort.MinValue} to {short.MaxValue}");
Console.WriteLine ($"uint : {uint.MinValue} to {int.MaxValue}");
Console.WriteLine ($"ulong : {ulong.MinValue} to {long.MaxValue}");

//Floating point types
Console.WriteLine ("Evaluate floating-point types");

Console.WriteLine($"float : {float.MinValue} to {float.MaxValue}");
Console.WriteLine($"double : {double.MinValue} to {double.MaxValue}");
Console.WriteLine($"decimal : {decimal.MinValue} to {decimal.MaxValue}");

// Reference Types:
int[] data = new int[3];
data[0] = 1;
data[1] = 2;
data[2] = 3;
Console.WriteLine(data[0]);