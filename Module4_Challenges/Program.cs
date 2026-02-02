// This file contains solutions for all the challenges related to Module 4

// Challenge 1: Write code to reverse each word in a message
// Input:
string pangram = "The quick brown fox jumps over the lazy dog";

// Expected Output:
// ehT kciuq nworb xof spmuj revo eht yzal god

string[] splitPangram = pangram.Split(' ');
// The,quick,brown,fox,jumps,over,the,lazy,dog

string[] resultPangram = new string[splitPangram.Length];

for(int i=0; i<splitPangram.Length; i++)
{
    char[] charPangram = splitPangram[i].ToCharArray();
    Array.Reverse(charPangram);
    resultPangram[i] = new string (charPangram);
}

string result = string.Join(" ", resultPangram);
Console.WriteLine(result);

// Challenge 2: Complete a challenge to parse a string of orders, sort the orders and tag possible errors
string orderStream = "B123,C234,A345,C15,B177,G3003,C235,B179";

// Expected Output:
// A345
// B123
// B177
// B179
// C15     - Error
// C234
// C235
// G3003   - Error 

string[] orderArray = orderStream.Split(',');
Array.Sort(orderArray);
foreach(var items in orderArray)
{
    if (items.Length == 4)
        Console.WriteLine(items);
    else
        Console.WriteLine($"{items} \t - Error");
}

// Challenge 3: Complete a challenge to apply string interpolation to a form letter
// Expected Output:
// Dear Ms. Barros,
// As a customer of our Magic Yield offering we are excited to tell you about a new financial product that would dramatically increase your return.

// Currently, you own 2,975,000.00 shares at a return of 12.75%.

// Our new product, Glorious Future offers a return of 13.13%.  Given your current volume, your potential profit would be ¤63,000,000.00.

// Here's a quick comparison:

// Magic Yield         12.75%   $55,000,000.00      
// Glorious Future     13.13%   $63,000,000.00
// Input:
string customerName = "Ms. Barros";

string currentProduct = "Magic Yield";
int currentShares = 2975000;
decimal currentReturn = 0.1275m;
decimal currentProfit = 55000000.0m;

string newProduct = "Glorious Future";
decimal newReturn = 0.13125m;
decimal newProfit = 63000000.0m;

// Your logic here
Console.WriteLine($"Dear {customerName},");
Console.WriteLine($"As a customer of our {currentProduct} offering we are excited to tell you about a new financial product that would dramatically increase your return.");
Console.WriteLine($"Currently, you own {currentShares:N} shares at a return of {currentReturn:P}.");
Console.WriteLine($"Our new product, {newProduct} offers a return of {newReturn:P}.  Given your current volume, your potential profit would be {newProfit:C2}");
Console.WriteLine("Here's a quick comparison:\n");

string comparisonMessage = "";

// Your logic here
comparisonMessage = currentProduct.PadRight(20);
comparisonMessage += String.Format("{0:P}", currentReturn).PadRight(10);
comparisonMessage += String.Format("{0:C}", currentProfit).PadRight(20);

comparisonMessage += "\n";
comparisonMessage += newProduct.PadRight(20);
comparisonMessage += String.Format("{0:P}", newReturn).PadRight(10);
comparisonMessage += String.Format("{0:C}", newProfit).PadRight(20);
Console.WriteLine(comparisonMessage);

// Challenge 4: Complete a challenge to extract, replace, and remove data from an input string
// Output:
// Quantity: 5000
// Output: <h2>Widgets &reg;</h2><span>5000</span>
const string input = "<div><h2>Widgets &trade;</h2><span>5000</span></div>";

string quantity = "";
string output = "";

// Your work here
string firstStr = "<span>";
int openingIndex = input.IndexOf(firstStr) + firstStr.Length;
quantity = input.Substring(openingIndex, 4);

string replaceInput = input.Replace("trade", "reg");
string firstStr_1 = "<div>";
string firstStr_2 = "</div>";
int openIndex = replaceInput.IndexOf(firstStr_1);

string output_1 = replaceInput.Remove(openIndex, firstStr_1.Length);
int closeIndex = output_1.IndexOf(firstStr_2);

output = output_1.Remove(closeIndex, firstStr_2.Length);

Console.WriteLine(quantity);
Console.WriteLine(output);