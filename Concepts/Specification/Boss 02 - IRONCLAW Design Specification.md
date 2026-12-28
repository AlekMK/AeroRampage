# Aero Rampage: Boss 02 — IRONCLAW Design Specification

> **Status:** Concept and future implementation planning only. Do not implement until explicitly requested.
>
> **Naming note:** The earlier campaign outline used **IRONCLAD** for Stage 2. This concept art introduces **IRONCLAW**; use IRONCLAW as the proposed updated name, and reconcile the earlier campaign document when the name is finalized.

## 1. Boss Overview

| Attribute | Design |
|---|---|
| Name | IRONCLAW (proposed) |
| Boss number | 02 |
| Class | Autonomous Mining Command Platform / Mining Assault Platform |
| Role | Stage 2 Final Boss |
| Campaign stage | Industrial Megacity |
| Arena | Underground mining complex and industrial tunnels |
| Difficulty | Medium–Hard |
| Visual identity | Giant industrial mining machine with dual drill arms |

IRONCLAW is a massive autonomous mining machine repurposed into a combat platform. Unlike LEVIATHAN's flying battleship silhouette, it is a broad, heavy mechanical structure with prominent rotating drills and a central armored command unit.

## 2. Visual Direction

- Modern, detailed 3D industrial machinery with realistic metal surfaces and mechanical joints.
- Dark steel, gunmetal, and industrial yellow armor, with orange heat and energy lighting.
- Two oversized rotating drill arms, one on each side, forming the boss's signature silhouette.
- Central circular command housing and protected reactor/core.
- Hydraulic arms, articulated supports, exposed mechanical structures, and reinforced plating.
- Integrated mining lasers, defensive weapons, and deployable drone bays.
- Sparks, dust, debris, heat glow, and mechanical motion during attacks.
- Distinct, readable weak points even when viewed from the fixed side-scrolling gameplay camera.
- Suggested on-screen scale: approximately 45% of screen width during the main encounter, subject to gameplay testing.

**Concept art is a visual reference, not a guaranteed geometrically consistent model sheet.** Build final gameplay views from one coherent 3D model.

## 3. Destructible Components

| Component | Function | Destruction effect |
|---|---|---|
| Left Mining Drill | Heavy mechanical attacks | Disables or reduces left-side drill attacks |
| Right Mining Drill | Heavy mechanical attacks | Disables or reduces right-side drill attacks |
| Left Shield Generator | Protects critical systems | Removes associated shield coverage |
| Right Shield Generator | Protects critical systems | Removes associated shield coverage |
| Drone Bays (Left/Right) | Deploy mining drones | Stops deployment from destroyed bays |
| Command Core | Final weak point | Defeats IRONCLAW when destroyed in final phase |

- Each component should be independently targetable and damageable.
- Destroyed components must visibly change and stop providing their corresponding function.
- Boss behavior should adapt when components are destroyed.
- The command core remains protected until the final phase.
- Component health, protection rules, and relationship to total boss health must be configurable.

## 4. Three-Phase Boss Encounter

### Phase 1 — EXTRACTION (100%–70% HP)

**Focus:** Introduce the boss's drill mechanics and readable attack warnings.

- IRONCLAW enters or activates within the mining arena.
- Alternates drill-arm attacks with basic defensive fire.
- Creates falling debris and rock hazards.
- Players learn to recognize safe movement lanes and target exposed components.

**Example attacks:**
- **Drill Charge:** A clearly telegraphed drill-arm attack across a limited area.
- **Rock Barrage:** Falling or launched debris with readable trajectories.

### Phase 2 — DEPLOYMENT (Below 70%–35% HP)

**Focus:** Combine environmental navigation with multiple threats.

- Mining drone bays activate.
- Small mining drones attack the player.
- Environmental machinery and pipe hazards become more active.
- IRONCLAW coordinates drill attacks with drones and defensive weapons.

**Example attacks:**
- **Mining Drones:** Deploys smaller autonomous attackers.
- **Rock Barrage:** More complex but fair debris patterns.
- **Drill Charge:** May combine with other hazards, subject to balancing.

