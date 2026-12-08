using System;
using System.Collections.Generic;

/// <summary>
/// Presentation layer: menus and screens. It asks TournamentManager to do the real work.
/// </summary>
public class TournamentApp
{
    private TournamentManager manager;

    public TournamentApp(TournamentManager manager)
    {
        this.manager = manager;
    }

    public void Run()
    {
        Logger.GetInstance().Log("Program started.");
        bool running = true;
        while (running)
        {
            ConsoleUI.ShowHeader("Main Menu");
            ConsoleUI.ShowMenu(new string[]
            {
                "1. Registrations",
                "2. Reports",
                "0. Exit"
            });
            int choice = InputValidator.ReadMenuChoice(2);
            switch (choice)
            {
                case 1:
                    ShowRegistrationsMenu();
                    break;
                case 2:
                    ShowReportsMenu();
                    break;
                case 0:
                    if (InputValidator.ReadYesNo("Are you sure you want to exit?"))
                        running = false;
                    break;
            }
        }
        Logger.GetInstance().Log("Program finished.");
        ConsoleUI.ShowSuccess("Goodbye!");
    }

    // ------------------------------------------------------------ Task 3
    private void ShowRegistrationsMenu()
    {
        bool back = false;

    while (!back)
    {
        ConsoleUI.ShowHeader("Main Menu > Registrations");

        ConsoleUI.ShowMenu(new string[]
        {
            "1. Register entrant",
            "2. View all entrants",
            "3. Change entrant tier",
            "4. Withdraw entrant",
            "0. Back to Main Menu"
        });

        int choice = InputValidator.ReadMenuChoice(4);

        switch (choice)
        {
            case 1:
                RegisterEntrant();
                break;

            case 2:
                ViewAllEntrants();
                break;

            case 3:
                ChangeTier();
                break;

            case 4:
                WithdrawEntrant();
                break;

            case 0:
                back = true;
                break;
        }
    }
    }

    // ------------------------------------------------------------ Given
    private void ShowReportsMenu()
    {
        bool back = false;
        while (!back)
        {
            ConsoleUI.ShowHeader("Main Menu > Reports");
            ConsoleUI.ShowMenu(new string[]
            {
                "1. Entrants per tier",
                "2. Find an entrant by tag",
                "0. Back to Main Menu"
            });
            int choice = InputValidator.ReadMenuChoice(2);
            switch (choice)
            {
                case 1:
                    ShowTierReport();
                    break;
                case 2:
                    FindEntrant();
                    break;
                case 0:
                    back = true;
                    break;
            }
        }
    }

    private void ShowTierReport()
    {
        ConsoleUI.ShowHeader("Main Menu > Reports > Entrants per tier");
        foreach (string tier in TournamentManager.Tiers)
            Console.WriteLine($"  {tier,-10}{manager.CountByTier(tier),3}");
        ConsoleUI.Pause();
    }

    private void FindEntrant()
    {
        ConsoleUI.ShowHeader("Main Menu > Reports > Find an entrant");
        string tag = InputValidator.ReadTag("Tag to find: ");
        Entrant entrant = manager.FindByTag(tag);
        if (entrant == null)
            ConsoleUI.ShowWarning("No entrant with the tag " + tag + ".");
        else
            ConsoleUI.ShowEntrantTable(new List<Entrant> { entrant });
        ConsoleUI.Pause();
    }

    private void ViewAllEntrants()
    {
        ConsoleUI.ShowHeader("Main Menu > Registrations > All entrants");
        ConsoleUI.ShowEntrantTable(manager.GetAllSortedByTag());
        ConsoleUI.Pause();
    }

    private void ChangeTier()
    {
        ConsoleUI.ShowHeader("Main Menu > Registrations > Change tier");
        string tag = InputValidator.ReadTag("Tag: ");
        Entrant entrant = manager.FindByTag(tag);
        if (entrant == null)
        {
            ConsoleUI.ShowError("No entrant with the tag " + tag + ".");
        }
        else
        {
            Console.WriteLine("Current tier: " + entrant.Tier);
            string newTier = InputValidator.ReadChoiceFromList("New tier:", TournamentManager.Tiers);
            manager.ChangeTier(entrant, newTier);
            ConsoleUI.ShowSuccess(entrant.Tag + " is now " + newTier + ".");
        }
        ConsoleUI.Pause();
    }

    // ------------------------------------------------------------ Task 4
        
    private void RegisterEntrant()
    {
        ConsoleUI.ShowHeader("Main Menu > Registrations > Register Entrant");

        // Step 1: Collect and validate player details
        string tag = InputValidator.ReadTag("Player tag (3-16 characters): ");
        string email = InputValidator.ReadEmail("Email email: ");

        int age = InputValidator.ReadIntInRange(
            "Age (13-60): ",
            TournamentManager.MinAge,
            TournamentManager.MaxAge
        );

        string tier = InputValidator.ReadChoiceFromList(
            "Select tournament tier:",
            TournamentManager.Tiers
        );

        // Step 2: Display registration summary
        Console.WriteLine("\n--- Registration Summary ---");
        Console.WriteLine("Player Tag: " + tag);
        Console.WriteLine("Email: " + email);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Tier: " + tier);

        // Step 3: Ask for confirmation
        if (InputValidator.ReadYesNo("Confirm registration?"))
        {
            try
            {
                Entrant entrant = new Entrant(tag, email, age, tier);

                manager.Register(entrant);

                ConsoleUI.ShowSuccess("Player registered successfully!");
            }
            catch (DuplicateEntrantException ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }
            catch (ArgumentException ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }
        }
        else
        {
            ConsoleUI.ShowWarning("Registration cancelled.");
        }

        // Step 4: Pause before returning
        ConsoleUI.Pause();
    }

    // ------------------------------------------------------------ Task 5
    
    private void WithdrawEntrant()
    {
        ConsoleUI.ShowHeader("Main Menu > Registrations > Withdraw Entrant");

        // Step 1: Ask for the player's tag
        string tag = InputValidator.ReadTag("Enter player tag: ");

        // Step 2: Find the player
        Entrant entrant = manager.FindByTag(tag);

        if (entrant == null)
        {
            ConsoleUI.ShowError("No entrant found with tag: " + tag);
        }
        else
        {
            // Step 3: Display player details
            Console.WriteLine("\n--- Entrant Details ---");
            Console.WriteLine("Player Tag: " + entrant.Tag);
            Console.WriteLine("Email: " + entrant.Email);
            Console.WriteLine("Age: " + entrant.Age);
            Console.WriteLine("Tier: " + entrant.Tier);

            // Step 4: Ask for confirmation
            if (InputValidator.ReadYesNo("Are you sure you want to withdraw this entrant?"))
            {
                if (manager.Withdraw(tag))
                {
                    ConsoleUI.ShowSuccess("Entrant withdrawn successfully!");
                }
                else
                {
                    ConsoleUI.ShowError("Withdrawal failed.");
                }
            }
            else
            {
                ConsoleUI.ShowWarning("Withdrawal cancelled.");
            }
        }

        // Step 5: Pause before returning
        ConsoleUI.Pause();
    }

}
