//ConditionalOperators
int SaleAmount = 1050;
int discount = SaleAmount > 1000 ? 100 : 50;
Console.WriteLine("Discount: " + discount);
//String Interpolation
Console.WriteLine($"Discount: {discount}");

//Using the conditional operator inline
int SaleAmount1 = 850;
Console.WriteLine($"Discount: {(SaleAmount1 > 1000 ? 100: 0)}");

//Exercise1: In this challenge, you'll implement a conditional operator to simulate a "coin flip." 
//The resulting decision logic will display either heads or tails.
//Use Random class
Random coin = new Random();
Console.WriteLine(coin.Next(0,2));
Console.WriteLine((coin.Next(0,2) == 0) ? "heads":"tails");

//Exercise2: In this challenge, you implement decision logic based on a series of business rules. 
//The business rules specify the access that is granted to users based on their role-based permissions and their career level. 
//Code branches display a different message to the user depending on their permissions and level.
string permission = "Admin|Manager";
int level = 55;
//If the user is an Admin with a level greater than 55, output the message: Welcome, Super Admin user.
//If the user is an Admin with a level less than or equal to 55, output the message: Welcome, Admin user.
//If the user is a Manager with a level 20 or greater, output the message: Contact an Admin for access.
//If the user is a Manager with a level less than 20, output the message:You do not have sufficient privileges.
//If the user isn't an Admin or a Manager, output the message: You do not have sufficient privileges.
//Evaluate the output.
//When you run your code, including the initial configuration data, you should see the following output:
//Welcome, Admin user.

if (permission.Contains("Admin"))
{
    Console.WriteLine (level > 55 ? "Welcome, Super Admin user.": "Welcome, Admin user.");
}
else if (permission.Contains("Manager"))
{
    Console.WriteLine (level >= 20 ? "Contact an Admin for access.": "You do not have sufficient privileges.");
}
else
{
    Console.WriteLine ("You do not have sufficient privileges.");
}