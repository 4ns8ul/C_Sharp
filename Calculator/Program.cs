// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello!");

Console.WriteLine("Input the first number: ");
var input = Console.ReadLine();
int num1 = int.Parse(input);

Console.WriteLine("Input the second number: ");
input = Console.ReadLine();
int num2 = int.Parse(input);

Console.WriteLine("What do you want to do with those numbers?");
Console.WriteLine("[A]dd");
Console.WriteLine("[S]ubtract?");
Console.WriteLine("[M]ultiply]");
input = Console.ReadLine();


if (input == "A" || input == "a")
{
    Console.WriteLine("[+] Addition: " + (num1 + num2));
}
else if (input == "S" || input == "s")
{
    Console.WriteLine("[+] Subtraction: " + (num1 - num2));
}
else if (input == "M" || input == "m")
{
    Console.WriteLine("[+] Multiplication: " + (num1 * num2));
}
else
{
    Console.WriteLine("[-] Invalid option!");
}

Console.WriteLine();
Console.WriteLine("Press any key to close"); ;
Console.ReadKey();
