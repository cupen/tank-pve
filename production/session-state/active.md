# Session State

*Last updated: 2026-07-22*

## Current Phase
**Systems Design** — Systems index: 21 systems (14 MVP / 2 VS / 3 Alpha / 3 Full Vision), progress 1/14 MVP complete + 1 in design. ① Co-op Input GDD COMPLETE (Designed, pending review). **Active task: designing `arena` GDD** (system ②, MVP/Foundation, S-effort). Current section: **Overview ✅ · Player Fantasy ✅** — next: Detailed Design (spawn layout is the live question). Prototype grounding: half 16, script clamp, bullets despawn at +4, camera clamps to walls. Next after: ③ Weapons Arsenal → ④ Tank Locomotion → ⑤ Combat → ⑥ Shield → ⑦ Health/Revive → ⑧ Boss AI → ⑨ Camera → ⑩ Loadout → ⑪ Run Manager → ⑫ HUD → ⑬ Juice → ⑭ Audio.

## Just Completed
- `/design-system coop-input` (2026-07-22, lean) → **GDD complete** — 5 device configs (incl. keyboard-split "FC mode": aim-follows-move + strafe-lock), menu/loadout join only, fixed MVP bindings, binary move (dz 0.20), mouse ε 0.05, aim snap normative, downstream contract D1–D7. systems-designer consulted (Formulas), qa-lead consulted (Acceptance Criteria — PASS-WITH-ADDITIONS, all incorporated). CD-GDD-ALIGN skipped (lean).
- `/map-systems` (2026-07-21, lean) → **systems index written** — enumeration (14 MVP + 7 post-MVP), dependency map (acyclic; event-driven damage flow required), design order 1–14, high-risk register (5), progress tracker 0/21. Review-mode gates skipped (TD-SYSTEM-BOUNDARY, PR-SCOPE, CD-SYSTEMS).

## Decomposition Decisions (2026-07-21)
- **Solo play RESOLVED**: solo-scaled 1P mode in **Alpha** — no bot partner AI. Boss AI gets a player-count scaling hook from day one.
- **HUD**: minimal HUD in MVP (HP, boss HP, shield CD, revive prompt, phase sting); full menus stay Vertical Slice.
- **Persistence**: folded into Loadout & Unlocks (no separate Save GDD).
- **Fold-ins**: damage resolution/weak points → Combat; telegraph rendering → Boss AI (data) + HUD/Juice (pixels).

## Prototype — tank-boss-feel — ✅ COMPLETE → **PROCEED** (2026-07-15)
- **Verdict**: PROCEED. Hypothesis CONFIRMED ("非常成立"). Best: 走位躲弹反击 + 开盾死里逃生. Worst: 卡顿 (fixed via pooling + hit-stop rate-limit). Report: `prototypes/tank-boss-feel-concept/REPORT.md`
- **Caveats (unproven)**: co-op (2P) feel, networked feel — deferred to vertical slice / 2P prototype
- **Validated tuning**: moveSpeed 9 · accel 60 · fireRate 0.11 · projectileSpeed 17 · recoil 0.25 · telegraph 0.85s / beam 0.35s / cooldown 2.0s · shield 1.2s / 3s · arena half 16 · camera fit-zoom 7/18/3.5 · hit-stop 0.05s rate-limited 0.3s · boss HP 1000

## Key Decisions (cumulative)
- **Concept**: 2D top-down **co-op boss-rush** tank action (roguelite retry) — NOT deathmatch
- **Platform**: PC (Steam) + WebGL · **Engine**: **Unity 2022.3 LTS** (URP 2D, Physics2D)
- **Visual**: clean vector / flat (lean seed; full identity in `/art-bible`)
- **Co-op model**: mirror coordination (identical kits; cooperation via positioning)
- **Online**: in scope, **sequenced second** (Vertical Slice) — prove fun locally first
- **PvP**: future seasoning, NOT MVP · **Timeline**: MVP ~4–8 weeks; full vision = months
- **Review mode**: `lean` (directors only at `/gate-check`)

## Pillars (locked)
1. 合作即核心 / Cooperation is the core
2. 公平可学 / Fair, learnable telegraphs
3. 精通胜于数值 / Mastery over stats
4. 小而锋利的武器池 / Small, sharp arsenal

## Next Steps (design order from systems index)
1. ✅ `/setup-engine` → ✅ `/prototype tank-boss-feel` (PROCEED) → ✅ `/design-review` concept (APPROVED) → ✅ `/map-systems` (index written)
2. `/design-system coop-input` ← **NEXT** (design order: ① Co-op Input → ② Arena → ③ Weapons Arsenal → ④ Tank Locomotion → ⑤ Combat & Projectiles → ⑥ Shield → ⑦ Health/Revive → ⑧ **Boss AI (L, top risk)** → ⑨ Camera → ⑩ Loadout & Unlocks → ⑪ Run Manager → ⑫ HUD → ⑬ Juice → ⑭ Audio)
3. `/art-bible` (can run any time; visual identity seed already in concept)
4. (Optional) `/gate-check systems-design` — formal CD/TD sign-off on the system set
5. Later: `/create-architecture` (netcode-model ADR; **event-driven damage flow** is a recorded requirement) → `/architecture-decision` ×N → `/architecture-review` → `/vertical-slice`

## Open Questions (for later phases)
- Netcode model: authoritative server+prediction vs rollback? → `/create-architecture` ADR
- ~~Solo play: bot partner or solo-scaled difficulty?~~ **RESOLVED 2026-07-21**: solo-scaled 1P, Alpha tier
- Co-op input scheme: 2 gamepads vs keyboard-split → Co-op Input GDD (first in design order)
- Co-op (2P) validation: **DEFERRED per user (2026-07-15)** → vertical slice / end; tracked in concept doc Open Questions, not a blocker

## Files Touched This Session (2026-07-22)
- `design/gdd/coop-input.md` — Co-op Input GDD (created, complete)
- `design/gdd/systems-index.md` — row 1 status/doc link, rows 11+16 deps += Co-op Input, UX flag, tracker 1/14
- `design/registry/entities.yaml` — 3 formulas (move_binary, aim_gate, mouse_aim_direction) + 1 constant (gamepad_deadzone) registered
- `production/session-state/active.md` — this file

<details><summary>Files touched 2026-07-21 (systems decomposition session)</summary>

- `design/gdd/systems-index.md` — systems index (created)
- `production/session-state/active.md` — this file
</details>

<details><summary>Files touched 2026-07-15 (concept + prototype session)</summary>

- `production/stage.txt`, `production/review-mode.txt` — `Concept`, `lean`
- `design/gdd/game-concept.md` — game concept (created, then APPROVED via design-review)
- `CLAUDE.md`, `.claude/docs/technical-preferences.md`, `docs/engine-reference/unity/VERSION.md` — Unity 2022.3 LTS configuration
- `.claude/agents/unity-*-specialist.md` — Version Awareness sections
- `prototypes/tank-boss-feel-concept/` — `TankBossFeelPrototype.cs`, `SETUP.md`, `REPORT.md`; `prototypes/index.md`
</details>
