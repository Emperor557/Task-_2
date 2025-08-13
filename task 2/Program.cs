using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine($"\nMultiplication Table of {number}:");
        for (int i = 1; i <= 12; i++)
        {
            Console.WriteLine($"{number} x {i} = {number * i}");
        }
    }
}
