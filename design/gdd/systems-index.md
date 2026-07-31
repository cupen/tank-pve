# 系统索引 Systems Index：双坦合击 / Two-Tank Strike

> **状态 Status**：草案 Draft（用户已通过 `/map-systems` 批准；正式的总监签核可经 `/gate-check systems-design` 进行）
> **概念扩展 Concept Expansion（2026-07-31）**：概念从"纯 boss-rush"扩展为"D4 式 overworld 探索 + 地下层 boss-rush"——+4 新 MVP 系统（Overworld World / World Enemies / Dungeon Generation / Dungeon Descent）、既有系统重新映射、MVP 重构、加支柱 5。详见 `game-concept.md`。
> **创建 Created**：2026-07-21
> **最近更新 Last Updated**：2026-07-31
> **来源概念 Source Concept**：design/gdd/game-concept.md
> **原型参考 Prototype Reference**：prototypes/tank-boss-feel-concept/REPORT.md（结论：PROCEED）

---

## 分解期间的决定 Decisions Made During Decomposition（2026-07-21）

- **单人模式 Solo play**：solo-scaled 1P 模式，层级 **Alpha** —— 不做 bot 队友 AI。Boss AI
  从第一天起就必须带玩家数量缩放旋钮。（了结概念文档中的开放问题
  “bot 队友还是 solo-scaled 难度？”。）
- **HUD 范围**：MVP 采用**极简 HUD**（玩家 HP、boss HP、护盾冷却、救援提示、
  phase sting）。“UI/菜单”按概念文档的层级表仍是 Vertical Slice 交付物。
- **持久化 Persistence**：并入 **Loadout & Unlocks** —— 不单设存档系统 GDD（MVP 唯一的
  持久化内容是武器解锁池）。
- **评审模式 Review mode**：lean —— 跳过 TD-SYSTEM-BOUNDARY、PR-SCOPE、CD-SYSTEMS 三个 gate。

---

## 概述 Overview

双坦合击是双人本地合作 boss-rush：两辆坦克、一座竞技场、一个多阶段 boss，反复挑战直至
精通。机制上它需要：一个紧凑的手感核心（移动、战斗、护盾——均已通过原型验证）、一个
扛起整场游戏的高风险 Boss AI、一套轻量的 roguelite 元循环（loadout、解锁、即时重试），
以及一个明确服务于支柱 2 可读性（公平、可读的 telegraph）与 Sensation juice 的表现层。
其余一切——线上合作、菜单、单人缩放、难度、boss 多样性、元进度、PvP——都排在本地乐趣
被验证之后，与概念文档的范围层级一致。四大支柱（合作即核心；公平可学的 telegraph；
精通胜于数值；小而锋利的武器池）约束着每个系统的验收标准。

---

## 系统枚举 Systems Enumeration

