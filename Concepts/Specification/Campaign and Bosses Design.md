# Aero Rampage: Campaign & Bosses Design

> **Status:** Future design proposal. Plan architectural support now; do not implement until explicitly requested. Stage 1 with LEVIATHAN and saved progress is implemented; later stages and bosses are proposed.

## 1. Campaign Structure

| Stage | Environment | Boss | Tunnel Gameplay |
|---|---|---|---|
| 1. Mountain Skies | Mountains, clouds, military installations | **LEVIATHAN** | No |
| 2. Industrial Megacity | Futuristic city, factories, industrial tunnels | **IRONCLAW** | Introduce tunnel navigation |
| 3. Ocean Fortress | Ocean, offshore platforms, underwater facilities | **ABYSS** | Underwater tunnels |
| 4. Orbital Frontier | Space stations, orbital structures, asteroid fields | **SENTINEL** | Station tunnels (optional) |
| 5. Enemy Homeworld | Alien megastructures, hostile terrain, energy facilities | **OVERLORD** | Advanced tunnel sections |

Each stage has its own visual theme, enemy pool, difficulty profile, and predefined boss. Campaign stages can use hybrid procedural encounters while preserving scripted events and boss mechanics.

## 2. Boss Concepts

### Stage 1: LEVIATHAN — Heavy Aerial Fortress

**Visual design:** Massive armored airborne battleship with six propulsion engines, destructible turrets and missile launchers, and a central red reactor.

**Mechanics:** Three scripted phases (Assault, Siege, Overload), destructible weapon systems, and an exposed reactor in the final phase.

**Special attack:** **Crimson Wave**, a telegraphed energy pulse.

**Gameplay focus:** Shooting, dodging, and targeting weak points.

### Stage 2: IRONCLAW — Industrial Siege Machine

**Visual design:** Gigantic mechanical guardian integrated into industrial infrastructure, with dark steel and industrial yellow armor, rotating gears, hydraulic arms, railguns, and plasma weapons.

**Mechanics:** Moves between industrial structures, uses mechanical arms and turrets, activates environmental hazards, and challenges players in tunnel sections.

**Special attack:** **Steel Crusher**, a mechanical compression attack that temporarily restricts movement.

**Gameplay focus:** Precision navigation and environmental awareness.

### Stage 3: ABYSS — Submersible War Fortress

**Visual design:** Huge armored submarine-like platform with propulsion turbines, blue-green energy lighting, torpedo launchers, defensive drones, and reinforced hull plating.

**Mechanics:** Deploys underwater drones, guided torpedoes, and currents; uses pipelines and structures to restrict movement.

**Special attack:** **Pressure Surge**, an expanding energy wave that pushes players away.

**Gameplay focus:** Environmental hazards and controlled movement.

### Stage 4: SENTINEL — Orbital Defense Platform

**Visual design:** Circular automated defense platform with rotating rings, energy cannons, white and dark metallic armor, and cyan energy systems.

**Mechanics:** Rotating weapons, laser barriers, interceptor drones, and moving station sections.

**Special attack:** **Solar Lance**, a powerful directional energy beam.

**Gameplay focus:** Timing, positioning, and navigating narrow structures.

### Stage 5: OVERLORD — Planetary Command Fortress

**Visual design:** Gigantic alien-inspired mechanical fortress with dark armor, violet energy veins, independently moving structures, a massive core, and transforming weapon platforms.

**Mechanics:** Combines attack patterns, deploys elite enemies, alters the environment, and uses energy conduits and moving structures.

**Special attack:** **Omega Pulse**, a large energy discharge with clearly telegraphed safe zones.

**Gameplay focus:** Mastery of shooting, dodging, environmental navigation, and equipment upgrades.

## 3. Tunnel Navigation Feature Reference

- Stage 1 teaches basic flight and combat without tunnel-assist equipment.
- Stage 2 introduces narrow tunnel navigation in Industrial Megacity.
- Stages 3–5 expand tunnel navigation through underwater facilities, orbital structures, and alien megastructures.
- The optional **Tunnel Safety Skis** equipment is specified separately in `Feature - Aero Rampage Tunnel Safety Skis.md`.
- Tunnel routes remain flyable without skis, though they are more difficult and carry greater collision risk.
- Do not implement tunnel navigation equipment until explicitly requested.

---

**Design note:** Boss names and mechanics beyond LEVIATHAN are proposals. Keep campaign and boss systems modular and configurable.
