using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AeroRampage.Players;

/// <summary>Tunable values for one aircraft, loaded from JSON. Speeds are in virtual pixels per second.</summary>
public sealed record AircraftDefinition(
    string Name,
    float Speed,
    int MaxHealth,
    float SafeSeconds,
    Area Sprite,
    Area Hitbox,
    Point2 Muzzle,
    WeaponDefinition Weapon)
{
    public static AircraftDefinition LoadFalcon()
    {
        using var stream = typeof(AircraftDefinition).Assembly
            .GetManifestResourceStream("AeroRampage.Data.falcon.json")
            ?? throw new InvalidOperationException("falcon.json is missing from the build.");
        using var reader = new StreamReader(stream);
        return Parse(reader.ReadToEnd());
    }

    /// <summary>Reads a definition and rejects values the game cannot work with.</summary>
    public static AircraftDefinition Parse(string json)
    {
        var aircraft = JsonSerializer.Deserialize(json, AircraftJson.Default.AircraftDefinition)
            ?? throw new InvalidDataException("Aircraft data is empty.");

        if (string.IsNullOrWhiteSpace(aircraft.Name) ||
            aircraft.Speed <= 0 || aircraft.MaxHealth <= 0 || aircraft.SafeSeconds < 0 ||
            aircraft.Sprite is null || aircraft.Sprite.Width <= 0 || aircraft.Sprite.Height <= 0 ||
            aircraft.Hitbox is null || aircraft.Hitbox.Width <= 0 || aircraft.Hitbox.Height <= 0 ||
            aircraft.Muzzle is null || aircraft.Weapon is null ||
            aircraft.Weapon.BulletSpeed <= 0 || aircraft.Weapon.FireInterval <= 0 ||
            aircraft.Weapon.BulletWidth <= 0 || aircraft.Weapon.BulletHeight <= 0)
            throw new InvalidDataException($"Aircraft '{aircraft.Name}' has missing or invalid values.");

        return aircraft;
    }
}

/// <summary>A rectangle in virtual pixels, relative to the sprite's top left corner.</summary>
public sealed record Area(int X, int Y, int Width, int Height);

public sealed record Point2(int X, int Y);

public sealed record WeaponDefinition(
    float BulletSpeed,
    float FireInterval,
    int BulletWidth,
    int BulletHeight);

// Generated serializer code: works with the trimming and AOT used on mobile.
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(AircraftDefinition))]
internal partial class AircraftJson : JsonSerializerContext
{
}