| # | 系统 System | 分类 Category | 优先级 Priority | 状态 Status | 设计文档 Design Doc | 依赖于 Depends On |
|---|-------------|---------------|-----------------|-------------|---------------------|-------------------|
| 1 | Co-op Input | Core | MVP | 已设计 Designed（待评审） | [design/gdd/coop-input.md](coop-input.md) | — |
| 2 | Arena | Core | MVP | 已设计 Designed（待评审） | [design/gdd/arena.md](arena.md) | — |
| 3 | Weapons Arsenal | Gameplay | MVP | 已设计 Designed（待评审） | [design/gdd/weapons-arsenal.md](weapons-arsenal.md) | Co-op Input (soft) |
| 4 | Tank Locomotion | Core | MVP | 已设计 Designed（待评审） | [design/gdd/tank-locomotion.md](tank-locomotion.md) | Co-op Input, Arena |
| 5 | Combat & Projectiles | Gameplay | MVP | 未开始 Not Started | — | Weapons Arsenal, Tank Locomotion, Co-op Input, Arena |
| 6 | Defensive Shield | Gameplay | MVP | 未开始 Not Started | — | Co-op Input, Tank Locomotion |
| 7 | Health, Down & Revive | Gameplay | MVP | 未开始 Not Started | — | Combat & Projectiles, Tank Locomotion, Co-op Input |
| 8 | Boss AI | Gameplay | MVP | 未开始 Not Started | — | Arena, Combat & Projectiles, Tank Locomotion, Weapons Arsenal (soft) |
| 9 | Dynamic Fit Camera | Core | MVP | 未开始 Not Started | — | Tank Locomotion, Boss AI, Arena |
| 10 | Loadout & Unlocks | Progression | MVP | 未开始 Not Started | — | Weapons Arsenal |
| 11 | Run Manager | Meta | MVP | 未开始 Not Started | — | Health/Down/Revive, Boss AI, Loadout & Unlocks, Arena, Co-op Input, Tank Locomotion |
| 12 | HUD (inferred) | UI | MVP | 未开始 Not Started | — | Health/Down/Revive, Defensive Shield, Boss AI, Run Manager, Arena (soft), Weapons Arsenal (soft) |
| 13 | Juice / Game-Feel Feedback (inferred) | Feedback | MVP | 未开始 Not Started | — | Combat & Projectiles, Tank Locomotion, Defensive Shield, Boss AI, Weapons Arsenal (soft) |
| 14 | Audio (inferred) | Audio | MVP | 未开始 Not Started | — | Combat & Projectiles, Boss AI, Run Manager |
| 15 | **Overworld World**（新增 2026-07-31）| Core | MVP | 未开始 Not Started | — | Tank Locomotion, Dynamic Fit Camera, Run Manager |
| 16 | **World Enemies / Encounters**（新增 2026-07-31）| Gameplay | MVP | 未开始 Not Started | — | Combat & Projectiles, Tank Locomotion, Overworld World |
| 17 | **Dungeon Generation**（新增 2026-07-31）| Core | MVP | 未开始 Not Started | — | Combat & Projectiles, Weapons Arsenal（房间/敌人数据）|
| 18 | **Dungeon Descent**（新增 2026-07-31）| Meta | MVP | 未开始 Not Started | — | Run Manager, Arena, Tank Locomotion, Dungeon Generation |
| 19 | Online Co-op / Netcode | Core | Vertical Slice | 未开始 Not Started | — | Co-op Input, Combat & Projectiles, Health/Down/Revive, Boss AI |
| 20 | Menus & Lobby UX | UI | Vertical Slice | 未开始 Not Started | — | Run Manager, Loadout & Unlocks, Online Co-op / Netcode, Co-op Input |
| 21 | Solo-Scaled 1P Mode | Gameplay | Alpha | 未开始 Not Started | — | Boss AI, Run Manager |
| 22 | Difficulty Modes | Gameplay | Alpha | 未开始 Not Started | — | Boss AI, Combat & Projectiles |
| 23 | Boss Variants / Ladder | Gameplay | Alpha → Full Vision | 未开始 Not Started | — | Boss AI, Run Manager |
| 24 | Meta-Progression | Progression | Full Vision | 未开始 Not Started | — | Loadout & Unlocks |
| 25 | PvP | Gameplay | Full Vision | 未开始 Not Started | — | Online Co-op / Netcode, Combat & Projectiles, Weapons Arsenal |

> **📌 概念扩展重新映射（2026-07-31）**：概念从"纯 boss-rush"扩展为"D4 式 overworld 探索 + 地下层 boss-rush"（详见 `game-concept.md`）。既有系统的角色更新——
> **Arena**（#2）：现亦作"地下层房间 + boss 场"（不只是孤立竞技场；half-extent-16 clamp 泛化为 per-room/per-arena 边界）；
> **Tank Locomotion**（#4）：两层都开车（overworld + 地下层房户），clamp 按场景换；
> **Combat & Projectiles**（#5）：敌人 = 世界敌人 + 地下层敌人 + boss 三类；
> **Run Manager**（#11）：跨层 run 状态（overworld 探索进度持久 + 地下层 roguelite 重试）；
> **Dynamic Fit Camera**（#9）：overworld 取景 + 地下层 boss 战取景。
> 4 份既有 GDD 正文暂不改——待各自修订/扩展时落实上述映射。

> **📌 UX 标记 — Co-op Input（第 1 行）**：该系统会贡献 UI 界面（加入提示、槽位-设备指示器、
> 重连提示、分方案的操作提示）。进入 Pre-Production 后，先为这些界面运行 `/ux-design`
> 再写 epic；story 引用 `design/ux/[screen].md`，而非 GDD。*（记于 2026-07-22。）*

---

## 分类 Categories

| 分类 Category | 描述 Description | 本游戏中的系统 Systems In This Game |
|---------------|------------------|-------------------------------------|
| **Core** | 一切系统赖以建立的地基 | Co-op Input, Arena, Tank Locomotion, Dynamic Fit Camera, Online Co-op / Netcode |
| **Gameplay** | 让游戏好玩的系统 | Combat & Projectiles, Defensive Shield, Health/Down/Revive, Boss AI, Weapons Arsenal, Solo-Scaled 1P, Difficulty Modes, Boss Variants / Ladder, PvP |
| **Progression** | 玩家可选内容如何增长 | Loadout & Unlocks, Meta-Progression |
| **UI** | 面向玩家的信息展示 | HUD, Menus & Lobby UX |
| **Audio** | 声音与音乐系统 | Audio |
| **Meta** | 围绕核心循环的系统 | Run Manager |
| **Feedback**（自定义） | 手感表现：火花、震屏、hit-stop、squash | Juice / Game-Feel Feedback |

