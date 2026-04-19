using System;

public static class PositiveIntSort
{
    public static string SortDigits(string input)
    {

        if (!int.TryParse(input, out int number) || number < 0)
        {
            return "Please enter a positive integer.";
        }

        var sorted = input
            .Select(c => int.Parse(c.ToString()))
            .OrderByDescending(x => x);

        return string.Concat(sorted);
    }

    public static void Run()
    {
        while (true)
        {
            Console.Write("Enter The Number (Type Exit to back) : ");
            var input = Console.ReadLine();

            if (string.Equals(input, "Exit", StringComparison.OrdinalIgnoreCase))
                return;

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty.");
                continue;
            }

            var result = SortDigits(input);

            Console.WriteLine($"Sorted: {result}");
        }
    }
}
