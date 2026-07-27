# Arena

> **Status**: Designed (pending review — run `/design-review design/gdd/arena.md` in a fresh session)
> **Author**: cupen + Claude (design-system skill)
> **Last Updated**: 2026-07-22
> **Implements Pillar**: Pillar 2 (公平可学 / Fair, learnable telegraphs — the arena edge is combat-relevant and must be readable); stage for Pillar 1 (合作即核心 — two tanks, one screen)

## Overview

The Arena is the game's single bounded stage: a square play space of half-extent **16 world units** (32×32) that owns the spatial contract every other system enforces against. It has four responsibilities: **bounds** — the playable limits that player tanks and the boss cannot exit (position clamps flush with the wall; no bounce, no damage); **spawn points** — the fixed locations where players and the boss enter at run start and on every retry; **despawn margin** — the region just past the walls (+4 units) where projectiles die, so boss patterns end at the arena's edge rather than on a timer; and **spatial anchors** — the reference points (center, walls, corners) that the fit-camera frames against and boss attack patterns are authored against.

Players interact with the Arena passively but constantly: it is why "don't get cornered" is a core-loop skill, and its prototype-validated size (grown from 9→16 when 9 felt cramped) is what makes dodging tense-but-fair. Without it the core loop collapses — infinite space makes every boss pattern trivially out-runnable, killing Pillar 3's mastery — and the camera, spawns, and bullet lifetimes would each invent their own private geometry. The Arena is the single source of spatial truth for the whole game.

## Player Fantasy

**"One room, nowhere to hide — and you know every inch of it."** The player never thinks about the Arena as a system; they feel it as *pressure and permission*. Permission: 32 units of validated dodging room — enough that a well-read telegraph always has an escape line, so every death is owned. Pressure: the boss's patterns herd, and the player who stops watching their *position* feels the wall loom — not as a surprise, but as a debt they ran up themselves, dodge by dodge. That is Pillar 2 applied to space: the wall is always where you last saw it, readable at a glance, and getting cornered is a fair loss, never a cheap one. Over a session the room stops being a box and becomes a *known* space — players develop home positions, escape lanes, and corner-avoidance habits without being told. The Arena's fantasy is the quiet confidence of fighting in a room you have memorized, against a boss who is trying to take that room away from you.

## Detailed Design

### Core Rules

1. **Geometry.** A square centered at world origin (0, 0), half-extent **H = 16** world units (playable region: x, y ∈ [−16, +16]). Flat open floor — **no obstacles, no hazards, no cover**: the boss is the level (concept content volume: "1 arena"; anti-pillar: no level design).
2. **Bounds enforcement (edge-flush, per 2026-07-22 decision).** Player tanks and the boss cannot exit the playable region. Each frame, every bounded entity's center is clamped to ±(H − r) on both axes, where r is the entity's body radius (owned by Tank Locomotion / Boss AI; provisional player default r = 0.5 until Tank Locomotion confirms). Contact reads as *touching* the wall: **no bounce, no damage, no slowdown** — movement stops only along the blocked axis; the tangential component is unaffected, so **sliding along walls works** and feels clean.
3. **Spawn points (per 2026-07-22 decision).** P1 **(−4, −12)** · P2 **(+4, −12)** · Boss **(0, +8)**. All entities are placed simultaneously at run start and on every retry (Run Manager triggers placement). Players spawn 8 units apart (≥ 2 tank widths — no overlap); the boss spawns 20 units from each player — the opening reaction window before its first telegraph.
4. **Projectile despawn (per 2026-07-22 decision).** Any projectile (player or boss) despawns when **|x| > H + M or |y| > H + M**, M = 4 (strictly greater than ±20). Boss patterns end by leaving the room, never by timer — the validated spiral-expansion behavior depends on this.
5. **Spatial anchors.** Named reference points for pattern authoring, camera, and HUD: `Center` (0,0) · wall midpoints `N` (0,+16), `S` (0,−16), `E` (+16,0), `W` (−16,0) · corners `NE` (+16,+16), `NW`, `SE`, `SW` · HUD boss-bar anchor (0, **+16.6**) (prototype-validated placement, north wall).
6. **Corner pressure is intended.** Corners are the highest-pressure zones by geometry (two blocked axes). Boss patterns may herd players toward corners; escape is the players' positioning responsibility ("don't get cornered" — core loop language). Not a bug — the skill.

### States and Transitions

