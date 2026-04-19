using System;

public static class Program
{
    public static void Main(string[] args)
    {
        while (true)
        {
            var serviceName = args.Length > 0 ? args[0] : AskServiceName();
            args = Array.Empty<string>();

            switch (serviceName?.Trim().ToLowerInvariant())
            {
                case "1":
                case "bracket":
                    Bracket.Run();
                    break;
                case "2":
                case "sorting":
                    Sorting.Run();
                    break;
                case "3":
                case "autocomplete":
                    Autocomplete.Run();
                    break;
                case "4":
                case "romannumeral":
                    RomanNumeral.Run();
                    break;
                case "5":
                case "positiveintsort":
                    PositiveIntSort.Run();
                    break;
                case "6":
                case "tribonacci":
                    Tribonacci.Run();
                    break;
                case "Exit":
                    return;
                default:
                    Console.WriteLine("Service not found.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static string? AskServiceName()
    {
        Console.WriteLine("Choose a service :");
        Console.WriteLine("1. Bracket");
        Console.WriteLine("2. Sorting");
        Console.WriteLine("3. Autocomplete");
        Console.WriteLine("4. RomanNumeral");
        Console.WriteLine("5. PositiveIntSort");
        Console.WriteLine("6. Tribonacci");
        Console.WriteLine("Type Exit to close program");
        Console.Write("\nEnter service name or number: ");

        return Console.ReadLine();
    }
}
