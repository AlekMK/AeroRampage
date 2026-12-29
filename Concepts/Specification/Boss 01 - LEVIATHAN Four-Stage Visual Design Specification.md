# LEVIATHAN: Four-Stage Visual Design Specification

For **Aero Rampage's LEVIATHAN**, treat the four images as progressive destruction states of the **exact same ship**, rather than four different designs.

Each state should clearly communicate the boss's remaining capabilities, increasing damage, and approaching defeat.

## General Rules for All Four Images

- Use the original LEVIATHAN concept as the definitive reference.
- Preserve the exact hull shape, proportions, armor layout, and engine positions.
- Maintain an identical side-view camera angle, scale, and orientation.
- Preserve damage from previous phases.
- Only change components affected by the current battle phase.
- Keep destroyed components in their original locations as damaged remains.
- Use consistent lighting and realistic metallic materials.
- Export each state as a separate transparent PNG.
- Maintain identical dimensions and pivot coordinates.

---

## 1. ASSAULT: Fully Operational

**Health: 100–70%**

**Reference:** Original LEVIATHAN concept art.

### Appearance

- All armor panels intact.
- All rotating gun turrets operational.
- Missile launchers concealed behind armored covers.
- Central reactor protected by reinforced armor.
- All six propulsion engines operational.
- Red energy lights functioning normally.
- No visible battle damage.

### Visual characteristics

- Clean military appearance.
- Dark titanium and gunmetal armor.
- Subtle red energy illumination.
- No smoke, sparks, or exposed internal machinery.

**Visual goal:** Show LEVIATHAN at full strength, imposing and heavily armored.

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

## Additional Recommendations

### 1. Keep the original silhouette

Even in the Destroyed state, LEVIATHAN should remain recognizable.

Avoid:

- Completely removing large sections of the ship.
- Changing the overall shape.
- Moving engines or turrets.
- Changing the camera angle.
- Adding new structures that weren't present originally.

### 2. Damage should be cumulative

Each image must preserve the previous state's damage.

For example:

**Assault → Destroyed Turrets → Destroyed Missile Bays → Destroyed Reactor**

The ship should never appear to repair itself between phases.

### 3. Separate destruction effects from sprites

For better gameplay performance, keep the four sprites relatively clean.

Use the game engine to add:

- Smoke particles.
- Electrical sparks.
- Small flames.
- Reactor energy pulses.
- Explosions during transitions.

This avoids permanently embedding effects into the artwork and makes the same sprites more reusable.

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
| Geometry | Same original LEVIATHAN |

**Important:** The resolution is a proposed export target. Actual sprite resolution should be chosen based on the boss's maximum displayed size and performance testing.

---

**Recommendation:** Use the original LEVIATHAN image as the untouched Assault state, then create the other three states by editing copies of that same master image to preserve the boss's visual identity.
