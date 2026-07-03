// See https://aka.ms/new-console-template for more information
Console.WriteLine("Difference between Pass by value and Pass by reference");

//pass by value - argumrnt value doesnt change even parameter value changes. this will pass the value 
//pass by reference - argumrnt value changes if parameter value changes. this will pass the address of variable

int x = 10;
PassByValue(x);
Console.WriteLine("Value of X = "+ x);

PassByReference(ref x);
Console.WriteLine("Value of X = " + x);
static void PassByValue(int x)
{
    x = 20; // This change will not affect the original argument
}

static void PassByReference(ref int x)
{
    x = 30; // This change will affect the original argument
}