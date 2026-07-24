# Co-op Input

> **Status**: Designed (pending review — run `/design-review design/gdd/coop-input.md` in a fresh session)
> **Author**: cupen + Claude (design-system skill)
> **Last Updated**: 2026-07-22
> **Implements Pillar**: Pillar 1 (合作即核心 / Cooperation is the core); enables Pillar 3 (精通胜于数值 / Mastery over stats)

## Overview

Co-op Input is the foundation system that converts physical input devices into the game's device-agnostic verb set (Move, Aim, Fire, Shield, Revive, plus menu navigation). It owns three responsibilities: **verb abstraction** — each gameplay action is defined once, and downstream systems (Tank Locomotion, Combat & Projectiles, Defensive Shield, Health/Down & Revive) consume verbs without knowing which physical device produced them; **device routing** — assigning connected devices to Player 1 / Player 2 slots across all supported configurations (the exact configuration set — 2 gamepads vs keyboard-split — is this GDD's core open question, resolved in Detailed Design); and **join & conflict rules** — how a second player enters a local session and how device contention is resolved.

Players never interact with Co-op Input directly; it is invisible when working correctly. Without it, the game loses three things: downstream systems would hardcode device checks (every new device configuration would mean code changes across four systems), KBM would rot into a second-class fallback — unacceptable, because WebGL gamepad support is inconsistent and KBM must remain a fully first-class experience per the technical preferences — and the future online netcode (Vertical Slice) would have no clean input stream to synchronize. The design constraint carried through every section of this GDD: **gamepad is the primary feel target; KBM is an equally complete experience.**

## Player Fantasy

**The direct layer — "the controls disappear."** Within thirty seconds of picking up either device, the player stops thinking about input entirely: they think *dodge* and the tank is already moving; they think *shield* and it snaps up between them and the beam. The fantasy is not "using a controller well" — it is the fighting-game feeling of pure intent-to-action, where every death is **owned** ("I mistimed") and never **excused** ("the input ate it"). This is the substrate of Pillar 3 (精通胜于数值 / mastery over stats): mastery can only be the growth axis if the game faithfully executes what the player's hands decided. The prototype's best moments — 花式走位躲弹反击 (fancy footwork into a counterattack) and 千钧一发之际开盾 (the frame-perfect clutch shield) — are exactly what this layer must never get in the way of, on *any* supported device, keyboard or gamepad.

**The infrastructure layer — "hand a friend a controller and you're playing."** The emotional anchor is the FC memory: two players, one couch, one screen, zero setup ceremony. The second player grabs a gamepad (or takes half the keyboard), presses a button, and is *in* — no menu maze, no configuration ritual. Cooperation being the core (Pillar 1) starts before the first shot is fired: the barrier to playing together must be low enough that "want to try this boss?" is a 10-second yes. Players should never think about device routing at all — it simply works, for both of them, on whatever they have plugged in.

**Reference points:** *Cuphead*'s couch co-op (drop-in second player), *Enter the Gungeon*'s input immediacy (intent = action; deaths feel owned), and the FC *Battle City* memory itself (two tanks, one keyboard, instant start).

## Detailed Design

### Core Rules

**Player slots.** The game has exactly two player slots, P1 and P2. P1 is claimed at launch (first active device). P2 is claimed by joining. A run requires ≥1 assigned slot; game-mode rules (solo scaling vs. co-op) belong to Run Manager, not this system.

**Verb set.** All gameplay input is expressed as these device-agnostic verbs, indexed per player. Downstream systems consume verbs only — **no system may read a physical device directly.**

