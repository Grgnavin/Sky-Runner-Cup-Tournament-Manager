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
        Console.Write(prompt);
        return Convert.ToInt32(Console.ReadLine());
    }

    public static string ReadTag(string prompt)
    {
        // TODO (Task 2): this version accepts anything, even an empty tag
        Console.Write(prompt);
        return Console.ReadLine();
    }

    public static string ReadEmail(string prompt)
    {
        // TODO (Task 2): this version accepts anything, even "ram@"
        Console.Write(prompt);
        return Console.ReadLine();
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
