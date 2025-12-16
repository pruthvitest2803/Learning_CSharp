//Variable Data Types
int first = 2;
string second = "4";

//int result = first + second;
string result = first + second;
Console.WriteLine(result);

//Data Type Conversion (Casting)
//1. Implicit Conversion
int myint = 3;
Console.WriteLine($"Int: {myint}");

decimal mydec = myint;
Console.WriteLine($"Decimal: {mydec}");

//2. Explicit Conversion
decimal num1 = 3.145m;
Console.WriteLine ($"Dec: {num1}");

int num2 = (int)num1;
Console.WriteLine ($"Int: {num2}");

//Performing Data Conversions using helper methods.
//(Int ----> String)
//1. Helper method on variable: 
int a1 = 3;
int a2 = 5;
string res = a1.ToString() + a2.ToString();
Console.WriteLine(res);

//(String ----> Int)
//2. Helper method on datatype:
string a3 = "4";
string a4 = "3";
int res1 = int.Parse(a3) + int.Parse(a4);
Console.WriteLine(res1);

//3. Convert helper method:
string a5 = "7";
string a6 = "5";
int res2 = Convert.ToInt32(a5) * Convert.ToInt32(a6);
Console.WriteLine(res2);

//TryParse() Method:
string value = "102";
int finresult = 0;

if (int.TryParse(value, out finresult))
{
    Console.WriteLine($"Measurement: {finresult}");
}
else
{
    Console.WriteLine("Unable to convert the measurement");
}

//Exercise: Complete a challenge to combine string array values as strings and as integers
//To instantiate a string array, enter the following "starter" code:
string[] values = { "12.3", "45", "ABC", "11", "DEF" };
//Create a looping structure that can be used to iterate through each string value in the array values.
//Complete the required code, placing it within the array looping structure code block. It's necessary to implement the following business rules in your code logic:
//Rule 1: If the value is alphabetical, concatenate it to form a message.
//Rule 2: If the value is numeric, add it to the total.
//Rule 3: The result should match the following output:
//Message: ABCDEF, Total: 68.3
decimal Totalvalue = 0;
string message = "";
foreach (var a in values)
{
    if (decimal.TryParse(a, out decimal Resultt))
    {
        Totalvalue += Resultt;
    }
    else
    {
        message += a;
    }
}

Console.WriteLine ($"Message: {message}");
Console.WriteLine ($"Total: {Totalvalue}");

//Exercise: Enter the following "starter" code:
int value1 = 11;
decimal value2 = 6.2m;
float value3 = 4.3f;

// Your code here to set result1
// Hint: You need to round the result to nearest integer (don't just truncate)
int result1 = Convert.ToInt32(value1/value2);
Console.WriteLine($"Divide value1 by value2, display the result as an int: {result1}");

// Your code here to set result2
decimal result2 = value2 / (decimal)value3;
Console.WriteLine($"Divide value2 by value3, display the result as a decimal: {result2}");

// Your code here to set result3
float result3 = value3 / value1;
Console.WriteLine($"Divide value3 by value1, display the result as a float: {result3}");