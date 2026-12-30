using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using AeroRampage.Data;
using AeroRampage.Players;

namespace AeroRampage.Enemies;

/// <summary>
/// Tunable values for one enemy type. From wave FromWave on, a type appears on every
/// EveryWaves-th wave; when several match, the last in the file wins. A FireInterval of 0 means it does not shoot.
/// </summary>
public sealed record EnemyDefinition(
    string Name,
    string Sprite,
    int Width,
    int Height,
    Area Hitbox,
    float Speed,
    int Health,
    int Score,
    int EveryWaves,
    int MaxPerWave,
    int FromWave = 1,
    float FireInterval = 0,
    float ShotSpeed = 0,
    Point2? Muzzle = null)
{
    public static EnemyDefinition[] LoadAll() => Parse(GameData.ReadText("Data.enemies.json"));

    public static EnemyDefinition[] Parse(string json)
    {
        var enemies = JsonSerializer.Deserialize(json, EnemyJson.Default.EnemyDefinitionArray);

        // The first type fills every wave the others do not claim.
        if (enemies is not { Length: > 0 } || enemies[0] is not { EveryWaves: 1, FromWave: <= 1 })
            throw new InvalidDataException("Enemy data needs a first type with everyWaves 1.");

        foreach (var enemy in enemies)
            if (enemy is null || string.IsNullOrWhiteSpace(enemy.Sprite) ||
                enemy.Width <= 0 || enemy.Height <= 0 || enemy.Hitbox is null ||
                enemy.Speed <= 0 || enemy.Health <= 0 || enemy.EveryWaves <= 0 ||
                enemy.MaxPerWave <= 0 || enemy.FireInterval < 0 ||
                (enemy.FireInterval > 0 && (enemy.ShotSpeed <= 0 || enemy.Muzzle is null)))
                throw new InvalidDataException($"Enemy '{enemy?.Name}' has missing or invalid values.");

        return enemies;
    }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(EnemyDefinition[]))]
internal partial class EnemyJson : JsonSerializerContext
{
}