| Verb | Type | Consumed by | Notes |
|---|---|---|---|
| `Move` | Vector2, continuous | Tank Locomotion | Normalized, deadzoned |
| `AimDirection` | Vector2, world-space, continuous | Tank Locomotion (turret), Combat | Always valid; never zero-length (holds last direction) |
| `Fire` | Button, held + pressed-edge | Combat & Projectiles | Hold = continuous fire; in keyboard-split, hold also strafe-locks |
| `Shield` | Button, pressed-edge | Defensive Shield | Edge-triggered burst |
| `Revive` | Button, held | Health, Down & Revive | Hold near downed partner |
| `Pause` | Button, pressed-edge | Run Manager | Either player may pause |
| `Navigate` / `Confirm` / `Cancel` | Vector2 / edge / edge | Loadout, Menus (VS) | Confirm on an unassigned device = Join |
| *(implicit)* `Join` | device-activity event | Run Manager | See join rules |

**Supported configurations (all five, per 2026-07-22 decision):**

| Config | Players | P1 scheme | P2 scheme |
|---|---|---|---|
| Solo KBM | 1 | KBM | — |
| Solo Gamepad | 1 | Gamepad 1 | — |
| Co-op Dual Pad | 2 | Gamepad 1 | Gamepad 2 |
| Co-op Mixed | 2 | KBM | Gamepad 1 |
| Co-op Keyboard-Split | 2 | KB-left | KB-right (mouse unbound — symmetric kits) |

**Default bindings (MVP fixed; rebinding arrives with VS menus):**

| Scheme | Move | Aim | Fire (hold) | Shield | Revive (hold) | Pause |
|---|---|---|---|---|---|---|
| KBM | WASD | Mouse position | LMB | RMB | E | Esc |
| Gamepad | Left stick | Right stick | RT | LT | A / ✕ | Start |
| KB-left (P1) | WASD | aim-follows-move | Space | Left Shift | E | Esc |
| KB-right (P2) | Arrows | aim-follows-move | Enter | Right Shift | `/` | Esc |

*(Split bindings are provisional defaults — must be laptop-safe (no numpad), avoid OS-reserved combos, and be validated in the 2P co-op playtest. Listed as tuning knobs.)*

**Aim models per scheme:**
1. **Mouse**: `AimDirection = normalize(cursorWorld − tankPos)`, every frame. Absolute, no persistence needed.
2. **Gamepad**: if right-stick magnitude > deadzone, `AimDirection = normalize(stick)`; otherwise **retain last non-zero direction** (turret holds aim when the stick is released).
3. **Keyboard-split (FC mode)**: `AimDirection` follows current `Move` direction. **While Fire is held, the turret strafe-locks** at the direction captured when Fire was pressed; on Fire release, the turret resumes following movement. This preserves shoot-while-retreating (kiting) on a single keyboard.

**Join & conflict rules:**
1. Join is enabled in menu/loadout states only — **no mid-run join in MVP** (runs are 3–5 min).
2. Any button press on an unassigned device while join-enabled claims the next free slot (with visible "P2 joined" feedback).
3. A bound device drives exactly one slot; its input has no effect on any other slot (no cross-talk).
4. Contention for a slot is first-come-first-served; later devices are ignored until a slot frees.
5. P2 may unjoin at loadout (Cancel releases the slot). P1 cannot unjoin.
6. **Mid-run gamepad disconnect**: the run pauses immediately with a reconnect prompt; reconnecting resumes play, or either player may quit to menu. (Keyboard has no detectable disconnect — this rule is gamepad-only.)

### States and Transitions

**Player slot lifecycle:**

| State | Meaning | Entered by | Exited by |
|---|---|---|---|
| `Unassigned` | No device bound | Launch (P2), unjoin, quit-to-menu | Device claim → `AssignedIdle` |
| `AssignedIdle` | Device bound, in menus/loadout | Claim, run end | Run start → `Active`; unjoin → `Unassigned` |
| `Active` | In a run, verbs flowing | Run start | Run end → `AssignedIdle`; pad disconnect → `Suspended` |
| `Suspended` | Device lost mid-run; run paused | Pad disconnect | Reconnect → `Active`; quit-to-menu → `Unassigned` |

**Turret aim (keyboard-split only):** `FollowMove` → (Fire pressed) → `StrafeLocked` → (Fire released) → `FollowMove`.

