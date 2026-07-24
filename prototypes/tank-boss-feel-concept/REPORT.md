# Concept Prototype Report: 双坦合击 / Two-Tank Strike — tank-boss-feel

> **Date**: 2026-07-15
> **Prototype Path**: Engine (Unity 2022.3 LTS, native)
> **Concept File**: design/gdd/game-concept.md

---

## Hypothesis

"If a player drives an agile-arcade tank (snappy move/aim, low input lag, juicy hit
feedback) and fights a single boss that does ONE clearly-telegraphed attack, the
moment-to-moment combat will feel satisfying — evidenced by the player voluntarily
retrying ≥3 times within 5 minutes, and landing hits + dodging ≥1 telegraph within
~30 seconds of picking up the controls."

---

## Riskiest Assumption Tested

That the tank's drive/shoot/dodge **feel** is intrinsically good. If the tank feels
sluggish or the juice doesn't land, the whole concept (co-op, boss-rush, weapon
variety) is dead on arrival. **Proved out** — the feel is good; the tester loved it
and kept playing/expanding voluntarily.

---

## Approach

**Path chosen:** Engine (Unity 2022.3 LTS, native)
**Reason for path:** Feel IS the hypothesis. Browser latency (HTML) lies about
action-game feel; Paper can't validate moment-to-moment feel. Native Unity = real
feel + learnings transfer to the WebGL production target.

**What was built:** A single self-bootstrapping C# script (`TankBossFeelPrototype.cs`)
that generates the entire scene in code — arena, player tank, boss, telegraphed beam,
HUD, projectiles, particles. Attach to one empty GameObject → Play. No scene setup,
no assets, no prefabs.

Started as v1 (1P, 1 boss, 1 telegraphed beam). Through playtest-driven iteration it
grew (all feel-related, still 1P):

- 3 boss attacks: telegraphed beam, straight spiral bullet-hell, curving/expanding
  bullet-hell (转圈扩散)
- Player shield (right-click, 1.2s, blocks beam + eats bullets)
- Dynamic fit-camera (zooms on player↔boss distance)
- "YOU DIED!" death screen + 3s retry countdown
- Bigger arena (half 9→16)
- Object pooling (500 pre-allocated quads) + hit-stop rate-limit (stutter fixes)

**Shortcuts taken (intentional):**

