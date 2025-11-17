int number = 10;
string my_string = "Hector Lara";
float my_float = 3.1416f;
bool my_bool = false;

Console.WriteLine(number);
Console.WriteLine(my_string);


if (my_bool)
{
    Console.WriteLine("is true");
}
else {
    for (int i = 0; i < number; i++) { 
        Console.WriteLine($"The current value of i = {i}");
    }
}