### Interactions with Other Systems

**Upstream:** none (foundation system).

**Downstream contract — the interface all consumers use:**

| Consumer | Receives | Delivery | Timing |
|---|---|---|---|
| Tank Locomotion | `Move`, `AimDirection` | Polled snapshot | Per-frame |
| Combat & Projectiles | `Fire` held + pressed-edge | Poll + event | Per-frame |
| Defensive Shield | `Shield` pressed-edge | Event | On press |
| Health, Down & Revive | `Revive` held (per player) | Polled | Per-frame |
| Run Manager | `Pause` edge; `PlayerJoined` / `PlayerLeft` / `DeviceDisconnected` | Events | On occurrence |
| Loadout / Menus (VS) | `Navigate`, `Confirm`, `Cancel` | Events | On occurrence |
| Online Co-op / Netcode (VS) | The complete per-player verb stream — **the abstraction seam**: everything above is plain serializable data, so netcode synchronizes verbs without touching devices | — | — |

Contract guarantees: (1) verbs are per-player-indexed; (2) one consistent input snapshot per frame — a consumer polling twice in the same frame sees identical values; (3) `AimDirection` is never zero-length.

> ✅ **Index amendment applied (2026-07-22)**: Run Manager's Depends On in the systems index now includes Co-op Input (it consumes `Pause`/join events).

## Formulas

### F1 — Mouse Aim Direction

The `mouse_aim_direction` formula is defined as:

`cursorWorld = ScreenToWorld(cursorScreen); d = cursorWorld − aimOrigin; AimDirection = (|d| ≥ ε) ? d / |d| : AimDirection_prev`

**Variables:**

| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| Cursor position | `cursorScreen` | Vector2 (px) | [0,0]–[screenW, screenH] | Mouse position in screen pixels this frame |
| Aim origin | `aimOrigin` | Vector2 (world) | arena bounds | Turret pivot of the player tank, supplied per frame by Tank Locomotion |
| Cursor world | `cursorWorld` | Vector2 (world) | unbounded | Screen→world projection using the **current frame's** camera state (fit-camera zoom 7–18 changes this mapping per frame) |
| Offset | `d` | Vector2 (world) | unbounded | Cursor offset from tank |
| Dead radius | `ε` | float (world u) | 0.03–0.1, default **0.05** | Radius around tank center inside which aim holds (prototype validated ≈0.032) |
| Previous aim | `AimDirection_prev` | Vector2 (unit) | \|·\|=1 | Last frame's output (retain-last) |

**Output range:** always unit-length, never zero-length; continuous 360°.
**Example:** ortho size 10, 1920×1080; cursor px (1440, 810) → `cursorWorld ≈ (8.89, 5.0)`; tank at (3, 2) → `d = (5.89, 3.0)`, `|d| ≈ 6.61 ≥ 0.05` → `AimDirection ≈ (0.891, 0.454)`. Cursor at (3.01, 2.01) → `|d| ≈ 0.014 < ε` → outputs `AimDirection_prev` (no turret jitter).

### F2 — Gamepad Stick Processing

The `stick_preclamp` formula (both sticks) is defined as:

`s_c = (|s| > 1) ? s / |s| : s` — hardware can report |s| ≈ 1.1 on square-gate diagonals.

| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| Raw stick | `s` | Vector2 | \|s\| ∈ [0, ~1.1] | Raw stick read |
| Clamped stick | `s_c` | Vector2 | \|s_c\| ∈ [0, 1] | Pre-clamped stick |
| Deadzone | `dz` | float | 0.15–0.25, default **0.20** | Shared radial deadzone (rejects worn-stick drift 0.1–0.18 on cheap pads; uncommanded drift is an unfair-death vector per Pillar 2) |

The `move_binary` formula (left stick, **binary per 2026-07-22 decision**) is defined as:

`Move = (|s_c| ≥ dz) ? s_c / |s_c| : (0, 0)`

| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| Clamped stick | `s_c` | Vector2 | [0,1] | Pre-clamped left stick |
| Deadzone | `dz` | float | default 0.20 | As above |
| Move output | `Move` | Vector2 | **\|Move\| ∈ {0, 1}** | Zero, or full-magnitude unit vector in the exact stick direction — never fractional |

**Output range:** \|Move\| ∈ {0, 1}; direction free-angle 360°, speed binary (validated-feel parity with keyboard; dodge determinism per Pillar 3).
**Example:** stick (0.55, −0.35) → |s_c| ≈ 0.652 ≥ 0.20 → `Move ≈ (0.843, −0.537)`; worn-stick rest (0.08, 0.05) → |s_c| ≈ 0.094 < 0.20 → `Move = (0,0)`.

The `aim_gate` formula (right stick) is defined as:

`AimDirection = (|s_c| ≥ dz) ? s_c / |s_c| : AimDirection_prev`
`AimMagnitude = (|s_c| ≥ dz) ? clamp01((|s_c| − dz) / (1 − dz)) : 0` *(reserved side-output)*

| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| Clamped stick | `s_c` | Vector2 | [0,1] | Pre-clamped right stick |
| Previous aim | `AimDirection_prev` | Vector2 (unit) | \|·\|=1 | Retain-last inside deadzone — turret holds aim on stick release |
| Aim magnitude | `AimMagnitude` | float | [0, 1] | Continuous, no discontinuity at deadzone edge; **reserved — no MVP consumer, not part of the guaranteed contract** |

**Output range:** `AimDirection` always unit-length, never zero, updates only outside deadzone.
**Example:** stick (0.55, −0.35) → `AimDirection ≈ (0.843, −0.537)`, `AimMagnitude ≈ 0.565`; stick released to rest → aim holds (0.843, −0.537).

### F3 — Keyboard-Split Strafe-Lock

The `strafe_lock` rule set is defined as (per frame, keyboard-split players only):

```
on Fire.pressedEdge:  state = StrafeLocked; aimLocked = (|Move| > 0) ? Move : AimDirection_prev
on Fire.released:     state = FollowMove
per frame:            StrafeLocked → AimDirection = aimLocked
                      FollowMove   → AimDirection = (|Move| > 0) ? Move : AimDirection_prev
```

| Variable | Symbol | Type | Range | Description |
|---|---|---|---|---|
| Move verb | `Move` | Vector2 | \|·\| ∈ {0,1} | This frame's move from the player's keyboard half (chord-normalized) |
| Lock state | `state` | enum | {FollowMove, StrafeLocked} | Turret aim sub-state |
| Locked aim | `aimLocked` | Vector2 (unit) | \|·\|=1 | Direction captured on Fire press |

**Output range:** unit-length, never zero; **quantized to 8 directions** (45° increments) in FollowMove; constant during StrafeLocked.
**Example:** hold A+W → `Move ≈ (−0.707, 0.707)` → aim up-left; Fire pressed → lock (−0.707, 0.707); switch to S (retreat) → `Move = (0,−1)` but aim **stays** up-left — shooting up-left while backing down (kiting). Fire released → next frame aim = (0,−1).

### Aim Snap (normative, all schemes)

`AimDirection` changes **instantaneously** on every scheme — no turn-rate, no slew. The validated prototype rotated instantly; during kiting, a finite slew fires the first retreat shots backward, which reads as input lag. If a visual turret rotation is ever wanted, its angular speed is **owned by Tank Locomotion (presentation), is cosmetic only, and projectiles fire along the logical `AimDirection`** — never along the visual barrel.

### Downstream Contract (normative — Tank Locomotion / Combat GDDs must honor)

