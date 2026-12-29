# LEVIATHAN: Four-Stage Visual Design Specification

Each state should clearly communicate the boss's remaining capabilities, increasing damage, and approaching defeat.

## General Rules for All Four Images

- Preserve the exact hull shape, proportions, armor layout, and engine positions.
- Maintain an identical side-view camera angle, scale, and orientation.
- Preserve damage from previous phases.
- Keep destroyed components in their original locations as damaged remains.
- Export each state as a separate transparent PNG.
- Maintain identical dimensions and pivot coordinates.

---

## 1. ASSAULT: Fully Operational

**Health: 100–70%**

### Appearance

- All armor panels intact.
- All rotating gun turrets operational.
- Missile launchers concealed behind armored covers.
- Central reactor protected by reinforced armor.
- All six propulsion engines operational.
- Red energy lights functioning normally.
- No visible battle damage.

---

## 2. SIEGE: Weapons Damaged

**Health: 70–35%**

### Changes from Assault

**Destroyed turrets**

- Several upper gun turrets are destroyed.
- Gun barrels are broken or missing.
- Turret housings remain attached to the hull.
- Exposed mechanical interiors and damaged mounting points.
- Small fires and occasional electrical sparks around destroyed turrets.

**Missile systems activated**

- Armored missile bay covers open.
- Multiple missile launchers become visible.
- Red illumination inside missile compartments.
- Some missiles visible inside their launch tubes.

**Hull damage**

- Moderate armor damage around turret positions.
- Scorch marks and scratches.
- A few displaced armor panels.
- Small areas of exposed internal machinery.

**Reactor**

- Remains protected.
- No significant changes to its appearance.

**Engines**

- All engines remain operational.

### Visual goal

LEVIATHAN has suffered significant damage but remains dangerous, switching from turret-based attacks to missile barrages.

---

## 3. OVERLOAD: Reactor Exposed

**Health: 35–0%**

### Changes from Siege

**Turrets**

- Previously destroyed turrets remain destroyed.
- Their damaged housings remain visible.
- Additional scorch marks around weapon mounts.

**Missile systems destroyed**

- Missile launchers are heavily damaged.
- Several missile bay covers are broken or missing.
- Missile racks are destroyed or partially collapsed.
- Empty launch tubes and exposed internal structures remain visible.
- Small fires inside damaged missile compartments.

**Central reactor exposed**

- Protective reactor armor retracts or breaks apart.
- Large circular red energy reactor becomes visible.
- Reactor glows intensely.
- Bright red energy pulses illuminate nearby armor.
- Electrical discharges appear around the reactor housing.

**Hull damage**

- More extensive armor damage.
- Exposed internal mechanical structures.
- Additional scorch marks and localized fires.
- Some broken armor plating.

**Engines**

- Some engines show signs of damage.
- Engine glow becomes less stable.
- Main propulsion remains operational.

### Visual goal

LEVIATHAN is severely damaged and fighting desperately, with its exposed reactor becoming the primary target.

---

## 4. DESTROYED: Total Defeat

**Health: 0%**

### Changes from Overload

**Central reactor**

- Reactor is destroyed.
- Circular reactor housing is ruptured.
- Bright internal energy glow is extinguished.
- Broken reactor components remain visible.
- Smoke and residual sparks emerge from the damaged housing.

**Hull**

- Severe structural damage.
- Large sections of armor torn open.
- Exposed internal machinery.
- Broken structural supports.
- Multiple fires across the ship.
- Visible damage concentrated around the reactor.

**Weapon systems**

- All turrets remain destroyed.
- Missile bays remain destroyed.
- Weapon systems completely disabled.

**Engines**

- Propulsion engines disabled.
- Engine exhaust extinguished.
- Damaged engine housings and exposed mechanical components.

**Overall appearance**

- Heavily damaged but still recognizable as LEVIATHAN.
- Original silhouette mostly preserved.
- No massive explosion obscuring the ship.
- Small residual fires, smoke, and occasional sparks.

### Visual goal

Show a defeated airborne fortress that has suffered catastrophic internal damage while remaining visually recognizable.

---

## Visual Progression Summary

| Component | Assault | Siege | Overload | Destroyed |
|---|---|---|---|---|
| Hull armor | Intact | Moderate damage | Heavy damage | Severe damage |
| Gun turrets | Operational | Destroyed | Destroyed | Destroyed |
| Missile bays | Closed | Open, operational | Destroyed | Destroyed |
| Central reactor | Protected | Protected | Exposed, glowing | Destroyed |
| Engines | Operational | Operational | Partially damaged | Disabled |
| Fires | None | Small | Moderate | Extensive |
| Smoke | None | Minimal | Moderate | Heavy |
| Energy effects | Normal | Normal | Intense red | Mostly extinguished |
| Structural integrity | 100% | High | Compromised | Critical |

---

### Sprite Export Requirements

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
| Geometry | Same original LEVIATHAN |

**Important:** The resolution is a proposed export target. Actual sprite resolution should be chosen based on the boss's maximum displayed size and performance testing.
