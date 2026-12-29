# OVERLORD: Four-Stage Visual Design Specification

**Aero Rampage | Boss 05 | Enemy Homeworld | Planetary Command Fortress**

> **Status:** Proposed visual specification. The final intact OVERLORD model must be approved as the master reference before producing damage variants. Do not implement until requested.

OVERLORD is a gigantic alien-inspired mechanical command fortress, distinct from the other four bosses. Its defining elements are a layered dark-metal hull, violet energy veins, articulated outer weapon platforms, and an enormous central command core.

## General Rules for All Four Images

- Use one approved OVERLORD master model for all four states.
- Preserve the exact hull silhouette, armor layers, articulated platform mounts, and core location.
- Maintain identical side-view camera angle, scale, orientation, lighting direction, canvas, and pivot.
- Damage must accumulate across phases without restoring destroyed components.
- Keep destroyed parts identifiable at their original attachment points.
- Maintain dark metallic materials, violet energy accents, and realistic mechanical detail.
- Export four transparent PNGs with no background, labels, or large baked-in explosions.

---

## 1. DOMINION: Fully Operational

**Health: 100–70%**

### Appearance

- Layered command fortress hull completely intact.
- All articulated weapon platforms deployed and operational.
- Elite enemy deployment hangars closed behind protective armor.
- Energy conduit network glows steadily violet.
- Central command core fully sealed beneath reinforced armor shutters.
- Mechanical arms, armor segments, and external structures undamaged.
- No battle damage, smoke, sparks, or exposed broken systems.

### Visual Characteristics

- Massive, imposing alien-industrial silhouette with asymmetrical detail but coherent structure.
- Violet illumination traces the fortress's internal energy network.

**Visual goal:** Present OVERLORD as an overwhelming planetary command machine at full strength.

---

## 2. SUPREMACY: Weapon Platforms Destroyed, Elite Hangars Active

**Health: 70–35%**

### Changes from Dominion

**Weapon platforms damaged**

- Several external turrets and articulated weapon mounts are destroyed or disabled.
- Broken emitters, damaged mechanical arms, and scorched armor remain in place.
- Exposed joints and internal cabling indicate loss of weapon functionality.

**Elite hangars activated**

- Armored hangar shutters open to reveal launch bays and elite enemy deployment racks.
- Violet interior illumination intensifies around active hangars.
- Hangars remain operational in this state.

**Hull and conduits**

- Moderate damage appears around destroyed weapon platforms.
- Some energy veins flicker, while the main conduit network remains functional.

**Central core**

- Remains sealed and protected.

**Visual goal:** OVERLORD loses some direct firepower and responds by deploying elite defenders and manipulating its environment.

---

## 3. OMEGA AWAKENING: Hangars Destroyed, Core Exposed

**Health: 35–0%**

### Changes from Supremacy

**Weapon platforms**

- Previously destroyed mounts remain broken and disabled.
- Additional damage appears around remaining articulation joints.

**Elite hangars destroyed**

- Launch bays are collapsed or ruptured, with twisted racks and broken armor shutters.
- No functional elite deployment ports remain.

**Energy conduits**

- Multiple violet conduits are ruptured, exposing internal energy channels.
- Broken connections flicker or discharge intermittently.

**Central command core exposed**

- Heavy core shutters retract or break apart.
- A large violet-white energy core becomes the primary visible weak point.
- Intense illumination spreads across nearby armor as **Omega Pulse** charges.
- Core housing, support rings, and conduits remain in their original locations.

**Hull**

- Heavy localized armor damage and exposed internal machinery.
- Preserve the original fortress outline despite the accumulated destruction.

**Visual goal:** OVERLORD is critically damaged, its external defenses are failing, and its exposed core powers the final Omega Pulse attack.

---

## 4. DESTROYED: Command Collapse

**Health: 0%**

### Changes from Omega Awakening

**Central command core**

- Core housing ruptured and the violet-white glow extinguished.
- Broken energy rings and damaged conduits remain visible.

**Weapon platforms and hangars**

- All previously destroyed weapons and elite hangars remain disabled.
- Articulated arms sag or fracture while retaining recognizable mounting positions.

**Energy network**

- Violet conduits are dark, broken, or faintly flickering.
- No active Omega Pulse charging effects remain.

**Main hull**

- Severe structural damage around the core and outer platform supports.
- Torn armor, exposed mechanical framework, and limited residual fires or sparks.
- Preserve enough of the layered hull and articulated silhouette to identify OVERLORD immediately.

**Visual goal:** Show the final defeat of the planetary command fortress without losing the identity of the original boss design.

---

## Visual Progression Summary

| Component | Dominion | Supremacy | Omega Awakening | Destroyed |
|---|---|---|---|---|
| Weapon platforms | Operational | Damaged / disabled | Destroyed | Destroyed |
| Elite hangars | Closed | Open, operational | Destroyed | Destroyed |
| Energy conduits | Stable violet | Partially damaged | Ruptured, unstable | Mostly dark |
| Central core | Protected | Protected | Exposed, intense violet-white | Ruptured, inactive |
| Articulated supports | Intact | Damaged | Heavily damaged | Broken / sagging |
| Hull armor | Intact | Moderate damage | Heavy damage | Severe damage |
| Energy effects | Normal violet | Active hangar lights | Intense core glow | Mostly extinguished |
| Structural integrity | 100% | High | Compromised | Critical |

---

## Additional Recommendations

### 1. Preserve the Original Silhouette

- Keep the layered fortress hull, platform attachment points, and central core fixed.
- Do not change the camera or invent new structures in later states.
- Maintain recognizable asymmetrical mechanical detail without changing the underlying model.

### 2. Make Damage Cumulative

**Dominion → Destroyed Weapon Platforms / Active Elite Hangars → Destroyed Hangars / Exposed Core → Destroyed Core**

Previously destroyed structures never reappear intact in later states.

### 3. Separate Dynamic Effects from Sprites

Use the game engine for elite enemy deployment, environmental changes, Omega Pulse, energy arcs, smoke, debris, and explosions. Keep the static state sprites relatively clean.

### 4. Sprite Export Requirements

| Property | Requirement |
|---|---|
| Format | PNG RGBA |
| Background | Fully transparent |
| Resolution | 2048 × 512 proposed target; adjust to actual aspect ratio |
| Camera | Fixed side view |
| Orientation and scale | Identical across states |
| Canvas and pivot | Identical across states |
| Sprite count | 4 |
| Shadows | No external shadows |
| Labels | None |
| Geometry | Same approved OVERLORD master |

**Important:** Resolution is a proposed target. The fortress may require a taller canvas; maintain its actual proportions and test performance at the intended gameplay scale.

---

**Recommendation:** Approve the intact Dominion master model before creating the other three states, then derive each progressively damaged variant from the same geometry.
