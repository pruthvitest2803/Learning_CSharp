//This file contains solutions for all the challenges related to Module 2

//Challenge 1: Write code to reverse each word in a message
//Input:
string pangram = "The quick brown fox jumps over the lazy dog";

//Expected Output:
//ehT kciuq nworb xof spmuj revo eht yzal god

string[] splitPangram = pangram.Split(' ');
//The,quick,brown,fox,jumps,over,the,lazy,dog

string[] resultPangram = new string[splitPangram.Length];

for(int i=0; i<splitPangram.Length; i++)
{
    char[] charPangram = splitPangram[i].ToCharArray();
    Array.Reverse(charPangram);
    resultPangram[i] = new string (charPangram);
}

string result = string.Join(" ", resultPangram);
Console.WriteLine(result);

//Challenge 2: Complete a challenge to parse a string of orders, sort the orders and tag possible errors
string orderStream = "B123,C234,A345,C15,B177,G3003,C235,B179";

//Expected Output:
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