using System;
using PrimeChecker;

class Program
{
    static void Main()
    {
        Console.WriteLine("Prime Number Checker");
        Console.WriteLine("Enter a number to check if it's prime (or 'quit' to exit):");

        while (true)
        {
            string input = Console.ReadLine();

            if (input?.ToLower() == "quit")
                break;

            if (long.TryParse(input, out long number))
            {
                bool isPrime = PrimeChecker.IsPrime(number);
                Console.WriteLine($"{number} is {(isPrime ? "prime" : "not prime")}");
            }
            else
            {
                Console.WriteLine("Please enter a valid number or 'quit' to exit.");
            }

            Console.WriteLine("Enter another number (or 'quit' to exit):");
        }

        Console.WriteLine("Goodbye!");
    }
}