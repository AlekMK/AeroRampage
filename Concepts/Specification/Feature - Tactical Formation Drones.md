# Aero Rampage: Tactical Formation Drones

> **Status:** Approved feature concept for future development. Plan architectural support now; do not implement until explicitly requested.

## 1. Core Concept

**Tactical Formation Drones** are collectible, autonomous support units that accompany the player's aircraft during a stage. Each drone has a distinct combat role, and pairs unlock complementary effects called **synergies**.

- Players start each stage with **zero drones**.
- Certain enemies drop **Drone Power-Ups** during gameplay.
- Each aircraft can carry a maximum of **two active drones**.
- Drones fly and act automatically alongside the player.
- Each drone type has a distinct ability.
- Players may collect any combination, including two of the same type.
- Two drones activate a pair-specific synergy.
- Drones reset when starting or restarting a stage.
- Falcon, Viper, and Titan can use all drone types.
- Drone progression is independent of weapon upgrades (Levels 1–3) and Magnetic Skis.

**Design principle:** Keep drones autonomous so the player can concentrate on flying and shooting.

## 2. Collectible Drone Types

### STRIKER — Attack Drone

- **Role:** Offensive support
- **Appearance:** Small angular fighter-like drone, red illuminated weapons, twin miniature plasma cannons.
- **Behavior:** Automatically fires at nearby enemies, prioritizing targets ahead of the player and increasing sustained damage.
- **Special ability — Overdrive:** Temporarily increases firing rate while the player attacks continuously.
- **Suggested pair:** Striker + Striker for maximum firepower.

### GUARDIAN — Defense Drone

- **Role:** Protective support
- **Appearance:** Compact armored drone with blue energy emitters and circular defensive elements.
- **Behavior:** Intercepts selected incoming projectiles, positions near vulnerable areas, and provides limited protection.
- **Special ability — Barrier Pulse:** Periodically creates a brief defensive barrier.
- **Suggested pair:** Guardian + Guardian for stronger defense.

### SEEKER — Precision Drone

- **Role:** Targeting and homing support
- **Appearance:** Sleek triangular reconnaissance drone with green optical sensors and guided micro-missile launchers.
- **Behavior:** Identifies nearby targets, fires guided micro-missiles, and prioritizes exposed boss weak points.
- **Special ability — Target Lock:** Periodically marks an enemy to improve the drone's accuracy against that target.
- **Suggested pair:** Seeker + Striker for focused damage.

### PULSE — Area-Control Drone

- **Role:** Crowd control
- **Appearance:** Rounded drone with glowing yellow energy rings and compact electromagnetic emitters.
- **Behavior:** Emits short-range energy pulses to damage or disrupt nearby smaller enemies.
- **Special ability — EMP Burst:** Temporarily disables eligible enemy drones or projectiles within a limited radius.
- **Suggested pair:** Pulse + Guardian for survivability.

## 3. Dual-Drone Synergy System

Collecting a second drone activates a synergy determined by the pair. All ten unordered combinations are supported:

| Combination | Synergy | Effect |
|---|---|---|
| Striker + Striker | Twin Assault | Increased forward firepower |
| Guardian + Guardian | Fortress Shield | Stronger defensive coverage |
| Seeker + Seeker | Hunter Network | Faster target acquisition |
| Pulse + Pulse | Shockwave Field | Larger disruption radius |
| Striker + Guardian | Armored Assault | Offensive support with defensive coverage |
| Striker + Seeker | Precision Strike | Concentrated fire on marked targets |
| Striker + Pulse | Suppression Field | Damage combined with crowd control |
| Guardian + Seeker | Protected Hunter | Defensive support while targeting threats |
| Guardian + Pulse | Defensive Matrix | Enhanced projectile interception |
| Seeker + Pulse | Disruption Lock | Improved disruption against marked targets |

**Implementation principle:** Do not build ten unrelated special-ability systems. Each drone retains its core behavior, while configurable synergy modifiers coordinate or enhance their existing abilities.

**Example — Striker + Seeker:** Seeker marks a priority target, and Striker prioritizes firing at that target. Both continue using their normal weapons.

## 4. Formation Modes (Future Enhancement)