| # | Guarantee | Consumer impact |
|---|---|---|
| D1 | **\|Move\| ∈ {0, 1}** on all schemes, never fractional | `velocityTarget = Move × moveSpeed` directly; no analog-walk path. Analog move would be a contract change across both GDDs |
| D2 | `AimDirection` unit-length, never zero, changes instantaneously | Combat may spawn a projectile along it the same frame aim changed; turret slew never gates firing |
| D3 | Aim is free-angle on mouse/gamepad, **8-way-quantized** on keyboard-split | Combat/VFX must tolerate 45°–180° instantaneous aim hops |
| D4 | Strafe-lock is internal to Co-op Input | Combat consumes `Fire` + `AimDirection`; never implement lock logic downstream |
| D5 | `aimOrigin` (turret pivot) supplied per player per frame | Tank Locomotion owns the pivot definition; Co-op Input consumes it |
| D6 | `AimMagnitude` is reserved, non-guaranteed | No MVP system may depend on it; excluded from the netcode serialization promise |
| D7 | Input sampling runs **after** camera update each frame | The fit-camera's per-frame zoom changes screen→world mapping; sampling pre-camera-update = one-frame aim lag (perceptible mush). One line goes in both GDDs |

## Edge Cases

- **If the mouse cursor sits exactly on the tank** (`|d| < ε`): output `AimDirection_prev`. The turret never spins or jitters when the cursor crosses the tank center.
- **If Fire is pressed with no move keys held (keyboard-split)**: `aimLocked = AimDirection_prev` — a no-op lock; the turret keeps its current direction rather than snapping to zero. Firing from standstill is always safe.
- **If all move keys are released during FollowMove (keyboard-split)**: `AimDirection` retains its last value, consistent with gamepad stick-release behavior — no scheme ever outputs a zero-length aim.
- **If the WebGL cursor leaves the browser canvas**: the browser reports the last in-canvas position; aim holds at that edge direction. Accepted behavior — the alternative (freezing aim mid-flight) feels worse.
- **If a gamepad disconnects mid-run**: the run pauses immediately, that slot enters `Suspended`, and a reconnect prompt appears. Reconnecting resumes; either player may quit to menu. Gamepad-only rule — keyboards raise no disconnect event.
- **If a gamepad disconnects in menus/loadout**: its slot releases to `Unassigned` immediately; any in-progress loadout picks for that slot are discarded (Loadout system owns re-pick flow).
- **If one physical device tries to claim both slots**: the second claim is ignored — one device drives exactly one slot. Contention for any slot is first-come-first-served.
- **If a third device activates with both slots taken**: its input is ignored for gameplay (it may navigate menus only if a slot frees — no queue, no spectator input).
- **If both players press Pause on the same frame**: the per-frame snapshot deduplicates edges — one pause toggle, never pause+instant-unpause. Same rule for any doubled edge verb.
- **If the OS reports |stick| > 1 (square-gate diagonals)**: pre-clamp to unit length before deadzone processing (F2 `stick_preclamp`) — diagonal movement is never faster than cardinal.
- **If window focus is lost (Alt-Tab, browser tab switch)**: all held verbs are released to neutral before the frame ends — no stuck-held `Fire`/`Revive` on refocus. Run Manager auto-pauses on focus loss (its GDD owns the pause rule; this system owns the input reset).
- **If P2's physical hand drifts onto P1's keys in keyboard-split**: no system-level guard exists — this is a social/hardware reality of split keyboards, mitigated by choosing spatially separated clusters (WASD+Space/Shift vs Arrows+Enter/RightShift).
- **If the keyboard ghosts simultaneous presses (cheap hardware)**: binding clusters avoid same-column chords known to ghost (validated in the 2P playtest); the game never *misreads* ghosted input as a different verb — ghosted keys simply don't register, which fails safe (no phantom movement).
- **If OS mouse pointer speed/acceleration settings differ**: no effect — mouse aim is absolute cursor *position*, never delta. OS sensitivity is invisible to this system.
- **If `Revive` is held while no partner is down**: reported faithfully as held; the no-op decision belongs to Health/Down & Revive, not this system. Input never second-guesses consumers.
- **If a verb edge needs buffering (e.g., Shield pressed 100ms before cooldown ready)**: all verb edges carry frame timestamps so downstream systems may implement input-buffer windows. Buffer policy (length, which verbs) is owned by the consuming system's GDD — Co-op Input guarantees only that no edge is dropped.

