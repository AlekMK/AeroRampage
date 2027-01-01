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
    float BobDistance,
    float ShotSpeed,
    Area[] Hull,
    TurretDefinition[] Turrets,
    float MissileSpeed,
    float MissileTurn,
    DroneDefinition Drones,
    BayDefinition[] MissileBays,
    ReactorDefinition Reactor,
    OverloadDefinition Overload,
    EngineDefinition[] Engines,
    float EngineLoss,
    float HullDamage = 0)
{
    public static LeviathanDefinition Load() => Parse(GameData.ReadText("Data.leviathan.json"));

    public static LeviathanDefinition Parse(string json)
    {
        var boss = JsonSerializer.Deserialize(json, BossJson.Default.LeviathanDefinition)
            ?? throw new InvalidDataException("Boss data is empty.");

        if (boss.Width <= 0 || boss.Height <= 0 || boss.MaxHealth <= 0 ||
            boss.EntrySpeed <= 0 || boss.ShotSpeed <= 0 ||
            boss.Hull is not { Length: > 0 } || boss.Turrets is not { Length: > 0 } ||
            boss.MissileSpeed <= 0 || boss.MissileTurn < 0 || boss.Drones is not { Max: > 0, Interval: > 0, Speed: > 0, Climb: >= 0,
                StrikerHealth: > 0, StrikerFireInterval: > 0, GuardianHealth: > 0 } ||
            boss.MissileBays is not { Length: > 0 } || boss.Reactor?.Area is null ||
            boss.Reactor.Health <= 0 ||
            boss.Engines is not { Length: > 0 } || boss.EngineLoss < 0 ||
            boss.EngineLoss * boss.Engines.Length >= 1 ||
            boss.HullDamage is < 0 or > 1 ||
            boss.Overload is not { BurstSpreadDegrees.Length: > 0 } ||
            boss.Overload.Pause < 0 || boss.Overload.BeamWarning <= 0 ||
            boss.Overload.BeamSeconds <= 0 || boss.Overload.WaveWarning <= 0 ||
            boss.Overload.WaveShots <= 0 || boss.Overload.WaveSpeed <= 0)
            throw new InvalidDataException($"Boss '{boss.Name}' has missing or invalid values.");

        foreach (var turret in boss.Turrets)
            if (turret?.Area is null || turret.Pivot is null || turret.Health <= 0 ||
                turret.FireInterval <= 0 || turret.SpreadDegrees is not { Length: > 0 })
                throw new InvalidDataException($"Boss '{boss.Name}' has an invalid turret.");

        var total = boss.Reactor.Health;
        foreach (var turret in boss.Turrets) total += turret.Health;
        foreach (var bay in boss.MissileBays)
        {
            if (bay?.Area is null || bay.Health <= 0 || bay.FireInterval <= 0)
                throw new InvalidDataException($"Boss '{boss.Name}' has an invalid missile bay.");
            total += bay.Health;
        }

        foreach (var engine in boss.Engines)
        {
            if (engine?.Area is null || engine.Health <= 0)
                throw new InvalidDataException($"Boss '{boss.Name}' has an invalid engine.");
            total += engine.Health;
        }

        if (total != boss.MaxHealth)
            throw new InvalidDataException($"Boss '{boss.Name}': weak point health must add up to maxHealth.");

        return boss;
    }
}

/// <summary>
/// The drones launched during the Siege. Strikers fly across and shoot; the one Guardian holds
/// GuardianLead pixels ahead of the boss to block shots.
/// </summary>
public sealed record DroneDefinition(
    int Max,
    float Interval,
    float Speed,
    float Climb,
    int StrikerHealth,
    float StrikerFireInterval,
    int GuardianHealth,
    float GuardianLead);

public sealed record TurretDefinition(
    Area Area,
    Point2 Pivot,
    int Health,
    float FireInterval,
    float FirstShot,
    float[] SpreadDegrees);

public sealed record BayDefinition(Area Area, int Health, float FireInterval, float FirstShot);

/// <summary>Each destroyed engine takes EngineLoss (0-1) off the boss's up and down movement.</summary>
public sealed record EngineDefinition(Area Area, int Health);

public sealed record ReactorDefinition(Area Area, int Health);

/// <summary>Timing of the final phase's attacks. Pause is the rest before the aimed bursts.</summary>
public sealed record OverloadDefinition(
    float Pause,
    float[] BurstSpreadDegrees,
    float BeamWarning,
    float BeamSeconds,
    float WaveWarning,
    int WaveShots,
    float WaveSpeed);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(LeviathanDefinition))]
internal partial class BossJson : JsonSerializerContext
{
}
