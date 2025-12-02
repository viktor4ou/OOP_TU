namespace University.Models;

public static class InputHelper
{
    public static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.WriteLine("Input cannot be empty. Please try again.");
        }
    }

    public static decimal ReadDecimal(string prompt, decimal minValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (decimal.TryParse(input, out var value) && value >= minValue)
            {
                return value;
            }

            Console.WriteLine($"Invalid value. Please enter a decimal number ≥ {minValue}.");
        }
    }

    public static double ReadDouble(string prompt, double minValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (double.TryParse(input, out var value) && value >= minValue)
            {
                return value;
            }

            Console.WriteLine($"Invalid value. Please enter a number ≥ {minValue}.");
        }
    }

    public static int ReadInt(string prompt, int minValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (int.TryParse(input, out var value) && value > minValue)
            {
                return value;
            }

            Console.WriteLine($"Invalid value. Please enter an integer ≥ {minValue}.");
        }
    }

    public static void ValidatePositiveInt(int input)
    {
        if (input <= 0)
            throw new ArgumentException("Group number must be a positive integer.");
    }
}