*（模板中的 Economy、Persistence、Narrative 三个分类已移除——不适用于本概念。
Persistence 按 2026-07-21 的决定并入 Loadout & Unlocks。）*

---

## 优先级层级 Priority Tiers

| 层级 Tier | 定义 Definition | 目标里程碑 Target Milestone | 设计紧迫度 Design Urgency |
|-----------|-----------------|-----------------------------|---------------------------|
| **MVP** | 核心循环必需：本地 2P 合作、坦克手感、3 阶段 boss、护盾、6 选 2 武器、roguelite 重试 | 首个可玩版本（4–8 周） | 最先设计 |
| **Vertical Slice** | 一段完整打磨的体验 + 线上合作这个 headline 特性 | Vertical slice / demo（+4–6 周） | 第二优先 |
| **Alpha** | 完整机制范围的粗糙版本：单人缩放、难度、boss 变体 | Alpha 里程碑（+6–10 周） | 第三优先 |
| **Full Vision** | Boss 天梯、元进度、PvP 调味 | Beta / 发售（+3–6 个月） | 按需设计 |

---

## 依赖图 Dependency Map

系统按依赖顺序排列——自上而下进行设计与实现。

### 基础层 Foundation Layer（无依赖）

1. **Co-op Input** —— 纯设备路由/抽象；概念的情感核心（2 名玩家、1 张沙发）要求它先于
   其他任何系统被设计。该 GDD 负责的开放问题：双手柄 vs 键盘拆分；KBM 必须是完全
   一等的路径。
2. **Arena** —— 边界 + 出生点；已验证 half-extent 16。
3. **Weapons Arsenal** —— 纯数据：约 6 个武器定义，个性张扬，无最佳用途重叠
   （支柱 4 硬性上限）。

### 核心层 Core Layer（依赖基础层）

1. **Tank Locomotion** —— 依赖于：Co-op Input, Arena。（已验证：moveSpeed 9、accel 60、
   recoil 0.25。）
2. **Combat & Projectiles** —— 依赖于：Weapons Arsenal, Tank Locomotion, Co-op Input。
   武器数值定义开火行为；坦克提供炮口/瞄准原点。拥有命中检测、伤害事件、弱点倍率。
   从第一天起就必须做对象池（原型教训）。
3. **Defensive Shield** —— 依赖于：Co-op Input, Tank Locomotion。（已验证：1.2s 无敌 /
   3s 冷却。）
4. **Health, Down & Revive** —— 依赖于：Combat & Projectiles（订阅伤害事件——单向）、
   Tank Locomotion（救援距离）、Co-op Input（救援交互）。

### 特性层 Feature Layer（依赖核心层）

1. **Boss AI** —— 依赖于：Arena, Combat & Projectiles, Tank Locomotion。通过共享弹道系统
   开火；经由命中事件承受伤害；以玩家位置为目标。Boss HP / 弱点 / 阶段阈值都活在本
   系统内。**必须暴露玩家数量缩放 hook**（供 Alpha 的 Solo-Scaled 1P 使用），并从第一天
   起暴露难度 hook。
2. **Dynamic Fit Camera** —— 依赖于：Tank Locomotion, Boss AI。（已验证：zoom min 7 /
   max 18 / margin 3.5；扩展到 2P 取景。）
3. **Loadout & Unlocks** —— 依赖于：Weapons Arsenal。拥有解锁持久化（并入的存档职责）。
4. **Run Manager** —— 依赖于：Health/Down/Revive, Boss AI, Loadout & Unlocks, Arena,
   Co-op Input, Tank Locomotion（放置/重置/暂停 tick/dt 钳制——待入项，Run Manager 未设计）。Run 状态机：**overworld 探索 → 地下层下探 → 楼层末 boss → 胜/负 → 地下层 roguelite 重试 / overworld 进度持久**（2026-07-31 概念扩展：跨层 run 状态）。
