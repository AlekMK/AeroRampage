using System;
using System.IO;

namespace AeroRampage.Data;

/// <summary>Reads files that are embedded in the game, which works the same on every platform.</summary>
public static class GameData
{
    public static Stream Open(string name) =>
        typeof(GameData).Assembly.GetManifestResourceStream($"AeroRampage.{name}")
        ?? throw new InvalidOperationException($"{name} is missing from the build.");

    public static string ReadText(string name)
    {
        using var reader = new StreamReader(Open(name));
        return reader.ReadToEnd();
    }
}