### Phase 3 — CORE OVERLOAD (Below 35%–0% HP)

**Focus:** Survive an intense final phase and destroy the command core.

- The central core becomes exposed and glows intensely.
- Energy output and attack frequency increase.
- IRONCLAW uses powerful laser sweeps and any surviving weapon systems.
- Destroying the exposed command core ends the encounter.

**Example attack:**
- **Laser Sweep:** A powerful directional beam with a clear charge-up warning and safe escape route.

All phases must remain beatable regardless of which optional components the player destroyed earlier.

## 5. Arena: Underground Mining Complex

The boss fight takes place in a large industrial mining facility beneath Stage 2's futuristic city.

**Environment elements:**
- Large industrial pipelines and curved conduits.
- Heavy cranes, platforms, gantries, and mechanical machinery.
- Mining shafts, rocky canyon-like spaces, and reinforced tunnel structures.
- Blue glowing mineral deposits contrasting with warm industrial lighting.
- Destructible or animated environmental details that communicate danger.

**Gameplay objective:** Use the arena to create a distinctive fight based on positioning, precision movement, environmental hazards, and weak-point targeting.

## 6. Integration With Magnetic Skis

Magnetic Skis, introduced in Stage 2, should have a meaningful role during the IRONCLAW encounter.

- Provide compatible pipe routes through or around parts of the arena.
- Let properly attached aircraft follow manageable pipe curves without colliding with those pipe surfaces.
- Allow pipe routes to help avoid drill machinery or reach favorable firing positions.
- Keep attachment range, maximum supported bend angle/curvature, and safe disengagement configurable.
- Sharp bends beyond supported limits must not grant automatic collision immunity.
- Other hazards, projectiles, and enemies remain dangerous while attached.
- Clearly telegraph transitions, obstacles, and areas where the skis cannot protect the aircraft.
- Ensure Falcon, Viper, and Titan can complete the encounter.
- Provide the Magnetic Skis upgrade before any mandatory pipe section.
- Generated or selected pipe segments must preserve a fair, traversable route.

**Design recommendation:** Introduce the mechanic in safe Stage 2 sections before combining it with boss attacks. The boss should test a skill the player has already learned.

## 7. Gameplay and Balance Requirements

- Prioritize readable silhouettes, weak points, and attack telegraphs over visual clutter.
- Avoid unavoidable overlaps between drill attacks, falling rocks, drones, and pipe obstacles.
- Limit simultaneous enemies, projectiles, and effects to maintain performance on Windows and future mobile targets.
- Preserve fair recovery windows between demanding attack sequences.
- Test the encounter with all three aircraft and weapon upgrade levels.
- Design targeting and arena space for future Windows-only two-player shared-screen cooperative play, without implementing co-op yet.

## 8. Technical Architecture Planning

- Reuse the shared boss controller, health, damage, phase, attack, and destructible-component systems planned for LEVIATHAN.
- Keep drill attacks, rock hazards, drone deployment, laser sweeps, and environmental triggers as configurable behaviors.
- Separate boss logic from mining arena geometry and Magnetic Skis navigation.
- Support independently animated drill arms, shield generators, drone bays, and command core.
- Use data-driven thresholds, attack timing, cooldowns, damage values, and spawn limits.
- Reuse pooling for mining drones, debris, projectiles, and effects where appropriate.
- Keep scripted phase transitions independent of procedural encounter generation.
- Preserve current PoC functionality; do not add dependencies or build the boss before requested.

## 9. Implementation Timing

This document describes the **intended design**, not completed functionality.

1. Keep IRONCLAW in the campaign and architecture planning documents.
2. Validate Stage 2's Magnetic Skis navigation independently before using it in a boss encounter.
3. When boss implementation is requested, start with a simple placeholder and one attack pattern.
4. Add destructible components and scripted phase transitions incrementally.
5. Add drones, environmental hazards, visuals, and final balancing after the core encounter is playable.

**Do not implement IRONCLAW or its associated features until explicitly requested.**
