# Game Concept: 双坦合击 / Two-Tank Strike

*Created: 2026-07-15*
*Status: Draft*

---

## Elevator Pitch

> A 2-player local co-op top-down tank boss-rush — you and a friend each pick a
> weapon from a small loud arsenal, then fight a single multi-phase boss tank
> together, dying and retrying until you crack it. Like the classic FC co-op
> tank games you grew up with, **AND ALSO** each run you solve a multi-phase
> boss with a weapon combo — mastery, not grinding, wins. Online play comes
> after the fun is proven.
>
> *10-second test: "You and a friend drive tanks and fight one big boss
> together, over and over, until you master it."*

---

## Core Identity

| Aspect | Detail |
| ---- | ---- |
| **Genre** | 2D top-down co-op boss-rush tank action (roguelite retry loop) |
| **Platform** | PC (Steam) + WebGL (browser) |
| **Target Audience** | Mid-core to hardcore co-op action fans, 18–35 — see Player Profile |
| **Player Count** | Local 2-player co-op (MVP); online 2P co-op (post-MVP); PvP (future seasoning) |
| **Session Length** | 30 min – 2 hr (co-op with a friend) |
| **Monetization** | Premium (none configured yet) |
| **Estimated Scope** | Large (9–12 months, solo) — **MVP ships in ~4–8 weeks**; full vision is months |
| **Comparable Titles** | Cuphead, Enter the Gungeon, 坦克大战 / Battle City (FC) |

---

## Core Fantasy

The FC-memory made real: **two tanks, one screen, pushing through a hard boss
together** — the cooperative triumph of breaking through with a friend and
shared-killing the final boss. The player gets the "we finally beat it"
moment that single-player mastery can't deliver, and the build-crafting itch
of *Borderlands*-style weapon variety (small-scale), all in service of
**challenge & mastery**, not stat accumulation.

This is the answer to "why choose THIS over anything else": the *cooperative*
mastery of one escalating opponent, with a buddy.

---

## Unique Hook

> **"Like the FC co-op tank games, AND ALSO each run you solve a multi-phase
> boss with a small, loud weapon combo — mastery, not grinding, wins."**

- Explainable in one sentence ✓
- Genuinely novel for the tank genre (most tank games are deathmatch or
  defense; few are co-op *boss-rush* with loadout craft) ✓
- Connected to the core fantasy (the boss is the climax of the co-op triumph) ✓
- Affects gameplay, not just aesthetics ✓

---

## Player Experience Analysis (MDA Framework)

### Target Aesthetics (What the player FEELS)

| Aesthetic | Priority | How We Deliver It |
| ---- | ---- | ---- |
| **Sensation** (sensory pleasure) | 3 | Juice: hit sparks, screen shake, snappy audio — feel carries the agile arcade identity |
| **Fantasy** (make-believe, role-playing) | 4 | Light — you're a tank pilot fighting alongside a buddy; not heavy role-play |
| **Narrative** (drama, story arc) | N/A | No story; the "arc" is the boss's escalating phases within a run |
| **Challenge** (obstacle course, mastery) | **1** | The dominant aesthetic — learnable telegraphs, mastery growth, clean-clear chase |
| **Fellowship** (social connection) | **2** | Co-op triumph; the shared victory is the emotional anchor |
| **Discovery** (exploration, secrets) | 6 | Minor — discovering weapon-combo synergies against specific boss phases |
| **Expression** (self-expression, creativity) | 5 | Minor — loadout choice (which 2 weapons) as self-expression |
| **Submission** (relaxation, comfort zone) | N/A | Not a relaxation game — challenge-focused |

### Key Dynamics (Emergent player behaviors)

- Players develop **crossfire / pincer positioning** habits without being told
- Players **informally specialize** (one baits, one flanks) despite identical kits
- Players **experiment with weapon combos** to find synergies per boss phase
- Players **chase clean (no-death) clears** for mastery prestige

### Core Mechanics (Systems we build)

