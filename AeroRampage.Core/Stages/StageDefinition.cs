using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using AeroRampage.Data;
using AeroRampage.Players;

namespace AeroRampage.Stages;

/// <summary>A stage: sections played in order, then the boss.</summary>
public sealed record StageDefinition(
    string Name,
    SectionDefinition[] Sections,
    BaseDefinition[] Bases,
    int BasesFireFromSection = 0,
    int WeaponDropKills = 70,
    int HealthDropKills = 50,
    string Id = "stage1",
    bool HasBoss = true,
    StageBackdrop Backdrop = StageBackdrop.Mountains,
    int FloorHeight = 0,
    int BaseGapMin = 70,
    int BaseGapMax = 220)
{
    /// <summary>How many stages have data files, numbered from 1.</summary>
    public const int Count = 2;

    public int TotalWaves
    {
        get
        {
            var total = 0;
            foreach (var section in Sections) total += section.Waves;
            return total;
        }
    }

    public static StageDefinition Load(int number) =>
        Parse(GameData.ReadText($"Data.stage{number}.json"));

    public static StageDefinition Parse(string json)
    {
        var stage = JsonSerializer.Deserialize(json, StageJson.Default.StageDefinition);
        if (stage?.Sections is not { Length: > 0 })
            throw new InvalidDataException("Stage data needs at least one section.");

        foreach (var section in stage.Sections)
        {
            if (section is null || section.Waves <= 0 || section.Interval <= 0 ||
                section.Formations is not { Length: > 0 })
                throw new InvalidDataException($"Stage '{stage.Name}' has an invalid section.");

            foreach (var formation in section.Formations)
            {
                if (formation is not { Length: > 0 and <= 3 })
                    throw new InvalidDataException("A formation has one to three groups.");

                foreach (var group in formation)
                    if (group is null || string.IsNullOrWhiteSpace(group.Enemy) || group.Count <= 0)
                        throw new InvalidDataException("A group needs an enemy and a count.");
            }
        }

        if (stage.BaseGapMin < 0 || stage.BaseGapMax < stage.BaseGapMin)
            throw new InvalidDataException($"Stage '{stage.Name}' has an invalid building gap.");

        if (stage.FloorHeight < 0)
            throw new InvalidDataException($"Stage '{stage.Name}' has an invalid floor.");

        if (stage.WeaponDropKills <= 0 || stage.HealthDropKills <= 0)
            throw new InvalidDataException($"Stage '{stage.Name}' has an invalid drop rate.");

        if (stage.Bases is not { Length: > 0 })
            throw new InvalidDataException("Stage data needs buildings.");

        foreach (var item in stage.Bases)
            if (item?.Hitbox is null || string.IsNullOrWhiteSpace(item.Sprite) ||
                item.Width <= 0 || item.Height <= 0 ||
                (item.Weapon != BaseWeapon.None && (item.Health <= 0 || item.FireInterval <= 0 ||
                    item.ShotSpeed <= 0 || item.Muzzle is null)))
                throw new InvalidDataException($"Stage '{stage.Name}' has an invalid building.");

        return stage;
    }
}

/// <summary>
/// Waves arrive every Interval seconds; each is one formation picked by the seed. A formation
/// with several groups is a mixed wave, the groups flying in separate lanes, top to bottom.
/// </summary>
public sealed record SectionDefinition(
    int Waves, float Interval, GroupDefinition[][] Formations, Ceiling Ceiling = Ceiling.None);

/// <summary>What is overhead: open sky, a rail for hanging turrets, or a tunnel roof.</summary>
public enum Ceiling { None, Rail, Tunnel }

public sealed record GroupDefinition(string Enemy, int Count);

public enum StageBackdrop { Mountains, City }

public enum BaseWeapon { None, Gun, Missile }

public sealed record BaseDefinition(
    string Sprite,
    int Width,
    int Height,
    Area Hitbox,
    BaseWeapon Weapon = BaseWeapon.None,
    int Health = 0,
    int Score = 0,
    float FireInterval = 0,
    float ShotSpeed = 0,
    Point2? Muzzle = null);

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true)]
[JsonSerializable(typeof(StageDefinition))]
internal partial class StageJson : JsonSerializerContext
{
}
