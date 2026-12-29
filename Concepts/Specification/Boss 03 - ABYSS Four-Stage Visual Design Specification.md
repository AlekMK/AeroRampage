# ABYSS: Four-Stage Visual Design Specification

For **Aero Rampage's ABYSS**, create four progressively damaged images of **one identical submersible war fortress**, preserving its broad manta-like armored hull, twin outboard turbines, torpedo systems, and central Pressure Core.

Each static state should communicate the boss's changing capabilities and accumulated battle damage without altering its recognizable original design.

## General Rules for All Four Images

- Use the original **ABYSS Boss 03 concept art** as the definitive reference.
- Preserve the exact hull silhouette, proportions, turbine placement, armor arrangement, and weapon locations.
- Maintain the same fixed side-view camera angle, scale, orientation, and lighting direction.
- Keep damage cumulative; destroyed components never return intact.
- Leave damaged component remains at their original mounting points.
- Maintain realistic dark navy titanium, weathered bronze accents, and cyan energy lighting.
- Export four separate transparent PNGs with identical canvas dimensions and pivot coordinates.
- Do not include underwater scenery, bubbles, labels, or large explosions baked into the sprites.

---

## 1. DEEP PATROL: Fully Operational

**Health: 100–70%**

**Reference:** Original ABYSS concept art.

### Appearance

- Broad manta-shaped pressure hull completely intact.
- Both large outboard propulsion turbines operational, with steady cyan illumination.
- Left and right torpedo batteries protected and ready to fire.
- Drone hangars closed behind armored covers.
- Mine launchers and defensive systems intact.
- Central Pressure Core sealed beneath reinforced protective shutters.
- Armor plates, fins, command structure, and maneuvering thrusters undamaged.
- No visible battle damage, smoke, sparks, or exposed broken machinery.

### Visual characteristics

- Imposing, streamlined underwater fortress with a wide, recognizable silhouette.
- Subtle cyan energy strips and illuminated turbine interiors.
- Clean mechanical detail with normal operational weathering only.

**Visual goal:** Present ABYSS as a fully functional underwater war machine with strong torpedo defenses and protected critical systems.

---

## 2. HUNTER SWARM: Torpedo Systems Damaged, Drone Hangars Active

**Health: 70–35%**

### Changes from Deep Patrol

**Torpedo batteries damaged**

- Both torpedo battery housings show visible damage; at least one launcher is destroyed or disabled.
- Broken launch tubes, scorched armor, and damaged internal loading mechanisms remain visible.
- Damaged batteries stay at their original locations.
- Small localized fires or electrical sparks appear near affected launchers.

**Drone hangars activated**

- Armored hangar doors open, revealing docking racks and small hunter drones.
- Cyan or amber interior lights indicate active deployment systems.
- Hangars remain operational in this state.

**Turbines and hull**

- Turbines remain operational but show superficial impact damage.
- Moderate armor scratches, scorch marks, and displaced panels around weapon mounts.
- No significant change to the original hull silhouette.

**Pressure Core**

- Remains sealed behind protective shutters.
- Normal cyan energy illumination only.

### Visual goal

ABYSS has lost some torpedo capability and switches to hunter drones and environmental pressure tactics while keeping its core protected.

---

## 3. PRESSURE BREACH: Hangars Destroyed, Pressure Core Exposed

**Health: 35–0%**

### Changes from Hunter Swarm

**Torpedo batteries**

- Previously damaged batteries remain broken and disabled.
- Additional scorch marks and exposed launch mechanisms are visible.

**Drone hangars destroyed**

- Both hangars are visibly damaged or collapsed.
- Hangar doors are broken, docking racks twisted, and launch systems disabled.
- Empty racks or fragments of destroyed drones remain visible.
- No functional hangar doors or launch systems reappear.

**Propulsion turbines damaged**

- At least one turbine has a cracked outer housing or damaged rotor cover.
- Cyan turbine illumination becomes uneven or reduced.
- Turbines retain their original positions and recognizable shapes.
- Some propulsion remains functional for the final phase.

**Pressure Core exposed**

- Central armored shutters retract or break apart.
- The large circular cyan Pressure Core becomes clearly visible.
- Bright cyan energy illuminates nearby armor and internal machinery.
- Controlled electrical arcs or pressure-energy leaks emphasize instability.

**Hull damage**

- Heavy localized armor damage around hangars, turbine mounts, and core shutters.
- Exposed internal mechanisms, cracked plating, and limited localized fires.
- Main manta-like silhouette remains intact.

