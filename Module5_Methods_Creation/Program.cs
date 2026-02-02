using System;

// Method Structure
int[] a = {1, 2, 3, 4};

Console.WriteLine("Contents of array");
PrintArray();

void PrintArray()
{
    foreach(int i in a)
    {
        Console.Write(i);
    }
    Console.WriteLine();
}

// Creating a first method
DisplayRandomNumbers();

void DisplayRandomNumbers()
{
    Random numbers = new Random();
    for (int i=0; i<5; i++)
    {
        Console.WriteLine(numbers.Next(1,500));
    }
}

// Identify duplicated code

int[] times = {800, 1200, 1600, 2000};
int diff = 0;

Console.WriteLine("Enter current GMT");
int currentGMT = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Current Medicine Schedule:");

/* Format and display medicine times */
// foreach (int val in times)
// {
//     string time = val.ToString();
//     int len = time.Length;

//     if (len >= 3)
//     {
//         time = time.Insert(len - 2, ":");
//     }
//     else if (len == 2)
//     {
//         time = time.Insert(0, "0:");
//     }
//     else
//     {
//         time = time.Insert(0, "0:0");
//     }

//     Console.Write($"{time} ");
// }

// Console.WriteLine();

// Updated Code here............
DisplayTimes();

Console.WriteLine("Enter new GMT");
int newGMT = Convert.ToInt32(Console.ReadLine());

if (Math.Abs(newGMT) > 12 || Math.Abs(currentGMT) > 12)
{
    Console.WriteLine("Invalid GMT");
}
else if (newGMT <= 0 && currentGMT <= 0 || newGMT >= 0 && currentGMT >= 0) 
{
    diff = 100 * (Math.Abs(newGMT) - Math.Abs(currentGMT));

    /* Adjust the times by adding the difference, keeping the value within 24 hours */
    // for (int i = 0; i < times.Length; i++) 
    // {
    //     times[i] = ((times[i] + diff)) % 2400;
    // }

    // Updated Code here............
    AdjustedTime();
} 
else 
{
    diff = 100 * (Math.Abs(newGMT) + Math.Abs(currentGMT));

    /* Adjust the times by adding the difference, keeping the value within 24 hours */
    // for (int i = 0; i < times.Length; i++) 
    // {
    //     times[i] = ((times[i] + diff)) % 2400;
    // }

    // Updated Code here............
    AdjustedTime();
}

Console.WriteLine("New Medicine Schedule:");

/* Format and display medicine times */
// foreach (int val in times)
// {
//     string time = val.ToString();
//     int len = time.Length;

//     if (len >= 3)
//     {
//         time = time.Insert(len - 2, ":");
//     }
//     else if (len == 2)
//     {
//         time = time.Insert(0, "0:");
//     }
//     else
//     {
//         time = time.Insert(0, "0:0");
//     }

//     Console.Write($"{time} ");
// }

// Console.WriteLine();

    // Updated Code here............
    DisplayTimes();

// Create methods to perform the repeated tasks
void DisplayTimes()
{
    foreach (int val in times)
    {
        string time = val.ToString();
        int len = time.Length;

        if (len >= 3)
        {
            time = time.Insert(len - 2, ":");
        }
        else if (len == 2)
        {
            time = time.Insert(0, "0:");
        }
        else
        {
            time = time.Insert(0, "0:0");
        }

        Console.Write($"{time} ");
    }
    Console.WriteLine();
}

void AdjustedTime()
{
    for (int i = 0; i < times.Length; i++) 
    {
        times[i] = ((times[i] + diff)) % 2400;
    }
}

// Adding parameters to method:
CountTo(6);

void CountTo(int max)
{
    int result = 0;
    for (int i=0; i<max; i++)
    { 
        result += i; 
    }
    Console.WriteLine($"Total Sum: {result}");
}

// Example:
string[] students = {"Jenna", "Ayesha", "Carlos", "Viktor"};

DisplayStudents(students);
DisplayStudents(["Robert","Vanya"]);

void DisplayStudents(string[] students) 
{
    foreach (string student in students) 
    {
        Console.Write($"{student}, ");
    }
    Console.WriteLine();
}

PrintCircleArea(12);

void PrintCircleArea(int radius)
{
    double pi = 3.14159;
    double area = pi * (radius * radius);
    Console.WriteLine($"Area = {area}");
}

// Methods having return values
double usd = 23.73;
int vnd = UsdToVnd(usd);

Console.WriteLine($"${usd} USD = ${vnd} VND");

int UsdToVnd(double usd) 
{
    int rate = 23500;
    return (int) (rate * usd);
}