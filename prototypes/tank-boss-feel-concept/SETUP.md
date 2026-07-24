# tank-boss-feel — Setup & Run

**PROTOTYPE — NOT FOR PRODUCTION.** Throwaway feel validation. Do not refactor this
into `src/`. Tests one question: *is agile-arcade tank combat vs a single
telegraphed boss fun enough to retry?*

Target: **Unity 2022.3 LTS**, 2D project. Legacy Input Manager (no package setup).

---

## Run it (3 steps)

1. **Create a Unity project** (if you don't have a scratch one):
   - Unity Hub → New Project → **2D (Core)** template → Unity 2022.3 LTS.
   - Name it anything (e.g. `tank-feel-scratch`). Location doesn't matter.

2. **Drop in the script:**
   - Copy `TankBossFeelPrototype.cs` into the project's `Assets/` folder.

3. **Attach & play:**
   - Open the default scene (or any scene).
   - In the Hierarchy, create an **Empty GameObject** (right-click → Create Empty),
     name it `Prototype`.
   - Drag `TankBossFeelPrototype.cs` onto it (or Add Component → type the name).
   - **Press Play.**

That's it — the script builds the arena, tank, boss, beam, HUD, projectiles and
particles entirely in code. No manual scene setup, no assets, no prefabs.

## Controls

| Action | Input |
|---|---|
| Move | **WASD** (or arrow keys) |
| Aim | **Mouse** (tank rotates to face cursor) |
| Shoot | **Hold left mouse** |
| Restart | Automatic on wipe / win |

## What you're testing (the hypothesis)

> *If you drive an agile-arcade tank and fight one boss with one clearly-telegraphed
> beam attack, the moment-to-moment combat feels satisfying — true if you
> voluntarily retry 3+ times in 5 min and can hit + dodge within ~30s.*

The boss telegraphs a red line toward where you stood, holds it ~0.85s, then fires
a damaging beam along that line for ~0.35s. **Move off the line during the
telegraph.** Shoot it to drain its HP.

## Tweak the feel (this is the whole point)

Every number is exposed on the component in the Inspector (or edit the `TUNING`
region in the script). Start with these to shape feel:

- **`moveSpeed` / `accel`** — responsiveness. Higher accel = snappier stop/start.
- **`fireRate` / `projectileSpeed`** — how the cannon feels to fire.
- **`recoil`** — knockback on shoot (adds punch).
- **`shakeOnBossHit` / `shakeOnPlayerHit` / `shakeOnBeamFire`** — screen shake.
- **`hitStopDuration`** — the brief freeze when you hit the boss (juice).
- **`telegraphTime` / `beamActiveTime` / `attackCooldown`** — boss pacing/fairness.

## If something breaks

Paste the Unity console error here and I'll fix it — that's the normal Engine-path
iteration loop (2–4 rounds is expected). Common gotchas:
- **No Main Camera in scene:** the script finds `Camera.main`; the 2D template
  ships one. If missing, add one (it self-configures).
- **Pink/missing squares:** shouldn't happen (sprite is generated in code) — if it
  does, paste the console error.
- **Input does nothing:** confirm the project uses the **legacy Input Manager**
  (Project Settings → Player → Active Input Handling = **Input Manager (Old)** or
  **Both**). The 2D template defaults to this.

## What's deliberately NOT here (cut for focus)

Multiple weapons, multiple boss phases, menus, save, meta-progression, online,
real art, audio. The 2nd player (co-op) is an easy v2 add-on once 1P feel is good.
