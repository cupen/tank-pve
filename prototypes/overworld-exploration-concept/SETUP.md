# overworld-exploration — Setup & Run

**PROTOTYPE — NOT FOR PRODUCTION.** Throwaway exploration validation. Do not refactor this
into `src/`. Tests one question: *is driving a tank around a bounded open-zone overworld
with visible off-path POIs intrinsically curiosity-driven + rewarding (Pillar 5)?*

Target: **Unity 2022.3 LTS**, 2D project. Legacy Input Manager (no package setup).

---

## Run it (3 steps)

1. **Use your existing scratch Unity project** (the one from `tank-boss-feel`), or create a
   new **2D (Core)** project in Unity Hub → Unity 2022.3 LTS.

2. **Drop in the script:**
   - Copy `OverworldExplorationPrototype.cs` into the project's `Assets/` folder.

3. **Attach & play:**
   - Open the default scene.
   - In the Hierarchy, create an **Empty GameObject** (right-click → Create Empty),
     name it `Prototype`.
   - Drag `OverworldExplorationPrototype.cs` onto it (or Add Component → type the name).
   - **Press Play.**

The script builds the world, tank, POIs, beacons, dungeon entrance entirely in code.
No manual scene setup, no assets, no prefabs.

## Controls

**P1 (green)** — left side of keyboard + mouse:
| Action | Input |
|---|---|
| Move | **WASD** |
| Aim | **Mouse** |
| Shoot | **Hold left mouse** |
| Shield | **Right-click** |

**P2 (cyan) — INDEPENDENT instance** — right side of keyboard:
| Action | Input |
|---|---|
| Move | **Arrow keys** |
| Aim | Move direction (aim-follows-move, FC mode) |
| Shoot | **Right-Shift** |
| Shield | **Right-Ctrl** |

## What you're testing (the hypothesis)

> *If TWO players drive independent tanks across a big open-zone overworld — shooting
> roaming patrols, dodging obstacles, detouring to POIs, journeying together toward the
> distant dungeon — the co-op "travel-and-fight" feel is satisfying — true if players
> voluntarily play 2+ minutes, form emergent crossfire / division-of-labor, and report
> the drive-shoot-travel-together feel is fun. (Solo: control P1 only — P2 idles at spawn.)*

**The setup:** big map (200×120), ~80 obstacles, ~18 enemy patrols (chase nearest tank +
shoot back). Two INDEPENDENT tanks: P1 (WASD+mouse+LMB/RMB) + P2 (arrows+RShift/RCtrl,
aim-follows-move). 3s badass opening. 6 POIs (yellow/blue = +HP, shared heal). Minimap
(top-right) shows both tanks + POIs + enemies + dungeon. HP 0 → 2s down → revive at 1 HP
(no permadeath); both downed simultaneously = run ends. Either tank reaching the dungeon = win.

## What each POI does

Each POI gives +1 scrap (counter) when driven over — a light mechanical reward for the
detour. The hypothesis asks whether that reward + curiosity is enough to make detours
feel worth it.

| Color | POI |
|---|---|
| yellow | Resource |
| purple | Event |
| blue | Camp |
| orange | Cache |
| red | Dungeon entrance (the GOAL) |

## Tweak

`moveSpeed` / `accel` are the validated tank-feel values (9 / 60) — **don't change these**
(feel is a known-good from `tank-boss-feel`; we're testing exploration on top). Tweak
`worldHalfX/Y`, `camOrtho`, POI positions (in the script's `AddPOI` calls), or
`sessionMaxTime` to reshape the exploration space.

## If something breaks

Paste the Unity console error here and I'll fix it — normal Engine-path iteration (2–4
rounds is expected). Common gotchas:
- **No Main Camera in scene:** the script finds `Camera.main`; the 2D template ships one.
  If missing, it creates one.
- **Input does nothing:** confirm Active Input Handling = **Input Manager (Old)** or **Both**
  (Project Settings → Player). The 2D template defaults to this.

## What's deliberately NOT here (cut for focus)

Boss fight, dungeon interior, multiple regions, menus, save, real art/audio. Combat +
2P local co-op ARE here now (world-enemy patrols + an independent P2 tank — the concept's
#16 World Enemies + the co-op core, previously unvalidated). The boss stays out
(validated separately in `tank-boss-feel`). No adjacency-revive yet (downed = 2s auto-revive).

## Playtest tip

Play it like a stranger would: don't read the hypothesis first, just drive. Try to notice
the **moment** you decide to detour (or not) and what you felt. The debrief will ask:
did detours feel worth it, or like filler?
