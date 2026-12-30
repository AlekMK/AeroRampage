using System;

// "--seed 42" replays the same enemy waves. "--boss" starts at LEVIATHAN, for testing.
var at = Array.IndexOf(args, "--seed");
int? seed = at >= 0 && at + 1 < args.Length && int.TryParse(args[at + 1], out var value)
    ? value
    : null;

using var game = new AeroRampage.AeroRampageGame(seed, Array.IndexOf(args, "--boss") >= 0);
game.Run();
