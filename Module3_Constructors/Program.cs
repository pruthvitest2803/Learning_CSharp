int employeeLevel = 100;
string employeeName = "Pruthvi Raj";
string title;

switch(employeeLevel)
{
    case 100:
        //title = "Junior Associate";
        //break;
        //In this case, case 100 and case 200 are combined and executed.
    case 200:
        title = "Associate";
        break;
    case 300:
        title = "Senior Associate";
        break;
    default:
        title = "Manager";
        break;
}
Console.WriteLine($"{employeeName} : {title}");

//for Loop:
for (int i=0; i<=10; i++)
{
    Console.Write(i);
}

//do-while loop:
Random random = new Random();
int current = 0;

do
{
    current = random.Next(1, 11);
    Console.WriteLine(current);
} while (current != 7);

//while loop:
Random dice = new Random();
int curr = dice.Next(1, 11);

while (curr >= 3)
{
    Console.WriteLine(curr);
    curr = dice.Next(1,11);
}
Console.WriteLine($"Last number: {curr}");

//Understanding difference between do-while and while loop:
string? readResult;
bool validEntry = false;
Console.WriteLine("Enter a string containing at least three characters:");
do
{
    readResult = Console.ReadLine();
    if (readResult != null)
    {
        if (readResult.Length >= 3)
        {
            validEntry = true;
        }
        else
        {
            Console.WriteLine("Your input is invalid, please try again.");
        }
    }
} while (validEntry == false);