# Aero Rampage: Tunnel Safety Skis

> **Status:** Revised feature design for future development. This replaces the earlier **Magnetic Skis** concept. Plan for it architecturally; do not implement until explicitly requested.

## 1. Core Concept

**Tunnel Safety Skis** are temporary, retractable protective skids fitted **above and below** the aircraft to make flying through narrow tunnels less risky.

- A **tunnel** is an enclosed passage with a ceiling and floor, not a pipe surface or magnetic rail.
- The skis are **not magnetic** and do not attach the aircraft to a path.
- They protect against some tunnel-wall collisions by guiding the aircraft away from contact when its approach angle is shallow enough.
- Players remain in control of movement and shooting throughout.
- All tunnels can be flown **without** skis, but the narrow clearance makes collisions easier.
- The skis are removed automatically when the aircraft exits the tunnel.
- Skis are independent of weapon upgrades and Tactical Formation Drones.

## 2. Intended Behavior

1. Before a tunnel section, the player may collect or receive a **Tunnel Safety Skis** pickup.
2. Retractable protective skids deploy **on top of and beneath** the aircraft.
3. The player flies into the tunnel normally, controlling movement and firing weapons.
4. If the aircraft approaches the tunnel ceiling or floor at a **shallow, configurable angle**, the skis make contact and gently guide the aircraft along the surface, reducing collision risk.
5. The skis do **not** automatically steer the aircraft through the tunnel or follow a predetermined route.
6. If the approach is too steep, or the impact is outside the supported limits, normal collision consequences apply.
7. When the aircraft leaves the tunnel, the skis retract and are **removed automatically**.

## 3. Collision and Safety Rules

- The skis protect against **eligible glancing contacts**, not all crashes.
- Protection applies only while equipped and within configured contact-angle and speed limits.
- The upper skis handle ceiling contact; the lower skis handle floor contact.
- The player can still hit tunnel walls at dangerous angles, obstacles, enemies, and projectiles.
- Tunnel navigation must remain responsive; the assist should feel like a gentle slide or deflection, not forced autopilot.
- Give clear visual and audio feedback when the skis contact a surface, fail to protect, deploy, or retract.
- Configure contact-angle threshold, allowed contact speed, clearance, deflection strength, and collision behavior per stage as needed.
- Test narrow passages with Falcon, Viper, and Titan to ensure each can navigate with and without skis.

## 4. Campaign Integration

| Stage | Tunnel Design | Skis Usage |
|---|---|---|
| 1. Mountain Skies | No tunnel tutorial | Not introduced |
| 2. Industrial Megacity | Industrial service tunnels and ventilation corridors | Introduce in a safe tutorial, then optional challenging sections |
| 3. Ocean Fortress | Submerged facility tunnels and reinforced passageways | Add currents and environmental hazards |
| 4. Orbital Frontier | Station corridors and rotating structural passages | Add moving tunnel geometry and tighter timing |
| 5. Enemy Homeworld | Alien megastructure passages | Combine advanced tunnels with combat and hazards |

## 5. Equipment and Progression

- Skis are a **temporary tunnel-specific pickup**, not a permanent campaign upgrade.
- They can be made available before difficult tunnel sections but are **not required** to complete them.
- Each tunnel is designed to be traversable without skis.
- When exiting a tunnel, skis are automatically removed; a later tunnel may offer another pickup.
- Starting or restarting a stage does not carry skis over from a previous run.
- Falcon, Viper, and Titan can all use the same mechanic, with configurable collision geometry as needed.
- Weapon progression remains Levels 1–3 and is unaffected.

## 6. Architecture and Future Planning

- Keep tunnel geometry, equipment state, collision detection, glancing-contact assistance, and exit detection as separate responsibilities.
- Use reusable tunnel definitions for both scripted and procedurally assembled stage segments.
- Validate generated tunnels for adequate clearance, safe entrances/exits, and traversability without skis.
- Make the mechanic compatible with Windows, Android, and iOS, and future Windows-only local co-op.
- Avoid unnecessary physics complexity or automatic path-following systems.
- Preserve existing working functionality and **do not implement until explicitly requested**.

## 7. Intended Learning Curve

1. **Mountain Skies:** Learn basic flight and combat.
2. **Industrial Megacity:** Learn narrow tunnel flight and optional skid assistance.
3. **Ocean Fortress:** Handle tunnel navigation with currents and hazards.
4. **Orbital Frontier:** Navigate moving and rotating passages.
5. **Enemy Homeworld:** Combine advanced tunnel flight with combat challenges.

---

**Key distinction:** These are protective **Tunnel Safety Skis**, not magnetic rails or guided path-following equipment. They reduce the chance of a glancing crash while preserving full player control.