## Dependencies

**Upstream (what this system needs):**

| Dependency | Hard/Soft | Interface | Notes |
|---|---|---|---|
| — *(none structural — foundation system)* | — | — | Produces verbs from raw devices; needs no other gameplay system to function |
| Tank Locomotion *(soft, mouse scheme only)* | Soft | `aimOrigin` provider — per-slot world position, polled per frame | F1 mouse aim only. Gamepad/split schemes work without it. Via interface; Co-op Input never reads Locomotion internals — no cycle |
| Dynamic Fit Camera *(soft)* | Soft | Evaluation-order contract (D7): camera updates before input sampling each frame | Prevents one-frame aim lag from zoom-changed screen→world mapping |

**Downstream (what needs this system):**

| Dependent | Hard/Soft | Consumes | Delivery |
|---|---|---|---|
| Tank Locomotion | Hard | `Move`, `AimDirection` | Per-frame polled snapshot |
| Combat & Projectiles | Hard | `Fire` held + edge | Poll + event |
| Defensive Shield | Hard | `Shield` edge (+ frame timestamps for its buffer policy) | Event |
| Health, Down & Revive | Hard | `Revive` held (per player) | Poll |
| Run Manager | Hard | `Pause` edge; `PlayerJoined`/`PlayerLeft`/`DeviceDisconnected` events | Events |
| Loadout & Unlocks | Hard | `Navigate`, `Confirm`, `Cancel` (loadout screen), `Join` claims | Events |
| Menus & Lobby UX (VS) | Hard | `Navigate`, `Confirm`, `Cancel` | Events |
| Online Co-op / Netcode (VS) | Hard | Complete per-player verb stream (the serialization seam, D1–D6 guaranteed shapes) | — |

**Bidirectional consistency:** verified against `design/gdd/systems-index.md` — Tank Locomotion, Combat, Shield, Health, and Netcode rows correctly list Co-op Input. **Two index rows amended (2026-07-22)**: Run Manager and Menus & Lobby UX now list Co-op Input as a dependency.

## Tuning Knobs

| Knob | Default | Safe Range | Too High | Too Low | Interacts With |
|---|---|---|---|---|---|
| `dz` — gamepad deadzone | **0.20** | 0.15–0.25 | Eats intentional light input; stick feels sluggish/vague at small deflections | Worn-stick drift leaks through → uncommanded aim/move (unfair-death vector, Pillar 2) | Shared by both sticks; no other knob |
| `ε` — mouse aim dead radius | **0.05** world u | 0.03–0.1 | Precise close-range aim feels sticky (aim "catches" near the tank) | Turret jitter when cursor crosses tank center | Scales with camera zoom perceptually — re-validate if fit-camera zoom range changes |
| Keyboard-split bindings (P1: WASD/Space/LShift/E · P2: Arrows/Enter/RShift/`/`) | as tabled in Section C | any laptop-safe, OS-unreserved keys | — | — | Must stay spatially separated across the keyboard (ghosting + hand drift); validated in 2P playtest |

**Cross-system knob references:** none — no dependency GDDs exist yet. `moveSpeed`/`accel` (prototype-validated 9 / 60) are *consumed* by Tank Locomotion and will be owned by its GDD, not duplicated here. Input buffering windows are owned by consuming systems (Shield, etc.), per the Edge Cases timestamp guarantee.

## Visual/Audio Requirements

This system owns no visual or music surface. One haptics contract:

- **Per-slot gamepad rumble channel**: haptic output is addressed per player slot — an event near P1 must never rumble P2's pad. Rumble *triggers and envelopes* are specified by the Juice / Game-Feel GDD; Co-op Input guarantees only that the device layer can route haptics to the correct slot's device (and nowhere else) on Dual-Pad and Mixed configs. Haptics on/off + intensity is a settings concern for the VS menus tier.

## UI Requirements