- Hardcoded values everywhere (exposed as Inspector fields for live tuning)
- Primitive colored-rectangle art (generated white sprite + procedural circle shield)
- Legacy Input Manager (no Input System package setup)
- No menus / save / meta-progression / online / real art / audio
- 1P only — co-op (the concept's emotional core) deliberately deferred
- Self-bootstrapping script (no manual scene wiring)

---

## Result

The tester (the developer) played many rounds across several iterations and
**voluntarily kept playing and requesting more features** — the strongest engagement
signal a feel prototype can produce.

- **Hypothesis: CONFIRMED.** Tester: "非常成立" (very much holds).
- **Best moment (tester quote):** "控制tank花式走位躲开子弹，并打出反击。千钧一发
  之际开盾挡住子弹死里逃生。" — fancy dodging to avoid bullets + counterattacking,
  and a clutch last-second shield block to survive. Maps directly onto the concept's
  core fantasy (agile mastery + high-stakes moments).
- **Worst moment (tester quote):** "卡顿" (stutter). Diagnosed as two throwaway-code
  artifacts, NOT concept flaws: (1) per-shot `new GameObject`+`Destroy` allocation
  (dozens/sec), (2) hit-stop freeze triggered on every rapid-fire hit (~45% of time
  frozen). **Both fixed**: object pooling + hit-stop rate-limit (0.3s).
- **Verdict: PROCEED** ("我很喜欢" / "收尾。进入下一步").

---

## Metrics

| Metric | Value |
|--------|-------|
| Path used | Engine (Unity 2022.3 LTS) |
| Iterations to playable | 1 (ran first try; later iterations were features/polish) |
| Prototype duration | ~1 session (within 1-day cap) |
| Playtesters | 1 internal (developer) |
| Feel assessment | Agile-arcade tank feel is satisfying; dodge+counterattack and clutch shield are the highs. Stutter (allocation + hit-stop spam) was the one negative — fixed via pooling + rate-limit. |
| Hypothesis verdict | **CONFIRMED** |

---

## Recommendation: PROCEED

The core feel hypothesis is confirmed: agile-arcade tank combat vs a telegraphed boss
is intrinsically satisfying, and the tester voluntarily kept playing and expanding it.
The best moments (fancy dodging + counterattack, clutch shield survival) are exactly
the concept's core fantasy. The single negative (stutter) was an implementation
artifact of throwaway code, fixed in-session. The concept is worth designing properly.

**Two honest caveats (not blockers, but unproven):**

1. **Co-op is still unvalidated.** This prototype was 1P. The concept's emotional core
   is 2-player co-op (mirror coordination, crossfire, revive). 1P feel ≠ co-op fun.
   The next validation (vertical slice or a 2P prototype) must test co-op specifically.
2. **Networked feel is unvalidated** (and out of scope for a local prototype). Local
   feel says nothing about how combat/prediction feels at 80ms. Matches the concept's
   sequencing (online second), but it's a real open risk for the full vision.

---

## If Proceeding

- **Core tuning values discovered:** moveSpeed 9, accel 60, fireRate 0.11,
  projectileSpeed 17, recoil 0.25; hit-stop 0.05s rate-limited to 0.3s; screen-shake on
  hit/fire; telegraph 0.85s / beam 0.35s / cooldown 2.0s; arena half 16; camera
  fit-zoom (min 7 / max 18 / margin 3.5); shield 1.2s / 3s cooldown; boss HP 1000 (long
  fight); 3 attack types.
- **Assumptions confirmed:** agile-arcade feel is right; telegraphed attacks are
  readable/fair (Pillar 2); dodge+counterattack loop is fun; juice (shake, hit-stop,
  sparks) carries feel.
- **Assumptions disproved:** "one boss attack is enough" — tester immediately wanted
  attack variety (3 types) and a bigger arena. MVP boss needs multiple patterns to stay
  engaging. Also "hit-stop on every hit is good juice" — false for rapid-fire; must
  rate-limit.
- **Emergent mechanics (worth formalizing in GDD):**
  - **Shield (right-click defensive burst)** — emerged as a star mechanic (clutch
    survival). Not in the original concept; add as a core player tool.
  - **Dynamic fit-camera** (zoom on player↔boss distance) — emerged as desirable;
    extends naturally to 2P co-op framing.
  - **Bullet-hell patterns** (spiral + curving/expanding) — emerged as the boss's identity.
- **Production lessons:** object pooling is required for projectile-heavy 2D from day
  one; rate-limit hit-stop on rapid-fire weapons.

**Next steps:**
1. `/design-review design/gdd/game-concept.md` — fold prototype learnings (shield
   mechanic, attack variety, tuning) into the concept doc
2. `/gate-check` — confirm readiness to advance to Systems Design
3. `/art-bible` — define visual identity (clean vector/flat seed already in concept)
4. `/map-systems` — decompose into systems (combat, movement, boss AI, shield, camera,
   loadout, roguelite loop, networking, co-op)
5. `/design-system [mechanic]` — GDD per MVP system; use these tuning values in Tuning
   Knobs/Formulas
6. `/review-all-gdds` — cross-system consistency

---

## Lessons Learned

- **Assumptions broken by building:** "One boss attack suffices for a feel test" — even
  a feel prototype benefits from 2-3 patterns. "Hit-stop on every hit is good juice" —
  wrong for rapid-fire; rate-limit it.
- **Surprised us (not in brainstorm):** the **shield** became a star mechanic (clutch
  survival) — it wasn't in the concept at all. Dynamic zoom camera emerged as a want.
  Projectile-heavy 2D stutters without pooling.
- **Test differently next time:** build pooling + hit-stop rate-limit in from the start
  for projectile tests. **Test co-op earlier** — the concept's heart is 2P, but this
  prototype was 1P; the next prototype/vertical-slice should put two players in the arena.

---

> *Prototype code location: `prototypes/tank-boss-feel-concept/`*
> *This code is throwaway. Never refactor into production.*
