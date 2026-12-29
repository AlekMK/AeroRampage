# IRONCLAW: Four-Stage Visual Design Specification

For **Aero Rampage's IRONCLAW**, create four progressively damaged images of **one identical industrial mining boss**, preserving its original dual-drill silhouette, central command structure, and mechanical proportions.

The images should communicate the transition from an operational mining assault platform to an exposed, defeated machine. These are static visual states, not animation frames.

## General Rules for All Four Images

- Use the original **IRONCLAW Boss 02 concept art** as the definitive design reference.
- Preserve the exact hull, drill-arm geometry, supports, armor arrangement, and component positions.
- Maintain the same fixed side-view camera angle, scale, orientation, and lighting direction.
- Damage must be cumulative: previously destroyed components never return intact.
- Leave destroyed components recognizable at their original mounting points.
- Keep realistic dark steel and industrial yellow materials, with orange energy lighting.
- Export four separate transparent PNGs with identical dimensions and pivot coordinates.
- Do not add backgrounds, labels, or large explosions that obscure the boss.

---

## 1. EXTRACTION: Fully Operational

**Health: 100–70%**

**Reference:** Original IRONCLAW concept art.

### Appearance

- Both enormous rotating drill arms fully intact and operational.
- Hydraulic joints, articulated supports, and mechanical claws undamaged.
- Left and right shield generators operational.
- Mining drone bays closed and protected by armor.
- Central command core sealed beneath reinforced armor.
- Industrial yellow and gunmetal plating intact, with normal weathering only.
- Mining lights and orange energy systems functioning normally.
- No battle damage, fires, or exposed broken machinery.

### Visual characteristics

- Heavy, intimidating industrial machine with a broad, recognizable silhouette.
- Visible mechanical detail, reinforced drill mounts, and operational warning lights.
- Minimal environmental effects embedded in the sprite.

**Visual goal:** Show IRONCLAW at full strength, emphasizing its massive twin drills and armored mining-platform identity.

---

## 2. DEPLOYMENT: Drills Damaged, Drone Bays Active

**Health: 70–35%**

### Changes from Extraction

**Drill arms damaged**

- Both drill assemblies show substantial combat damage; at least one drill head is visibly broken or disabled.
- Broken cutting teeth, scorched drill housings, and damaged hydraulic lines remain attached to the original arms.
- Drill mounting points stay in their original positions.
- Exposed mechanical interiors and small localized sparks communicate the loss of drill effectiveness.

**Drone systems activated**

- Left and right drone bay covers open.
- Visible compact mining drones or docking rails inside the bays.
- Orange illumination highlights the active deployment mechanisms.
- Bays remain operational in this state.

**Shield generators**

- Protective housings show damage, with at least one generator visibly disabled.
- Remaining shield hardware stays in its original location.

**Hull damage**

- Moderate impact marks, displaced armor panels, and exposed cables around damaged drill mounts.
- Small localized fires or heat glow, without obscuring the machine.

**Command core**

- Remains sealed and protected.

### Visual goal

IRONCLAW has lost much of its close-range drilling capability and now relies on mining drones and defensive systems.

---

## 3. CORE OVERLOAD: Drone Bays Destroyed, Core Exposed

**Health: 35–0%**

### Changes from Deployment

**Drill arms**

- Previously damaged drills remain broken and disabled.
- Additional scorch marks, fractured armor, and exposed hydraulics are visible.
- Large structural pieces remain attached to preserve the original silhouette.

**Drone bays destroyed**

- Both drone bays are heavily damaged or collapsed.
- Bay covers are broken, docking rails bent, and launch mechanisms disabled.
- Damaged drone fragments or empty deployment racks remain visible.
- No intact launch bays reappear.

**Shield generators**

- Both shield generators visibly disabled, with cracked casings and exposed internal hardware.

**Command core exposed**