### Visual goal

ABYSS is critically damaged, its drone and torpedo systems disabled, and its exposed Pressure Core becomes the final weak point.

---

## 4. DESTROYED: Total Defeat

**Health: 0%**

### Changes from Pressure Breach

**Pressure Core**

- Core housing ruptured and visibly destroyed.
- Bright cyan energy glow extinguished or reduced to a faint residual flicker.
- Broken internal rings, damaged conduits, and exposed mechanical parts remain visible.

**Torpedo batteries and drone hangars**

- All torpedo batteries remain destroyed and inactive.
- Drone hangars remain broken and unable to deploy drones.
- Defensive weapon systems visibly disabled.

**Propulsion turbines**

- Both turbines disabled, with fractured housings and damaged rotor assemblies.
- Active propulsion glow extinguished.
- Turbine nacelles remain attached enough to preserve the original silhouette.

**Hull and structure**

- Severe structural damage concentrated around the core and weapon systems.
- Torn armor plates, cracked fins, exposed support frames, and internal machinery.
- Small residual fires, smoke, and sparks may be present without obscuring the model.
- Main manta-shaped hull remains recognizable as ABYSS.

**Overall appearance**

- An inert, heavily damaged underwater fortress.
- No active torpedo launches, drone deployment, or pressure-energy effects.
- Avoid a giant explosion or complete disintegration within the static sprite.

### Visual goal

Show catastrophic core failure and total defeat while keeping ABYSS's unique underwater fortress identity recognizable.

---

## Visual Progression Summary

| Component | Deep Patrol | Hunter Swarm | Pressure Breach | Destroyed |
|---|---|---|---|---|
| Hull armor | Intact | Moderate damage | Heavy damage | Severe damage |
| Torpedo batteries | Operational | Damaged / disabled | Destroyed | Destroyed |
| Drone hangars | Closed | Open, operational | Destroyed | Destroyed |
| Propulsion turbines | Operational | Operational, lightly damaged | Partially damaged | Disabled |
| Pressure Core | Protected | Protected | Exposed, glowing | Ruptured, inactive |
| Defensive systems | Operational | Active | Mostly disabled | Disabled |
| Fires | None | Small | Moderate | Residual / localized |
| Smoke | None | Minimal | Moderate | Heavy |
| Energy effects | Normal cyan | Active hangar lights | Intense cyan core | Mostly extinguished |
| Structural integrity | 100% | High | Compromised | Critical |

---

## Additional Recommendations

### 1. Preserve the original silhouette

Even in the Destroyed state, ABYSS should be identifiable by its broad manta-like hull, twin outboard turbines, and central Pressure Core housing.

Avoid:

- Moving or replacing turbine nacelles.
- Changing the overall wing or hull shape.
- Relocating torpedo bays, hangars, or core.
- Changing the camera angle or apparent scale.
- Removing so much armor that the original design becomes unrecognizable.
- Introducing major new structures in later states.

### 2. Make damage cumulative

**Deep Patrol → Damaged Torpedo Batteries / Active Hangars → Destroyed Hangars / Exposed Core → Destroyed Core**

Every state must retain the damage from the preceding state. Components should never appear repaired between phases.

### 3. Separate dynamic effects from sprites

Keep static sprites relatively clean and add the following through the game engine:

- Bubbles and underwater particles.
- Electrical sparks and energy leaks.
- Torpedo trails and mine launches.
- Drone deployment effects.
- Pressure Core pulses and Pressure Surge.
- Smoke, debris, and explosions during transitions.

This improves readability, reuse, and performance, particularly for future mobile support.

### 4. Sprite Export Requirements

| Property | Requirement |
|---|---|
| Format | PNG RGBA |
| Background | Fully transparent |
| Resolution | 2048 × 512 minimum target |
| Camera | Fixed side view |
| Orientation | Identical across all states |
| Scale | Identical |
| Pivot | Identical |
| Sprite count | 4 |
| Shadows | No external shadows |
| Labels | None |
| Geometry | Same original ABYSS |

**Important:** The resolution is a proposed target. Final export dimensions should reflect the boss's maximum displayed size and performance testing. All four images should derive from one master model or carefully edited master artwork.

---

**Recommendation:** Keep the original ABYSS concept as the untouched Deep Patrol reference, then derive Hunter Swarm, Pressure Breach, and Destroyed from that same master with cumulative damage and consistent geometry.
