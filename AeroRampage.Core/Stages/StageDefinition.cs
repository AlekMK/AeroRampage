using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using AeroRampage.Data;

namespace AeroRampage.Stages;

/// <summary>Waves is how many enemy waves come before the boss.</summary>
public sealed record StageDefinition(string Name, int Waves)
{
    public static StageDefinition LoadStage1() => Parse(GameData.ReadText("Data.stage1.json"));

    public static StageDefinition Parse(string json)
    {
        var stage = JsonSerializer.Deserialize(json, StageJson.Default.StageDefinition);
        if (stage is null || stage.Waves <= 0)
            throw new InvalidDataException("Stage data needs a positive number of waves.");
        return stage;
    }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(StageDefinition))]
internal partial class StageJson : JsonSerializerContext
{
}
