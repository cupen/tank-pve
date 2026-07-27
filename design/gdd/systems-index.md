# Systems Index: 双坦合击 / Two-Tank Strike

> **Status**: Draft (user-approved via `/map-systems`; formal director sign-off available via `/gate-check systems-design`)
> **Created**: 2026-07-21
> **Last Updated**: 2026-07-22
> **Source Concept**: design/gdd/game-concept.md
> **Prototype Reference**: prototypes/tank-boss-feel-concept/REPORT.md (verdict: PROCEED)

---

## Decisions Made During Decomposition (2026-07-21)

- **Solo play**: Solo-scaled 1P mode, tier **Alpha** — no bot partner AI. Boss AI must be
  designed with a player-count scaling knob from day one. (Resolves the concept's open
  question "bot partner or solo-scaled difficulty?".)
- **HUD scope**: **Minimal HUD in MVP** (player HP, boss HP, shield cooldown, revive prompt,
  phase sting). "UI/menus" remains a Vertical Slice deliverable per the concept's tier table.
- **Persistence**: Folded into **Loadout & Unlocks** — no separate Save system GDD (the only
  MVP persistence is the weapon unlock pool).
- **Review mode**: Lean — TD-SYSTEM-BOUNDARY, PR-SCOPE, and CD-SYSTEMS gates skipped.

---

## Overview

Two-Tank Strike is a 2-player local co-op boss-rush: two tanks, one arena, one multi-phase
boss, retried until mastered. Mechanically it needs a tight player-feel core (locomotion,
combat, shield — all prototype-validated), one high-risk boss AI carrying the entire game,
a light roguelite meta loop (loadout, unlocks, instant retry), and a presentation layer
whose explicit job is Pillar 2 legibility (fair, readable telegraphs) and Sensation juice.
Everything else — online co-op, menus, solo scaling, difficulty, boss variety, meta
progression, PvP — is sequenced after the local fun is proven, matching the concept's
scope tiers. The four pillars (cooperation is the core; fair learnable telegraphs; mastery
over stats; small sharp arsenal) constrain every system's acceptance criteria.

---

## Systems Enumeration

| # | System Name | Category | Priority | Status | Design Doc | Depends On |
|---|-------------|----------|----------|--------|------------|------------|
| 1 | Co-op Input | Core | MVP | Designed (pending review) | [design/gdd/coop-input.md](coop-input.md) | — |
| 2 | Arena | Core | MVP | Designed (pending review) | [design/gdd/arena.md](arena.md) | — |
| 3 | Weapons Arsenal | Gameplay | MVP | Not Started | — | — |
| 4 | Tank Locomotion | Core | MVP | Not Started | — | Co-op Input, Arena |
| 5 | Combat & Projectiles | Gameplay | MVP | Not Started | — | Weapons Arsenal, Tank Locomotion, Co-op Input, Arena |
| 6 | Defensive Shield | Gameplay | MVP | Not Started | — | Co-op Input, Tank Locomotion |
| 7 | Health, Down & Revive | Gameplay | MVP | Not Started | — | Combat & Projectiles, Tank Locomotion, Co-op Input |
| 8 | Boss AI | Gameplay | MVP | Not Started | — | Arena, Combat & Projectiles, Tank Locomotion |
| 9 | Dynamic Fit Camera | Core | MVP | Not Started | — | Tank Locomotion, Boss AI, Arena |
| 10 | Loadout & Unlocks | Progression | MVP | Not Started | — | Weapons Arsenal |
| 11 | Run Manager | Meta | MVP | Not Started | — | Health/Down/Revive, Boss AI, Loadout & Unlocks, Arena, Co-op Input |
| 12 | HUD (inferred) | UI | MVP | Not Started | — | Health/Down/Revive, Defensive Shield, Boss AI, Run Manager, Arena (soft) |
| 13 | Juice / Game-Feel Feedback (inferred) | Feedback | MVP | Not Started | — | Combat & Projectiles, Tank Locomotion, Defensive Shield, Boss AI |
| 14 | Audio (inferred) | Audio | MVP | Not Started | — | Combat & Projectiles, Boss AI, Run Manager |
| 15 | Online Co-op / Netcode | Core | Vertical Slice | Not Started | — | Co-op Input, Combat & Projectiles, Health/Down/Revive, Boss AI |
| 16 | Menus & Lobby UX | UI | Vertical Slice | Not Started | — | Run Manager, Loadout & Unlocks, Online Co-op / Netcode, Co-op Input |
| 17 | Solo-Scaled 1P Mode | Gameplay | Alpha | Not Started | — | Boss AI, Run Manager |
| 18 | Difficulty Modes | Gameplay | Alpha | Not Started | — | Boss AI, Combat & Projectiles |
| 19 | Boss Variants / Ladder | Gameplay | Alpha → Full Vision | Not Started | — | Boss AI, Run Manager |
| 20 | Meta-Progression | Progression | Full Vision | Not Started | — | Loadout & Unlocks |
| 21 | PvP | Gameplay | Full Vision | Not Started | — | Online Co-op / Netcode, Combat & Projectiles, Weapons Arsenal |

