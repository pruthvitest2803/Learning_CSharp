//****Challenge 1: Display literal and variable values
//Store the following values in variables:
//Bob
//3
//34.4
//Output: Hello, Bob! You have 3 messages in your inbox. The temperature is 34.4 celsius.

//MySolution:
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text;

string first_name = "Bob";
int no_messages = 3;
decimal temperature = 34.4m;

Console.WriteLine($"Hello, {first_name}!, You have {no_messages} messages in your inbox. The temperature is {temperature} celsius.");

//****Challenge 2: Format and display instructions
string projectName = "ACME";
string russianMessage = "\u041f\u043e\u0441\u043c\u043e\u0442\u0440\u0435\u0442\u044c \u0440\u0443\u0441\u0441\u043a\u0438\u0439 \u0432\u044b\u0432\u043e\u0434";

//Output:
//View English output:
  //c:\Exercise\ACME\data.txt

//Посмотреть русский вывод:
  //c:\Exercise\ACME\ru-RU\data.txt

//MySolution:
Console.WriteLine($@"View English output:
    c:\\Exercise\{projectName}\data.txt");
Console.WriteLine($@"{russianMessage}:
    c:\\Exercise\{projectName}\ru-RU\data.txt");

//****Challenge 3: Calculate Celsius given the current temperature in Fahrenheit
int fahrenheit = 94;
decimal celsius = (fahrenheit - 32m) * 5m/9m;
Console.WriteLine("The temperature is " + celsius + " celsius.");

//****Challenge 4: You're developing a Student Grading application that automates the calculation of current grades for each student in a class. 
int currentAssignments = 5;

int sophia1 = 93;
int sophia2 = 87;
int sophia3 = 98;
int sophia4 = 95;
int sophia5 = 100;

int nicolas1 = 80;
int nicolas2 = 83;
int nicolas3 = 82;
int nicolas4 = 88;
int nicolas5 = 85;

int zahirah1 = 84;
int zahirah2 = 96;
int zahirah3 = 73;
int zahirah4 = 85;
int zahirah5 = 79;

int jeong1 = 90;
int jeong2 = 92;
int jeong3 = 98;
int jeong4 = 100;
int jeong5 = 97;

int sophiaSum = sophia1 + sophia2 + sophia3 + sophia4 + sophia5;
int nicolasSum = nicolas1 + nicolas2 + nicolas3 + nicolas4 + nicolas5;
int zahirahSum = zahirah1 + zahirah2 + zahirah3 + zahirah4 + zahirah5;
int jeongSum = jeong1 + jeong2 + jeong3 + jeong4 + jeong5;

decimal sophiaavg = sophiaSum / currentAssignments;
decimal nicolasavg = nicolasSum / currentAssignments;
decimal zahirahavg = zahirahSum / currentAssignments;
decimal jeongavg = jeongSum / currentAssignments;

Console.WriteLine($@" Below are the CGPA details of following students 
1. Sophia: {sophiaavg} 
2. Nicolas: {nicolasavg} 
3. Zahirah: {zahirahavg} 
4. Jeong: {jeongavg} ");

//****Challenge 5: Write code that generates three random numbers and displays them in output
Random dice = new Random();

int roll1 = dice.Next(1,7);
int roll2 = dice.Next(1,7);
int roll3 = dice.Next(1,7);
int total1 = roll1 + roll2 + roll3;
Console.WriteLine($"Roll_1: {roll1}, Roll_2: {roll2}, Roll_3: {roll3}, Total: {total1}");

if (total1 > 14)
{
  Console.WriteLine("Won");
}
if (total1 < 14)
{
  Console.WriteLine("Lost");
}

//****Challenge 6: Improve renewal rate of subscriptions
//You've been asked to add a feature to your company's software.
//The feature is intended to improve the renewal rate of subscriptions to the software.
//Your task is to display a renewal message when a user logs into the software system and is notified their subscription will soon end.
//You'll need to add a couple of decision statements to properly add branching logic to the application to satisfy the requirements.
Random random = new Random();
int daysUntilExpiration = random.Next(12);
int discountPercentage = 0;

//If the user's subscription will expire in 10 days or less, display the message: Your subscription will expire soon. Renew now!
//If the user's subscription will expire in five days or less, display the messages:
//Your subscription expires in _ days.
//Renew now and save 10%!
//If the user's subscription will expire in one day, display the messages:
//Your subscription expires within a day!
//Renew now and save 20%!
//If the user's subscription has expired, display the message:
//Your subscription has expired.
if (daysUntilExpiration == 0)
{
  Console.WriteLine("Your subscription has expired.");
}
else if (daysUntilExpiration == 1)
{
  Console.WriteLine("Your subscription expires within a day!");
  discountPercentage = 20;
}
else if (daysUntilExpiration <= 5)
{
  Console.WriteLine($"Your subscription expires in {daysUntilExpiration} days.");
  discountPercentage = 10;
}
else if (daysUntilExpiration <= 10)
{
  Console.WriteLine("Your subscription will expire soon. Renew now!");
}
if (daysUntilExpiration > 0)
{
  Console.WriteLine($"Renew now and save {discountPercentage}%!");
}

//****Challenge 7: Report the Order IDs that need further investigation
//Declare an array and initialize it to contain the following elements:
string[] fraudOrderIds = {"B123", "C234", "A345", "C15", "B177", "G3003", "C235", "B179"};
foreach (string items in fraudOrderIds)
{
  if (items.StartsWith("B"))
  {
    Console.WriteLine(items);
  }
}

//****Challenge 8: Student Grading System
int[] sophiaScores = {90, 87, 86, 98, 100};
int[] andrewScores = {92, 89, 81, 96, 90};
int[] emmaScores = {90, 85, 87, 98, 68};
int[] loganScores = {90, 95, 87, 88, 96};

int sumSophia = 0;
int sumAndrew = 0;
int sumEmma = 0;
int sumLogan = 0;

foreach(var i in sophiaScores)
{
  sumSophia += i;
}
foreach(var j in andrewScores)
{
  sumAndrew += j;
}
foreach(var k in emmaScores)
{
  sumEmma += k;
}
foreach(var l in loganScores)
{
  sumLogan += l;
}

decimal avgSophia = (decimal)sumSophia / 5;
decimal avgAndrew = (decimal)sumAndrew / 5;
decimal avgEmma = (decimal)sumAndrew / 5;
decimal avgLogan = (decimal)sumLogan / 5;

Console.WriteLine($"Student\t\t AvgScore\t\t Grade");
Console.WriteLine($"Sophia\t\t {avgSophia}\t\t A");
Console.WriteLine($"Andrew\t\t {avgAndrew}\t\t B");
Console.WriteLine($"Emma\t\t {avgEmma}\t\t B");
Console.WriteLine($"Logan\t\t {avgLogan}\t\t A");

//Another approach
string[] names = {"Sophia", "Andrew", "Emma", "Logan"};
decimal[] avgScores = {avgSophia, avgAndrew, avgEmma, avgLogan};
for(int m = 0; m < names.Length; m++)
{
  string grade;
  if(avgScores[m] > 90)
  {
    grade = "A";
  }
  else if(avgScores[m] > 80)
  {
    grade = "B";
  }
  else
    grade = "C";
  Console.WriteLine($"{names[m]}\t\t{avgScores[m]}\t\t{grade}");
}

//****Challenge 9: Implement a conditional operator to simulate a "coin flip."
Random toss = new Random();
int tossOutcome = toss.Next(0,2);
string result = tossOutcome == 0 ? "Heads" : "Tails";
Console.WriteLine($"Toss OutCome: {result}");

//****Challenge 10: Remove braces in the if else statements
int[] numbers = { 4, 8, 15, 16, 23, 42 };
int total = 0;
bool found = false;

foreach (int number in numbers)
{
    total += number;
    if (number == 42)
       found = true;
}

if (found) 
    Console.WriteLine("Set contains 42");

Console.WriteLine($"Total: {total}");

//****Challenge 11: Convert the below code to switch constructor:
// SKU = Stock Keeping Unit. 
// SKU value format: <product #>-<2-letter color code>-<size code>
string sku = "01-MN-L";
string[] product = sku.Split('-');

string type = "";
string color = "";
string size = "";

// if (product[0] == "01")
// {
//     type = "Sweat shirt";
// } else if (product[0] == "02")
// {
//     type = "T-Shirt";
// } else if (product[0] == "03")
// {
//     type = "Sweat pants";
// }
// else
// {
//     type = "Other";
// }

// if (product[1] == "BL")
// {
//     color = "Black";
// } else if (product[1] == "MN")
// {
//     color = "Maroon";
// } else
// {
//     color = "White";
// }

// if (product[2] == "S")
// {
//     size = "Small";
// } else if (product[2] == "M")
// {
//     size = "Medium";
// } else if (product[2] == "L")
// {
//     size = "Large";
// } else
// {
//     size = "One Size Fits All";
// }

// Console.WriteLine($"Product: {size} {color} {type}");

//MySolution
switch(product[0])
{
  case "01":
    type = "Sweat shirt";
    break;
  case "02":
    type = "T-Shirt";
    break;
  case "03":
    type = "Sweat pants";
    break;
  default:
    type = "Other";
    break;
}

switch(product[1])
{
  case "BL":
    color = "Black";
    break;
  case "MN":
    color = "Maroon";
    break;
  default:
    color = "White";
    break;
}
switch(product[2])
{
  case "S":
    size = "Small";
    break;
  case "M":
    size = "Medium";
    break;
  case "L":
    size = "Large";
    break;
  default:
    size = "One Size Fits All";
    break;
}
Console.WriteLine($"Product: {size} {color} {type}");

//****Challenge 12: FizzBuzz challenge
//Output values from 1 to 100, one number per line, inside the code block of an iteration statement.
//When the current value is divisible by 3, print the term Fizz next to the number.
//When the current value is divisible by 5, print the term Buzz next to the number.
//When the current value is divisible by both 3 and 5, print the term FizzBuzz next to the number.
for (int i=1; i<=100; i++)
{
  if (i % 3 == 0 && i % 5 == 0)
    Console.WriteLine($"{i} - FizzBuzz");
  else if (i % 3 == 0)
    Console.WriteLine($"{i} - Fizz");
  else if (i % 5 == 0)
    Console.WriteLine($"{i} - Buzz");
  else
    Console.WriteLine(i);
}

//****Challenge 13: write code to implement the game rules
// You must use either the do-while statement or the while statement as an outer game loop.
// The hero and the monster start with 10 health points.
// All attacks are a value between 1 and 10.
// The hero attacks first.
// Print the amount of health the monster lost and their remaining health.
// If the monster's health is greater than 0, it can attack the hero.
// Print the amount of health the hero lost and their remaining health.
// Continue this sequence of attacking until either the monster's health or hero's health is zero or less.
// Print the winner.
 
 int heroPoints = 10;
 int monsterPoints = 10;
 Random attack = new Random();
 do
 {
    //Hero attacks
    int points = attack.Next(1,11);
    monsterPoints -= points;
    Console.WriteLine($"Monster was damaged and lost {points} points, Now monster has {monsterPoints} points!");

    //If the monster's health is greater than 0, it can attack the hero.
    if (monsterPoints <= 0) continue;

    //Monster attacks
    points = attack.Next(1,11);
    heroPoints -= points;
    Console.WriteLine($"Hero was damaged and lost {points} points, Now hero has {heroPoints} points!");

 } while (heroPoints > 0 && monsterPoints > 0);

Console.WriteLine(heroPoints > monsterPoints ? "Hero wins!" : "Monster Wins");

//****Challenge 14: Write code that validates integer input
//Your solution must use a Console.WriteLine() statement to prompt the user for an integer value between 5 and 10.
//Your solution must use a Console.ReadLine() statement to obtain input from the user.
//Your solution must ensure that the input is a valid representation of an integer.
// If the integer value isn't between 5 and 10, 
//your code must use a Console.WriteLine() statement to prompt the user for an integer value between 5 and 10.
// Your solution must ensure that the integer value is between 5 and 10 before exiting the iteration.
string? readResult;
string valueEntered = "";
int numValue = 0;
bool validNumber = false;

Console.WriteLine("Enter an integer value between 5 and 10");

do
{
    readResult = Console.ReadLine();
    if (readResult != null) 
    {
        valueEntered = readResult;
    }

    validNumber = int.TryParse(valueEntered, out numValue);

    if (validNumber == true)
    {
        if (numValue <= 5 || numValue >= 10)
        {
            validNumber = false;
            Console.WriteLine($"You entered {numValue}. Please enter a number between 5 and 10.");
        }
    }
    else 
    {
        Console.WriteLine("Sorry, you entered an invalid number, please try again");
    }
} while (validNumber == false);

Console.WriteLine($"Your input value ({numValue}) has been accepted.");

//****Challenge 15: 
// Before the iteration block: 
// your solution must use a Console.WriteLine() statement to prompt the user for one of three role names: Administrator, Manager, or User.
// Inside the iteration block:
// Your solution must use a Console.ReadLine() statement to obtain input from the user.
// Your solution must ensure that the value entered matches one of the three role options.
// Your solution should use the Trim() method on the input value to ignore leading and trailing space characters.
// Your solution should use the ToLower() method on the input value to ignore case.
// If the value entered isn't a match for one of the role options, your code must use a Console.WriteLine() statement to prompt the user for a valid entry.
string? readValue;
bool validInput = false;
string acceptValue = "";
string conValue;
do
{
  Console.WriteLine("Please enter your role: 'Administrator', 'User', 'Manager'");
  readValue = Console.ReadLine();
  if (readValue != null)
  {
    acceptValue = readValue;
  }
  conValue = acceptValue.Trim().ToLower();
  if (conValue.Contains("administrator") || conValue.Contains("user") || conValue.Contains("manager"))
  {
    validInput = true;
  }
  else
  {
    validInput = false;
    Console.WriteLine("You have entered a wrong input. Please enter again!");
  }
}while(validInput == false);
Console.WriteLine($"Entered  value {conValue} is accepted");

//****Challenge 16:
//Write code that processes the contents of a string array
// Your solution must declare an integer variable named periodLocation that can be used to hold the location of the period character within a string.
// Your solution must include an outer foreach or for loop that can be used to process each string element in the array. The string variable that you'll process inside the loops should be named myString.
// In the outer loop, your solution must use the IndexOf() method of the String class to get the location of the first period character in the myString variable. The method call should be similar to: myString.IndexOf("."). If there's no period character in the string, a value of -1 will be returned.
// Your solution must include an inner do-while or while loop that can be used to process the myString variable.
// In the inner loop, your solution must extract and display (write to the console) each sentence that is contained in each of the strings that are processed.
// In the inner loop, your solution must not display the period character.
// In the inner loop, your solution must use the Remove(), Substring(), and TrimStart() methods to process the string information.

string[] myStrings = new string[2] { "I like pizza. I like roast chicken. I like salad", "I like all three of the menu choices" };
int stringsCount = myStrings.Length;

string myString = "";
int periodLocation = 0;

for (int i = 0; i < stringsCount; i++)
{
    myString = myStrings[i];
    periodLocation = myString.IndexOf(".");

    string mySentence;

    // extract sentences from each string and display them one at a time
    while (periodLocation != -1)
    {

        // first sentence is the string value to the left of the period location
        mySentence = myString.Remove(periodLocation);

        // the remainder of myString is the string value to the right of the location
        myString = myString.Substring(periodLocation + 1);

        // remove any leading white-space from myString
        myString = myString.TrimStart();

        // update the comma location and increment the counter
        periodLocation = myString.IndexOf(".");

        Console.WriteLine(mySentence);
    }
 
    mySentence = myString.Trim();
    Console.WriteLine(mySentence);
}