1. Agile arcade tank control — drive + aim + shoot + dodge, with juice
2. Local 2-player co-op — identical kits (mirror coordination), revive window
3. Multi-phase boss with **learnable telegraphs** — 3 escalating phases, each with **2–3 distinct telegraphed attack patterns** (beam, spiral bullet-hell, curving/expanding bullet-hell — validated in prototype)
4. Small loadout system — ~6 weapons, pick 2 per run, each a loud personality
5. Roguelite retry loop — restart + weapon-pool unlock between runs
6. **Defensive shield** (right-click burst) — brief invulnerability (~1.2s, ~3s cooldown) that blocks beams and eats bullets; the "clutch survival" tool that emerged as a star mechanic in the prototype
7. **Dynamic fit-camera** — zooms on player↔boss distance to keep the engagement framed; extends naturally to 2-player co-op framing

> **Prototype-validated tuning** (reference for `/design-system` Tuning Knobs/Formulas):
> moveSpeed 9 · accel 60 · fireRate 0.11 · projectileSpeed 17 · recoil 0.25 · telegraph 0.85s / beam 0.35s / cooldown 2.0s · shield 1.2s / 3s · arena half 16 · camera fit-zoom (min 7/max 18). Full set: `prototypes/tank-boss-feel-concept/REPORT.md`.

---

## Player Motivation Profile

### Primary Psychological Needs Served

| Need | How This Game Satisfies It | Strength |
| ---- | ---- | ---- |
| **Autonomy** (freedom, meaningful choice) | Loadout choice (which 2 weapons), approach (aggressive vs bait-and-punish), positioning decisions | Moderate–High |
| **Competence** (mastery, skill growth) | Boss-pattern learning, execution improvement, zero-death chase | **Core** |
| **Relatedness** (connection, belonging) | Co-op triumph — the shared "we beat it" moment | **Core** (co-op mode) |

### Player Type Appeal (Bartle Taxonomy)

- [x] **Achievers** (goal completion, progression) — *How: mastery growth, weapon unlocks, clean-clear chase*
- [ ] **Explorers** (discovery, secrets) — *Minor: weapon-combo discovery*
- [x] **Socializers** (cooperation, shared experiences) — *How: co-op triumph is the emotional anchor*
- [ ] **Killers/Competitors** (domination, PvP) — *Secondary: future PvP mode serves them; not MVP*

### Flow State Design

- **Onboarding curve**: First attempt uses an intro phase with extra-long telegraphs teaching dodge + shoot; the boss "lets you breathe" before escalating.
- **Difficulty scaling**: Boss phases escalate mechanically; weapon pool grows (more options = deeper mastery, harder to balance).
- **Feedback clarity**: Hit sparks, phase-transition stings, unambiguous damage telegraphs, clear death cause (which pattern killed you).
- **Recovery from failure**: Instant retry (roguelite). Death teaches a pattern. Failure is **educational, not punishing** — you restart in seconds.

---

## Core Loop

### Moment-to-Moment (30 seconds)

