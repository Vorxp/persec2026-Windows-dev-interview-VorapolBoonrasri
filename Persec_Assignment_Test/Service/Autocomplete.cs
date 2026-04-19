using System;

public static class Autocomplete
{
    public static void Run()
    {
        while (true)
        {
            Console.Write("Autocomplete service is ready. Type Exit to back: ");
            var input = Console.ReadLine();

            if (string.Equals(input, "Exit", StringComparison.OrdinalIgnoreCase))
                return;
        }
    }
}
