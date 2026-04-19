using System.Linq;
using System;

public static class Sorting
{
    public static void Run()
    {
        while (true)
        {
            Console.Write("Enter The String (Type Exit to back) : ");
            var input = Console.ReadLine();
            if (string.Equals(input, "Exit", StringComparison.OrdinalIgnoreCase))
                return;
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty.");
                continue;
            }
        }
    }
}
