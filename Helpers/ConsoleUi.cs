using System.Globalization;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace G_ASP_NET_80_EFCore05.Helpers;


public static class ConsoleUi
{
    // ---------------- Output ----------------
    public static void Success(string message) => WriteColored(message, ConsoleColor.Green);
    public static void Error(string message) => WriteColored(message, ConsoleColor.Red);
    public static void Info(string message) => WriteColored(message, ConsoleColor.Cyan);

    private static void WriteColored(string message, ConsoleColor color)
    {
        var old = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ForegroundColor = old;
    }

    public static void ClearScreen()
    {
        try { Console.Clear(); }
        catch (IOException) {  }
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey(true);
    }

    // ---------------- Input ----------------
    private static string Prompt(string label)
    {
        Console.Write($"{label.PadRight(15)}: ");
        return (Console.ReadLine() ?? string.Empty).Trim();
    }

    public static string ReadText(string label, int maxLength, bool allowSpaces = true)
    {
        while (true)
        {
            string input = Prompt(label);

            if (input.Length == 0)
            {
                Error($"  {label} cannot be empty. Please try again.");
                continue;
            }
            if (input.Length > maxLength)
            {
                Error($"  {label} cannot be longer than {maxLength} characters.");
                continue;
            }
            if (!allowSpaces && input.Contains(' '))
            {
                Error($"  {label} cannot contain spaces.");
                continue;
            }
            return input;
        }
    }

    public static int ReadPositiveInt(string label)
    {
        while (true)
        {
            string input = Prompt(label);
            if (int.TryParse(input, NumberStyles.None, CultureInfo.InvariantCulture, out int value) && value > 0)
                return value;

            Error($"  '{input}' is not a valid number. Please enter a positive whole number.");
        }
    }

    public static DateTime ReadDate(string label)
    {
        while (true)
        {
            string input = Prompt($"{label} (yyyy-MM-dd)");
            if (!DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime date))
            {
                Error("  Invalid date. Please use the format yyyy-MM-dd (example: 2000-01-25).");
                continue;
            }
            if (date.Date > DateTime.Today)
            {
                Error("  The date cannot be in the future.");
                continue;
            }
            if (date.Year < 1900)
            {
                Error("  The date is too old. Please enter a year from 1900 onwards.");
                continue;
            }
            return date.Date;
        }
    }

    public static string ReadEmail(string label, int maxLength)
    {
        while (true)
        {
            string input = Prompt(label);
            if (input.Length == 0 || input.Length > maxLength)
            {
                Error($"  {label} is required and must be at most {maxLength} characters.");
                continue;
            }

            try
            {
                var address = new MailAddress(input);
                if (address.Address == input && input.Contains('.'))
                    return input;
            }
            catch (FormatException) {  }

            Error("  Invalid email address (example: name@example.com).");
        }
    }

    public static string ReadPhone(string label)
    {
        while (true)
        {
            string input = Prompt(label);
            if (Regex.IsMatch(input, @"^\+?\d{7,15}$"))
                return input;

            Error("  Invalid phone number. Use 7 to 15 digits (an optional leading + is allowed).");
        }
    }

    public static string ReadNationalId(string label)
    {
        while (true)
        {
            string input = Prompt(label);
            if (Regex.IsMatch(input, @"^\d{10,20}$"))
                return input;

            Error("  Invalid National ID. It must contain digits only (10 to 20 digits).");
        }
    }

    
    public static int ReadChoice(string title, params string[] options)
    {
        Console.WriteLine(title);
        for (int i = 0; i < options.Length; i++)
            Console.WriteLine($"    {i + 1}) {options[i]}");

        while (true)
        {
            Console.Write("  Choice: ");
            string input = (Console.ReadLine() ?? string.Empty).Trim();

            if (int.TryParse(input, out int choice) && choice >= 1 && choice <= options.Length)
                return choice;

            Error($"  Please enter a number between 1 and {options.Length}.");
        }
    }
}
