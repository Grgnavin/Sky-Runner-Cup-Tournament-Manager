using System;
using System.Text.RegularExpressions;

/// <summary>
/// Reads input and keeps asking until it is valid. Nothing here should ever crash.
/// </summary>
public static class InputValidator
{
    // ------------------------------------------------------------ Task 2
    public static int ReadIntInRange(string prompt, int min, int max)
    {
        // TODO (Task 2): this version crashes on "abc" and accepts any number
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";
            if (int.TryParse(input, out int value))
            {
                if (value >= min && value <= max)
                    return value;
                else
                    ConsoleUI.ShowError($"Please enter a number between {min} and {max}.");
            }
            else
            {
                ConsoleUI.ShowError("Invalid input. Please enter a valid integer.");
            }
        }
    }

    public static string ReadTag(string prompt)
    {
        // TODO (Task 2): this version accepts anything, even an empty tag
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";
            if (Regex.IsMatch(input, @"^[A-Za-z0-9_]{3,16}$"))
            {
                return input;
            }
            else
            {
                ConsoleUI.ShowError("Invalid tag. Please enter a non-empty alphanumeric tag.");
            }
        }
    }

    public static string ReadEmail(string prompt)
    {
        // TODO (Task 2): this version accepts anything, even "ram@"
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";
            if (Regex.IsMatch(input, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return input;
            }
            else
            {
                ConsoleUI.ShowError("Invalid email. Please enter a valid email address.");
            }
        }
    }

    // ------------------------------------------------------------ Given
    public static int ReadMenuChoice(int maxOption)
    {
        return ReadIntInRange("Choose an option (0-" + maxOption + "): ", 0, maxOption);
    }

    public static bool ReadYesNo(string question)
    {
        while (true)
        {
            Console.Write(question + " (Y/N): ");
            string input = (Console.ReadLine() ?? "").Trim().ToUpper();
            if (input == "Y" || input == "YES")
                return true;
            if (input == "N" || input == "NO")
                return false;
            ConsoleUI.ShowError("Please type Y or N.");
        }
    }

    /// <summary>
    /// Shows a numbered list and returns the item the user picks.
    /// The user never types the value itself, so it cannot be misspelled.
    /// </summary>
    public static string ReadChoiceFromList(string title, string[] items)
    {
        Console.WriteLine(title);
        for (int i = 0; i < items.Length; i++)
            Console.WriteLine("  " + (i + 1) + ". " + items[i]);
        int choice = ReadIntInRange("Choose (1-" + items.Length + "): ", 1, items.Length);
        return items[choice - 1];
    }
}