| Formation | Position | Advantage |
|---|---|---|
| Attack | Ahead of aircraft | Offensive targeting |
| Defense | Above and below aircraft | Protective coverage |
| Support | Behind aircraft | Balanced automatic assistance |

- On Windows, a configurable keyboard or gamepad button could cycle formations.
- On mobile, a small on-screen formation button could be used.
- **Initially use automatic positioning.** Add manual formation switching only when explicitly requested.

## 5. Collection, Replacement & Reset

1. **Stage start:** Player selects an aircraft, begins at weapon Level 1, and has no drones.
2. **First pickup:** The collected drone occupies Slot 1 and activates immediately.
3. **Second pickup:** The collected drone occupies Slot 2 and activates the pair synergy.
4. **Third and later pickups:** Automatically replace the oldest active drone with the newly collected drone.
5. **Replacement feedback:** Clearly show which drone was replaced and which synergy is now active.
6. **Stage restart or new stage:** Reset both drone slots to empty.

**Example:** Collect Striker, then Guardian, then Seeker. Seeker replaces Striker, leaving **Guardian + Seeker** and activating **Protected Hunter**.

## 6. Drone Durability & Balancing

- **Initially drones are indestructible** to reduce frustration and implementation complexity.
- Balance their effects with cooldowns, limited defensive interception, targeting range, and controlled damage output.
- In a future expansion, certain enemy EMP attacks may temporarily disable drones.
- Ensure drone combinations enhance gameplay without replacing the player's need to aim, dodge, and make tactical decisions.

## 7. Aircraft Compatibility

All drones work consistently across the three aircraft; the following are suggested combinations, not restrictions:

| Aircraft | Suggested Pair | Playstyle |
|---|---|---|
| Falcon | Striker + Guardian | Balanced offense and defense |
| Viper | Striker + Seeker | High-speed precision attacks |
| Titan | Guardian + Pulse | Heavy defensive control |

Players remain free to use any drone combination.

## 8. Visual Design

- Modern, detailed 3D drone models with distinct silhouettes.
- Approximate drone visual size: **20–30%** of the player aircraft.
- Striker: angular, red weapons and effects.
- Guardian: armored, blue protective emitters.
- Seeker: triangular, green targeting sensors.
- Pulse: rounded, yellow energy rings.
- Smooth following motion and visible formation transitions.
- Clear visual feedback when a synergy activates or changes.
- Drones should resemble miniature futuristic machines, not generic glowing orbs.

## 9. Suggested Campaign Introduction

| Stage | Introduction |
|---|---|
| 1. Mountain Skies | Introduce Striker early, Guardian mid-stage, and a second drone pickup before LEVIATHAN. |
| 2. Industrial Megacity | Introduce Seeker. |
| 3. Ocean Fortress | Introduce Pulse. |
| 4. Orbital Frontier | Expand encounter design around existing drone combinations. |
| 5. Enemy Homeworld | Encourage mastery of drone synergies alongside previously learned mechanics. |

Introduce new drones gradually to avoid overwhelming players.

## 10. Architecture & AI Coding Agent Planning Rules

- Plan a collectible **Tactical Formation Drones** power-up system.
- Support a maximum of two active drones per player.
- Define four drone types: Striker, Guardian, Seeker, and Pulse.
- Give each drone an independent, autonomous core behavior and special ability.
- Support all pair combinations, including duplicates.
- Keep synergies configurable and reuse core drone abilities.
- Plan future Attack, Defense, and Support formations, but start with automatic positioning.
- Keep drone behavior independent of aircraft selection.
- Reset collected drones at the start or restart of each stage.
- Replace the oldest active drone automatically when collecting a third.
- Initially keep drones indestructible.
- Use modular, data-driven definitions for drone stats, behavior, cooldowns, targeting, and synergies.
- Keep effects and rendering optimized for Windows and future Android/iOS support.
- Plan independent drone slots for each player in future Windows-only local cooperative mode.
- Avoid unnecessary abstractions and preserve existing working systems.
- **Do not implement this feature until explicitly requested.**

---

**Feature identity:** Magnetic Skis change how the player navigates; Tactical Formation Drones change how the player fights. The two systems should remain independent and complement one another.
