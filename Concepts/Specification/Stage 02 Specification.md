# Aero Rampage: Stage 02 — Industrial Megacity Specification

> **Status:** In development, requested 2027-01-01. The rest of this document is the design; "Implementation so far" lists what exists.

## Implementation so far

- Playable part: City Approach and Industrial Defenses, as four data-driven sections. It ends when the last wave is gone.
- Enemies from `Concepts/Art/Stage 02`, grouped by flight or ground and by size:

| Size | Air | Ground |
|---|---|---|
| Drone | `Drone Air.png`: reserved for IRONCLAW to deploy | not needed |
| Small | `Small Air.png`: Mining Drone (flies in, hovers, fires, retreats) | `Rail Turret.png`: Rail Turret (drives along the floor, firing) |
| Medium | art to come | `Medium Ground.png`: Crawler |
| Big | `Big Air.png`: Heavy Gunship | `Big Ground.png`: Heavy Crawler |

- The Ground Turret stands on the factory floor and scrolls with it.
- Top rail: in the Industrial Defenses section a girder runs overhead and turrets drive along it upside down.
- Straight tunnel with entrance and exit (one section, wall and girder from `Tunnel 1.jpeg`). The roof and floor block the ship and do no damage yet; no skis yet.
- City: the two building sheets form the near and far skylines; the two floor strips alternate. The floor (`floorHeight` in the stage data) limits how low everything flies.
- Not in the game yet: the sloped tunnel picture.
- Stage 02 unlocks when Stage 01 is completed and can be picked on the title screen. `--stage 2` flies it at once for testing.
- Not yet: turrets on wall tracks, wall and ceiling crawlers, Repair Drone, Tunnel Safety Skis, mining descent, IRONCLAW.

## Tunnel segment plan

| # | Segment | Description | Priority | State |
|---|---|---|---|---|
| 1 | Straight Tunnel | Horizontal passage with consistent ceiling and floor clearance | Critical | Done (simple) |
| 2 | Ascending Tunnel | Straight passage sloping up at a set angle | Critical | Later |
| 3 | Descending Tunnel | Straight passage sloping down at a set angle | Critical | Later |
| 4 | Upward Bend | Horizontal to ascending | Critical | Later |
| 5 | Downward Bend | Horizontal to descending | Critical | Later |
| 6 | Leveling Bend | Ascending or descending back to horizontal | Critical | Later |
| 7 | Narrow Passage | Reduced vertical clearance, precise navigation | High | Later |
| 8 | Wide Chamber | Room to manoeuvre and fight | High | Later |
| 9 | Tunnel Entrance | Open air into tunnel | Critical | Done (simple) |
| 10 | Tunnel Exit | Tunnel back to open space | Critical | Done (simple) |
| 11 | Hazard Tunnel | Machinery, moving obstacles, environmental hazards | Medium | Later |
| 12 | Branching Tunnel | Splits into routes that rejoin | Future | Later |

## 1. Stage Overview

| Property | Specification |
|---|---|
| Stage | 02 — Industrial Megacity |
| Theme | Futuristic industrial city, factories, service tunnels, underground mining complex |
| Final boss | **IRONCLAW** — Autonomous Mining Command Platform |
| Gameplay camera | Fixed side view, horizontal scrolling |
| Core feature | Narrow tunnel navigation with optional **Tunnel Safety Skis** |
| Encounter style | Hybrid procedural enemies with scripted events and boss fight |
| Difficulty | Progressively harder than Stage 01; exact balancing TBD |

Stage 02 expands Aero Rampage beyond open-air combat. Players face enemies attached to industrial structures, moving machinery, narrow tunnels, and environmental hazards before confronting IRONCLAW in an underground mining arena.

## 2. Visual Direction and Environment

- Modern, detailed 3D industrial architecture with realistic PBR materials and lighting.
- Tall futuristic buildings, factory complexes, pipes, cranes, ventilation structures, gantries, and service tunnels.
- Dark steel, concrete, industrial-yellow markings, orange work lights, and selective cyan energy lighting.
- Multiple parallax background layers to communicate depth while preserving clear side-view gameplay.
- Underground sections with reinforced walls, maintenance corridors, mining machinery, and occasional glowing mineral deposits.
- Strong contrast between interactive hazards, enemies, collectibles, and background decoration.
- All gameplay routes must remain readable at different screen resolutions.

## 3. Stage Flow and Difficulty

