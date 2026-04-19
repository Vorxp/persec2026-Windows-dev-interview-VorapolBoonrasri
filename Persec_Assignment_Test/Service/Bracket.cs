using System;
using System.Collections.Generic;

public static class Bracket
{
    public static void Run()
    {
        while (true)
        {
            Console.Write("Input brackets (type Exit to back): ");
            var input = Console.ReadLine() ?? string.Empty;

            if (input.Equals("Exit", StringComparison.OrdinalIgnoreCase))
                return;

            if (!BracketValidator.ContainsOnlyBrackets(input))
            {
                Console.WriteLine("Error: input must contain only these characters: (){}[]");
                continue;
            }

            Console.WriteLine(BracketValidator.IsValid(input));
        }
    }
}

public class BracketValidator
{
    public static bool IsValid(string input)
    {
        if (string.IsNullOrEmpty(input))
            return false;

        Stack<char> stack = new Stack<char>();

        foreach (char text in input)
        {
            if (text == '(' || text == '{' || text == '[')
            {
                stack.Push(text);
            }
            else if (text == ')' || text == '}' || text == ']')
            {
                if (stack.Count == 0)
                    return false;

                char top = stack.Pop();

                if (!IsMatchingPair(top, text))
                    return false;
            }
            else
            {
                return false;
            }
        }

        return stack.Count == 0;
    }

    public static bool ContainsOnlyBrackets(string input)
    {

        foreach (char c in input)
        {
            if (c != '(' && c != '{' && c != '[' && c != ')' && c != '}' && c != ']')
                return false;
        }

        return true;
    }

    private static bool IsMatchingPair(char open, char close)
    {
        return (open == '(' && close == ')') ||
               (open == '{' && close == '}') ||
               (open == '[' && close == ']');
    }
}
