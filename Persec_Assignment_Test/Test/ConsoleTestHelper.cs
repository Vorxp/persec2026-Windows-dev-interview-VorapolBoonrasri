using System;
using System.IO;

public static class ConsoleTestHelper
{
    private static readonly object _consoleLock = new();

    public static void RunWithInput(string input, Action action)
    {
        RunWithInputAndGetOutput(input, action);
    }

    public static string RunWithInputAndGetOutput(string input, Action action)
    {
        lock (_consoleLock)
        {
            var originalIn = Console.In;
            var originalOut = Console.Out;

            try
            {
                using var writer = new StringWriter();
                Console.SetIn(new StringReader(input));
                Console.SetOut(writer);
                action();
                return writer.ToString();
            }
            finally
            {
                Console.SetIn(originalIn);
                Console.SetOut(originalOut);
            }
        }
    }
}