1. **City Approach:** Introduce flying enemies and familiar combat patterns in open space.
2. **Industrial Defenses:** Add rail turrets, ground defenses, and machinery-based threats.
3. **Tunnel Introduction:** Teach narrow tunnel flight and optional Tunnel Safety Skis in a safe section.
4. **Factory and Mining Descent:** Combine moving enemies, surface-following threats, and environmental hazards.
5. **Final Assault:** Increase encounter complexity using mixed enemy formations and coordinated attacks.
6. **Recovery:** Provide a brief safe interval and appropriate collectible opportunities before the boss.
7. **IRONCLAW Encounter:** Stop stage scrolling and enter a scripted, three-phase boss battle.

The sequence is proposed; encounter lengths and timing remain configurable.

## 4. Enemy Roster and Movement

| Enemy | Movement | Primary Behavior |
|---|---|---|
| Interceptor Drone | Curved flight paths, usually entering from the right | Fast plasma attacks |
| Mining Drone | Hover, approach, fire, retreat | Short-range energy bursts |
| Rail Turret | Moves on predefined ceiling/wall tracks | Stops or slows to fire targeted projectiles |
| Crawler Machine | Follows tunnel floors, ceilings, or selected walls | Close-range attacks |
| Heavy Gunship | Slow entry and limited vertical repositioning | Heavy projectile volleys |
| Repair Drone | Travels from maintenance bays to damaged enemies | Repairs eligible nearby units |

### Movement Rules

- Use reusable, configurable paths and movement behaviors with controlled procedural variation.
- Rail and crawler enemies must follow valid track or surface geometry.
- Flying enemies must respect stage boundaries and avoid unavoidable player collisions.
- Enemy spawns and attacks must remain fair in narrow tunnels.
- Keep movement frame-rate independent and performance-conscious.
- Reuse existing enemy systems and assets when possible rather than duplicating code.

## 5. Tunnel Safety Skis

The Stage 02 tunnel feature uses the **revised Tunnel Safety Skis** concept, not automatic path-following.

- A tunnel is a narrow enclosed passage with ceiling and floor surfaces.
- Aircraft can fly through tunnels **without skis**, but have a higher risk of crashing.
- Optional skis are offered before challenging tunnel sections.
- The player retains full movement and shooting control.
- Upper and lower protective skis reduce collision risk during eligible shallow-angle contact.
- Steep impacts, obstacles, enemies, and projectiles remain dangerous.
- Skis are automatically removed on leaving the tunnel.
- Do not automatically steer or lock the aircraft to a tunnel path.
- All tunnel segments must be traversable by Falcon, Viper, and Titan, with or without skis.
- Use configurable collision-angle limits, clearance, and safe exit behavior.

**Visual-design note:** The latest proposed appearance uses compact, forward-positioned, magnetically suspended skis with no connecting arms. This describes their mounting appearance only; they are **not** magnetic rails or a guided flight system.

## 6. Procedural Encounters and Scripted Events

### Procedural Elements

- Enemy formations, combinations, and spawn timing.
- Valid spawn positions within stage-specific rules.
- Variations in enemy movement and attack patterns.
- Controlled use of elite enemies and repair drones.
- Reusable encounter templates and deterministic random seeds for debugging.

### Scripted Elements

- Tunnel mechanic introduction and safe tutorial sequence.
- Major environmental transitions and special machinery events.
- Entrance to the underground mining complex.
- IRONCLAW entrance, boss phases, and completion sequence.

### Difficulty Rules

- Increase difficulty through enemy combinations, coordination, movement, and hazards rather than enemy count alone.
- Respect active-enemy, projectile, and effect limits.
- Avoid impossible generated combinations, especially in tunnels.
- Include a short recovery period before IRONCLAW.

## 7. Boss 02 — IRONCLAW

**Class:** Autonomous Mining Command Platform / Mining Assault Platform  
**Arena:** Underground mining complex  
**Visual identity:** Massive armored industrial machine with two oversized drill arms, mechanical supports, shield generators, drone bays, and a central command core.

### Movement and Arena Behavior

- Keep the boss mainly on the right or center-right side of the arena.
- Use slow, heavy repositioning supported by articulated mechanical legs.
- Animate drill arms independently from the main body.
- Allow limited vertical adjustment and forward pressure without making it behave like a freely flying aircraft.
- Keep the player primarily in the left-side combat space, with clear safe routes.
- The boss arena may include optional tunnel routes and machinery hazards.

