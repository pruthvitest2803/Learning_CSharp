//Methods Creation
int[] a = {1, 2, 3, 4 , 5};

Console.WriteLine ("Returns the whole numbers");

void PrintArray()
{
    foreach (int x in a)
    {
        Console.WriteLine($"ArrayList: {x}");
    }
}

PrintArray();

//Exercise 1: Create a method to display random numbers
Random random = new Random();

void RandomNumbers()
{
    for(int i=0; i<5; i++)
    {
        Console.WriteLine($"RandomNumbers: {random.Next(0, 100)}");
    }
}

RandomNumbers();