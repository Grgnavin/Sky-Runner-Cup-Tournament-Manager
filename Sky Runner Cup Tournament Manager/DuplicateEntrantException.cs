using System;

/// <summary>
/// Thrown when a tag is already registered.
/// </summary>
public class DuplicateEntrantException : Exception
{
    public DuplicateEntrantException(string tag)
        : base("The tag " + tag + " is already registered.")
    { }
}
