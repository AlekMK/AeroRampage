using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using AeroRampage.Data;
using AeroRampage.Players;

namespace AeroRampage.Enemies;

/// <summary>
/// Tunable values for one enemy type; the stage file says when it appears.
/// With MissileEvery set, every that-many-th shot is a guided missile instead of a bullet.
/// A ShotLimit above zero is the most times one ship fires.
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
    EnemyWeapon Weapon = EnemyWeapon.None,
    float FireInterval = 0,
    float ShotSpeed = 0,
    Point2? Muzzle = null,
    float FirstShot = 0.8f,
    int MissileEvery = 0,
    EnemyMove Move = EnemyMove.Fly,
    float HoverSeconds = 0,
    int ShotLimit = 0)
{
    public static EnemyDefinition[] LoadAll() => Parse(GameData.ReadText("Data.enemies.json"));

    public static EnemyDefinition[] Parse(string json)
    {
        var enemies = JsonSerializer.Deserialize(json, EnemyJson.Default.EnemyDefinitionArray);

        if (enemies is not { Length: > 0 })
            throw new InvalidDataException("Enemy data is empty.");

        foreach (var enemy in enemies)
            if (enemy is null || string.IsNullOrWhiteSpace(enemy.Sprite) ||
                enemy.Width <= 0 || enemy.Height <= 0 || enemy.Hitbox is null ||
                enemy.Speed <= 0 || enemy.Health <= 0 || enemy.MissileEvery < 0 || enemy.ShotLimit < 0 ||
                (enemy.Move == EnemyMove.Hover && enemy.HoverSeconds <= 0) ||
                (enemy.Weapon != EnemyWeapon.None &&
                    (enemy.FireInterval <= 0 || enemy.ShotSpeed <= 0 || enemy.Muzzle is null)))
                throw new InvalidDataException($"Enemy '{enemy?.Name}' has missing or invalid values.");

        return enemies;
    }
}

public enum EnemyWeapon { None, Bullet, Laser }

/// <summary>
/// Fly crosses the screen weaving; Ground drives along the floor; Ceiling hangs from the rail
/// or roof overhead; Hover flies in, stays for HoverSeconds and leaves the way it came.
/// </summary>
public enum EnemyMove { Fly, Ground, Hover, Ceiling }

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true)]
[JsonSerializable(typeof(EnemyDefinition[]))]
internal partial class EnemyJson : JsonSerializerContext
{
}
