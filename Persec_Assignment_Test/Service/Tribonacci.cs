using System;
using System.Collections.Generic;

public static class Tribonacci
{
    private static bool TryParseSeedInput(string input, out int[] seed)
    {
        seed = Array.Empty<int>();

        var normalized = input.Trim();
        var isBracketFormat = false;
        if (normalized.StartsWith("[") && normalized.EndsWith("]") && normalized.Length >= 2)
        {
            isBracketFormat = true;
            normalized = normalized.Substring(1, normalized.Length - 2).Trim();
        }

        if (normalized.Length == 0)
            return true;

        if (!normalized.Contains(','))
        {
            if (isBracketFormat)
            {
                if (!int.TryParse(normalized, out var singleValue))
                    return false;

                seed = new[] { singleValue };
                return true;
            }

            if (normalized.Length > 3)
                return false;

            var digits = new List<int>();
            foreach (var ch in normalized)
            {
                if (!char.IsDigit(ch))
                    return false;

                digits.Add(ch - '0');
            }

            seed = digits.ToArray();
            return true;
        }

        var parts = normalized.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length > 3)
            return false;

        var values = new List<int>(parts.Length);
        foreach (var part in parts)
        {
            if (!int.TryParse(part, out var value))
                return false;

            values.Add(value);
        }

        seed = values.ToArray();
        return true;
    }

    public static int[] Generate(int[] seed, int n)
    {
        if (seed == null)
            throw new ArgumentNullException(nameof(seed));

        if (seed.Length > 3)
            throw new ArgumentException("Seed must contain between 0 and 3 numbers.", nameof(seed));

        if (n < 0)
            throw new ArgumentOutOfRangeException(nameof(n), "Input must be a non-negative integer.");

        if (n == 0)
            return Array.Empty<int>();

        var result = new List<int>(n);

        for (var i = 0; i < seed.Length && result.Count < n; i++)
        {
            result.Add(seed[i]);
        }

        while (result.Count < n)
        {
            var count = result.Count;
            var a = count >= 1 ? result[count - 1] : 0;
            var b = count >= 2 ? result[count - 2] : 0;
            var c = count >= 3 ? result[count - 3] : 0;
            result.Add(a + b + c);
        }

        return result.ToArray();
    }

    public static void Run()
    {
        while (true)
        {
            Console.Write("Enter seed (0-3 values, e.g. 051 or [10,10,10]) (Type Exit to back): ");
            var seedInput = Console.ReadLine();

            if (string.Equals(seedInput, "Exit", StringComparison.OrdinalIgnoreCase))
                return;

            if (seedInput == null)
            {
                Console.WriteLine("Input cannot be empty. Please try again.");
                continue;
            }

            if (!TryParseSeedInput(seedInput, out var seed))
            {
                Console.WriteLine("Invalid seed. Use up to 3 values, e.g. 051 or [10,10,10].");
                continue;
            }

            Console.Write("Enter result count (non-negative integer): ");
            var countInput = Console.ReadLine();

            if (!int.TryParse(countInput, out var count) || count < 0)
            {
                Console.WriteLine("Invalid count. Please enter a non-negative integer.");
                continue;
            }

            var result = Generate(seed, count);
            Console.WriteLine($"[{string.Join(",", result)}]");


        }
    }
}
