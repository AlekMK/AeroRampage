# Aero Rampage: Aircraft & Boss Design Specification

## 1. Visual Direction

- Modern 3D look with realistic materials and lighting, shown as 2D sprites pre-rendered from 3D models.
- Futuristic military aircraft with original designs.
- Detailed mechanical structures, engines, weapons, and effects.
- Fixed side-view gameplay camera.
- Modern visual effects, including engine glow, plasma weapons, explosions, and shields.
- The game must have its own visual identity, with no assets or designs copied from existing games.

### Multiplayer Plans

- Initially single-player.
- Future two-player local cooperative mode on Windows.
- Both players share one screen, without split-screen.
- Supported configurations: keyboard + gamepad or two gamepads.
- Android and iOS remain single-player.
- No online multiplayer planned.

## 2. Player Aircraft

Implement three selectable aircraft with distinct gameplay characteristics.

All aircraft share the same underlying player architecture but use configurable stats, weapons, abilities, and visual models.

### Aircraft Statistics

Scale: **1–5**, where 5 represents the highest value.

| Attribute | Falcon | Viper | Titan |
|---|---|---|---|
| Firepower | 3 | 4 | 5 |
| Speed | 3 | 5 | 2 |
| Defense | 3 | 2 | 5 |
| Weapon Spread | 3 | 2 | 4 |
| Difficulty | Easy | Hard | Medium |

These are relative balancing values, not final gameplay parameters.

### 2.1 FALCON: Balanced Fighter

- **Role:** Versatile multirole fighter
- **Color scheme:** White, metallic gray, and electric blue
- **Player type:** Beginner / balanced gameplay

**Visual design:**
- Sleek, aerodynamic military-inspired fighter.
- Conventional swept wings.
- Twin engines with blue exhaust.
- Twin vertical stabilizers.
- Medium-sized fuselage.
- Modern cockpit with blue-tinted canopy.

**Weapons:**
- Primary: Dual Plasma Cannons
- Secondary: Homing Missiles
- Special Ability: Energy Shield

**Gameplay:**
- Balanced movement speed.
- Moderate damage and armor.
- Medium weapon spread.
- Reliable performance in most combat situations.

### 2.2 VIPER: Speed Attacker

- **Role:** High-speed interceptor
- **Color scheme:** Crimson red, black, and dark metallic gray
- **Player type:** Experienced / aggressive gameplay

**Visual design:**
- Extremely narrow, elongated fuselage.
- Sharp, needle-shaped nose.
- Distinctive curved delta-wing configuration.
- Aggressive, aerodynamic silhouette.
- Compact high-performance engines.
- Red engine exhaust and weapon effects.

**Weapons:**
- Primary: Rapid-Fire Laser
- Secondary: Piercing Beam
- Special Ability: Speed Boost

**Gameplay:**
- Fastest aircraft.
- High offensive damage.
- Low armor and survivability.
- Narrow weapon spread.
- Rewards precise movement and aggressive positioning.

### 2.3 TITAN: Heavy Fighter

- **Role:** Armored heavy gunship
- **Color scheme:** Gunmetal gray, white, and industrial yellow
- **Player type:** Defensive / heavy firepower

**Visual design:**
- Large, wide-bodied armored fuselage.
- Short, broad wings.
- Four powerful engines.
- Heavy mechanical structures and reinforced armor.
- Prominent missile pods and external weapons.
- Orange engine exhaust and weapon effects.

**Weapons:**
- Primary: Heavy Plasma Cannon
- Secondary: Spread Missiles
- Special Ability: Shockwave Blast

**Gameplay:**
- Slowest aircraft.
- Highest firepower.
- Highest defense.
- Wide weapon coverage.
- Rewards positioning and sustained attacks.

## 3. Aircraft Progression

Each aircraft should support three weapon upgrade levels.

| Level | Description |
|---|---|
| 1 | Basic weapons and standard attack patterns |
| 2 | Increased damage and improved projectile patterns |
| 3 | Maximum weapon effectiveness and enhanced visual effects |

**Implementation requirements:**
- Weapon upgrades must be configurable per aircraft.
- Different aircraft can use different projectile patterns.
- Special abilities should have configurable cooldowns.
- Avoid hardcoding weapon behavior into player classes.
- Keep weapon damage, projectile speed, cooldowns, and upgrade values data-driven.

## 4. Boss 01: LEVIATHAN

### Overview

- **Name:** LEVIATHAN
- **Class:** Heavy Aerial Fortress
- **Role:** Stage 1 Final Boss
- **Difficulty:** Medium–Hard

### Visual Design

LEVIATHAN is an enormous futuristic airborne battleship. Unlike the player aircraft, it resembles a heavily armored flying aircraft carrier.

