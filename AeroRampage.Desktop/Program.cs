using System;

// For testing: "--seed 42" replays the same enemy waves, "--boss" starts at LEVIATHAN and
// "--stage 2" flies that stage at once. Test runs save no progress.
var at = Array.IndexOf(args, "--seed");
int? seed = at >= 0 && at + 1 < args.Length && int.TryParse(args[at + 1], out var value)
    ? value
    : null;

var stageAt = Array.IndexOf(args, "--stage");
int? stage = stageAt >= 0 && stageAt + 1 < args.Length &&
    int.TryParse(args[stageAt + 1], out var number)
    ? number
    : null;

using var game = new AeroRampage.AeroRampageGame(
    seed, Array.IndexOf(args, "--boss") >= 0, stage);
game.Run();