Co-op Input owns no rendering — HUD/Menus draw these surfaces — but it **owns the state and events** behind four required prompts, and the HUD GDD must include them:

| Surface | Trigger (owned here) | Content |
|---|---|---|
| **Join prompt** | Join-enabled state + free slot exists | "Press any button to join" with per-device-type icon (gamepad/keyboard) |
| **Slot-device indicator** | Slot assigned (`AssignedIdle`/`Active`) | Subtle persistent P1/P2 icons showing which device drives each slot (loadout screen) |
| **"P2 joined" confirmation** | `PlayerJoined` event | Brief flash + slot indicator update |
| **Reconnect prompt** | `DeviceDisconnected` (mid-run → `Suspended`) | Centered "P2 controller disconnected — reconnect to continue · [Confirm] quit to menu" |
| **Per-scheme control hints** | Slot's claimed scheme | Loadout screen verb hints (Fire/Shield/Revive) rendered per scheme — pad glyphs vs key caps |

## Acceptance Criteria

*Evidence classification (per testing standards): this is a **Logic**-type system — automated unit/integration tests are the BLOCKING gate. Criterion 10 (bindings) is Config/Data → smoke check. "Debug overlay" = a dev-only AimDirection/Move readout required by several criteria.*

**Aim — mouse (F1):**
1. **GIVEN** KBM scheme, ε=0.05, **WHEN** the cursor rests >ε world units from the tank, **THEN** the debug overlay's `AimDirection` equals `normalize(cursorWorld − tankPos)` within ±0.01 per component.
2. **GIVEN** the cursor within ~3 px of tank center (1080p, default zoom), **WHEN** frames advance with the mouse still, **THEN** `AimDirection` is identical frame-over-frame — no jitter or spin.

**Aim — gamepad (F2.2):**
3. **GIVEN** gamepad, dz=0.20, **WHEN** the right stick deflects past dz then releases to rest, **THEN** `AimDirection` holds the last non-zero direction indefinitely. *(Also covers keyboard-split standstill retain-last.)*

**Move processing (F2):**
4. **[Automated property]** **GIVEN** any scheme, **WHEN** 1000 frames of arbitrary simulated input are sampled, **THEN** |Move| ∈ {0, 1±1e-6} every frame — never fractional (keyboard chords, normalized diagonals, and stick included).
5. **[Automated]** **GIVEN** a simulated stick report of |s|=1.1 (square-gate diagonal, injected via debug override), **WHEN** sampled, **THEN** |Move| ≤ 1+1e-6.

**Keyboard-split aim (F3, D3):**
6. **GIVEN** keyboard-split P1 holding W+D, **WHEN** frames advance, **THEN** `AimDirection` = (0.707, 0.707)±0.01 — and across all 8 chords, aim is always one of the 8 quantized 45° directions.
7. **GIVEN** keyboard-split, moving up-left with Fire held, **WHEN** movement switches to down, **THEN** `AimDirection` stays up-left every frame until Fire releases; on release, the next frame's `AimDirection` = current move direction.
8. **GIVEN** keyboard-split from standstill, **WHEN** Fire is pressed, **THEN** `AimDirection` keeps its previous value — no zero-snap.

**Aim snap (all schemes):**
9. **[Automated, frame-stepped capture]** **GIVEN** any scheme, **WHEN** the aim target changes by ≥45°, **THEN** frame-stepped capture shows zero intermediate values between old and new direction.

**Bindings (Config/Data smoke check):**
10. **GIVEN** each scheme's default table (KBM: WASD/mouse/LMB/RMB/E/Esc · Gamepad: LStick/RStick/RT/LT/A/Start · KB-left: WASD/Space/LShift/E/Esc · KB-right: Arrows/Enter/RShift/`/`/Esc), **WHEN** each binding is exercised, **THEN** the bound verb — and no other — fires. *(A swapped Shield/Revive binding fails this check.)*

