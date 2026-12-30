using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using AeroRampage.Data;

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
        return Parse(GameData.ReadText("Data.falcon.json"));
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
            aircraft.Weapon.BulletSpeed <= 0 ||
            aircraft.Weapon.BulletWidth <= 0 || aircraft.Weapon.BulletHeight <= 0 ||
            !HasValidLevels(aircraft.Weapon))
            throw new InvalidDataException($"Aircraft '{aircraft.Name}' has missing or invalid values.");

        return aircraft;
    }

    private static bool HasValidLevels(WeaponDefinition weapon)
    {
        if (weapon.Levels is not { Length: WeaponDefinition.LevelCount }) return false;

        foreach (var level in weapon.Levels)
            if (level is null || level.FireInterval <= 0 || level.Damage <= 0 ||
                level.Shots is not { Length: > 0 } ||
                level.Missiles is { } missiles && (missiles.Interval <= 0 || missiles.Damage <= 0 ||
                    missiles.Speed <= 0 || missiles.TurnDegrees <= 0 || missiles.Shots is not { Length: > 0 }))
                return false;

        return true;
    }
}

/// <summary>A rectangle in virtual pixels, relative to the sprite's top left corner.</summary>
public sealed record Area(int X, int Y, int Width, int Height);

public sealed record Point2(int X, int Y);

public sealed record WeaponDefinition(
    float BulletSpeed,
    int BulletWidth,
    int BulletHeight,
    WeaponLevel[] Levels)
{
    public const int LevelCount = 3;
}

/// <summary>Missiles is set on levels that also launch guided missiles.</summary>
public sealed record WeaponLevel(
    float FireInterval, int Damage, Shot[] Shots, MissileDefinition? Missiles = null);

/// <summary>Guided missiles, launched on their own timer. TurnDegrees is per second.</summary>
public sealed record MissileDefinition(
    float Interval, int Damage, float Speed, float TurnDegrees, Shot[] Shots);

/// <summary>One bullet of a volley. Angle is in degrees; positive points down.</summary>
public sealed record Shot(float OffsetY, float Angle);

// Generated serializer code: works with the trimming and AOT used on mobile.
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(AircraftDefinition))]
internal partial class AircraftJson : JsonSerializerContext
{
}
