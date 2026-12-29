using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using AeroRampage.Data;
using AeroRampage.Players;

namespace AeroRampage.Bosses;

/// <summary>Tunable values for LEVIATHAN. Areas are relative to the sprite's top left corner.</summary>
public sealed record LeviathanDefinition(
    string Name,
    int Width,
    int Height,
    int MaxHealth,
    float EntrySpeed,
    float RetreatSpeed,
    float BobDistance,
    float ShotSpeed,
    Area[] Hull,
    TurretDefinition[] Turrets)
{
    public static LeviathanDefinition Load() => Parse(GameData.ReadText("Data.leviathan.json"));

    public static LeviathanDefinition Parse(string json)
    {
        var boss = JsonSerializer.Deserialize(json, BossJson.Default.LeviathanDefinition)
            ?? throw new InvalidDataException("Boss data is empty.");

        if (boss.Width <= 0 || boss.Height <= 0 || boss.MaxHealth <= 0 ||
            boss.EntrySpeed <= 0 || boss.RetreatSpeed <= 0 || boss.ShotSpeed <= 0 ||
            boss.Hull is not { Length: > 0 } || boss.Turrets is not { Length: > 0 })
            throw new InvalidDataException($"Boss '{boss.Name}' has missing or invalid values.");

        foreach (var turret in boss.Turrets)
            if (turret?.Area is null || turret.Pivot is null || turret.Health <= 0 ||
                turret.FireInterval <= 0 || turret.SpreadDegrees is not { Length: > 0 })
                throw new InvalidDataException($"Boss '{boss.Name}' has an invalid turret.");

        return boss;
    }
}

public sealed record TurretDefinition(
    Area Area,
    Point2 Pivot,
    int Health,
    float FireInterval,
    float FirstShot,
    float[] SpreadDegrees);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(LeviathanDefinition))]
internal partial class BossJson : JsonSerializerContext
{
}
