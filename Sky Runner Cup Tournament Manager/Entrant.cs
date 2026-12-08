using System;

/// <summary>
/// One player registered for the Sky Runner Cup.
/// </summary>
public class Entrant : IComparable<Entrant>
{
    public string Tag { get; set; }
    public string Email { get; set; }
    public int Age { get; set; }
    public string Tier { get; set; }
    public DateTime RegisteredOn { get; set; }

    // Empty constructor: the JSON deserializer needs this one
    public Entrant() { }

    public Entrant(string tag, string email, int age, string tier)
    {
        Tag = tag;
        Email = email;
        Age = age;
        Tier = tier;
        RegisteredOn = DateTime.Now;
    }

    /// <summary>
    /// Sorts entrants by tag, A to Z, ignoring capital letters.
    /// </summary>
    public int CompareTo(Entrant other)
    {
        return string.Compare(Tag, other.Tag, StringComparison.OrdinalIgnoreCase);
    }
}