**Slots & join:**
11. **GIVEN** fresh launch at menu, **WHEN** two distinct devices activate in sequence, **THEN** the first drives P1, the second claims P2, and the "P2 joined" confirmation + slot indicator visibly update.
12. **GIVEN** an active run, **WHEN** an unassigned device presses any button, **THEN** no slot is claimed and no gameplay verb changes.
13. **GIVEN** P2 assigned at loadout, **WHEN** P2 holds Cancel to unjoin, **THEN** the slot indicator clears, the join prompt re-appears, and the device can re-claim.
14. **GIVEN** P1 at loadout, **WHEN** P1's device triggers Cancel-unjoin, **THEN** no state change occurs — P1 cannot unjoin.
15. **GIVEN** both slots taken with a third device ignored, **WHEN** P2 unjoins, **THEN** the previously ignored device may claim the freed slot.

**Contention:**
16. **GIVEN** both slots taken, **WHEN** a third device activates, **THEN** it produces zero verb changes on either slot.
17. **GIVEN** P1's pad bound, **WHEN** P1 mashes buttons during the join window, **THEN** P1's device cannot also claim P2 and P1's verbs are unaffected.

**Disconnects:**
18. **GIVEN** an active dual-pad run, **WHEN** P2's pad disconnects, **THEN** the run pauses and the reconnect prompt appears immediately; **[Automated]** pause lands within 1 frame of the event; **WHEN** the pad reconnects, **THEN** resume succeeds and P2's verbs flow again.
19. **GIVEN** P2's pad claimed at loadout, **WHEN** it disconnects, **THEN** the slot releases to `Unassigned` immediately, the indicator clears, and P2's in-progress picks are discarded.

**Events & edges:**
20. **[Automated, injected edges]** **GIVEN** both players, **WHEN** Pause is pressed on the same frame, **THEN** exactly one pause toggle occurs.
21. **[Automated]** **GIVEN** an edge verb (Shield), **WHEN** press+release occur within a single frame, **THEN** the edge is still delivered with its frame timestamp — no dropped edges.
22. **GIVEN** Fire/Move/Revive held, **WHEN** window focus is lost, **THEN** all held verbs read neutral; on refocus, no stuck-held state persists.

**Cross-system contracts (D1–D7):**
23. **[Automated property]** **GIVEN** any scheme, **WHEN** 1000 frames of arbitrary input are sampled, **THEN** `AimDirection` is unit-length (1±1e-6) and never (0,0).
24. **[Automated integration]** **GIVEN** Tank Locomotion and Combat polling the same verb in one frame, **THEN** both observe identical values.
25. **[Automated]** **GIVEN** the fit-camera zoom changed this frame, **WHEN** mouse aim is sampled, **THEN** it uses the new screen→world mapping — no one-frame aim lag.
26. **[Automated]** **GIVEN** the tank is moving, **WHEN** mouse aim is sampled, **THEN** `aimOrigin` equals the tank's current-frame position.

**Performance:**
27. **[Automated]** **GIVEN** min-spec PC and WebGL development builds, **WHEN** both players provide maximal simultaneous input over 600 frames, **THEN** mean input-processing ≤ 0.1 ms/frame (p95 ≤ 0.2 ms) via profiler markers.

## Open Questions

| Question | Owner | Target |
|---|---|---|
| Keyboard-split default bindings — validate cluster comfort + ghosting on real hardware | 2P co-op playtest (deferred validation milestone) | Before Vertical Slice |
| WebGL gamepad reality-check — browser/gamepad reliability matrix; does "gamepad primary" hold on Web? | WebGL build spike | Vertical Slice |
| MVP rumble scope — none, or light (hit/shield)? | Juice / Game-Feel GDD (#13 in design order) | At Juice GDD authoring |
| Rebinding scope when menus arrive — full per-verb remap vs preset layouts | Menus & Lobby UX GDD (VS tier) | Vertical Slice design |
| Controller glyph strategy — Xbox vs PlayStation vs Switch prompt art | HUD / Menus GDDs | Vertical Slice |
