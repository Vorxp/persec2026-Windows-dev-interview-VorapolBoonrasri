using System;

public static class Tribonacci
{
    public static void Run()
    {
        while (true)
        {
            Console.Write("Tribonacci service is ready. Type Exit to back: ");
            var input = Console.ReadLine();

            if (string.Equals(input, "Exit", StringComparison.OrdinalIgnoreCase))
                return;
        }
    }
}
