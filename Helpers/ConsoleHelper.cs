using System.Globalization;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace BankSystem.Helpers;

public static class ConsoleHelper
{
    public static void Success(string message) => Write(message, ConsoleColor.Green);
    public static void Info(string message)    => Write(message, ConsoleColor.Cyan);
    public static void Error(string message)   => Write(message, ConsoleColor.Red);

    private static void Write(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey(true);
    }

    // Reads a required string, re-prompting until it is valid.
    public static string ReadString(string label, int maxLength = 100, Func<string, string?>? validate = null)
    {
        while (true)
        {
            Console.Write($"{label} : ");
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input)) { Error("  This field is required."); continue; }
            if (input.Length > maxLength) { Error($"  Maximum length is {maxLength} characters."); continue; }

            var problem = validate?.Invoke(input);
            if (problem != null) { Error($"  {problem}"); continue; }

            return input;
        }
    }

    public static int ReadInt(string label, int min = 1, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write($"{label} : ");
            if (int.TryParse(Console.ReadLine()?.Trim(), out var value) && value >= min && value <= max)
                return value;
            Error($"  Please enter a whole number between {min} and {max}.");
        }
    }

    public static DateTime ReadDate(string label, string format = "yyyy-MM-dd")
    {
        while (true)
        {
            Console.Write($"{label} : ({format}) ");
            var input = Console.ReadLine()?.Trim();

            if (!DateTime.TryParseExact(input, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                Error($"  Invalid date. Use the format {format}.");
                continue;
            }
            if (date.Date > DateTime.Today) { Error("  Date cannot be in the future."); continue; }
            if (date.Year < 1900) { Error("  Date is too old."); continue; }
            return date.Date;
        }
    }

    // Shows the enum values as a numbered list and returns the chosen one.
    public static T ReadEnum<T>(string title) where T : struct, Enum
    {
        var values = Enum.GetValues<T>();
        Console.WriteLine(title);
        for (int i = 0; i < values.Length; i++)
            Console.WriteLine($"    {i + 1}) {values[i]}");

        var choice = ReadInt("  Choice", 1, values.Length);
        return values[choice - 1];
    }

    public static string? ValidateEmail(string email) =>
        MailAddress.TryCreate(email, out var addr) && addr.Address == email && email.Contains('.')
            ? null : "Invalid email address.";

    public static string? ValidatePhone(string phone) =>
        Regex.IsMatch(phone, @"^\+?\d{8,15}$") ? null : "Phone must be 8-15 digits (optionally starting with +).";

    public static string? ValidateNationalId(string id) =>
        Regex.IsMatch(id, @"^\d{10,20}$") ? null : "National ID must contain 10-20 digits only.";
}
