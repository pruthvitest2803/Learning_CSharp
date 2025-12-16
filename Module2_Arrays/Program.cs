//To initialize an array
string[] faultOrderIds = new string[3];

//To assign the values
faultOrderIds[0] = "A123";
faultOrderIds[1] = "B456";
faultOrderIds[2] = "C789";

//Display the values
Console.WriteLine(faultOrderIds.Length);
Console.WriteLine($"faultOrderIds[0]: {faultOrderIds[0]}");
Console.WriteLine($"faultOrderIds[1]: {faultOrderIds[1]}");
Console.WriteLine($"faultOrderIds[2]: {faultOrderIds[2]}");

//Implement the foreach loop to display every elements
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

//Special Properties:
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