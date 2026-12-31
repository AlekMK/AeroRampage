# Aero Rampage: Assessment and Roadmap

Status: written at the end of the proof of concept (PoC). Items marked "proposed" are not yet agreed.

## Decisions so far
- Name: Aero Rampage (working name).
- Technology: C# and MonoGame 3.8.5. PoC runs on .NET 10 with DesktopGL.
- Microsoft Store route: GDK game (needs a Windows DirectX 12 build later).
- Visuals: 2D gameplay with hand-made 2D sprites from `Concepts/Art` (no 3D).
- Follow `Specification/General Development Rules.md` for every change.

## Current state
- One project, about 500 lines: movement, shooting, enemy waves, health, restart, one boss.
- Reusable: action-style input (`PlayerInput`), virtual-resolution scaling, frame-rate-independent movement, `Starfield`.
- Throwaway: rectangle art for enemies and effects, `PixelText`.

## Risks and missing foundations
1. Gameplay and platform entry point are now separate projects.
2. `AeroRampageGame` holds player, weapon, collision, rules and drawing.
3. Player state and input are now per player; co-op itself is not built.
4. Falcon, enemy and boss values are data.
5. Enemy waves are seeded (`--seed`); boss behaviour is not random.
6. Only the player and aircraft data have tests.
7. Player bullets are pooled; boss volleys are not yet.
8. Rendering is 1920x1080 (logic stays in 480x270 units); phones are wider than 16:9.
9. Only the Falcon, Stage 1 enemies and LEVIATHAN have sprites; no audio, menus, saving or touch input.

## Technology fit
MonoGame can support the planned 2D side-scrolling game on Windows, Android and iOS. It has no editor, so stages and bosses are defined in data and code. Real-time 3D with realistic lighting would cost much more, especially on mobile.

Decided: **2D gameplay with 2D sprites**. Originals live in `Concepts/Art`; trimmed, downscaled copies go in `AeroRampage.Core/Assets`. The earlier 3D-rendered sprites and their scripts were removed.

## Proposed architecture
    AeroRampage.Core      gameplay, data, drawing (no platform code)
    AeroRampage.Desktop   Windows entry point and input
    AeroRampage.Tests     rules that need no window
    (later)               Android, iOS and GDK (DirectX 12) entry points

Folders in Core are added when first needed: Input, Players, Weapons, Enemies, Bosses, Stages. No entity-component framework or other new runtime dependencies.

## Roadmap (each step is testable)
| # | Step | Done when |
|---|---|---|
| 1 | Automated build on GitHub (done) | A push shows a pass or fail result |
| 2 | Split into Core and Desktop (done) | Game plays exactly as before |
| 3 | Player object with its own input and state (done) | Plays as before |
| 4 | Falcon stats and weapon from data, first tests (done) | Changing data changes the game; tests pass |
| 5 | 1920x1080 rendering and a Falcon sprite (done) | Looks sharp at several window sizes |
| 6 | Pooled projectiles, weapon levels 1-3 (done) | Pickups upgrade; restart resets to 1 |
| 7 | Seeded wave spawner (done) | Same seed gives the same waves |
| 8 | LEVIATHAN phase 1 with four destructible turrets (done) | Destroyed turrets stop firing |
| 8b | LEVIATHAN Siege, Overload and destruction (done) | Boss can be defeated |
| 8c | Stage 1: background, four enemy types, ending (done) | Stage can be completed |
| 9 | Android build with touch | Playable on a real phone |
| 10+ | Shield and missiles, phases 2-3, Viper and Titan, stage saving, audio, publishing | Planned one at a time |

## Smallest vertical slice (steps 1-8)
A short Stage 1: fly the Falcon, fight seeded waves, collect upgrades, then beat LEVIATHAN phase 1. Excluded: missiles, shield, aircraft selection, saving, drones, tunnels, co-op.

## Assumptions (proposed)
- Primary weapon fires while the button is held; on touch it fires automatically.
- Gameplay space is 16:9, with extra background on wider screens.
- Component damage lowers LEVIATHAN's total health. Non-reactor components hold 65% of it, so phase 3 starts when all are gone.
- In phase 1 all four turrets painted on the top deck can be destroyed; their damaged look is cut from the Phase 2 sprite. Each holds 7.5% of the health; with all destroyed the Siege begins.
- Falcon fires 2, 4 and 4 plasma shots at weapon levels 1-3; level 3 adds 2 guided missiles every 0.9 seconds.
- Stage 1 enemies (`Data/enemies.json`): Drone (small, fast, unarmed), Attack Helicopter (bullets), Interceptor (laser), Gunship (bullets, every 4th shot a missile).
- Boss weak points: live ones block shots, destroyed ones never do. Each phase only opens its own weak points.
- Stage 1 is 90 waves in six sections, easy to mixed (`Data/stage1.json`), then LEVIATHAN, then "Stage clear". About 5 minutes before the boss. Each new section repairs one hit; Falcon takes 5.
- Towers (guns) and bunkers (missiles) fire from section 2 and can be destroyed. Radar stations are scenery; buildings are not solid.
- Shots, missiles, explosions and smoke are drawn from textures painted in code, until there is sprite art.
- Stage 1 background: code-drawn sky, cloud art, two ranges from the four mountain sprites (far one faded at load), Bunker/Radar/Tower as the front parallax layer. Decoration only.
- Siege: two missile bays (12.5% each) fire homing missiles; two rear engines (5% each) each cut its movement by 35%; up to six drones: Strikers (2 hits, shoot) and one Guardian (6 hits, blocks shots in front of the boss).
- Overload: reactor (35%) with aimed bursts, a warned beam and the warned Crimson Wave. Turrets and missiles stay destroyed.
- Shots lined up with an open weak point pass over the armour in front of it.
- `--boss` starts the game at LEVIATHAN for testing.
- iOS waits until a Mac or cloud build is available.

## Open points in the specifications
- **Skis:** the text says they are a pickup; the art says they deploy on entering a tunnel.
- **ABYSS:** the art has a Defense Turret that the component table lacks.
- **IRONCLAW:** the campaign file describes a Steel Crusher attack and industrial structures; the boss file describes a mining machine with drills.
- **Side view:** IRONCLAW and ABYSS art is mostly front-facing. Both drills or turbines will not show from a pure side view.

## Title screen and aircraft selection

- The game opens on a title screen: pick Falcon, Viper or Titan (top view art), then Continue, Start or Exit. Keyboard, gamepad and mouse.
- Escape / Back in a run returns to the title screen; on the title screen it exits.
- With one stage, Continue resumes at the furthest part (or boss) reached, with the weapon level and score held there, in the aircraft picked. This differs from the "every stage starts at level 1" rule only for resuming; Start and Retry begin at level 1.
- Progress is saved in the user's local app data as versioned JSON.
- Viper (lasers, level 3 pierces what it destroys) and Titan (heavy plasma) are playable with first-pass balance. Special abilities and secondary weapons for them are not done.

- Titan level 3 is two heavy plasma shots plus four unguided missiles in a fan.
- The in-game health and weapon display uses each aircraft's accent colour (`accent` in its data file).
- Missiles: Falcon fires two homing missiles every 1.2 s; Viper level 3 fires one every 2 s, alternating sides.
