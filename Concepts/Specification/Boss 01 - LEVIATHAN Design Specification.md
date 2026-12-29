# Aero Rampage: Boss 01 — LEVIATHAN Design Specification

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