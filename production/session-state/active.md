# Session State

*Last updated: 2026-07-31*

## Current Phase
**Systems Design** — Systems index: 25 systems (18 MVP / 2 VS / 3 Alpha / 2 Full Vision), progress **4/18 MVP**（2026-07-31 概念扩展：+4 新 MVP 系统——Overworld World / World Enemies / Dungeon Generation / Dungeon Descent；MVP 重构为"1 overworld 区域 + 1 地下层 + 1 三阶段 boss"；详见 game-concept.md）. ① Co-op Input ✅ · ② Arena ✅ · ③ Weapons Arsenal ✅ · ④ Tank Locomotion ✅ (all Designed, pending review). **Next: ⑤ Combat & Projectiles** via `/design-system tank-locomotion` (lean, S-effort) — `design/gdd/tank-locomotion.md` GDD 完成（全部 11 节写入，2026-07-31）。已定：恒定加速度闭式积分（非 Euler，1e-4 契约）· 对称减速 · 实体推开 · 速度冲量消费 F10 · `r=0.5` · `RECOIL_SCALE=6`（安全 [4,8]）· `aimOrigin`=坦克中心 · 求值顺序 D7。systems-designer 已咨询（D 节）。Phase 5 完成（registry +3 常量 +4 referenced_by + recoil_displacement output_range [0,0.80]→[1.2,4.8] 修正；Index row 4 + row 11 + tracker 4/14；CD-GDD-ALIGN skipped lean）。Remaining: ⑤ Combat → ⑥ Shield → ⑦ Health/Revive → ⑧ Boss AI → ⑨ Camera → ⑩ Loadout → ⑪ Run Manager → 〔新〕Overworld World → Dungeon Generation → World Enemies → Dungeon Descent → ⑫ HUD → ⑬ Juice → ⑭ Audio.
**✅ 待定修订已落实（2026-07-30）**：Co-op Input GDD 已新增 `SwitchWeapon` verb（pressed-edge）+ 5 种配置默认绑定（KBM: Q · Gamepad: RB · KB-left: Q · KB-right: `.`）；Weapons Arsenal GDD 三处"需修订"措辞同步更正为已落实。

## Prototype Session Checkpoint（2026-07-31，rev4）
- **概念名**：overworld-exploration（验证 2P 合作 overworld 赶路杀怪手感——co-op 核心 + 世界敌人 + P5）
- **假设（rev4）**：双玩家开独立 tank 射巡逻小怪、躲障碍、绕路 POI、赶路到地下层——co-op 赶路杀怪手感令人满足；2+ 分钟、涌现交叉火力/分工、报告 drive-shoot-travel-together 有趣 → 成立（单人也支持：P2 闲置 spawn）
- **路径**：Engine（Unity 2022.3 LTS），复用 boss-feel 移动/射击/对象池/火花/hit-stop/震屏 + 大世界/障碍/POI/开场/小地图 + Tank 类双实例
- **Scope（rev4）**：大世界 200×120 + ~80 障碍 + ~18 小怪 + 6 POI + 2 独立 tank（P1 WASD+mouse+LMB/RMB；P2 方向键+RShift/RCtrl，aim-follows-move）+ 相机取景双坦 + HP 条 + 倒地2s复活 + 低HP红边 + 地面散点 + juice。砍：boss/地下层内部/菜单/存档/真美术音频/adjacency-revive
- **当前 Phase**：Phase 5 — Implement（rev4 written，待用户运行）
- **目录**：prototypes/overworld-exploration-concept/（OverworldExplorationPrototype.cs rev4 + SETUP.md）