The Arena is **stateless within a run** — static geometry, no behavior states. Lifecycle (owned by Run Manager):

| State | Meaning | Entered by | Exited by |
|---|---|---|---|
| `Unloaded` | Not in memory | App launch, run teardown | Run setup → `Active` |
| `Active` | Geometry + anchors queryable; entities clamped | Run setup | Run teardown → `Unloaded` |

Retry does **not** reload the Arena — only entity positions reset to spawn points. Arena data is immutable between runs in MVP (one arena).

### Interactions with Other Systems

**Upstream:** none (foundation system).

**Downstream contract:**

| Consumer | Receives | Delivery | Timing |
|---|---|---|---|
| Tank Locomotion | Bounds clamp: `ClampToBounds(pos, radius) → clampedPos` (or equivalent bounds data) | Per entity per frame | Post-movement, pre-render |
| Boss AI | Spawn anchor (0, +8); clamp; named anchors for pattern authoring | Data + same clamp | Per frame / pattern authoring |
| Combat & Projectiles | Despawn test: `OutsideDespawn(pos) → bool` (threshold ±(H+M)) | Per projectile per frame | Per frame |
| Dynamic Fit Camera | Half-extent H (camera owns the math that keeps its frame inside the walls; Arena supplies H) | Data read | Per frame |
| Run Manager | Spawn points (P1/P2/Boss); entity placement at run start/retry | Data + placement call | Run transitions |
| HUD | Boss-bar anchor (0, +16.6) | Data read | Once per run setup |

Contract guarantees: (1) geometry is immutable during a run; (2) the clamp is idempotent and deterministic — same input, same output, no history; (3) all coordinates are world-space and origin-centered — no per-scene offsets.

## Formulas

### F1 — clamp_to_bounds

The `clamp_to_bounds` formula is defined as:

`clampedPos = (clamp(x, −(H − r), H − r), clamp(y, −(H − r), H − r))`

**Variables:**

| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| Entity position | `pos = (x, y)` | Vector2 (world u) | finite | Entity center this frame, post-movement, pre-clamp |
| Arena half-extent | `H` | float (world u) | **16** (fixed, MVP) | Half of the 32-unit square side |
| Body radius | `r` | float (world u) | 0 < r < H; player **0.5** (provisional — Tank Locomotion owns); boss ~2.0 (Boss AI owns, TBD) | Entity body radius, constant per entity during a run |
| Clamped position | `clampedPos` | Vector2 (world u) | x, y ∈ [−(H−r), +(H−r)] | Legal entity center position |

**Output range:** both components in the closed interval [−(H−r), +(H−r)]. Idempotent: `clamp(clamp(p)) = clamp(p)`. Stateless, deterministic — no history.
**Guards:** precondition **0 < r < H** — enforced at content validation with a debug assert; no runtime silent repair (silent repair would desync visuals from collision). r ≤ 0 lets entities exit the room; r ≥ H collapses/inverts the legal interval.
**Example:** player r=0.5 → legal range ±15.5; post-movement pos (17.2, −20.4) → clampedPos (15.5, −15.5). Boss r=2.0 → ±14.0; pos (15.0, −8.0) → (14.0, −8.0).

**Normative — velocity ownership:** the clamp maps **position only**; velocity is owned solely by Tank Locomotion's movement model. The wall never changes tangential speed — diagonal input (0.707, 0.707) at the east wall slides at the input's tangential component (~6.36 u/s), with no slide-boost. Walls must never be advantageous (corner pressure is the intended risk gradient, Rule 6), and speed must remain a pure function of input so deaths stay owned (Pillar 3).

**Evaluation order:** runs post-movement, pre-render, per bounded entity per frame.

### F2 — outside_despawn

The `outside_despawn` formula is defined as:

`despawn = (|x| > H + M) OR (|y| > H + M)`

**Variables:**

| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| Projectile position | `pos = (x, y)` | Vector2 (world u) | finite | Projectile center this frame, post-movement |
| Arena half-extent | `H` | float (world u) | **16** | As F1 |
| Despawn margin | `M` | float (world u) | M ≥ 0, default **4** | Death-zone depth past the walls; must exceed the largest projectile visual radius so despawn never clips a visible sprite |
| Despawn flag | `despawn` | bool | {false, true} | true → Combat removes the projectile this frame |

