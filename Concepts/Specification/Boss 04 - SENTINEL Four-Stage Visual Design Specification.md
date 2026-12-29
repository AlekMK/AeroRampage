# SENTINEL: Four-State Visual Design Specification

**Aero Rampage | Boss 04 | Orbital Frontier | Orbital Defense Platform**

> **Status:** Proposed visual specification. The final intact SENTINEL model must be approved as the master reference before producing damage variants. Do not implement until requested.

SENTINEL is a massive automated orbital defense platform, visually distinct from the flying battleship LEVIATHAN, the mining machine IRONCLAW, and the underwater fortress ABYSS. Its defining features are a circular central body, rotating defensive rings, articulated weapon pylons, and cyan energy systems.

## General Rules for All Four Images

- Use one approved SENTINEL master model for every state.
- Preserve central hub size, ring diameter, weapon mount positions, and overall silhouette.
- Maintain an identical fixed side-view camera, scale, orientation, lighting direction, canvas, and pivot.
- Show cumulative damage; previously destroyed parts never return intact.
- Keep wrecked ring segments and weapon mounts near their original positions when possible.
- Use white ceramic armor, dark titanium, and cyan energy lighting consistently.
- Export separate transparent PNGs without scenery, labels, or baked-in large explosions.

---

## 1. ORBITAL GUARD: Fully Operational

**Health: 100–70%**

### Appearance

- Central armored command hub completely intact.
- All rotating defensive rings aligned and operational.
- Multiple energy cannons and laser-barrier emitters undamaged.
- Interceptor drone launch ports closed and protected.
- Central energy core sealed beneath reinforced shutters.
- Cyan illumination distributed evenly around rings and weapon mounts.
- No battle damage, exposed wiring, smoke, or sparks.

### Visual Characteristics

- Precise geometric construction, clean armor, and a symmetrical defensive silhouette.
- Mechanical ring supports and weapon pylons clearly readable from the gameplay camera.

**Visual goal:** Establish SENTINEL as a precise, fully functional orbital defense system.

---

## 2. DEFENSE BREACH: Cannons Destroyed, Drones Deployed

**Health: 70–35%**

### Changes from Orbital Guard

**Energy cannons damaged**

- Several outer cannon mounts are destroyed or disabled.
- Broken barrels and scorched housings remain at the original mounts.
- Exposed mechanical pivots, wiring, and small localized sparks show lost firepower.

**Interceptor drone ports activated**

- Armored bay doors open to reveal launch rails and compact interceptor drones.
- Cyan bay lights become brighter; launch systems remain operational.

**Defensive rings and barriers**

- Minor damage appears on outer ring armor and selected barrier emitters.
- Rings retain their original diameter, alignment, and recognizable geometry.

**Core**

- Remains sealed and protected.

**Visual goal:** Show SENTINEL losing direct cannon firepower and shifting toward drones and defensive barriers.

---

## 3. SOLAR LANCE: Rings Disabled, Core Exposed

**Health: 35–0%**

### Changes from Defense Breach

**Cannons**

- Previously destroyed cannon mounts remain broken and inactive.

**Drone ports destroyed**

- Launch bays are collapsed or heavily damaged, with bent rails and broken doors.
- No operational drone launchers remain visible.

**Rotating rings and barrier emitters**

- Several ring sections show fractured armor, damaged bearings, and disabled emitters.
- Ring segments may be offset slightly but must not change the platform's overall dimensions.
- Barrier lighting becomes intermittent or extinguished.

**Central energy core exposed**

- Protective shutters retract or break apart to reveal a bright cyan-white core.
- Nearby armor reflects intense light from the charging **Solar Lance**.
- Limited energy arcs and exposed conduits communicate instability.

**Hull**

- Heavy localized damage around ring supports, weapon pylons, and core shutters.

**Visual goal:** SENTINEL is critically damaged but can still fire its powerful Solar Lance from the exposed central system.

---

## 4. DESTROYED: Orbital Shutdown

**Health: 0%**

### Changes from Solar Lance

**Central core**

- Core housing ruptured, with its bright cyan-white glow extinguished.
- Internal rings and energy conduits visibly broken.

**Defensive rings**

- Rotating mechanisms stopped, with damaged segments and fractured supports.
- Keep enough ring structure to preserve SENTINEL's distinctive circular silhouette.

**Weapons and drone ports**

- All cannon mounts, launch bays, and barrier emitters remain disabled.
- No active laser or shield illumination.

**Main structure**

- Severe but localized structural damage around the core and support joints.
- Torn armor, exposed framework, and limited residual sparks or smoke.
- The platform remains recognizable as the same SENTINEL model.

**Visual goal:** Show total shutdown and structural failure without turning the boss into an unrecognizable debris cloud.

---

## Visual Progression Summary

| Component | Orbital Guard | Defense Breach | Solar Lance | Destroyed |
|---|---|---|---|---|
| Energy cannons | Operational | Destroyed / disabled | Destroyed | Destroyed |
| Drone ports | Closed | Open, operational | Destroyed | Destroyed |
| Defensive rings | Intact, rotating | Lightly damaged | Partially disabled | Broken, stopped |
| Barrier emitters | Operational | Damaged | Mostly disabled | Disabled |
| Central core | Protected | Protected | Exposed, intense cyan-white | Ruptured, dark |
| Hull armor | Intact | Moderate damage | Heavy damage | Severe damage |
| Energy effects | Stable cyan | Active bay lights | Intense core glow | Mostly extinguished |
| Structural integrity | 100% | High | Compromised | Critical |

---

## Additional Recommendations

### 1. Preserve the Original Silhouette

- Keep the circular hub, ring diameters, and weapon locations fixed.
- Do not add new structures, alter the camera, or replace the boss with a different platform.
- Damaged rings should remain identifiable even when no longer operational.

### 2. Make Damage Cumulative

**Orbital Guard → Destroyed Cannons / Active Drone Ports → Destroyed Ports and Rings / Exposed Core → Destroyed Core**

Never restore a damaged cannon, ring segment, or drone port in a later state.

### 3. Separate Dynamic Effects from Sprites

Use the game engine for rotating rings, drone deployment, laser beams, electrical arcs, sparks, debris, and transition explosions. Keep the four static state sprites visually clean.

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
| Geometry | Same approved SENTINEL master |

**Important:** The target resolution is provisional. Ring geometry may require a taller canvas; preserve proportions rather than stretching the model. Test maximum display size and mobile performance.

---

**Recommendation:** Finalize the intact Orbital Guard master model first, then derive all other states from it with cumulative destruction and consistent geometry.