Drive tank → dodge boss telegraphed attacks (or **shield** through the one you
can't dodge) → land shots on weak points → crossfire/flank with your partner →
manage positioning (don't get cornered, don't block your partner's shots). The
**shield** (right-click, on cooldown) is the clutch save — timing it is a core
skill. Each tank has independent HP; one player down → partner can revive within
a window; **both down → run ends**.

### Short-Term (5-15 minutes)

One run = one boss attempt (~3–5 min): pick 2 weapons from your unlocked
pool → enter the arena → fight the boss through its phases → **win** (advance
to next form / unlock something) or **die** (retry). The "one more run"
psychology: every death teaches a boss pattern; you come back with a new
weapon combo or better execution.

### Session-Level (30-120 minutes)

Early sessions = learn the boss, unlock weapons. Later sessions = push deeper
into the phase ladder, try new combos, chase clean (no-death) clears. Natural
stopping point = clearing the current phase or a full ladder clear. Hook to
return: *"I almost had phase 3 with the shotgun+rail combo."*

### Long-Term Progression

- **Mastery** (primary): memorize boss patterns, improve execution, chase
  zero-death clears — the main growth axis per "Challenge & Mastery."
- **Options growth** (secondary): unlock more weapons → more build combos.
- **Long-term goal**: clear the full boss phase ladder → unlock hard / final
  form. "Done" = all weapons unlocked + all forms cleared.

### Retention Hooks

- **Curiosity**: next boss phase, untried weapon combo
- **Investment**: unlocked weapons, hard-won mastery pride
- **Social**: co-op partner commitment ("same time tomorrow?")
- **Mastery**: the clean-clear chase

---

## Game Pillars

### Pillar 1: 合作即核心 / Cooperation is the core

Every boss mechanic must be *more interesting to solve with two players* than
alone — not merely "two people playing solo in the same room."

*Design test*: If a mechanic plays identically solo vs co-op, either redesign
it so cooperation helps, or cut it.

### Pillar 2: 公平可学 / Fair, learnable telegraphs

Every hit on the player comes from a clear, learnable telegraph. You get hit
because you misjudged, never because you were surprised.

*Design test*: Could a player who's never seen this attack reasonably react
within the telegraph window? If not, fix the telegraph — don't nerf the damage.

### Pillar 3: 精通胜于数值 / Mastery over stats

Player growth comes from skill and knowledge (patterns, positioning, combo
understanding), never from grinding numbers. The boss doesn't get weaker
because you "farmed."

*Design test*: Better execution vs better gear — we reward the first. Any
"stat-check" solution is a design failure.

### Pillar 4: 小而锋利的武器池 / Small, sharp arsenal

Few weapons, each with a loud personality and a clear use-case. No "strictly
better" overlaps. Hard cap ~6 for MVP.

*Design test*: If two weapons' best-use scenarios overlap, merge or rework
one.

> **Tension check (pillars must pull against each other):** P1 (cooperation)
> vs P3 (individual mastery) — cooperation must *amplify* mastery, not replace
> it. P2 (fairness) vs P3 (challenge) — telegraphs must be fair *but*
> unforgiving. P3 (mastery) vs P4 (arsenal) — the player wins, not the build.

### Anti-Pillars (What This Game Is NOT)

- **NOT 数值刷宝 / RNG stat-stick grinding**: *Borderlands/Diablo* **variety**
  yes, but not RNG stat-stick grinding — that violates Pillar 3 (mastery over stats).
- **NOT PvP mode (MVP)**: Doubles balance work and splits focus; the core is
  PvE co-op. PvP is future seasoning, not MVP.
- **NOT 关卡探索 / open-world level exploration**: Boss-rush tension comes
  from "one enemy, escalating." Level design would blow the weeks budget.
- **NOT 角色分工 / class-role asymmetry**: Violates mirror coordination;
  identical kits are what make this buildable *and* make cooperation pure.

> *(Online multiplayer was initially cut as an anti-pillar under the
> "first-game + weeks" assumption. The user knows netcode, so online is back
> **in scope** — but sequenced second: prove the fun locally, then add
> networking. The anti-pillar that remains is about development order, not
> feature exclusion.)*

---

## Visual Identity Anchor (Lean seed — full identity in `/art-bible`)

- **Visual direction**: 干净矢量 / Clean Vector / Flat
- **One-line visual rule**: *"Readability over ornament — every bullet,
  telegraph, and hit must be legible at a glance, because fair combat
  (Pillar 2) depends on the player reading the screen instantly."*
- **Supporting principles**:
  1. **High-contrast silhouettes** — tanks, boss, projectiles read as
     distinct shapes against the arena. *Design test: can you tell
     friend/foe/bullet apart in a screenshot at 50% opacity?*
  2. **Telegraph clarity** — boss attack windups use unambiguous
     shape/color/flash, never subtle motion. *Design test: a first-time
     player identifies the danger zone within the telegraph window.*
  3. **Flat shading, no busy texture** — reduces visual noise so action
     stays readable at speed. *Design test: if a detail doesn't aid
     legibility or juice, cut it.*
- **Color philosophy**: limited, high-saturation palette; warm = player/danger,
  cool = arena/safe; boss phase changes shift palette to signal escalation.
  *(Full palette defined in `/art-bible`.)*

---

## Inspiration and References

| Reference | What We Take From It | What We Do Differently | Why It Matters |
| ---- | ---- | ---- | ---- |
| **坦克大战 / Battle City (FC)** | 2-player top-down tank co-op; the emotional origin memory | Co-op boss-rush, not base defense | The nostalgia hook is also the audience signal (CN market) |
| **Cuphead** | Boss-rush + mastery + co-op | Tank theme, weapon-combo loadouts | Validates boss-rush+mastery+co-op has a large audience |
| **Enter the Gungeon / Nuclear Throne** | Twin-stick dodge-shoot mastery loop | Co-op + boss focus, not procedural runs | Validates the dodge-mastery core verb |
| **Helldivers** | Co-op + positioning + friendly-fire tension | Single-boss focus | Validates co-op-positioning appeal |

**Non-game inspirations**: FC-era "two buddies against the machine" arcade
ethos; the cooperative triumph of classic coin-op co-op cabinets.

---

## Target Player Profile

| Attribute | Detail |
| ---- | ---- |
| **Age range** | 18–35 |
| **Gaming experience** | Mid-core to hardcore |
| **Time availability** | 30-min–2-hr co-op sessions with a friend (weeknights short, weekends longer) |
| **Platform preference** | PC (Steam) primarily; WebGL for low-friction co-op invites |
| **Current games they play** | Co-op action, roguelites, twin-stick shooters (e.g., Cuphead, Gungeon, Helldivers) |
| **What they're looking for** | A tight **co-op boss mastery** experience — the "we beat it" moment |
| **What would turn them away** | Forced PvP, RNG stat grind, no solo option, long mandatory sessions |

---

## Technical Considerations

| Consideration | Assessment |
| ---- | ---- |
| **Recommended Engine** | **Unity** (user-chosen). ⚠️ The repo's pinned `docs/engine-reference/godot/VERSION.md` is now **stale** for this project — `/setup-engine` will configure Unity + Unity reference docs and update `CLAUDE.md` / `technical-preferences.md`. |
| **Key Technical Challenges** | (1) **WebGL + real-time multiplayer transport** — WebGL can't open raw UDP/ENet; needs WebRTC/WebSocket transport. (2) Netcode model choice (authoritative server + client prediction/interpolation vs rollback). (3) Boss AI quality. (4) **Game feel / juice** — the make-or-break. |
| **Art Style** | 2D clean vector / flat |
| **Art Pipeline Complexity** | Medium — custom 2D flat; solo-achievable (flat style needs fewer animation frames; juice via rotation/squash) |
| **Audio Needs** | Moderate — juice SFX + boss phase-charge music stings; light adaptive layering |
| **Networking** | MVP: **local same-machine co-op only**. Full vision: client-server / relay model, **WebGL-compatible** (candidate: **Photon Fusion** — mature, relay-friendly, WebGL-solid; or Netcode for GameObjects + WebSocket adapter). **Model decision deferred to `/create-architecture`.** |
| **Content Volume** | MVP: 1 boss (3 phases), ~6 weapons, 1 arena. Grows in later tiers. |
| **Procedural Systems** | None — hand-crafted boss phases |

---

## Risks and Open Questions

### Design Risks

- **Single boss feels thin** — the whole game rests on one fight. *Mitigation: 3 escalating phases + weapon-combo variety + clean-clear chase.*
- **Solo player has no partner** — local co-op needs 2 people; accessibility risk. *Open: bot partner or solo-scaled difficulty (design phase).*
- **Core loop may not sustain sessions >30 min** without enough variety. *Validated via prototype.*

### Technical Risks

- **WebGL + real-time netcode transport** — WebRTC/WebSocket constraint; Unity WebGL build size/perf; netcode model choice.
- **Boss AI quality** — a multi-phase boss is the hardest AI to make *good*, and it's the whole game.
- **Game feel** — if the tank doesn't feel great to drive/shoot, nothing else matters. *Prototype this first.*

### Market Risks

- **Boss-rush is a known but niche genre** — needs the co-op hook to stand out.
- **Audience may skew niche** for a paid co-op-only boss game; WebGL (browser) lowers the friction for co-op invites, which helps.

### Scope Risks

- **"Weeks" + WebGL + boss AI + juice + Unity learning curve (first game)** — even with netcode skills, the MVP timeline is tight. *Mitigation: prototype-first path; cut online from MVP entirely.*

### Open Questions

- **Netcode model** — authoritative server+prediction vs rollback? *Answer in `/create-architecture` (ADR).*
- **Solo play** — bot partner or solo-scaled difficulty? *Answer in `/map-systems` or per-system GDD.*
- **Boss variety strategy** — single escalating boss vs small ladder? *MVP = single escalating; ladder is full-vision.*
- **Co-op (2P) validation** — **DEFERRED per user decision (2026-07-15).** 1P feel is PROVEN (prototype: PROCEED), but co-op emergent fun (mirror coordination, crossfire, revive) is unproven. Tracked as a todo, NOT a current blocker. Validate in a 2P prototype or the vertical slice before Production. When picked up: design co-op-specific mechanics (revive, 2P camera framing, friendly-fire rules) — the dynamic fit-camera already extends to framing 2 players + boss.

---

## MVP Definition

**Core hypothesis**: *Two players find cooperative boss mastery fun enough to
retry for 30+ minute sessions.*

**Required for MVP**:
1. Local 2-player co-op (same machine, 2 inputs) — proves the core fun
2. Agile arcade tank feel (drive + shoot + dodge) **with juice**
3. One boss with **3 escalating phases**, each with **2–3 telegraphed attack patterns** (validated in prototype: beam, spiral, curving/expanding)
4. **Defensive shield** (right-click burst) — validated star mechanic in prototype
5. ~6 weapons with distinct personalities; pick 2 per run
6. Roguelite retry loop (restart + weapon-pool unlock)

**Explicitly NOT in MVP** (defer):
- Online multiplayer (sequenced second, after fun is proven)
- PvP mode
- Multiple bosses / levels
- RNG loot / deep meta-progression
- Solo bot partner (open — maybe)

### Scope Tiers (if budget/time shrinks)

| Tier | Content | Features | Timeline (first-game estimate) |
| ---- | ---- | ---- | ---- |
| **MVP** | 1 boss (3 phases), 1 arena, ~6 weapons | Local 2P co-op core loop + roguelite retry | ~4–8 weeks |
| **Vertical Slice** | + online co-op (PC/WebGL), UI/menus, 1–2 new weapons, polish | + netcode, lobby, basic progression | +4–6 weeks |
| **Alpha** | + 1–2 boss variants, more weapons, difficulty modes | + hard mode, solo bot partner | +6–10 weeks |
| **Full Vision** | Small boss ladder (3–4 forms), full weapon roster, online + PvP seasoning | + PvP mode (seasoning), meta-progression | +3–6 months |

> **Timeline honesty**: the user committed to "几周 = MVP/原型 horizon." The
> full vision (online + WebGL + boss variety + PvP) is months. This matches the
> `/start` pipeline: prototype/MVP → validate → vertical slice → production.

---

## Next Steps

Recommended path: **Prototype-First (Path B)** — the agile-arcade tank feel
is the make-or-break and must be validated before writing any GDDs.

1. Run `/setup-engine` to configure **Unity** (swap out the stale Godot
   reference, populate Unity version-aware reference docs, update `CLAUDE.md`
   + `technical-preferences.md`)
2. Run `/prototype tank-boss-feel` — throwaway 1–3 day build: validate the tank
   drives/shoots/dodges with juice, against one boss phase, **local 2P**. **This
   is the single most important validation in the whole project.**
3. **If prototype PROCEEDS** (fun): run `/art-bible`, then continue Path A
   steps 5–10 below, using prototype learnings to inform your GDDs
4. **If prototype PIVOTS**: return to `/brainstorm` with the learnings and
   reshape the concept
5. After full design + architecture: build the `/vertical-slice` to validate
   production readiness before committing to sprints

**Path A (design-first) steps 5–10** (after prototype proceeds):
6. `/map-systems` — decompose the concept into systems (combat, movement,
   networking, boss AI, loadout, roguelite loop…), map dependencies, assign
   priorities, create the systems index
7. `/design-system [system]` — author per-system GDDs in dependency order
8. `/create-architecture` — master architecture blueprint + Required ADR list
   (the **netcode model** ADR is on this list — WebGL transport is a key input)
9. `/architecture-decision (×N)` — one ADR per item on the Required ADR list
10. `/architecture-review` — bootstrap TR registry + Requirements Traceability
    Matrix (required before the Pre-Production gate)
11. `/gate-check` — validate readiness before committing to production

- [ ] Get concept approval from creative-director *(skipped — Lean mode)*
- [ ] `/setup-engine` (Unity)
- [ ] **`/prototype tank-boss-feel`** — validate feel before any GDD
- [ ] If PROCEEDS: `/art-bible` → `/map-systems` → `/design-system` →
      `/create-architecture` → `/architecture-decision` → `/architecture-review`
- [ ] `/vertical-slice` → `/playtest-report` → `/create-epics` → `/create-stories`
      → `/sprint-plan`
