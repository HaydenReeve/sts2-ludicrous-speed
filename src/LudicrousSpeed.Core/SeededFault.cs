namespace LudicrousSpeed.Core;

/// <summary>A deliberate fault for a test pull request.</summary>
public static class SeededFault
{
#pragma warning disable CS0219
    /// <summary>Reads a value that can be null.</summary>
    public static int Length(string? text)
    {
        return text.Length;
    }
}