**Output range:** boolean. Effective threshold **±20, strict >** — a projectile at exactly |coord| = 20.0 is alive that frame (closed alive-set, symmetric with F1's legal boundary). Tunneling is impossible by construction: the kill region is an unbounded exterior — speed changes *where* a projectile dies, never *whether*. Curving bullets that turn back inward before crossing legitimately stay in play — that is the designed "patterns end by leaving the room" behavior.
**Guards:** M ≥ 0 (M < 0 would kill visible projectiles inside the arena — content error, caught at validation). Finite positions guaranteed by spawn validation.
**Example:** (20.3, 5.1) → despawn. (19.9, −20.0) → alive (not strictly > 20). An accelerating spiral bullet sampled 19.6 → 20.0 → 20.5 dies on the third sample, ~4 units past the wall, off-camera.

**Evaluation order:** runs post-projectile-movement, per projectile per frame.

### F3 — spawn_valid

The `spawn_valid` predicate is defined as:

`spawnValid = (|sx| ≤ H − r) AND (|sy| ≤ H − r)`

| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| Spawn position | `(sx, sy)` | Vector2 (world u) | finite | Candidate spawn point from the spawn table |
| Body radius | `r` | float (world u) | 0 < r < H | Radius of the entity being placed |

**Output range:** boolean. Consumed by **Run Manager** at every placement (run start and retry) — a spawn table entry that fails is a content error, not a runtime situation.
**Example:** P1 (−4, −12), r=0.5 → 4 ≤ 15.5 ∧ 12 ≤ 15.5 → **true**.

### Frame-Rate Independence (normative)

All three formulas are pure per-frame position functions — no `dt`, no accumulation, exact IEEE comparisons. They are deterministic, netcode-safe for the VS online tier, and directly property-testable (`clamp(clamp(p)) = clamp(p)`; `|coord| ≤ 20 → despawn = false`).

### Named Constants (data)

| Name | Value | Unit | Consumers |
|---|---|---|---|
| `arena_half_extent` (H) | **16** | world u | Tank Locomotion, Boss AI, Combat, Camera, Run Manager, HUD |
| `despawn_margin` (M) | **4** | world u | Combat |
| `spawn_p1` | (−4, −12) | world u | Run Manager |
| `spawn_p2` | (+4, −12) | world u | Run Manager |
| `spawn_boss` | (0, +8) | world u | Run Manager, Boss AI |
| Anchors | Center (0,0) · N/S/E/W midpoints · 4 corners | world u | Boss AI (pattern authoring), Camera |
| HUD boss-bar anchor | (0, **+16.6**) | world u | HUD — lies in the margin band (16 < 16.6 < 20): it is a UI overlay anchor in world coordinates, **not** a legal entity position; no clamp/despawn semantics apply |

### Derived Facts (pinned — do not "correct")

- Boss↔player spawn distance = √416 ≈ **20.4** (from (±4, −12) to (0, +8)) — the opening reaction window; "20 units" in prose is a rounding of this value.
- Fastest projectile (24 u/s) dwells **≥10 frames** in the 16–20 margin band. Visibility note: vertically the despawn is off-camera under the fit-camera's inside-the-walls framing; **horizontally on wide aspects (16:9+) the band is partially visible** and projectiles may be seen expiring past the side walls — the validated prototype look, accepted ("leaving the room"). The Camera GDD owns the framing rule; Arena owns only the threshold.
- Spawn consistency (verified): P1/P2 at r=0.5 → 3.5 units of headroom to the south clamp line; boss at r=2.0 → 6.0 units of headroom; boss spawn stays legal for any boss radius up to 8.0.

## Edge Cases

- **If an entity sits exactly at the clamp boundary** (|coord| = H − r): the position is **legal** — the alive-region is a closed interval, so contact reads as *touching* the wall, never an error state.
- **If tank-tank collision resolution (Tank Locomotion's domain) pushes a tank past the wall**: the Arena clamp runs **after all position changes** — movement, knockback, collision resolution — so the clamp always wins last. No interaction may leave an entity outside the bounds at the end of a frame.
- **If input drives diagonally into a corner** (both axes blocked): the position is pinned at the corner clamp point with **no jitter** — the clamp is idempotent; velocity stays owned by Tank Locomotion and re-aims in ~0.11 s when the player steers away (per F1's velocity-ownership ruling).
- **If a projectile sits at exactly |coord| = 20.0**: it is **alive** that frame (strict `>` per F2). At any nonzero outward speed it crosses within a frame or two — a measure-zero event that costs nothing.
- **If a boss pattern spawns a projectile inside the margin band** (16 < |pos| < 20): **legal and alive** — this is what enables future "bullets entering from off-screen" patterns. **If a pattern spawns a projectile beyond ±20**: it despawns on the next despawn check — treated as a content error (pattern authoring bug), caught in Boss AI review, not a runtime feature.
- **If a curving boss bullet turns back inward before crossing ±20**: it **stays in play** — the designed "patterns end by leaving the room" behavior (F2), not an escape vector.
- **If a spawn table entry is later edited outside the clamp region**: `spawn_valid` (F3) fails at placement — surfaced as a **content error** at validation, never silently clamped (silent repair would desync spawn visuals from intent).
- **If an upstream bug produces a NaN position**: formulas propagate NaN (clamps/comparisons false); spawn validation and debug asserts surface it at the boundary. The Arena never silently repairs NaN — a NaN position is a caller bug and must crash loudly in debug builds.
- **If a radial effect (Shield bubble, revive radius) touches or crosses a wall**: **no interaction** — walls constrain entity *centers* only, not effect radii. A shield at the wall covers the same area as mid-arena. (Owned by the Shield/Health GDDs; stated here so no one adds wall-effect clipping.)
- **If the boss's clamp (r≈2.0 → ±14) keeps its center from reaching a wall-midpoint anchor (±16)**: pattern authoring must account for it — anchors are *points in space*, not guaranteed boss positions. Boss AI owns this; flagged here because the anchor table implies reachability it doesn't have.
- **If a wide-aspect camera (16:9+) reveals the side margin bands**: accepted — projectiles visibly expire ~4 units past the side walls, the validated prototype look ("leaving the room"). The Camera GDD owns framing; the Arena owns only the ±20 threshold.
- **If a retry triggers mid-pattern (both players down while bullets are live)**: leftover projectiles are **Combat/Run Manager's cleanup** at reset — the Arena holds no per-run state and despawns nothing itself. Retry never reloads Arena data.
- **If a downed tank's body lies near the wall awaiting revive**: it remains a bounded entity — the clamp applies to it exactly as to a live tank. Revive positioning rules belong to Health/Down & Revive; the Arena guarantees only that the body never leaves the room.

## Dependencies

**Upstream (what this system needs):**

| Dependency | Hard/Soft | Interface | Notes |
|---|---|---|---|
| — *(none — foundation system)* | — | — | Geometry and anchors are self-contained data. Entity body radius `r` arrives as a **caller-supplied parameter** of the clamp query (owned by Tank Locomotion / Boss AI), not a system dependency. |

**Downstream (what needs this system):**

| Dependent | Hard/Soft | Consumes | Delivery |
|---|---|---|---|
| Tank Locomotion | Hard | `ClampToBounds(pos, r)` (F1) | Per entity per frame, post-movement |
| Boss AI | Hard | `ClampToBounds` (F1); `spawn_boss`; named anchors for pattern authoring | Data + per-frame clamp |
| Combat & Projectiles | Hard | `OutsideDespawn(pos)` (F2, threshold ±20) | Per projectile per frame |
| Dynamic Fit Camera | Hard | `arena_half_extent` H (framing rule input — camera owns the math) | Data read per frame |
| Run Manager | Hard | `spawn_p1/p2/boss`; `spawn_valid` (F3); placement trigger | Data + validation at run transitions |
| HUD | Soft | Boss-bar anchor (0, +16.6) | Data read at run setup |

**Bidirectional consistency:** verified against `design/gdd/systems-index.md` — Tank Locomotion (row 4), Boss AI (row 8), and Run Manager (row 11) already list Arena. **Three index rows amended (2026-07-22)**: Combat & Projectiles, Dynamic Fit Camera, and HUD now list Arena as a dependency.

## Tuning Knobs

| Knob | Default | Safe Range | Too High | Too Low | Interacts With |
|---|---|---|---|---|---|
| `arena_half_extent` (H) | **16** world u | 12–20 | Patterns become out-runnable — tension (Pillar 3) dies; camera zooms out, telegraphs shrink on screen (Pillar 2 readability loss) | Cramped dodging — unfair deaths (prototype validated: 9 was too small) | **Everything** — camera zoom range, despawn threshold (±(H+M) follows automatically), spawn reaction window, all boss pattern tuning is authored against H. **Change only with Boss AI + Camera co-review.** |
| `despawn_margin` (M) | **4** world u | 2–8 | Projectiles linger visibly past walls; "leaving the room" reads sluggish | Despawn clips visible sprites — M must always exceed the largest projectile visual radius | Projectile visual sizes (Combat/Juice) |
| Player spawn points | (±4, −12) | y ∈ [−14, −10]; separation ≥ 4 | Spawn too close to boss → unfair opening, violates the 20.4u reaction window | Spawn overlapping/separation < 2 tank widths → spawn collision | Boss spawn (jointly sets the reaction window) |
| Boss spawn point | (0, +8) | y ∈ [+4, +10] | Too far north → patterns reach players late, run start drags | Too close → unfair opening | Player spawns; Boss AI's first-telegraph timing |
| Wall thickness (visual) | 1.0 world u | 0.5–2.0 | Walls dominate the frame, floor feels smaller than H | Walls unreadable at speed (Pillar 2) | Art direction only — no gameplay effect |

**Cross-system knob references:** entity body radius `r` (player ~0.5 provisional, boss ~2.0 TBD) is **owned by Tank Locomotion / Boss AI GDDs** and feeds F1 as a call-time parameter — not duplicated here.

## Visual/Audio Requirements

- **Wall readability (Pillar 2 — mandatory).** Walls must be instantly distinguishable from the floor at every fit-camera zoom (ortho 7–18) and pass the visual identity test: *identifiable as the boundary in a screenshot at 50% opacity*. The boundary must read as **continuous and unbroken** — no gap, seam, or decorative break a player could mistake for an exit.
- **Floor motion reference.** The floor carries a subtle, low-contrast grid or texture so movement *speed* is perceptible at a glance (dodge judgment is a core skill — a featureless floor kills speed perception). Hard constraint: floor detail must stay **below** telegraph/bullet contrast at all times and obey the identity rule — *if a detail doesn't aid legibility or juice, cut it*. No busy texture, ever.
- **Palette.** Cool = arena/safe per the concept's color philosophy (warm = player/danger). Walls sit one step cooler/darker than the floor; boss phase palette shifts may tint the arena to signal escalation (hook for Boss AI/Juice, not owned here).
- **Margin band.** The region past the walls reads as *outside the room* — darker, void-like, obviously not playable space. This supports the validated "bullets leave the room" despawn look on wide aspects.
- **Audio:** none owned — the Arena has no audio surface (ambient/music belongs to the Audio GDD).

## UI Requirements

None owned. The boss-bar anchor (0, +16.6) is spatial data handed to HUD — the HUD GDD owns the bar itself.

## Acceptance Criteria

*Evidence classification: **Logic**-type system — automated unit/integration tests are the BLOCKING gate. Criterion 22 is Visual/Feel → screenshot + lead sign-off (ADVISORY, evidence in `production/qa/evidence/`).*

**Geometry & data (Rule 1, 5):**
1. **GIVEN** the arena, **WHEN** the playable region is measured, **THEN** it is exactly 32×32 world units centered on (0,0).
2. **[Automated parameterization]** **GIVEN** an H=8 test-double injected, **WHEN** formulas evaluate, **THEN** clamp bound = ±7.5, despawn threshold = ±12, spawn_valid bound = 7.5 — proving H is the single source for all consumers.
3. **[Smoke check]** **GIVEN** the active arena scene, **WHEN** scanned, **THEN** zero colliders/trigger volumes exist inside the walls besides the bounded entities (no obstacles, no hazards, no cover).
4. **GIVEN** the anchor table, **WHEN** queried, **THEN** Center=(0,0), N=(0,+16), S=(0,−16), E=(+16,0), W=(−16,0), corners=(±16,±16), and boss-bar anchor=(0,+16.6) exactly — and the boss-bar anchor satisfies 16 < 16.6 < 20 as a UI overlay position with **no clamp/despawn semantics** applied to it.

**Bounds & clamp (Rule 2, F1):**
5. **GIVEN** player r=0.5, **WHEN** movement would exceed ±15.5 on any axis, **THEN** end-of-frame position is exactly ±15.5 on that axis (edge-flush).
6. **GIVEN** boss r=2.0 at pos (15.0, −8.0), **WHEN** clamped, **THEN** result is exactly (14.0, −8.0) — non-default radius honored.
7. **[Automated property]** **GIVEN** 1000 arbitrary positions, **WHEN** clamp is applied twice, **THEN** the result equals a single application (idempotent).
8. **[Automated integration — clamp wins last]** **GIVEN** an external position change (knockback / tank-tank collision resolution) that would place a tank outside ±(H−r), **WHEN** the frame ends, **THEN** the position is within ±(H−r) — the clamp runs after all position changes.
9. **[Automated]** **GIVEN** r=0 or r≥H at validation, **WHEN** content validation runs, **THEN** a debug assert fires — never a runtime silent repair.
10. **[Automated]** **GIVEN** a NaN position input, **WHEN** formulas evaluate in a debug build, **THEN** an assert/crash fires and the position is never silently repaired or clamped to a valid value.
11. **GIVEN** a tank at the east wall with diagonal input (0.707, 0.707) at test moveSpeed 9.0, **WHEN** frames advance, **THEN** tangential velocity equals the input's tangential component (9/√2 ≈ 6.36 ±1e-3) and east position stays pinned at exactly 15.5 for every contact frame — position never increases past the wall, never bounces back.
12. **[Automated]** **GIVEN** a tank driven diagonally into a corner, **WHEN** input is held, **THEN** position is bitwise-identical (within 1e-6) every frame — zero jitter.
13. **GIVEN** wall contact of any duration, **WHEN** contact persists, **THEN** no damage is dealt and no speed penalty applies beyond the blocked component.

**Spawns (Rule 3, F3):**
14. **GIVEN** run start, **WHEN** entities are placed, **THEN** P1=(−4,−12), P2=(+4,−12), Boss=(0,+8), all three placements occur in the same placement step, and boss↔player distance = 20.4 ±0.1.
15. **[Automated]** **GIVEN** the spawn table, **WHEN** placement validation runs, **THEN** all entries return valid for their entity radii; **GIVEN** a deliberately broken entry (99, 0), **THEN** validation fails loudly (content error + debug assert) — never silently clamped. *(M ≥ 0 validation folds into this family.)*
16. **GIVEN** a retry, **WHEN** reset completes, **THEN** entities sit at spawn points and the Arena instance reference is identical pre- and post-retry (reload counter == 0).

**Despawn (Rule 4, F2):**
17. **GIVEN** a projectile at (20.3, 5.1), **WHEN** the despawn check runs, **THEN** it despawns that frame; **GIVEN** (19.9, −20.0), **THEN** it stays alive (strict >, exact-20 lives).
18. **GIVEN** player-fired and boss-fired projectiles, **WHEN** each crosses ±20, **THEN** both despawn under the identical rule — no per-owner difference.
19. **[Automated negative test]** **GIVEN** a scripted projectile that approaches the threshold (reaches |x|=19.8) then curves back inward, **WHEN** frames advance, **THEN** it never despawns — protecting "patterns end by leaving the room" against future proximity/lifetime despawns.
20. **[Automated]** **GIVEN** a boss projectile spawned at (18, 0) (margin band), **WHEN** checked, **THEN** it remains alive and simulated; **GIVEN** one spawned at (21, 0), **THEN** it despawns on the next check and a **runtime content-error log** (naming pattern + coordinate) fires in debug builds.

**Cross-cutting:**
21. **[Automated]** **GIVEN** a fixed input script, **WHEN** simulated at 30/60/120 Hz, **THEN** clamped positions at matched simulation timestamps agree within 1e-4 and despawn decisions agree on the timestamp-sampled trajectory (frame-rate independence).
22. **[Visual/Feel — ADVISORY]** **GIVEN** the arena at ortho 7 and ortho 18, **WHEN** screenshots are taken at 50% opacity, **THEN** the wall boundary is identifiable by a reviewer (lead sign-off; evidence stored in `production/qa/evidence/`).
23. **[Automated perf]** **GIVEN** the CI runner, **WHEN** 3× `ClampToBounds` + 500× `OutsideDespawn` run per frame, **THEN** median processing ≤ 0.05 ms/frame over 100 runs.

## Open Questions

| Question | Owner | Target |
|---|---|---|
| Player body radius confirmation (provisional 0.5) | Tank Locomotion GDD (#4) | At Tank Locomotion authoring |
| Boss body radius (assumed ~2.0 — drives its clamp and pattern reach) | Boss AI GDD (#8) | At Boss AI authoring |
| Final wall/floor treatment — palette, grid density, phase-tint hooks | `/art-bible` → update this section | At art bible approval |
| Margin-band despawn VFX — fizzle vs impact flash | Juice / Game-Feel GDD (#13) | At Juice GDD authoring |
| Multi-arena strategy if Boss Variants ship (one arena per boss? reskins?) | Boss Variants / Ladder GDD | Alpha tier |
