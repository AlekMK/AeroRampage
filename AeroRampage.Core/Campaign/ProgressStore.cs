using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AeroRampage.Campaign;

/// <summary>Where a stage can be resumed. Section counts from 0; after the last one is the boss.</summary>
public sealed record Checkpoint(string Stage, int Section, int WeaponLevel, int Score);

public sealed record CampaignProgress(
    int Version,
    string[]? CompletedStages = null,
    Checkpoint? Checkpoint = null,
    string? Aircraft = null);

/// <summary>Campaign progress kept in a small JSON file. A bad file never stops the game.</summary>
public sealed class ProgressStore
{
    private const int Version = 1;

    private readonly string _path;
    private readonly bool _readOnly; // the file must not be replaced

    public ProgressStore(string path)
    {
        _path = path;
        try
        {
            if (!File.Exists(path)) return;

            var saved = Read(File.ReadAllText(path));
            if (saved is { Version: > Version })
                _readOnly = true; // written by a newer game
            else if (saved is { Version: Version })
                Progress = saved;
            else
                File.Copy(path, path + ".bak", overwrite: true); // keep the damaged file
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            _readOnly = true;
        }
    }

    public static string DefaultPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "AeroRampage", "save.json");

    public CampaignProgress Progress { get; private set; } = new(Version);

    public bool IsCompleted(string stage) => Progress.CompletedStages?.Contains(stage) ?? false;

    public void RememberAircraft(string aircraft) =>
        Save(Progress with { Aircraft = aircraft });

    /// <summary>Keeps the furthest point reached, so a short new run does not lose it.</summary>
    public void ReachCheckpoint(Checkpoint checkpoint)
    {
        if (checkpoint.Section <= 0) return;
        if (Progress.Checkpoint is { } kept)
        {
            // Stage ids sort in play order: "stage1", "stage2".
            var order = string.CompareOrdinal(checkpoint.Stage, kept.Stage);
            if (order < 0 || (order == 0 && checkpoint.Section < kept.Section)) return;
        }

        Save(Progress with { Checkpoint = checkpoint });
    }

    public void CompleteStage(string stage) => Save(Progress with
    {
        CompletedStages = IsCompleted(stage)
            ? Progress.CompletedStages
            : [.. Progress.CompletedStages ?? [], stage],
        Checkpoint = Progress.Checkpoint?.Stage == stage ? null : Progress.Checkpoint
    });

    private static CampaignProgress? Read(string json)
    {
        try
        {
            return JsonSerializer.Deserialize(json, ProgressJson.Default.CampaignProgress);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private void Save(CampaignProgress progress)
    {
        Progress = progress;
        if (_readOnly) return;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_path))!);
            // Write beside the file, then swap: a crash never leaves half a save.
            File.WriteAllText(_path + ".tmp",
                JsonSerializer.Serialize(progress, ProgressJson.Default.CampaignProgress));
            File.Move(_path + ".tmp", _path, overwrite: true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Progress stays in memory for this session.
        }
    }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(CampaignProgress))]
internal partial class ProgressJson : JsonSerializerContext
{
}
