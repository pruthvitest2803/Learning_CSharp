//Declaring a variable
string firstname;
firstname = "Bob";

//Var Keyword
var lastname = "Wilson";
var age = 25;

Console.WriteLine($"Full Name: {firstname + lastname}, and his age is: {age}");

//using \n and \t keywords:
Console.WriteLine("Hello\nWorld");
Console.WriteLine("Hello\tWorld");

//While writing paths should use double backward slashes
Console.WriteLine("C:Desktop\\Documents\\ReleaseNotes.txt");

//Verbatim string literal
Console.WriteLine(@"    c:\source\repos    
        this is where your code goes");

//Unicode escape characters
// Kon'nichiwa World
Console.WriteLine("\u3053\u3093\u306B\u3061\u306F World!");

//String Interpolation
int version = 11;
string updateText = "Update to Windows";
Console.WriteLine($"{updateText}{version}!");

//To cast results of integer division
int first = 7;
int second = 5;
decimal quotient = (decimal)first/(decimal)second;
Console.WriteLine(quotient);