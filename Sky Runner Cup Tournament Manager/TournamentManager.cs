using System;
using System.Collections.Generic;

/// <summary>
/// Business logic for the Sky Runner Cup. Every change is saved straight away.
/// </summary>
public class TournamentManager
{
    public const int MinAge = 13;
    public const int MaxAge = 60;
    public static readonly string[] Tiers = { "Bronze", "Silver", "Gold", "Platinum" };

    private List<Entrant> entrants;
    private EntrantRepository repository;

    public TournamentManager(EntrantRepository repository)
    {
        this.repository = repository;
        entrants = repository.Load();
        if (entrants.Count == 0)
        {
            Logger.GetInstance().Log("No entrants found. Adding 4 starter entrants.");
            entrants = CreateStarterEntrants();
            repository.Save(entrants);
        }
    }

    public List<Entrant> GetAllSortedByTag()
    {
        List<Entrant> copy = new List<Entrant>(entrants);
        copy.Sort();
        return copy;
    }

    /// <summary>
    /// Linear search by tag, ignoring capital letters. Returns null if not found.
    /// </summary>
    public Entrant FindByTag(string tag)
    {
        foreach (Entrant e in entrants)
        {
            if (e.Tag.Equals(tag, StringComparison.OrdinalIgnoreCase))
                return e;
        }
        return null;
    }

    public bool TagExists(string tag)
    {
        return FindByTag(tag) != null;
    }

    /// <summary>
    /// Business rules are checked again here, even if the menu already checked them.
    /// </summary>
    public void Register(Entrant entrant)
    {
        if (TagExists(entrant.Tag))
            throw new DuplicateEntrantException(entrant.Tag);
        if (entrant.Age < MinAge || entrant.Age > MaxAge)
            throw new ArgumentException("Age must be from " + MinAge + " to " + MaxAge + ".");
        if (Array.IndexOf(Tiers, entrant.Tier) == -1)
            throw new ArgumentException("Unknown tier: " + entrant.Tier);

        entrants.Add(entrant);
        repository.Save(entrants);
        Logger.GetInstance().Log("Registered " + entrant.Tag + " (" + entrant.Tier + ").");
    }

    public void ChangeTier(Entrant entrant, string newTier)
    {
        string oldTier = entrant.Tier;
        entrant.Tier = newTier;
        repository.Save(entrants);
        Logger.GetInstance().Log("Changed " + entrant.Tag + " from " + oldTier + " to " + newTier + ".");
    }

    public bool Withdraw(string tag)
    {
        Entrant entrant = FindByTag(tag);
        if (entrant == null)
            return false;
        entrants.Remove(entrant);
        repository.Save(entrants);
        Logger.GetInstance().Log("Withdrew " + entrant.Tag + ".");
        return true;
    }

    public int CountByTier(string tier)
    {
        int count = 0;
        foreach (Entrant e in entrants)
        {
            if (e.Tier == tier)
                count++;
        }
        return count;
    }

    private List<Entrant> CreateStarterEntrants()
    {
        DateTime opened = new DateTime(2026, 12, 1);
        List<Entrant> list = new List<Entrant>();
        list.Add(new Entrant("SkyFox_7", "sita.gurung@example.com", 19, "Gold") { RegisteredOn = opened });
        list.Add(new Entrant("PokharaPro", "aarav.k@example.com", 22, "Platinum") { RegisteredOn = opened });
        list.Add(new Entrant("MayaRuns", "maya.thapa@example.com", 17, "Silver") { RegisteredOn = opened });
        list.Add(new Entrant("Kiran_K", "kiran@example.com", 25, "Bronze") { RegisteredOn = opened });
        return list;
    }
}