5. **Overworld World**（新 2026-07-31）—— 依赖于：Tank Locomotion, Dynamic Fit Camera, Run Manager。Diablo4 式 bounded 手工开放区域，可驾驶探索；世界敌人、POI（资源/事件/营地）、地下层入口；overworld 探索进度跨地下层重试持久。
6. **Dungeon Generation**（新 2026-07-31）—— 依赖于：Combat & Projectiles, Weapons Arsenal（房间/敌人数据）。procgen 地下层房间布局 + 自然连接 + 楼层；roguelite 重试时重新生成。
7. **World Enemies / Encounters**（新 2026-07-31）—— 依赖于：Combat & Projectiles, Tank Locomotion, Overworld World。overworld 巡逻/遭遇敌人，守可学 telegraph（P2 扩展到 boss 之外）。
8. **Dungeon Descent**（新 2026-07-31）—— 依赖于：Run Manager, Arena, Tank Locomotion, Dungeon Generation。overworld↔地下层转场（入口下探、房间间开车、楼层电梯、出口回升）、地下层级 roguelite 重试逻辑。

### 表现层 Presentation Layer（依赖特性层）

1. **HUD** —— 依赖于：Health/Down/Revive, Defensive Shield, Boss AI, Run Manager。
   MVP 范围按 2026-07-21 决定从简。
2. **Juice / Game-Feel Feedback** —— 依赖于：Combat & Projectiles, Tank Locomotion,
   Defensive Shield, Boss AI。（已验证：hit-stop 0.05s，限频 0.3s；命中/开火时震屏。）
3. **Audio** —— 依赖于：Combat & Projectiles, Boss AI, Run Manager。Juice SFX +
   phase-charge sting + 轻量自适应分层。

### 打磨层 Polish Layer（MVP 之后，依赖已交付的核心）

1. **Online Co-op / Netcode**（Vertical Slice）—— 依赖于：Co-op Input（被网络化的正是
   输入——现在做好抽象将来就有回报）、Combat & Projectiles、Health/Down/Revive、Boss AI。
   WebGL 兼容的传输层（WebRTC/WebSocket）；模型 ADR 推迟到 `/create-architecture`。
2. **Menus & Lobby UX**（Vertical Slice）—— 依赖于：Run Manager, Loadout & Unlocks,
   Online Co-op / Netcode, Co-op Input。
3. **Solo-Scaled 1P Mode**（Alpha）—— 依赖于：Boss AI（缩放 hook）、Run Manager。
   按 2026-07-21 决定：缩放难度，**不做 bot 队友**。
4. **Difficulty Modes**（Alpha）—— 依赖于：Boss AI, Combat & Projectiles。
5. **Boss Variants / Ladder**（Alpha → Full Vision）—— 依赖于：Boss AI（变体框架）、
   Run Manager。
6. **Meta-Progression**（Full Vision）—— 依赖于：Loadout & Unlocks。
7. **PvP**（Full Vision）—— 依赖于：Online Co-op / Netcode, Combat & Projectiles,
   Weapons Arsenal。

---

## 推荐设计顺序 Recommended Design Order

综合依赖排序与优先级。每份 GDD 完成并评审后再开始下一份；同层且相互独立的系统可以
并行设计。

| 顺序 Order | 系统 System | 优先级 Priority | 层 Layer | 负责 Agent | 预估工作量 Est. Effort |
|------------|-------------|-----------------|----------|------------|------------------------|
| 1 | Co-op Input | MVP | Foundation | game-designer | M |
| 2 | Arena | MVP | Foundation | game-designer | S |
| 3 | Weapons Arsenal | MVP | Foundation | game-designer, systems-designer | M |
| 4 | Tank Locomotion | MVP | Core | game-designer | S（原型已预先解决探索） |
| 5 | Combat & Projectiles | MVP | Core | game-designer, systems-designer | M |
| 6 | Defensive Shield | MVP | Core | game-designer | S（数值已验证） |
| 7 | Health, Down & Revive | MVP | Core | game-designer | M（revive 是未验证的合作领域） |
| 8 | Boss AI | MVP | Feature | game-designer, ai-programmer（设计咨询） | **L**（3 阶段 × 2–3 种 pattern；最高风险） |
| 9 | Dynamic Fit Camera | MVP | Feature | game-designer | S（已验证；增加 2P 取景） |
| 10 | Loadout & Unlocks | MVP | Feature | game-designer, economy-designer（解锁节奏咨询） | M |
| 11 | Run Manager | MVP | Feature | game-designer | S |
| 12 | HUD | MVP | Presentation | game-designer, ux-designer | M |
| 13 | Juice / Game-Feel Feedback | MVP | Presentation | game-designer, sound-designer（SFX 规格重叠） | M |
| 14 | Audio | MVP | Presentation | audio-director, sound-designer | M |
| 15 | Overworld World（新 2026-07-31）| MVP | Core | game-designer | M（overworld 探索乐趣未验证——需 prototype） |
| 16 | Dungeon Generation（新 2026-07-31）| MVP | Core | game-designer, systems-designer | M（procgen 未验证——需 prototype） |
| 17 | World Enemies / Encounters（新 2026-07-31）| MVP | Gameplay | game-designer | S–M（世界敌人 telegraph 公平性，P2 扩展） |
| 18 | Dungeon Descent（新 2026-07-31）| MVP | Meta | game-designer | S |

