// "--seed 42" replays the same enemy waves; anything else gives a random run.
int? seed = args is ["--seed", var text] && int.TryParse(text, out var value) ? value : null;

using var game = new AeroRampage.AeroRampageGame(seed);
game.Run();
