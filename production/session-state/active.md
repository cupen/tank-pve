# Session State

*Last updated: 2026-07-28*

## Current Phase
**Systems Design** — Systems index: 21 systems (14 MVP / 2 VS / 3 Alpha / 3 Full Vision), progress **3/14 MVP**. ① Co-op Input ✅ · ② Arena ✅ · ③ Weapons Arsenal ✅ (all Designed, pending review). **Next: ④ Tank Locomotion** via `/design-system tank-locomotion` (S-effort；原型已预先解决探索；拥有 moveSpeed/accel/RECOIL_SCALE/aimOrigin/velocity 模型). Remaining: ④ Tank Locomotion → ⑤ Combat → ⑥ Shield → ⑦ Health/Revive → ⑧ Boss AI → ⑨ Camera → ⑩ Loadout → ⑪ Run Manager → ⑫ HUD → ⑬ Juice → ⑭ Audio.
**✅ 待定修订已落实（2026-07-30）**：Co-op Input GDD 已新增 `SwitchWeapon` verb（pressed-edge）+ 5 种配置默认绑定（KBM: Q · Gamepad: RB · KB-left: Q · KB-right: `.`）；Weapons Arsenal GDD 三处"需修订"措辞同步更正为已落实。

## Just Completed
- **Co-op Input 修订（2026-07-30）** → 应 Weapons Arsenal ③ 要求新增 verb `SwitchWeapon`（pressed-edge，按玩家独立、互不去重）+ 5 配置默认绑定（KBM: Q · Gamepad: RB · KB-left: Q · KB-right: `.`）。同步：verb 集/绑定表/下游契约/依赖/边界情况（+2）/验收标准（准则 10 更新 + 新增准则 28）。Weapons Arsenal GDD 三处"需修订"措辞更正为已落实；其开放问题该行标记完成。一致性维持（SwitchWeapon 非 registry 实体，无冲突）。
- **`/design-system weapons-arsenal` (2026-07-28→29, lean) → GDD complete** — 6 件阵容（MG/Shotgun/Rail/Ricochet/Lob/Boomerang）全字段数据表；自由切换（新 verb `SwitchWeapon`，切换不重置 fire_interval 防刷爆发）；无限弹药；MG damage=1（带心 4.09 DPS）；6 件现实 DPS 全落 ±20% 带 [3.27, 4.91]；**跨系统请求：Boss AI 2P HP = 1500–1800**；33 条验收标准（13–18 行为结算类标 depends-on-Combat 不阻塞，Combat GDD 继承）。systems-designer 已咨询（D 节数值），qa-lead 已咨询（H 节 PASS-WITH-ADDITIONS 全部纳入）。Registry: 6 items + 6 formulas + 3 constants。Index: 第 3 行 + 4 行依赖修订（8/12/13 += Weapons Arsenal (soft)；3 += Co-op Input (soft)），tracker 3/14。CD-GDD-ALIGN skipped (lean)。
- **文档中文化 4/4 ✅ 队列完成**（2026-07-28）→ `design/gdd/arena.md` 已译为中文（双语标题；常量名/锚点名/系统名/GWT 与 [Automated] 标记保持英文；数值与派生事实原样保留）。四份既有文档全部中文化完毕。
- **文档中文化 3/4**（2026-07-28）→ `design/gdd/coop-input.md` 已译为中文（双语标题；verb/系统名/变量名/配置名/GIVEN-WHEN-THEN 与 [Automated] 标记保持英文）。顺带修正 2 处原文遗留：Tuning Knobs 悬空引用 "Section C" → 核心规则一节；UI Requirements "four required prompts" 与表中 5 行不符 → 改为计数中性表述。
- **文档中文化 2/4**（2026-07-28）→ `design/gdd/systems-index.md` 已译为中文（双语标题；系统名/Agent 名/技能名/文件路径保持英文）。剩余队列：coop-input → arena。
- **文档中文化 1/4**（2026-07-28）→ `design/gdd/game-concept.md` 已译为中文（双语标题、术语保留英文）；顺带更正 Status: Draft → 已批准 Approved（2026-07-15 design-review）。
- `/design-system arena` (2026-07-22, lean) → **GDD complete** — half-extent 16 (validated), edge-flush clamp (no slide-boost), spawns P1(−4,−12)/P2(+4,−12)/Boss(0,+8) w/ 20.4u reaction window, uniform despawn ±20, anchors incl. boss-bar (0,16.6), F1–F3 + frame-rate independence, 23 acceptance criteria (qa-lead PASS-WITH-ADDITIONS incorporated). Registry: 3 formulas + 5 constants. Index: Combat/Camera/HUD deps += Arena.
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
- **Weapons Arsenal (2026-07-28→29)**: 6 件阵容定案 MG/Shotgun/Rail/Ricochet/Lob/Boomerang（布雷方案因 boss 移动未定被否）· 双武器局中**自由切换**（新增 `SwitchWeapon` verb → Co-op Input 待修订）· 切换不重置 fire_interval（防爆发叠加）· 无限弹药无换弹 · Boomerang 多发并存 + 两段对称伤害 · Rail pierce=命中续飞 · MG 0° 散布 · MG damage=1 为全池锚点（现实 DPS 4.09，±20% 均衡带）· 行为结算类验收标准（13–18）depends-on-Combat 不阻塞本系统 Done
- **文档语言约定 (2026-07-22)**: 所有输出文档用中文撰写 — 双语章节标题（如 `## 概述 Overview`，保技能兼容）· 技术术语保留英文（deadzone, hit-stop, frame 等）· 公式名/变量名/registry 键/文件名保持英文。范围：新文档 + 翻译已有 4 份（~~game-concept~~ ✅、~~systems-index~~ ✅、~~coop-input~~ ✅、~~arena~~ ✅，全部于 2026-07-28 完成 —— 翻译队列已清空）。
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

