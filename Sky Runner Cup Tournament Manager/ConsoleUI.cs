using System;
using System.Collections.Generic;

/// <summary>
/// Everything about how the screen looks lives here, so every screen follows the same standards.
/// </summary>
public static class ConsoleUI
{
    private const int Width = 73;

    /// <summary>
    /// Clears the screen and shows the app title and where the user is (breadcrumb).
    /// </summary>
    public static void ShowHeader(string breadcrumb)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(new string('=', Width));
        Console.WriteLine("  SKY RUNNER CUP  |  Tournament Manager  |  Phewa Games");
        Console.WriteLine(new string('=', Width));
        Console.ResetColor();
        Console.WriteLine("  " + breadcrumb);
        Console.WriteLine(new string('-', Width));
    }

    public static void ShowMenu(string[] options)
    {
        foreach (string option in options)
            Console.WriteLine("  " + option);
        Console.WriteLine();
    }

    // ------------------------------------------------------------ Task 1
    public static void ShowError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("[ERROR] " + message);
        Console.ResetColor();
    }

    public static void ShowSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("[OK] " + message);
        Console.ResetColor();
    }

    public static void ShowWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("[!] " + message);
        Console.ResetColor();
    }

    // ------------------------------------------------------------ Given
    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Press any key to continue...");
        Console.ReadKey(true);
    }

    public static void ShowEntrantTable(List<Entrant> entrants)
    {
        if (entrants.Count == 0)
        {
            ShowWarning("No entrants registered yet.");
            return;
        }
        Console.WriteLine($"{"Tag",-16}{"Email",-28}{"Age",5}  {"Tier",-10}{"Registered",-12}");
        Console.WriteLine(new string('-', Width));
        foreach (Entrant e in entrants)
        {
            Console.WriteLine($"{e.Tag,-16}{Shorten(e.Email, 27),-28}{e.Age,5}  {e.Tier,-10}" +
                              $"{e.RegisteredOn:yyyy-MM-dd}");
        }
        Console.WriteLine(new string('-', Width));
        Console.WriteLine("Total: " + entrants.Count + " entrant(s)");
    }

    private static string Shorten(string text, int max)
    {
        if (text.Length <= max)
            return text;
        return text.Substring(0, max - 3) + "...";
    }
}
