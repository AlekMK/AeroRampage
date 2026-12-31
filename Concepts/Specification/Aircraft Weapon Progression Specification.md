# Aero Rampage: Aircraft Weapon Progression Specification

> **Status:** Falcon weapon levels are implemented: 2 plasma shots, 4 plasma shots, then 4 plasma shots plus 2 guided missiles (this replaces the 6-shot example below). Viper and Titan main weapons follow the table below. Special abilities are future work; do not implement until explicitly requested.

The idea is that each aircraft starts with basic weapons and becomes more powerful as the player collects upgrades during gameplay.

## 1. Three Weapon Upgrade Levels

For example, the player starts with Falcon at Level 1. During gameplay, enemies may drop weapon upgrades. Collecting one increases the aircraft's weapon level.

| Aircraft | Level 1 | Level 2 | Level 3 |
|---|---|---|---|
| 🔵 **Falcon** | 2 plasma shots | 4 plasma shots | 6 plasma shots + homing improvement |
| 🔴 **Viper** | Single rapid laser | Dual rapid lasers | Dual lasers + piercing shots + 1 homing missile |
| 🟡 **Titan** | Single heavy plasma shot | Dual heavy plasma shots | Dual heavy plasma + spread missiles |

These are example configurations, not finalized balancing values.

## 2. How Upgrading Works

Example gameplay:

1. Player starts with Falcon at **Level 1**.
2. Destroys an enemy carrying a power-up.
3. Collects the power-up.
4. Falcon upgrades to **Level 2**.
5. Collects another power-up.
6. Falcon reaches **Level 3**, its maximum weapon level.

A possible future rule is to reduce weapon level by one when the player loses a life. **This is not part of the initial recommendation.**

## 3. Different Projectile Patterns

Each aircraft should retain its unique combat style.

### Falcon: Balanced

- **Level 1:** Two straight plasma shots.
- **Level 2:** Four shots with a slight spread.
- **Level 3:** Four shots with a slight spread plus a Homing missiles.

### Viper: Precision

- **Level 1:** Single rapid laser.
- **Level 2:** Two parallel lasers.
- **Level 3:** Two lasers with additional piercing capability, plus one homing missile every 2 seconds, alternating sides.

### Titan: Heavy Damage

- **Level 1:** One powerful plasma projectile.
- **Level 2:** Two heavy projectiles.
- **Level 3:** Two heavy projectiles plus a fan of unguided missiles.

The goal is to make upgrades visually satisfying while maintaining each aircraft's identity.

## 4. Implementation Requirements Explained

### A. Configurable Upgrades per Aircraft

Each aircraft has its own upgrade settings.

Example configuration:

```json
{
  "aircraft": "Falcon",
  "weaponLevels": [
    {
      "level": 1,
      "damage": 10,
      "projectiles": 2
    },
    {
      "level": 2,
      "damage": 12,
      "projectiles": 4
    },
    {
      "level": 3,
      "damage": 15,
      "projectiles": 6
    }
  ]
}
```

This allows the coding agent to adjust weapon balance without modifying the underlying C# gameplay code.

### B. Different Projectile Patterns

Rather than writing separate shooting systems for Falcon, Viper, and Titan, create one reusable weapon system.

It reads the aircraft configuration and determines:

- Number of projectiles.
- Direction of projectiles.
- Damage.
- Firing frequency.
- Projectile speed.
- Special behavior, such as piercing or homing.

### C. Configurable Special Ability Cooldowns

Each aircraft has a unique special ability.

| Aircraft | Ability | Example Cooldown |
|---|---|---|
| Falcon | Energy Shield | 15 seconds |
| Viper | Speed Boost | 10 seconds |
| Titan | Shockwave Blast | 20 seconds |

A cooldown is the time that must pass before the ability can be activated again.

These values are only starting suggestions for balancing.

### D. Avoid Hardcoding Weapon Behavior

Avoid this approach:

```csharp
if (aircraft == "Falcon")
{
    FireTwoPlasmaShots();
}
else if (aircraft == "Viper")
{
    FireRapidLaser();
}
```

Instead, use a shared weapon system:

```csharp
weaponSystem.Fire(aircraft.WeaponConfiguration);
```

The weapon system uses configuration to determine how the weapon behaves.

This makes it easier to add new aircraft without rewriting the shooting logic.

### E. Data-Driven Gameplay

Data-driven means storing gameplay values separately from the code.

For example:

- Weapon damage: 10
- Projectile speed: 800
- Fire interval: 0.15 seconds
- Projectile count: 2
- Upgrade level: 1

The C# code reads these values instead of embedding them throughout the gameplay systems.

## 5. Recommended Initial Design

Since Aero Rampage is a modern side-scrolling shooter, keep the upgrade system simple initially.

- Three weapon levels per aircraft.
- One common weapon power-up collectible.
- Each collected power-up increases the weapon level by one.
- Maximum weapon level is 3.
- Weapon upgrades reset when starting or restarting a campaign stage.
- Special abilities remain independent of weapon upgrades.
- Losing a life does not initially reduce weapon level.

This provides progression without introducing unnecessary complexity.

**Important design decision:** Weapon upgrades should improve each aircraft's existing weapons, not replace its identity.

Falcon should remain balanced, Viper should remain fast and precise, and Titan should remain powerful with wide-area attacks, even at maximum upgrade level.

---

**Campaign consistency note:** The original explanation said upgrades reset when starting a new game. This specification follows the later campaign decision: **every campaign stage starts at Level 1**, including stage replays and restarts. All numerical examples remain provisional balancing values.
