// To initialize an array
string[] faultOrderIds = new string[3];

// To assign the values
faultOrderIds[0] = "A123";
faultOrderIds[1] = "B456";
faultOrderIds[2] = "C789";

// Display the values
Console.WriteLine(faultOrderIds.Length);
Console.WriteLine($"faultOrderIds[0]: {faultOrderIds[0]}");
Console.WriteLine($"faultOrderIds[1]: {faultOrderIds[1]}");
Console.WriteLine($"faultOrderIds[2]: {faultOrderIds[2]}");

// Implement the foreach loop to display every elements
string[] names = {"Pruthvi", "Vikas", "Nikhil", "Bipin"}; //Initialization(Optional: No need to use 'new' sometimes)
foreach (string name in names)
{
    Console.WriteLine($"Names in array: {name}");
}

int[] numbers = {10, 20, 30, 40, 50};
int sum = 0;
foreach(var i in numbers)
{
    sum += i;
}
Console.WriteLine($"Total in array: {sum}");

// Special Properties:
string message = "The quick brown fox jumps over the lazy dog";
char[] mes = message.ToCharArray();
Array.Reverse(mes);
foreach(var i in mes)
{
    Console.Write(i);
}

int salesAmt = 1000;
int discount = (salesAmt > 800)? 100 : 50;
Console.WriteLine(discount);

// Helper Methods
// Sort and Reverse
string[] pallets = {"B14", "A11", "B12", "A13" };

Console.WriteLine("Reversed Array Items...");
Array.Reverse(pallets);
foreach (var pall in pallets)
{
    Console.WriteLine(pall);
}

Console.WriteLine("Sorted Array Items...");
Array.Sort(pallets);
foreach (var pallet in pallets )
{
    Console.WriteLine(pallet);
}

// Clear and Resize
Console.WriteLine("Cleared Array Items...");
Array.Clear(pallets, 0, 2);
foreach (var pallett in pallets )
{
    Console.WriteLine(pallett);
}

Console.WriteLine("Resized array items...");
Array.Resize(ref pallets, 6);
pallets[0] = "A11";
pallets[1] = "A13";
pallets[4] = "A15";
pallets[5] = "C12";

foreach (var ele in pallets)
{
    Console.WriteLine(ele);
}

// Using resize to remove elements
Console.WriteLine("Using resize to remove items...");
Array.Resize(ref pallets, 3);

foreach (var elem in pallets)
{
    Console.WriteLine(elem);
}

// ToCharArray - Used to convert string into a char array.
string value = "abc123";

char[] valueArray = value.ToCharArray();
Console.WriteLine("Converting string to char array - ToCharArray");

Array.Reverse(valueArray);
foreach (var item in valueArray)
{
    Console.WriteLine(item);
}

// Join
Console.WriteLine("Using join function...");
string result = string.Join(";", valueArray);
Console.WriteLine(result);

// Split
Console.WriteLine("Using split function...");
string[] items = result.Split(';');
foreach (var col in items)
{
    Console.WriteLine(col);
}

// String Formatting
// 1. Composite formatting
string first = "Hello";
string second = "World";
Console.WriteLine ("{0}{1}", first, second);
Console.WriteLine ("{0} {1}", first, second);
Console.WriteLine ("{0} {0}", first, second);

// 2. String Interpolation
Console.WriteLine ($"{first} {second}");

// Currency Formatters
decimal price = 325.64m;
decimal discountt = 32.00m;
Console.WriteLine ($"Price: {price:C}, Discount: {discountt:C}");

// Number Formatters
decimal mesaurement = 12345.987654m;
Console.WriteLine ($"Measurement: {mesaurement:N}");
Console.WriteLine ($"Measurement: {mesaurement:N4}");

// Percentage Formatters
decimal tax = 0.23564789m;
Console.WriteLine ($"Tas Payable: {tax:P}");
Console.WriteLine ($"Tas Payable: {tax:P4}");