**Appearance:**
- Massive, elongated armored hull.
- Dark titanium and gunmetal armor.
- Glowing red energy systems.
- Six enormous propulsion engines.
- Multiple rotating gun turrets.
- Retractable missile launchers.
- Deployable attack drones.
- Central red energy reactor.
- Heavy mechanical details, antennas, and reinforced armor plating.

**Visual scale:**
- The boss should occupy approximately **40–50%** of the visible gameplay area during its main encounter.
- The silhouette must remain recognizable from the side-scrolling camera.

## 5. LEVIATHAN: Boss Battle

The battle consists of three phases.

### Phase 1: ASSAULT

**Health:** 100% → 70%

**Behavior:**
- Boss enters the screen.
- Rotating turrets activate.
- Turrets fire alternating projectile patterns.
- Players must dodge incoming attacks while targeting weapon systems.

**Attack types:**
- Standard turret fire.
- Alternating projectile volleys.
- Directed shots toward the player.

**Gameplay objective:** Introduce the boss's attack patterns and allow players to identify destructible components.

### Phase 2: SIEGE

**Health:** Below 70% → 35%

**Behavior:**
- Missile launchers activate.
- Boss begins launching missile barrages.
- Small attack drones deploy.
- Projectile patterns become more complex.

**Attack types:**
- Missile barrages.
- Drone attacks.
- Turret fire.

**Gameplay objective:** Increase combat intensity and encourage players to prioritize dangerous weapon systems.

### Phase 3: OVERLOAD

**Health:** Below 35% → 0%

**Behavior:**
- Central reactor becomes exposed.
- Reactor begins glowing intensely.
- Boss activates its most powerful weapons.
- Attack frequency increases.

**Attack types:**
- High-energy beam.
- Rapid turret fire.
- Remaining missile systems.
- Crimson Wave special attack.

**Crimson Wave:** A large energy pulse emitted by the central reactor. It must have a clear visual warning before activation so players can react and dodge.

**Gameplay objective:** Survive the final assault and destroy the central reactor.

## 6. LEVIATHAN: Destructible Components

The boss should consist of independently damageable components.

| Component | Function | Destruction Effect |
|---|---|---|
| Left Turrets | Projectile attacks | Disables corresponding weapons |
| Right Turrets | Projectile attacks | Disables corresponding weapons |
| Missile Launchers | Missile barrages | Disables missile attacks |
| Auxiliary Engines | Propulsion | Reduces boss mobility |
| Central Reactor | Final weak point | Defeats boss when destroyed in Phase 3 |

**Implementation requirements:**
- Each component has independent health.
- Components can be targeted and destroyed.
- Destroyed components stop functioning.
- Destruction produces appropriate visual effects.
- Boss behavior adapts to destroyed components.
- Phase transitions depend on boss health.
- The central reactor is protected until Phase 3.
- The exact relationship between component damage and total boss health should remain configurable.

## 7. Technical Architecture Requirements

### Player Systems

Design the following as separate responsibilities:
- Player controller
- Player configuration and statistics
- Input handling
- Weapon system
- Special ability system
- Health and damage system
- Upgrade system
- Visual effects

All aircraft should reuse these systems through configuration and composition rather than duplicating gameplay logic.

### Boss Systems

Separate the following responsibilities:
- Boss controller
- Boss phase management
- Boss attack patterns
- Destructible components
- Health management
- Drone spawning
- Boss movement
- Visual effects

Boss attacks and phase transitions should be configurable.

### Cross-Platform Considerations

- Keep gameplay logic independent of Windows-specific APIs.
- Support keyboard and gamepad input through an abstraction layer.
- Use frame-rate-independent movement.
- Avoid unnecessary allocations during gameplay.
- Use object pooling for projectiles, missiles, drones, and effects where appropriate.
- Optimize assets and rendering for future mobile compatibility.

### Future Two-Player Support

Design player systems to support two independent player instances.

Each player must have:
- Independent controls.
- Independent health and lives.
- Independent weapon upgrades.
- Independent scoring.
- Independent special abilities.

Boss targeting must support selecting between multiple active players.

**Do not implement multiplayer yet.**

## 8. Campaign, Stages & Player Progression

### Campaign System
- The game will contain multiple campaign stages.
- Stages are unlocked sequentially by completing previous stages.
- Campaign progress must be saved persistently.
- Players can continue the campaign from their latest unlocked stage.
- Stage definitions must be modular and data-driven.
- New stages should be easy to add without modifying core game logic.

### Stage Selection & Replay
- Players can individually select and replay any unlocked stage.
- Locked stages cannot be played until unlocked through the campaign.
- Replaying stages does not reset campaign progress.
- Track stage completion status independently.
- Each stage can have its own enemies, environment, difficulty, and boss encounters.