### Boss Phases

| Phase | Health | Movement and Attacks | Visual State |
|---|---|---|---|
| **1. Extraction** | 100–70% | Slow advance, drill attacks, rock barrage, basic defensive fire | Intact drills and protected core |
| **2. Deployment** | Below 70–35% | Limited repositioning, mining drone deployment, environmental pressure | Damaged drills, opened drone bays |
| **3. Core Overload** | Below 35–0% | Unstable adjustments, laser sweep, remaining defensive attacks | Destroyed drone bays, exposed glowing core |
| **4. Destroyed** | 0% | No active attacks or locomotion | Ruptured core and disabled machinery |

### Destructible Components

- Left and right mining drills.
- Left and right shield generators.
- Drone bays.
- Central command core, protected until Phase 3.

Destroyed components must stop functioning and retain their damaged appearance. The relationship between component damage and total boss health should be configurable.

**Signature attack:** Laser Sweep during Core Overload, with a clearly visible charge-up and safe escape route.

## 8. Aircraft, Upgrades, and Power-Ups

- Players choose **Falcon, Viper, or Titan** before starting Stage 02.
- Every start or restart begins at **weapon Level 1**.
- Weapon pickups upgrade the selected aircraft to a maximum of Level 3.
- Health pickups can restore health according to configurable rules.
- Tactical Formation Drone pickups support a maximum of two active drones.
- **Striker** and **Guardian** are the initial drone types; **Seeker** may be introduced during Stage 02 as previously proposed, but its implementation timing remains optional.
- Tunnel Safety Skis are independent of weapon levels and drone slots.
- No specific aircraft or drone combination should be mandatory to complete the stage.

## 9. Stage 02 Asset Checklist

### Environment

- Industrial city skyline and layered backgrounds.
- Factory walls, platforms, cranes, gantries, and service structures.
- Scrolling terrain and industrial ground sections.
- Tunnel ceilings, floors, entrances, exits, and modular corners.
- Underground mining complex and boss arena.
- Hazard indicators, machinery, and destructible environmental variants where needed.

### Enemies and Boss

- Interceptor, mining, and repair drones.
- Rail turrets and crawler machines.
- Heavy gunship.
- IRONCLAW main body and component damage states.
- Drill arms, shield generators, drone bays, and command core visuals.

### Pickups and Effects

- Weapon, health, and drone pickups.
- Optional Tunnel Safety Skis pickup and deployed appearance.
- Plasma projectiles, missiles, mining lasers, debris, and impact effects.
- Small and large explosions, sparks, smoke, and engine effects.

### UI

- Health/lives and weapon-level indicators.
- Drone slots and active synergy feedback.
- Boss health and phase indicators.
- Stage completion and unlock feedback.

## 10. Architecture and Implementation Rules

- Reuse the existing player, weapon, damage, enemy, pickup, and boss foundations.
- Keep stage definitions, encounter templates, difficulty curves, and spawn rules data-driven.
- Separate enemy movement logic from attack behavior and rendering.
- Separate tunnel geometry, collision assistance, equipment state, and exit detection.
- Use a modular boss controller with configurable phases and destructible components.
- Keep movement frame-rate independent and use object pooling where appropriate.
- Target Windows first while keeping gameplay systems compatible with future Android and iOS builds.
- Plan for future Windows-only two-player shared-screen cooperative gameplay, without implementing it yet.
- Do not add major dependencies or refactor unrelated systems without a clear need.
- Build Stage 02 in small playable steps.

## 11. Campaign Progression and Validation

- Stage 02 unlocks after completing Stage 01.
- Completing Stage 02 unlocks Stage 03: Ocean Fortress.
- Unlocked Stage 02 remains individually replayable.
- Replays start with a newly selected aircraft and weapon Level 1.
- Save unlocked and completed stages persistently without storing temporary weapon or ski state as campaign progress.
- Validate generated encounters, tunnel routes, and boss attacks with all three aircraft.
- Test performance, readable warnings, and collision fairness at supported screen sizes.

---

**Related specifications:** Campaign & Bosses Design; Tunnel Safety Skis; Tactical Formation Drones; IRONCLAW Boss 02 Design Specification; IRONCLAW Four-State Visual Design; Aircraft Weapon Progression.

**Design note:** All stage timing, encounter quantities, movement distances, and balancing values remain proposals to be refined during implementation and playtesting.
