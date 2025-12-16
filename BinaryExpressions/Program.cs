//**Activity 1: Evaluate Boolean Expressions

//Basic Expressions
//****1. Equal Operator
Console.WriteLine ("a" == "a");
Console.WriteLine ("a" == "A");
Console.WriteLine (1 == 2);
Console.WriteLine (1);

string name = "a";
Console.WriteLine (name == "A");
Console.WriteLine ("a" == "a ");

//Enhanced Expressions
string name1 = " A";
Console.WriteLine (name1.Trim().ToLower() == name);

//****Not Equal to Operator
Console.WriteLine ("a" != "A");

//****GreaterThan(>), LesserThan(<), GreaterThanOrEqualTo (>=), LesserThanOrEqualTo (<=)
Console.WriteLine (1 > 2);
Console.WriteLine (1 < 2);
Console.WriteLine (1 >= 2);
Console.WriteLine (1 <= 2);
Console.WriteLine ("=========================================================================");

//****Contains(), StartsWith(), EndsWith()
string paragraph = "I love my India!";
Console.WriteLine (paragraph.Contains("my"));
Console.WriteLine (paragraph.StartsWith(" I"));
Console.WriteLine (paragraph.EndsWith("India!"));

//****Logical Negation
Console.WriteLine (!paragraph.Contains("my"));
Console.WriteLine (paragraph.Contains("my") == false);
Console.WriteLine ("=========================================================================");

string para1 = "   The whole number are starting from 0 and natural numbers are from 1  ";
Console.WriteLine (para1.Contains("1"));
Console.WriteLine(para1);
Console.WriteLine(para1.Trim());