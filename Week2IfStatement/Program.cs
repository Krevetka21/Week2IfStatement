Console.WriteLine("Please type your first name:");
string firstName = Console.ReadLine();


Console.WriteLine("Enter your gender (f/m/n):");
char userGender = Char.Parse(Console.ReadLine());

string greeting;

if (userGender == 'f')
{
    greeting = "Ms.";
}
else if (userGender == 'm')
{
    greeting = "Mr.";
}
else
{
    greeting = "";
}
Console.WriteLine("Hello, " + greeting + " " + firstName);

Console.WriteLine("Enter your year of birth:");

int userYB = Int32.Parse(Console.ReadLine());

int currentYear = DateTime.Now.Year;

int userAge = currentYear - userYB;




//int userAge = Int32.Parse(Console.ReadLine());

if (userAge >= 13)
{
    Console.WriteLine($"You are {userAge} - old enough to use an instagram");
}
else
{
    Console.WriteLine($"You are {userAge} - too young to use instagram");
}