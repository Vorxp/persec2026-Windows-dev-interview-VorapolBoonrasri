using System;

public static class RomanNumeral
{
    public static void Run()
    {
        while (true)
        {
            Console.Write("Enter Int or Roman Numerals (Type Exit to back): ");
            var input = Console.ReadLine();

            if (input == null)
            {
                Console.WriteLine("Input cannot be null. Please try again.");
                continue;
            }

            input = input.Trim();

            if (string.Equals(input, "Exit", StringComparison.OrdinalIgnoreCase))
                return;

            if (input.Length == 0)
            {
                Console.WriteLine("Input cannot be empty. Please try again.");
                continue;
            }

            if (int.TryParse(input, out var number))
            {
                try
                {
                    var result = ConvertToRoman(number);
                    Console.WriteLine($"Roman: {result}");
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine(ex.Message);
                }

                continue;
            }

            if (IsValidRomanNumeral(input))
            {
                var result = ConvertToInt(input);
                Console.WriteLine($"Integer: {result}");
                continue;
            }

            Console.WriteLine("Invalid input. Please enter a valid integer or Roman numeral.");
        }
    }


    public static string ConvertToRoman(int number)
    {
        if (number < 1 || number > 3999)
            throw new ArgumentOutOfRangeException(nameof(number), "Input must be between 1 and 3999.");
        var romanNumerals = new[]
        {
            new { Value = 1000, Symbol = "M" },
            new { Value = 900, Symbol = "CM" },
            new { Value = 500, Symbol = "D" },
            new { Value = 400, Symbol = "CD" },
            new { Value = 100, Symbol = "C" },
            new { Value = 90, Symbol = "XC" },
            new { Value = 50, Symbol = "L" },
            new { Value = 40, Symbol = "XL" },
            new { Value = 10, Symbol = "X" },
            new { Value = 9, Symbol = "IX" },
            new { Value = 5, Symbol = "V" },
            new { Value = 4, Symbol = "IV" },
            new { Value = 1, Symbol = "I" }
        };
        var result = string.Empty;
        foreach (var item in romanNumerals)
        {
            while (number >= item.Value)
            {
                result += item.Symbol;
                number -= item.Value;
            }
        }
        return result;
    }

    public static int ConvertToInt(string roman)
    {
        if (string.IsNullOrEmpty(roman))
            throw new ArgumentException("Input cannot be null or empty.", nameof(roman));
        var romanNumerals = new[]
        {
            new { Symbol = "M", Value = 1000 },
            new { Symbol = "CM", Value = 900 },
            new { Symbol = "D", Value = 500 },
            new { Symbol = "CD", Value = 400 },
            new { Symbol = "C", Value = 100 },
            new { Symbol = "XC", Value = 90 },
            new { Symbol = "L", Value = 50 },
            new { Symbol = "XL", Value = 40 },
            new { Symbol = "X", Value = 10 },
            new { Symbol = "IX", Value = 9 },
            new { Symbol = "V", Value = 5 },
            new { Symbol = "IV", Value = 4 },
            new { Symbol = "I", Value = 1 }
        };
        var result = 0;
        foreach (var item in romanNumerals)
        {
            while (roman.StartsWith(item.Symbol, StringComparison.OrdinalIgnoreCase))
            {
                result += item.Value;
                roman = roman.Substring(item.Symbol.Length);
            }
        }
        return result;
    }

    private static bool IsValidRomanNumeral(string input)
    {
        foreach (var ch in input)
        {
            var upper = char.ToUpperInvariant(ch);

            if (upper != 'I' && upper != 'V' && upper != 'X' && upper != 'L' && upper != 'C' && upper != 'D' && upper != 'M')
                return false;
        }

        var normalized = input.ToUpperInvariant();
        return ConvertToRoman(ConvertToInt(normalized)) == normalized;
    }

}
