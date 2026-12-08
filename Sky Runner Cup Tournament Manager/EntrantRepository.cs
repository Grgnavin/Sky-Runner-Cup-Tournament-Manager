using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

/// <summary>
/// Persistence layer: saves and loads entrants as JSON.
/// </summary>
public class EntrantRepository
{
    private string filePath;

    public EntrantRepository(string filePath)
    {
        this.filePath = filePath;
    }

    public void Save(List<Entrant> entrants)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(filePath, JsonSerializer.Serialize(entrants, options));
        Logger.GetInstance().Log("Saved " + entrants.Count + " entrants to " + filePath);
    }

    public List<Entrant> Load()
    {
        try
        {
            string json = File.ReadAllText(filePath);
            List<Entrant> entrants = JsonSerializer.Deserialize<List<Entrant>>(json);
            if (entrants == null)
                entrants = new List<Entrant>();
            Logger.GetInstance().Log("Loaded " + entrants.Count + " entrants from " + filePath);
            return entrants;
        }
        catch (FileNotFoundException)
        {
            Logger.GetInstance().Log(filePath + " not found. Starting with an empty list.");
            return new List<Entrant>();
        }
        catch (JsonException ex)
        {
            Logger.GetInstance().Log("Malformed JSON in " + filePath + ": " + ex.Message);
            return new List<Entrant>();
        }
    }
}
