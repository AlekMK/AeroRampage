# Aero Rampage: Boss 03 — ABYSS Design Specification

> **Status:** Proposed design for future development. Plan architectural compatibility now; do not implement until explicitly requested.

## 1. Boss Overview

| Attribute | Design |
|---|---|
| Name | **ABYSS** |
| Boss number | 03 |
| Class | Submersible War Fortress |
| Role | Stage 3 Final Boss |
| Campaign stage | Ocean Fortress |
| Arena | Flooded offshore military complex / underwater pipeline network |
| Difficulty | Hard (proposed) |
| Gameplay focus | Controlled movement, currents, guided threats, and environmental navigation |

ABYSS is an enormous autonomous underwater fortress, unlike LEVIATHAN's airborne battleship or IRONCLAW's industrial drill machine. Its broad manta-like pressure hull, oversized turbine nacelles, torpedo batteries, and luminous central pressure core create a distinctive silhouette.

## 2. Visual Design

- Original high-detail 3D design with physically based dark navy titanium, weathered bronze accents, and teal energy lighting.
- Broad manta-like armored hull with a compact central command structure.
- Two large outboard propulsion turbines and additional maneuvering thrusters.
- Retractable torpedo racks, guided mine launchers, and drone hangars.
- Cyan-glowing central **Pressure Core** behind protective armor shutters.
- Water turbulence, bubbles, suspended particles, volumetric lighting, and controlled mechanical animation.
- Readable weapon ports and weak points from the fixed side-scrolling camera.
- Boss scale should feel imposing without obscuring safe routes or player projectiles.

**Concept art:** Use the accompanying ABYSS image as visual inspiration. Its multiple projections are conceptual; the final model must use one consistent geometry across all angles.

## 3. Arena and Environmental Mechanics

- Set the encounter in a flooded defense installation with reinforced pipelines, pressure gates, turbines, and submerged platforms.
- Include clearly telegraphed water-current zones that push aircraft in predictable directions.
- Allow compatible **Magnetic Skis** pipe routes to provide guided movement through selected curved conduits.
- Skis protect against collision with the compatible pipe surface only while engaged within configurable curvature limits; they do not prevent torpedo, mine, drone, or environmental damage.
- Include alternative navigable space and recovery routes to avoid trapping players.
- Keep underwater movement readable and responsive; any drag or current effects should be configurable rather than assumed to require realistic water physics.
- Ensure Falcon, Viper, and Titan can complete all mandatory paths.

## 4. Destructible Components

| Component | Function | Destruction effect |
|---|---|---|
| Left Torpedo Battery | Guided torpedo volleys | Disables corresponding launches |
| Right Torpedo Battery | Guided torpedo volleys | Disables corresponding launches |
| Left Turbine | Propulsion / current control | Reduces maneuverability or current strength |
| Right Turbine | Propulsion / current control | Reduces maneuverability or current strength |
| Drone Hangars | Deploy underwater attack drones | Stops deployment from destroyed hangars |
| Pressure Core | Final weak point | Defeats ABYSS when destroyed during Phase 3 |

- Each component has independently configurable health and clear damage feedback.
- Destroyed components stop their corresponding behavior and alter attack selection.
- The Pressure Core remains shielded until the final phase.
- Total boss health and component-damage interactions remain configurable.

## 5. Three-Phase Encounter

### Phase 1 — DEEP PATROL (100%–70% HP)

**Goal:** Teach players to read underwater threats and current zones.

- ABYSS enters the arena and fires deliberate torpedo volleys.
- Mild, telegraphed currents affect player movement.
- Turbine and torpedo components become recognizable targets.

**Attacks:** Guided Torpedo Volley, Current Sweep.

### Phase 2 — HUNTER SWARM (Below 70%–35% HP)

**Goal:** Combine target prioritization, environmental movement, and drone pressure.

- Drone hangars deploy small underwater hunter drones.
- Guided mines and torpedoes create changing but readable paths.
- Currents intensify in selected zones, with safe corridors remaining available.
- Magnetic Skis routes may provide tactical repositioning opportunities.

**Attacks:** Hunter Drone Deployment, Minefield Pattern, Coordinated Torpedo Volley.

### Phase 3 — PRESSURE BREACH (Below 35%–0% HP)

**Goal:** Expose and destroy the central core while surviving the final assault.

- Armor shutters open to reveal the glowing Pressure Core.
- Remaining weapons attack more aggressively.
- ABYSS charges its signature attack with a clear warning and a visible escape route.
- Destroying the exposed core ends the fight.

**Signature attack — Pressure Surge:** A broad, expanding energy-pressure wave that pushes aircraft away and threatens poor positioning. The effect must be telegraphed, dodgeable, and compatible with Magnetic Skis disengagement rules.

## 6. Tactical Formation Drone Integration

- Player support drones (Striker, Guardian, Seeker, Pulse) retain their established roles underwater.
- **Seeker** can prioritize exposed torpedo batteries or the Pressure Core.
- **Guardian** can intercept eligible incoming torpedoes or projectiles within configured limits.
- **Pulse** can disrupt eligible small hunter drones and selected mines, without trivializing the encounter.
- **Striker** provides additional sustained fire against vulnerable components.
- Do not require any particular drone combination to win.

## 7. Balance, Readability and Accessibility

- Telegraph torpedo locks, current changes, mines, and Pressure Surge before they become dangerous.
- Avoid unavoidable combinations of currents, narrow pipes, and homing threats.
- Limit simultaneous drones, torpedoes, mines, and effects for mobile performance.
- Use distinct colors and silhouettes, not color alone, to communicate hazards and weak points.
- Test all three aircraft at weapon Levels 1–3, including runs without support drones.
- Prepare boss targeting for future Windows-only two-player shared-screen co-op, but do not implement multiplayer yet.

## 8. Technical Architecture Planning

- Reuse the common boss health, phase, destructible-component, attack-pattern, and effect systems from prior bosses.
- Keep underwater currents, pipe navigation, mines, torpedoes, and drone spawning as separate configurable systems.
- Use data-driven thresholds, attack cooldowns, damage, projectile speed, current forces, and active-object limits.
- Use seeded randomness only for bounded encounter variations; boss phase transitions remain scripted.
- Reuse object pooling for projectiles, mines, drones, bubbles, and effects where appropriate.
- Keep gameplay logic platform-independent and rendering scalable for Windows, Android, and iOS.
- Do not introduce unnecessary dependencies or implement features during the PoC assessment phase.

## 9. Suggested Implementation Sequence (When Requested)

1. Prototype ABYSS with placeholder geometry and one torpedo attack.
2. Validate readable underwater currents and safe movement paths.
3. Add independently destructible torpedo batteries and turbines.
4. Add drone deployment, mines, and scripted phase transitions.
5. Integrate optional Magnetic Skis pipe routes and Tactical Formation Drones.
6. Add the Pressure Core, Pressure Surge, visual effects, audio, and balancing.

**Do not implement ABYSS until explicitly requested.**

---

**Visual source note:** Visual in this file was generated with Microsoft Copilot. The generated concept artwork is supplied separately and is not embedded in this Markdown file.
