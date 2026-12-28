# Aero Rampage

Side-scrolling shoot 'em up built with MonoGame. Currently a proof of concept.

Requires the .NET 10 SDK.

    dotnet run --project AeroRampage.Desktop

To replay the same enemy waves, add `-- --seed 42`. The seed is shown in the window title.

Move with arrows, WASD or the left stick. Space (or A) fires. Enter (or Start) restarts after game over. Esc quits.

## Layout

- `AeroRampage.Core`: the game, shared by all platforms
- `AeroRampage.Desktop`: desktop entry point
- `AeroRampage.Tests`: automated tests (`dotnet test`)
- `Tools/Sprites`: scripts that render sprites from 3D models
- `Concepts`: specifications, art and roadmap
