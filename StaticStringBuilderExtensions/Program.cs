using StaticStringBuilderExtensions.Models;
using System;
Console.WriteLine("Enter number for odd or even");
int eded = Convert.ToInt32(Console.ReadLine());
if (eded.IsOdd())
{
    Console.WriteLine($"{eded} is odd");
}
if (eded.IsEven())
{
    Console.WriteLine($"{eded} is even");
}
Console.WriteLine("Enter string for hasdigit");
string str = Console.ReadLine();
if (str.HasDigit())
{
    Console.WriteLine("Have a number in string");
}
else
{
    Console.WriteLine("No number in string");
}
passwordinput:
Console.WriteLine("Enter Password:");
string password = Console.ReadLine();
if (password.CheckPassword())
{
    Console.WriteLine("Password is correct");
}
else
{
    Console.WriteLine("Password incorrect");
    Console.WriteLine("Password must contain 1 upper,1 lower,1 digit");
    goto passwordinput;
}
Console.WriteLine("Enter string for capitalize:");
string cap = Console.ReadLine();
Console.WriteLine(cap.Capitalize());

Console.WriteLine("Enter word for substring:");
string text = Console.ReadLine();
int startindex;
Console.WriteLine("Enter index for start:");
indexcheck:
bool isNumber = int.TryParse(Console.ReadLine(), out startindex);
if (!isNumber)
{
    Console.WriteLine("Please enter a valid number, not letters!");
    goto indexcheck;
}
Console.WriteLine(text.CustomSubstring(startindex));

Console.WriteLine("Enter string for contains:");
string text1 = Console.ReadLine();
Console.WriteLine("Enter target for contains:");
string target = Console.ReadLine();
Console.WriteLine(text1.CustomContains(target));

   