> **📌 UX Flag — Co-op Input (row 1)**: this system contributes UI surfaces (join prompt, slot-device indicator, reconnect prompt, per-scheme control hints). In Pre-Production, run `/ux-design` for these before writing epics; stories cite `design/ux/[screen].md`, not the GDD. *(Noted 2026-07-22.)*

---

## Categories

| Category | Description | Systems In This Game |
|----------|-------------|----------------------|
| **Core** | Foundation systems everything depends on | Co-op Input, Arena, Tank Locomotion, Dynamic Fit Camera, Online Co-op / Netcode |
| **Gameplay** | The systems that make the game fun | Combat & Projectiles, Defensive Shield, Health/Down/Revive, Boss AI, Weapons Arsenal, Solo-Scaled 1P, Difficulty Modes, Boss Variants / Ladder, PvP |
| **Progression** | How the player's options grow | Loadout & Unlocks, Meta-Progression |
| **UI** | Player-facing information displays | HUD, Menus & Lobby UX |
| **Audio** | Sound and music systems | Audio |
| **Meta** | Systems around the core loop | Run Manager |
| **Feedback** (custom) | Game-feel presentation: sparks, shake, hit-stop, squash | Juice / Game-Feel Feedback |

*(Template categories Economy, Persistence, and Narrative dropped — not applicable to this
concept. Persistence is folded into Loadout & Unlocks per the 2026-07-21 decision.)*

---

## Priority Tiers

| Tier | Definition | Target Milestone | Design Urgency |
|------|------------|------------------|----------------|
| **MVP** | Required for the core loop: local 2P co-op, tank feel, 3-phase boss, shield, 6 weapons/pick-2, roguelite retry | First playable (4–8 weeks) | Design FIRST |
| **Vertical Slice** | One complete polished experience + the online headline feature | Vertical slice / demo (+4–6 weeks) | Design SECOND |
| **Alpha** | Complete mechanical scope in rough form: solo scaling, difficulty, boss variants | Alpha milestone (+6–10 weeks) | Design THIRD |
| **Full Vision** | Boss ladder, meta-progression, PvP seasoning | Beta / Release (+3–6 months) | Design as needed |

---

## Dependency Map

Systems sorted by dependency order — design and build from top to bottom.

### Foundation Layer (no dependencies)

1. **Co-op Input** — pure device routing/abstraction; the concept's emotional core (2 players, 1 couch) requires it before anything else can be designed. Open question this GDD owns: 2 gamepads vs keyboard-split; KBM must be a fully first-class path.
2. **Arena** — bounds + spawn points; validated half-extent 16.
3. **Weapons Arsenal** — pure data: ~6 weapon definitions, loud personalities, no best-use overlap (Pillar 4 hard cap).