### Aircraft Selection & Upgrades
- Before starting any campaign stage, players choose their aircraft.
- Falcon, Viper, and Titan are available for selection.
- Every stage starts with weapon upgrade Level 1.
- Weapon upgrades are collected during the current stage.
- Maximum weapon upgrade level is 3.
- Weapon upgrades reset when starting or restarting a stage.
- Campaign progression is independent of aircraft selection.
- Completing a stage with any aircraft unlocks the next stage.

### Player Progress Saving
- Save unlocked stages and completed stages.
- Save progress locally using a versioned save format.
- Save automatically after completing a stage.
- Never overwrite valid progress with default values.
- Handle missing, corrupted, or outdated save files gracefully.
- Keep persistent campaign progress separate from temporary gameplay state.

### Future Endless Mode
- Plan for a future Endless Mode with procedurally generated stages.
- Endless Mode will be independent of campaign progression.
- Design stage loading and enemy spawning to support both predefined and procedurally generated content.
- Reuse existing aircraft, enemies, weapons, and gameplay systems.
- Do not implement procedural generation or Endless Mode yet.

### Architecture
- Separate CampaignManager, StageManager, ProgressManager, and AircraftSelection responsibilities.
- Avoid hardcoding stage sequences or unlock conditions.
- Use configurable stage definitions and identifiers.
- Keep stage-specific logic separate from core gameplay systems.
- Design for future expansion without unnecessary complexity.

## 9. Hybrid Procedural Campaign Stages

### General Design
- All campaign stages use hybrid procedural generation.
- Each stage has a predefined theme, environment, enemy pool, difficulty profile, and final boss.
- Generate enemy encounters dynamically within stage-specific rules.
- Preserve scripted events, boss entrances, and boss mechanics.
- Replaying a stage should produce varied encounters.

### Difficulty Progression
- Difficulty increases gradually throughout each stage.
- Use configurable difficulty curves.
- Increase challenge through formations, enemy behavior, attack patterns, and encounter combinations.
- Avoid relying solely on enemy health or enemy count.
- Include a short recovery period before boss encounters.

### Procedural Generation
- Use reusable enemy formations and encounter templates.
- Select encounters based on stage progress and difficulty.
- Support randomized spawn positions and timing.
- Use seeded random generation for reproducibility.
- Respect configurable limits for active enemies, projectiles, and environmental hazards.
- Ensure generated encounters remain fair and playable.

### Boss Encounters
- Each campaign stage ends with a predefined boss.
- Boss behavior uses scripted phases and attack mechanics.
- Minor attack variations may be randomized.
- Boss encounters must not depend on random generation.

### Architecture
- Separate StageDefinition, EncounterGenerator, DifficultyDirector, SpawnManager, and BossController.
- Keep stage configuration data-driven.
- Allow stage-specific generation rules.
- Support both scripted and procedural encounters.
- Design the system for future Endless Mode reuse.
- Do not implement Endless Mode yet.

### Testing & Balancing
- Allow developers to replay stages using fixed random seeds.
- Test generated encounters for fairness and performance.
- Validate that boss transitions always trigger correctly.
- Ensure difficulty scaling works across all three aircraft.
- Consider future two-player cooperative balancing.

## 10. AI Coding Agent Instructions

Follow these requirements throughout development:

- Preserve the established aircraft names, roles, statistics, and visual identities.
- Use modular, reusable C# components.
- Keep gameplay values configurable instead of hardcoded.
- Prioritize clean architecture, performance, and small package size.
- Avoid unnecessary dependencies and overengineering.
- Maintain compatibility with Windows, Android, and iOS.
- Design for future Windows-only local multiplayer.
- Make reasonable implementation assumptions independently when confidence is high and the impact is low.
- Clearly state assumptions and significant architectural decisions.
- Ask for clarification only when a decision has major consequences or requirements are genuinely ambiguous.
- Avoid unrelated refactoring or unnecessary changes.
- Validate changes through available compilation and testing tools.
- Never claim something was tested unless it was actually tested.

### Recommended Development Order

1. **Falcon:** Implement the core player movement, shooting, and damage systems.
2. **Viper and Titan:** Validate that aircraft differences work through configuration.
3. **Weapon upgrades:** Implement three upgrade levels and special abilities.
4. **LEVIATHAN:** Implement the boss model, movement, and destructible components.
5. **Boss phases:** Add the three attack phases and transitions.
6. **Balancing:** Adjust difficulty, weapon damage, movement speed, and survivability.
7. **Polish:** Add detailed effects, audio, animations, and destruction sequences.

**Important:** Treat the generated concept art as the visual design reference. The final 3D models must maintain consistent geometry across all viewing angles.

This specification defines the intended design, not completed functionality. The coding agent should inspect the existing project before implementing anything and preserve working systems wherever possible.
