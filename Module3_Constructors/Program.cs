int employeeLevel = 100;
string employeeName = "Pruthvi Raj";
string title;

switch(employeeLevel)
{
    case 100:
        //title = "Junior Associate";
        //break;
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