- Central protective shutters retract or break open.
- Bright orange-red command core becomes the dominant visual weak point.
- Strong internal illumination reveals surrounding gears, cables, and armored supports.
- Limited electrical arcs and overheating details suggest an unstable machine.

**Hull and support damage**

- Heavy localized damage around the central housing and weapon mounts.
- More exposed internal mechanisms and small fires.
- Main frame remains recognizable and structurally coherent.

### Visual goal

IRONCLAW is badly damaged, with its mining weapons and drone systems disabled and its exposed command core becoming the final target.

---

## 4. DESTROYED: Total Defeat

**Health: 0%**

### Changes from Core Overload

**Command core**

- Core housing ruptured and visibly destroyed.
- Orange-red core illumination extinguished or reduced to a faint residual glow.
- Broken mechanical parts and cables remain around the central cavity.

**Drill arms**

- Both drills remain destroyed, with shattered cutting heads and damaged hydraulic assemblies.
- Arms may sag or rest at damaged angles, but their attachment points and recognizable shapes remain consistent.

**Drone bays and shields**

- Drone bays remain destroyed and unable to deploy drones.
- Shield generators remain broken and inactive.
- All weapon systems visibly disabled.

**Hull and machinery**

- Severe structural damage around the central core and both drill mounts.
- Torn armor, exposed machinery, broken supports, and scattered small debris.
- Multiple localized fires, smoke, and residual sparks, without hiding the original design.
- Main silhouette remains recognizable as IRONCLAW.

**Overall appearance**

- No active mining lasers, shields, drone launchers, or drill effects.
- A defeated, inert industrial war machine rather than a completely unrecognizable pile of wreckage.

### Visual goal

Show catastrophic internal failure while retaining IRONCLAW's distinctive dual-drill identity.

---

## Visual Progression Summary

| Component | Extraction | Deployment | Core Overload | Destroyed |
|---|---|---|---|---|
| Drill arms | Operational | Damaged / disabled | Destroyed | Destroyed |
| Drone bays | Closed | Open, operational | Destroyed | Destroyed |
| Shield generators | Operational | Damaged / partially disabled | Disabled | Destroyed |
| Command core | Protected | Protected | Exposed, glowing | Ruptured, inactive |
| Hull armor | Intact | Moderate damage | Heavy damage | Severe damage |
| Hydraulic systems | Operational | Damaged | Exposed / failing | Disabled |
| Fires | None | Small | Moderate | Extensive |
| Smoke | None | Minimal | Moderate | Heavy |
| Energy effects | Normal orange | Active drone systems | Intense orange-red core | Mostly extinguished |
| Structural integrity | 100% | High | Compromised | Critical |

---

## Additional Recommendations

### 1. Preserve the original design

Even when destroyed, IRONCLAW must remain identifiable from its broad industrial frame, twin drill arms, central command housing, and yellow armor panels.

Avoid:

- Replacing the drill arms with different weapons.
- Moving the command core or changing the boss's proportions.
- Changing the camera angle between states.
- Removing so much of the hull that the silhouette becomes unrecognizable.
- Inventing major new structures in later states.

### 2. Make damage cumulative

**Extraction → Damaged Drills / Active Drone Bays → Destroyed Drone Bays / Exposed Core → Destroyed Core**

Previously damaged parts remain damaged, and all changes build on the original model.

### 3. Separate dynamic effects from sprites

Keep the four static images relatively clean; use the game engine for:

- Sparks and smoke.
- Drill motion and debris.
- Drone launches.
- Core pulses and electrical arcs.
- Explosion effects during state transitions.

This improves readability and avoids permanently baking dynamic effects into the sprite artwork.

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
| Geometry | Same original IRONCLAW |

**Important:** Resolution is a proposed target, subject to maximum display size and performance testing. The final geometry should be established from a single master model or carefully edited master artwork.

---

**Recommendation:** Use the original IRONCLAW concept as the untouched Extraction reference, then derive the other three states from that same master, retaining consistent geometry and cumulative destruction.