## Files Touched This Session (2026-07-28)
- `design/gdd/coop-input.md` — 修订：新增 `SwitchWeapon` verb + 绑定 + 契约 + 边界 + 验收（2026-07-30）
- `design/gdd/weapons-arsenal.md` — Weapons Arsenal GDD（新建，全部 11 节完成；Status: 已设计 Designed 待评审）+ 三处"需修订"措辞更正（2026-07-30）
- `design/registry/entities.yaml` — +6 items（6 武器）+ 6 formulas（F1/F2/F3/F5/F9/F10）+ 3 constants（weapon_pool_size/mg_baseline_dps/balance_band_tolerance）
- `design/gdd/systems-index.md` — 第 3 行状态/链接/依赖 + 第 8/12/13 行依赖修订 + tracker 3/14
- `design/gdd/arena.md` — 全文译为中文（双语标题保留英文）
- `design/gdd/coop-input.md` — 全文译为中文（双语标题保留英文）；顺带修正 2 处原文遗留（见 Just Completed）
- `design/gdd/game-concept.md` — 全文译为中文（双语标题保留英文）；Status 更正为已批准 Approved
- `production/session-state/active.md` — this file

<details><summary>Files touched 2026-07-22 (GDD session: coop-input + arena)</summary>

- `design/gdd/coop-input.md` — Co-op Input GDD (created, complete)
- `design/gdd/arena.md` — Arena GDD (created, complete)
- `design/gdd/systems-index.md` — rows 1+2 status/links, deps amendments (11, 16 += Co-op Input; 5, 9, 12 += Arena), UX flag, tracker 2/14
- `design/registry/entities.yaml` — 6 formulas + 6 constants registered (coop-input: 3F/1C; arena: 3F/5C)
- `production/session-state/active.md` — this file
</details>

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

<!-- CONSISTENCY-CHECK: 2026-07-30 | GDDs checked: 3 | Conflicts found: 0 | Verdict: PASS -->