### Core Layer (depends on Foundation)

1. **Tank Locomotion** — depends on: Co-op Input, Arena. (Validated: moveSpeed 9, accel 60, recoil 0.25.)
2. **Combat & Projectiles** — depends on: Weapons Arsenal, Tank Locomotion, Co-op Input. Weapon stats define fire behavior; tank supplies muzzle/aim origin. Owns hit detection, damage events, weak-point multipliers. Pooling required from day one (prototype lesson).
3. **Defensive Shield** — depends on: Co-op Input, Tank Locomotion. (Validated: 1.2s invuln / 3s cooldown.)
4. **Health, Down & Revive** — depends on: Combat & Projectiles (subscribes to damage events — one-directional), Tank Locomotion (revive proximity), Co-op Input (revive interaction).

### Feature Layer (depends on Core)

1. **Boss AI** — depends on: Arena, Combat & Projectiles, Tank Locomotion. Fires through the shared projectile system; takes damage via hit events; targets player positions. Boss HP / weak points / phase thresholds live inside this system. **Must expose a player-count scaling hook** (for Alpha's Solo-Scaled 1P) and difficulty hooks from day one.
2. **Dynamic Fit Camera** — depends on: Tank Locomotion, Boss AI. (Validated: zoom min 7 / max 18 / margin 3.5; extends to 2P framing.)
3. **Loadout & Unlocks** — depends on: Weapons Arsenal. Owns unlock persistence (folded-in save responsibility).
4. **Run Manager** — depends on: Health/Down/Revive, Boss AI, Loadout & Unlocks, Arena, Co-op Input. Run state machine: loadout → arena → win/lose → instant retry.

### Presentation Layer (depends on Features)

1. **HUD** — depends on: Health/Down/Revive, Defensive Shield, Boss AI, Run Manager. Minimal MVP scope per 2026-07-21 decision.
2. **Juice / Game-Feel Feedback** — depends on: Combat & Projectiles, Tank Locomotion, Defensive Shield, Boss AI. (Validated: hit-stop 0.05s rate-limited to 0.3s; screen shake on hit/fire.)
3. **Audio** — depends on: Combat & Projectiles, Boss AI, Run Manager. Juice SFX + phase-charge stings + light adaptive layers.

### Polish Layer (post-MVP, depends on the shipped core)

1. **Online Co-op / Netcode** (Vertical Slice) — depends on: Co-op Input (input is what gets networked — a clean abstraction now pays off here), Combat & Projectiles, Health/Down/Revive, Boss AI. WebGL-compatible transport (WebRTC/WebSocket); model ADR deferred to `/create-architecture`.
2. **Menus & Lobby UX** (Vertical Slice) — depends on: Run Manager, Loadout & Unlocks, Online Co-op / Netcode, Co-op Input.
3. **Solo-Scaled 1P Mode** (Alpha) — depends on: Boss AI (scaling hook), Run Manager. Per 2026-07-21 decision: scaled difficulty, **no bot partner**.
4. **Difficulty Modes** (Alpha) — depends on: Boss AI, Combat & Projectiles.
5. **Boss Variants / Ladder** (Alpha → Full Vision) — depends on: Boss AI (variant framework), Run Manager.
6. **Meta-Progression** (Full Vision) — depends on: Loadout & Unlocks.
7. **PvP** (Full Vision) — depends on: Online Co-op / Netcode, Combat & Projectiles, Weapons Arsenal.

---

## Recommended Design Order

Combining dependency sort and priority. Complete and review each GDD before starting the
next; independent systems at the same layer may be designed in parallel.

| Order | System | Priority | Layer | Agent(s) | Est. Effort |
|-------|--------|----------|-------|----------|-------------|
| 1 | Co-op Input | MVP | Foundation | game-designer | M |
| 2 | Arena | MVP | Foundation | game-designer | S |
| 3 | Weapons Arsenal | MVP | Foundation | game-designer, systems-designer | M |
| 4 | Tank Locomotion | MVP | Core | game-designer | S (prototype pre-solved discovery) |
| 5 | Combat & Projectiles | MVP | Core | game-designer, systems-designer | M |
| 6 | Defensive Shield | MVP | Core | game-designer | S (validated tuning) |
| 7 | Health, Down & Revive | MVP | Core | game-designer | M (revive is unvalidated co-op territory) |
| 8 | Boss AI | MVP | Feature | game-designer, ai-programmer (design consult) | **L** (3 phases × 2–3 patterns; top risk) |
| 9 | Dynamic Fit Camera | MVP | Feature | game-designer | S (validated; adds 2P framing) |
| 10 | Loadout & Unlocks | MVP | Feature | game-designer, economy-designer (unlock pacing consult) | M |
| 11 | Run Manager | MVP | Feature | game-designer | S |
| 12 | HUD | MVP | Presentation | game-designer, ux-designer | M |
| 13 | Juice / Game-Feel Feedback | MVP | Presentation | game-designer, sound-designer (SFX spec overlap) | M |
| 14 | Audio | MVP | Presentation | audio-director, sound-designer | M |

*(Effort: S = 1 session, M = 2–3 sessions, L = 4+ sessions. Post-MVP systems are designed
later via `/map-systems next` once the MVP tier is underway or complete.)*

---

## Circular Dependencies

- **None found.**
- **Standing requirement**: damage/hit flow must be **event-driven**. Boss AI ↔ Combat and
  Combat → Health are only acyclic because Boss consumes Combat's API/events and Health
  subscribes to damage events — never the reverse. If implementation makes Combat
  reference Boss or Health directly, these become real cycles. Flagged for
  `/create-architecture`.

---

## High-Risk Systems

| System | Risk Type | Risk Description | Mitigation |
|--------|-----------|------------------|------------|
| Boss AI | Design | The whole game rests on one fight; telegraph fairness (Pillar 2) must hold across 3 escalating phases | Prototype-validated patterns exist (beam, spiral, curving/expanding; 0.85s telegraph); per-pattern legibility design tests; vertical-slice validation |
| Co-op emergent fun (crosses Co-op Input, Health/Down/Revive, Camera) | Design | Mirror coordination / crossfire / revive unproven — prototype was 1P; concept defers validation | Tracked in concept open questions; validate in 2P prototype or vertical slice **before Production** |
| Combat & Projectiles | Technical | Projectile-heavy 2D stutters without pooling (prototype lesson); rapid-fire hit-stop spam | Object pooling from day one; hit-stop rate-limit 0.3s; both written into the GDD's acceptance criteria |
| Online Co-op / Netcode | Technical | WebGL blocks raw UDP — needs WebRTC/WebSocket transport; netcode model undecided; feel at 80ms unvalidated | Sequenced post-MVP; model ADR in `/create-architecture`; candidate: Photon Fusion or NGO + WebSocket adapter |
| Juice / Game-Feel Feedback | Design | Concept names game feel the make-or-break risk | Prototype verdict PROCEED; formalize validated tuning (shake, hit-stop, sparks) in the GDD |

---

## Progress Tracker

| Metric | Count |
|--------|-------|
| Total systems identified | 21 |
| Design docs started | 2 |
| Design docs reviewed | 0 |
| Design docs approved | 0 |
| MVP systems designed | 2/14 |
| Vertical Slice systems designed | 0/2 |

---

## Next Steps

- [x] Review and approve this systems enumeration (approved 2026-07-21)
- [ ] Design MVP-tier systems in order (use `/design-system [system-name]` or `/map-systems next`)
- [ ] Run `/design-review` on each completed GDD
- [ ] (Optional) Run `/gate-check systems-design` for formal director sign-off on the system set
- [ ] Run `/gate-check pre-production` when MVP systems are designed
- [ ] Validate the highest-risk systems (Boss AI, 2P co-op fun) with `/vertical-slice` before committing to Production
