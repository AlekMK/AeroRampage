# Aero Rampage

Side-scrolling shoot 'em up built with MonoGame. Stage 1 is playable.

Requires the .NET 10 SDK.

    dotnet run --project AeroRampage.Desktop

To replay the same enemy waves, add `-- --seed 42`. The seed is shown in the window title. `-- --boss` starts straight at LEVIATHAN and `-- --stage 2` flies Stage 2 at once; test runs save no progress.

Move with arrows, WASD or the left stick. Space (or A) fires. The title screen picks a plane, then continues, starts or exits (keyboard, gamepad or mouse). Enter (or Start) retries after game over. Esc, P, Back or Start pauses a run; the pause menu resumes or returns to the title screen. Esc exits from the title screen.

## Layout

- `AeroRampage.Core`: the game, shared by all platforms
- `AeroRampage.Desktop`: desktop entry point
- `AeroRampage.Tests`: automated tests (`dotnet test`)
- `Concepts`: specifications, art and roadmap
