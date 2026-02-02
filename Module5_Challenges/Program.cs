// This file contains solutions for all the challenges related to Module 5

// ************************************************************************************************************************
// Exercise - Build code with methods
/*
if ipAddress consists of 4 numbers
and
if each ipAddress number has no leading zeroes
and
if each ipAddress number is in range 0 - 255

then ipAddress is valid

else ipAddress is invalid
*/
using System.Runtime.Serialization;

Console.WriteLine("Enter the IP address to check whether it is valid or not");
string inputIP = Console.ReadLine();

if (ValidateLength() && ValidateZeroes() && ValidateRange()) 
{
    Console.WriteLine($"ip is a valid IPv4 address");
} 
else 
{
    Console.WriteLine($"ip is an invalid IPv4 address");
} 
bool ValidateLength()
{
    
    string[] arrayIP = inputIP.Split('.');
    if (arrayIP.Length == 4)
        return true;
    else    
        return false;
    
}

bool ValidateZeroes()
{
    
    string[] arrayIP = inputIP.Split('.');
    foreach(var i in arrayIP)
    {
        if (i.Length>1 && i.StartsWith("0"))
            return false;
    }
    return true;
}

bool ValidateRange()
{
    string[] arrayIP = inputIP.Split('.');
    foreach (var i in arrayIP)
    {
        if (!int.TryParse(i, out int val))
            return false;

        if (val < 0 || val > 255)
            return false;
    }
    return true;
}
// ************************************************************************************************************************

// ************************************************************************************************************************
// Exercise - Complete the challenge to create a reusable method
Random random = new Random();
int luck = random.Next(100);

string[] text = {"You have much to", "Today is a day to", "Whatever work you do", "This is an ideal time to"};
string[] good = {"look forward to.", "try new things!", "is likely to succeed.", "accomplish your dreams!"};
string[] bad = {"fear.", "avoid major decisions.", "may have unexpected outcomes.", "re-evaluate your life."};
string[] neutral = {"appreciate.", "enjoy time with friends.", "should align with your values.", "get in tune with nature."};

// Console.WriteLine("A fortune teller whispers the following words:");
// string[] fortune = (luck > 75 ? good : (luck < 25 ? bad : neutral));
// for (int i = 0; i < 4; i++) 
// {
//     Console.Write($"{text[i]} {fortune[i]} ");
// }

// My Logic...
FortuneTeller();

void FortuneTeller()
{
    Console.WriteLine("A fortune teller whispers the following words:");
    string[] fortune = (luck > 75 ? good : (luck < 25 ? bad : neutral));
    for (int i = 0; i < 4; i++) 
    {
        Console.Write($"{text[i]} {fortune[i]} ");
    }
    Console.WriteLine();
}

// Exercise - Create an RSVP application
string[] guestList = {"Rebecca", "Nadia", "Noor", "Jonte"};
Console.WriteLine("Please enter your name to check whether your appointment is registered or not!");
string guestname = Console.ReadLine();
CheckGuest(guestname);
DisplayGuestName();

//Check whether guest name exists or not
void CheckGuest(string guestname)
{
    bool found = false;
    foreach(string name in guestList)
    {
        if (name.Equals(guestname ,StringComparison.OrdinalIgnoreCase))
        {
            found = true;
            break;
        }
    }
    if (found)
        Console.WriteLine("Your appointment is scheduled for today.");
    else
        Console.WriteLine($"Sorry! Entered {guestname} is not in the current list!");
}

void DisplayGuestName()
{ 
    Console.WriteLine("Guest list who are all having RSVP for today!");
    foreach(string name in guestList)
    {
        Console.WriteLine(name);
    }
}

// Exercise - Add a method to display email addresses
string[,] corporate = 
{
    {"Robert", "Bavin"}, {"Simon", "Bright"},
    {"Kim", "Sinclair"}, {"Aashrita", "Kamath"},
    {"Sarah", "Delucchi"}, {"Sinan", "Ali"}
};

string[,] external = 
{
    {"Vinnie", "Ashton"}, {"Cody", "Dysart"}, {"Shay", "Lawrence"}, {"Daren", "Valdes"}
};

string externalDomain = "hayworth.com";
string internalDomain = "contoso.com";


for (int i = 0; i < corporate.GetLength(0); i++) 
{
    // display internal email addresses
    DisplayEmail(corporate[i,0], corporate[i,1], internalDomain);
}

for (int i = 0; i < external.GetLength(0); i++) 
{
    // display external email addresses
    DisplayEmail(external[i,0], external[i,1], externalDomain);
}

void DisplayEmail(string fir, string sec, string domain)
{
    string email = fir + sec + domain;
    email = email.ToLower();
    Console.WriteLine(email);
}