- **概念扩展 brainstorm（2026-07-31）→ game-concept.md 修订 + systems-index 扩展** —— 概念从"纯 boss-rush"扩展为"D4 式 overworld 探索 + 地下层 boss-rush"：结构=drivable 开放区域 overworld + 实例化 procgen 地下层（房间序列开车穿过，楼层末 boss）；boss-rush 搬进地下层作高潮；反支柱"NOT 探索"→"NOT BotW 式无缝无限开放世界，但 bounded 手工开放区域 overworld（D4 式）+ 地下层结构化房间序列 OK"；MVP 重构=1 overworld 区域+1 地下层+1 三阶段 boss（timeline 4-8 周→2-4 月）；重试=地下层级 roguelite（死→重开地下层房间 re-procgen，overworld 进度持久，Hades/Gungeon 式）；加**支柱 5 世界值得探索**（每个探索行为有实在回报，非填充）；Discovery 美学 6→3；Explorers 升共同主要。新增 4 MVP 系统 + 既有重新映射（Arena→地下层房+boss 场；Tank Loco→两层开车；Combat→世界+地下层+boss 敌人；Run Manager→跨层 run；Camera→两层取景）。tracker 4/14→4/18，总 21→25。未验证风险：overworld 探索乐趣 / 地下层 procgen / 世界敌人 telegraph——各自需 prototype。
- **`/design-system tank-locomotion` (2026-07-31, lean, S-effort) → GDD complete** — 11 节全写入（A–K）。恒定加速度闭式积分 F1（非 Euler，1e-4 契约，30/60/120 Hz 一致）· 对称减速（0→满速 0.15s / 反转 0.30s）· 求值顺序 D7（相机→输入→收敛→recoil→积分→坦克-坦克→clamp→aimOrigin）· aimOrigin=本帧最终位置（D5/D7 契约）· 速度冲量消费 F10（RECOIL_SCALE=6，安全 [4,8]；MG 1.5/Rail 4.8 u/s；向后开火 13.8 尖峰有意涌现）· r=0.5（确认 arena/weapons-arsenal 临时值）· 坦克-坦克等量反向推开（无传递无伤害，2-pass 迭代）。states: Controllable/Suppressed（倒地 aimOrigin 冻结）。39 条验收标准（qa-lead PASS-WITH-ADDITIONS 全部纳入；含 dt 异常/NaN/spawn 断言等跨系统契约测试）。Registry: +3 常量（recoil_scale/move_speed/player_collision_radius）+ 4 referenced_by + recoil_displacement output_range [0,0.80]→[1.2,4.8] 修正。Index: row 4 + row 11（Run Manager += Tank Loco）+ tracker 4/14。开放问题: r/RECOIL_SCALE 已落实；Rigidbody kinematic ADR / dt_max / Combat per-shot / netcode 模型 / hull 平滑常数 / 倒地可推 playtest 待决。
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
5. 世界值得探索 / The world rewards curiosity（2026-07-31 概念扩展新增——每个探索行为有实在回报，非填充；探索产出是选项不是数值，守 P3）

## Next Steps (design order from systems index)
1. ✅ `/setup-engine` → ✅ `/prototype tank-boss-feel` (PROCEED) → ✅ `/design-review` concept (APPROVED) → ✅ `/map-systems` (index written)
2. `/design-system combat` ← **NEXT** (design order: ~~① Co-op Input~~ ✅ → ~~② Arena~~ ✅ → ~~③ Weapons Arsenal~~ ✅ → ~~④ Tank Locomotion~~ ✅ → ⑤ Combat & Projectiles → ⑥ Shield → ⑦ Health/Revive → ⑧ **Boss AI (L, top risk)** → ⑨ Camera → ⑩ Loadout & Unlocks → ⑪ Run Manager → ⑫ HUD → ⑬ Juice → ⑭ Audio)
3. `/art-bible` (can run any time; visual identity seed already in concept)
4. (Optional) `/gate-check systems-design` — formal CD/TD sign-off on the system set
5. Later: `/create-architecture` (netcode-model ADR; **event-driven damage flow** is a recorded requirement) → `/architecture-decision` ×N → `/architecture-review` → `/vertical-slice`

## Open Questions (for later phases)
- Netcode model: authoritative server+prediction vs rollback? → `/create-architecture` ADR
- ~~Solo play: bot partner or solo-scaled difficulty?~~ **RESOLVED 2026-07-21**: solo-scaled 1P, Alpha tier
- Co-op input scheme: 2 gamepads vs keyboard-split → Co-op Input GDD (first in design order)
- Co-op (2P) validation: **DEFERRED per user (2026-07-15)** → vertical slice / end; tracked in concept doc Open Questions, not a blocker

## Files Touched This Session

<details><summary>Files touched 2026-07-31 (tank-locomotion GDD session)</summary>

- `design/gdd/tank-locomotion.md` — Tank Locomotion GDD（新建，全部 11 节完成；Status: 已设计 待评审）
- `design/registry/entities.yaml` — +3 常量（recoil_scale/move_speed/player_collision_radius）+ 4 referenced_by（move_binary/aim_gate/mouse_aim_direction/clamp_to_bounds += tank-locomotion）+ recoil_displacement output_range [0,0.80]→[1.2,4.8] + revised + last_updated
- `design/gdd/systems-index.md` — row 4 状态/链接 + row 11 Run Manager += Tank Locomotion + tracker 4/14 + Last Updated + 依赖图散文
- `production/session-state/active.md` — this file
</details>

<details><summary>Files touched 2026-07-31 (concept-expansion brainstorm session)</summary>

- `design/gdd/game-concept.md` — 概念扩展重写（电梯演讲/核心身份/幻想/卖点/MDA/动机/core loop/支柱+反支柱/MVP/范围层级/风险/技术/参考/next steps；+支柱 5；反支柱修订；MVP 重构；timeline 4-8 周→2-4 月）
- `design/gdd/systems-index.md` — +4 新 MVP 系统（Overworld World/World Enemies/Dungeon Generation/Dungeon Descent）+ 既有重新映射注记 + 依赖图 + 设计顺序 + 高风险表 + tracker（4/14→4/18，21→25）+ 状态头概念扩展注
- `production/session-state/active.md` — this file
</details>

## Files Touched (2026-07-28)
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
<!-- CONSISTENCY-CHECK: 2026-07-31 | GDDs checked: 4 (tank-locomotion added) | Conflicts found: 0 blocking (1 minor non-blocking recoil_displacement range expression; 2 stale open-question rows) | Verdict: PASS -->