*（工作量：S = 1 个会话，M = 2–3 个会话，L = 4+ 个会话。MVP 之后的系统在 MVP 层级
推进或完成后，经 `/map-systems next` 再行设计。）*

---

## 循环依赖 Circular Dependencies

- **未发现。**
- **长期要求**：伤害/命中流程必须**事件驱动**。Boss AI ↔ Combat 与 Combat → Health
  之所以无环，只是因为 Boss 消费 Combat 的 API/事件、Health 订阅伤害事件——绝不反向。
  如果实现时让 Combat 直接引用 Boss 或 Health，这些就会变成真正的环。已标记给
  `/create-architecture`。

---

## 高风险系统 High-Risk Systems

| 系统 System | 风险类型 Risk Type | 风险描述 Risk Description | 缓解措施 Mitigation |
|-------------|--------------------|---------------------------|---------------------|
| Boss AI | 设计 | 整场游戏压在一场战斗上；telegraph 公平性（支柱 2）必须在 3 个递升阶段中都成立 | 已有原型验证过的 pattern（beam、spiral、curve/扩散；0.85s telegraph）；逐 pattern 的可读性设计测试；vertical slice 验证 |
| 合作涌现乐趣（横跨 Co-op Input、Health/Down/Revive、Camera） | 设计 | mirror coordination / crossfire / revive 未被证明——原型是 1P；概念文档推迟了验证 | 在概念开放问题中跟踪；进入 Production **之前**用 2P 原型或 vertical slice 验证 |
| Combat & Projectiles | 技术 | 弹幕密集的 2D 不做对象池会卡顿（原型教训）；高射速引发 hit-stop 刷屏 | 从第一天起做对象池；hit-stop 限频 0.3s；两者都写进 GDD 验收标准 |
| Online Co-op / Netcode | 技术 | WebGL 禁用原始 UDP——需要 WebRTC/WebSocket 传输；netcode 模型未定；80ms 下的手感未验证 | 排在 MVP 之后；模型 ADR 在 `/create-architecture`；候选：Photon Fusion 或 NGO + WebSocket 适配器 |
| Juice / Game-Feel Feedback | 设计 | 概念文档把游戏手感列为成败攸关的风险 | 原型结论 PROCEED；在 GDD 中固化已验证数值（震屏、hit-stop、火花） |
| Overworld World（新）| 设计 | overworld 探索乐趣未验证（原型只验证 boss-rush）；探索变走廊填充违反 P5 | 小型 prototype 验证探索乐趣；每岔路给回报（P5 检验）|
| Dungeon Generation（新）| 技术+设计 | procgen 房间质量/连接自然度/难度可控性未验证 | prototype 生成器；房间布局规则 + 验收标准 |
| World Enemies（新）| 设计 | 世界敌人 telegraph 公平性（P2 扩展到 boss 之外）| 世界敌人 GDD 守 P2；telegraph 验收 |

---

## 进度追踪 Progress Tracker

| 指标 Metric | 数量 Count |
|-------------|------------|
| 已识别系统总数 | 25 |
| 已开始的设计文档 | 4 |
| 已评审的设计文档 | 0 |
| 已批准的设计文档 | 0 |
| 已设计的 MVP 系统 | 4/18 |
| 已设计的 Vertical Slice 系统 | 0/2 |

---

## 后续步骤 Next Steps

- [x] 评审并批准本系统枚举（2026-07-21 已批准）
- [ ] 按顺序设计 MVP 层级的系统（使用 `/design-system [system-name]` 或 `/map-systems next`）
- [ ] 对每份完成的 GDD 运行 `/design-review`
- [ ] （可选）运行 `/gate-check systems-design`，对系统集做正式总监签核
- [ ] MVP 系统设计完成后运行 `/gate-check pre-production`
- [ ] 在投入 Production 之前，用 `/vertical-slice` 验证最高风险系统（Boss AI、2P 合作乐趣）
