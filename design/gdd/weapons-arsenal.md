# 武器库 Weapons Arsenal

> **状态 Status**：已设计 Designed（待评审 —— 在新会话中运行 `/design-review design/gdd/weapons-arsenal.md`）
> **作者 Author**：cupen + Claude (design-system skill)
> **最近更新 Last Updated**：2026-07-29
> **承载支柱 Implements Pillar**：支柱 4（小而锋利的武器池 / Small, sharp arsenal）；服务支柱 3（精通胜于数值 / Mastery over stats）

## 概述 Overview

武器库是游戏的武器定义层：一组**纯数据**的武器规格——约 6 件个性鲜明的武器（支柱 4 硬性上限），每件占据独一无二的战术位。它承担三项职责：**武器定义**——一件武器的全部数值与行为参数（伤害、射速、弹速、弹数/散布、后坐力、射程等），Combat & Projectiles 按此执行开火行为；**个性分化**——每件武器的最佳使用场景互不重叠，发现重叠即合并或重做（支柱 4 设计检验）；以及**契约表面**——为下游系统提供统一数据接口：Combat 消费武器规格驱动弹道与伤害输入，Loadout & Unlocks 消费同一份数据做呈现与解锁。

玩家以两种方式与武器库交互：在 loadout 中**主动选择**（每局 2 件——概念文档"Autonomy"需求的主要载体），随后在整局中**持续感受**。没有武器库，Combat 只会硬编码一件原型机枪——loadout 选择消失（自主需求死亡）、武器组合发现消失（留存钩子死亡）、roguelite 解锁循环没有可解锁之物，支柱 4 整体不复存在。本系统**不拥有**：伤害结算与命中检测（归 Combat）、解锁持久化（归 Loadout）、弹体视觉与 juice（归 Juice / Game-Feel GDD）——它只拥有"每件武器是什么"这一事实。

## 玩家幻想 Player Fantasy

**"我选的不是数值，是打法。"** 武器库的幻想是**人格化的火力**：每件武器都像格斗游戏里的一个角色——你选它不是因为它的 DPS 表更高，而是因为"我就喜欢这样打"。机枪是行云流水的走位输出，shotgun 是贴脸爆发的亡命一搏，rail 是屏息等待的致命一击。选择即承诺：loadout 界面按下确认的那一刻，你就在对搭档说"这局我这样打"。这是支柱 3（精通胜于数值）在武器上的形状——武器没有等级、没有 RNG 词条，你与武器之间只有*熟练度*：第一周你拿着 shotgun 送死，第十周你用它穿过弹幕贴脸三连发——武器没变，变的是你。

**合作让 6 件武器变成 15 种组合。** 镜像协同（双方装备池相同）不意味着镜像打法：一人选 shotgun 贴脸引诱，一人选 rail 后排收割——非正式分工从武器选择自然涌现，无需任何系统强制。概念文档的留存钩子"我差点就用 shotgun+rail 组合打过第 3 阶段了"正是这个幻想的证词：值得回来的不是"更强的武器"，而是"还没试过的组合"。

**参照系：** *Enter the Gungeon* 的武器身份（每件武器都有记忆点）、格斗游戏的"本命角色"（选择即自我表达）、*Borderlands* 的多样性（但拒绝其 RNG 数值——多样性来自设计，不来自掉落）。

## 详细设计 Detailed Design

### 核心规则 Core Rules

1. **武器池 Weapon pool.** MVP 武器池固定为 **6 件**（支柱 4 硬性上限）：**MG 机枪**、**Shotgun 霰弹**、**Rail 磁轨**、**Ricochet 跳弹**、**Lob 榴弹**、**Boomerang 回旋刃**。每件武器是一份**武器定义（weapon definition）**——纯数据，无武器专属代码分支；Combat & Projectiles 逐字段执行。

2. **武器定义 Weapon definition（数据契约）。** 一件武器由以下字段完整定义：

| 字段组 | 字段 | 类型 | 说明 |
|---|---|---|---|
| 身份 | `weapon_id` | enum 键 | 全系统唯一引用键；netcode 序列化只传它 |
| 身份 | `display_name` / `tagline` | string | loadout 与 HUD 展示用名与个性一句话 |
| 开火 | `fire_mode` | enum {auto, semi} | auto = 按住连发（MG）；semi = 每次 pressed-edge 单发 |
| 开火 | `fire_interval` | float s | 两发最小间隔；按武器独立计时，**切换不重置**（规则 3） |
| 弹体 | `damage` | float | 单弹丸伤害（弱点倍率等在 Combat 结算） |
| 弹体 | `projectile_speed` | float u/s | 弹体速度 |
| 弹体 | `projectiles_per_shot` | int | 单次开火弹丸数（霰弹 >1） |
| 弹体 | `spread_angle` | float ° | 总扇形散布角（多弹丸均匀分布；单发武器为 0） |
| 弹体 | `projectile_radius` | float u | 弹体碰撞半径 |
| 弹体 | `range` | float u | 射程（寿命 = range ÷ speed；不超过 Arena despawn 阈值 ±20） |
| 行为 | `behavior_flags` | flags | {pierce 穿透， bounce:N 墙面弹跳 N 次， arc 抛射， return 回程} |
| 行为 | `aoe_radius` | float u | 落点范围伤害半径（Lob 专用，其余为 0） |
| 手感 | `recoil` | float | 开火后坐（由 Tank Locomotion 消费） |
| 手感 | `juice_class` | enum {light, medium, heavy} | Juice GDD 据此映射 hit-stop/震屏包络；本系统只声明等级，不拥有数值 |

3. **装备与切换 Equip & switch.** Loadout 阶段每名玩家从**已解锁**池中选 **2 件**（解锁状态归 Loadout & Unlocks；**MG 为默认起始武器**，新存档唯一已解锁）。局中持有 2 件：**1 件 Active**（响应 `Fire`）+ **1 件 Stowed**；`SwitchWeapon`（pressed-edge）**同帧**交换。**切换自由但不可刷爆发**：切换无冷却、无动画锁；但每件武器的 `fire_interval` 独立实时计时，**Stowed 期间照常走表、切换绝不重置**——霰弹开一枪立刻切磁轨，霰弹的间隔仍在冷却。爆发叠加被结构性封死，而"按局势换枪"零成本。

4. **弹药 Ammo.** **无限弹药、无换弹、无热度条。** 开火唯一限制是 `fire_interval`。精通轴是站位与时机，不是资源管理。

5. **个性分化规则（支柱 4 执行条款）。** **硬性上限**：池 ≤ 6，想加第 7 件先合并或移除其一。**合并或重做检验**：两件武器最佳场景重叠（同射程带 + 同伤害形态 + 同情境）→ 合并或重做。**无严格更优**：任何武器不得全情境 DPS ≥ 另一件且操作更简单（均衡带见公式节）。**无 RNG**：无数值词条、无品质、无随机掉落——多样性全部来自设计。

### 状态与转换 States and Transitions

武器定义本身无状态（纯数据）；**玩家持武器状态**（每玩家、每局）：

| 状态 State | 含义 Meaning | 进入方式 Entered by | 退出方式 Exited by |
|---|---|---|---|
| `Unequipped` | 未装备 | 会话开始、局结束 | loadout 确认 → `Active` |
| `Active` | 响应 `Fire` 的当前武器 | 装备确认、切换 | `SwitchWeapon` → `Stowed`；局结束 → `Unequipped` |
| `Stowed` | 已装备但收起；`fire_interval` 照常计时 | `SwitchWeapon` | `SwitchWeapon` → `Active`；局结束 → `Unequipped` |

（倒地时能否开火/切换归 Health, Down & Revive GDD 裁定，本系统不设规则。）

### 与其他系统的交互 Interactions with Other Systems

**上游 Upstream：**
- **Co-op Input（软）**：消费 `Fire`（held + pressed-edge）与 verb `SwitchWeapon`（Button, pressed-edge）。✅ Co-op Input GDD 已修订（2026-07-30）：verb 集 + `SwitchWeapon`，5 种配置默认绑定（KBM: Q · Gamepad: RB · KB-left: Q · KB-right: `.`；键位由 Co-op Input GDD 拥有与验证）。

**下游契约 Downstream contract：**

| 消费方 Consumer | 接收 Receives | 投递方式 Delivery | 时机 Timing |
|---|---|---|---|
| Combat & Projectiles | 完整武器定义（开火/弹体/行为字段） | 数据读取 | 装备与切换时缓存；每次开火读取 |
| Loadout & Unlocks | 武器池清单 + 身份字段 | 数据读取 | loadout 呈现时 |
| Juice / Game-Feel | `juice_class` | 数据读取 | 触发映射 |
| HUD | Active/Stowed 武器身份（图标/名） | 数据读取 | 切换时 |

契约保证：(1) 武器定义在局内**不可变**——无升级、无 buff、无 RNG；(2) 同一 `weapon_id` 在全系统指向同一份数据；(3) 数值调整只经调优流程修改定义本身，序列化与存档只存 `weapon_id`。

> ✅ **索引修订已落实（2026-07-29）**：系统索引第 3 行 Depends On 已 += Co-op Input（软，`SwitchWeapon` verb）。

## 公式 Formulas

所有武器数值以 MG 为基准锚点：**MG `damage` = 1**（per pellet）——fire_interval 0.11s（9.09 发/s）× 有效命中率 45%（mid-skill 基线，含闪避空窗与 boss 移动预判）→ 现实 DPS **4.09** → 1P 单刷 boss 1000 HP = 244s ≈ **4.07 min**，落在 3–5 min 目标区间。命中率是技巧变量：低手 ~25%、高手 ~65%（支柱 3）。

### F1 — projectile_lifetime（通用）

`lifetime = range / projectile_speed`

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| 射程 | `range` | float (u) | 12–45（逐武器） | 弹体最大行进距离（武器字段） |
| 弹速 | `projectile_speed` | float (u/s) | 12–30（逐武器） | 武器字段 |
| 寿命 | `lifetime` | float (s) | 0.9–2.9 | 未被 despawn 截断时的理论上限 |

**输出范围 Output range：** 0.9–2.9s；**实际寿命受 Arena `outside_despawn`（±20）截断**——越界即死，本公式只是上限。Combat 每帧先移动、再测 despawn、再测 range 耗尽。
**示例 Example：** MG（range 25 / speed 17）→ lifetime = 1.47s。从中心朝东墙发射：到 +20 需 1.18s → 先 despawn；从东墙边朝西发射：1.47s 寿终（range 先到）。

### F2 — effective_dps（均衡度量）

`effective_dps = damage × projectiles_per_shot × (1 / fire_interval) × effective_hit_rate`

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| 单发伤害 | `damage` | float | 1–10 | per-pellet/per-hit（武器字段） |
| 弹丸数 | `projectiles_per_shot` | int | 1–4 | 武器字段 |
| 开火间隔 | `fire_interval` | float (s) | 0.11–1.50 | 武器字段 |
| 有效命中率 | `effective_hit_rate` | float | 0–1 | mid-skill 基线假设（逐武器，见下表） |
| 有效 DPS | `effective_dps` | float | 0–12 | 现实期望 DPS |

**逐武器命中率假设（mid-skill 基线，playtest 验证目标）：**

| 武器 | 假设 | 理由 |
|---|---|---|
| MG | 0.45 | aim snap 使瞄准近乎免费；boss 移动 + 闪避空窗压缩（区间 0.25–0.65） |
| Shotgun | 衰减 0.65 × 弹丸命中 0.85（6u 距离） | 贴脸风险换命中；2u 贴脸时衰减 0.88、命中 0.95 → DPS 5.95 |
| Rail | 0.65 | 单发精确；20u 处弹体行进 0.67s，boss 移动 4–5u 需预判；高手 0.90 → 6.0 |
| Ricochet | E[hits] = 0.85（见 F7） | 几何方差大；高手 E=1.5 → 6.66 |
| Lob | E[dmg] = 3.25（见 F6） | 落点 1.0s 行进，boss 可逃，预判难度高 |
| Boomerang | 出 0.70 / 回 0.50（见 F8） | 回程要求投后走位；高手 0.90/0.70 → 4.8 |

**输出范围 Output range：** 0–12。
**示例 Example：** MG：1 × 1 × 9.09 × 0.45 = **4.09**。

### F3 — shotgun_distance_falloff

`falloff_mult(d) = 1 − FLOOR × (d / range)`，d ∈ [0, range]

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| 行进距离 | `d` | float (u) | 0–range | 弹丸已行进距离 |
| 衰减底线 | `FLOOR` | float | 0.5–0.8，默认 **0.7** | range 处剩余伤害比例 = 1 − FLOOR |

**输出范围 Output range：** [1 − FLOOR, 1.0] = [0.3, 1.0]，线性连续。
**示例 Example：** d=6, range=12, FLOOR=0.7 → 1 − 0.7×0.5 = **0.65**；贴脸 d=2 → 0.88；枪口 d=0 → 1.0。

### F4 — shotgun_expected_pellet_hits

`E[hits] = pellets × clamp(target_footprint / spread_footprint, 0, 1)`，`spread_footprint = 2d × tan(spread_angle / 2)`

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| 弹丸数 | `pellets` | int | 3–5，默认 **4** | projectiles_per_shot |
| 目标投影宽 | `target_footprint` | float (u) | ≈ 4 | boss 直径投影（r_boss 临时 2.0，Boss AI 拥有） |
| 交战距离 | `d` | float (u) | 0–range | — |
| 散布角 | `spread_angle` | float (°) | 20–35，默认 **28** | 武器字段 |

**输出范围 Output range：** [0, pellets]；动态战斗中另乘 ~0.85 偏移系数（boss 移出散布中心）。
**示例 Example：** d=6, 28° → spread_footprint = 2×6×tan(14°) ≈ 2.99 < 4 → E[hits] = 4（静态全中）；× 0.85 → **3.4**（动态）。

### F5 — lob_aoe_falloff

`aoe_mult(r) = 1 − 0.5 × (r / aoe_radius)`，r ∈ [0, aoe_radius]

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| 距落点中心 | `r` | float (u) | 0–aoe_radius | boss 中心到落点的距离 |
| AoE 半径 | `aoe_radius` | float (u) | 2.5–4.0，默认 **3.0** | 武器字段 |

**输出范围 Output range：** [0.5, 1.0]；r > aoe_radius → 0（脱靶）。
**示例 Example：** r=1.5, aoe_radius=3.0 → 0.75 → 伤害 5 × 0.75 = 3.75。

### F6 — lob_expected_shot_damage

`E[dmg] = damage × (P_direct × 1.0 + P_edge × AVG_edge_mult)`，约束 `P_direct + P_edge + P_miss = 1`

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| 直击概率 | `P_direct` | float | 默认 **0.35** | boss 在落点中心半径内 |
| 边缘命中概率 | `P_edge` | float | 默认 **0.40** | boss 在 AoE 内但非中心 |
| 边缘平均倍率 | `AVG_edge_mult` | float | 默认 **0.75** | 来自 F5 |

**输出范围 Output range：** [0, damage]。
**示例 Example：** 5 × (0.35 + 0.40×0.75) = **3.25** → × 1.25 发/s = 4.06 DPS。

### F7 — ricochet_expected_hits

`E[hits] = Σ_{k=1..bounce+1} P_k`

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| 弹跳次数 | `bounce_count` | int | 2–4，默认 **3** | 武器字段 bounce:N |
| 第 k 穿命中概率 | `P_k` | float | 默认 (0.50, 0.25, 0.10, 0) | k=1 为直射段，其后为弹跳段 |

**输出范围 Output range：** [0, bounce_count+1] = [0, 4]；每次穿越结算一次 damage（Combat 负责）。
**示例 Example：** 默认 P → E = 0.85 → DPS = 2 × 0.85 × 2.22 = **3.77**；高手 P=(0.85, 0.55, 0.30) → E=1.70 → 7.55（精通天花板，设计意图）。

### F8 — boomerang_expected_damage

`E[dmg] = damage × (P_outgoing + P_return)`

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| 出程命中概率 | `P_outgoing` | float | 默认 **0.70** | aim snap 辅助，较稳 |
| 回程命中概率 | `P_return` | float | 默认 **0.50** | 要求投后走位让回程穿 boss |

**输出范围 Output range：** [0, 2×damage] = [0, 6]。
**规则（2026-07-28 决定）**：两段伤害**对称**（同值 3）；**允许多发并存**（fire_interval 1.0s < 单程 1.29s，稳态约 2.5 个在飞），各自独立结算，无封顶特例。
**示例 Example：** 3 × (0.70 + 0.50) = **3.6** → 3.6 DPS；高手 0.90/0.70 → 4.8。

### F9 — balance_band（"无严格更优"校验）

`in_band = (LOWER ≤ effective_dps ≤ UPPER)`；`LOWER = mg_eff_dps × (1 − TOL)`，`UPPER = mg_eff_dps × (1 + TOL)`

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| MG 基准现实 DPS | `mg_eff_dps` | float | **4.09** | 均衡带带心 |
| 容差 | `TOL` | float | 0.15–0.25，默认 **0.20** | 带半宽比例 → 带 [3.27, 4.91] |

**输出范围 Output range：** 布尔。mid-skill 基线下 6 件必须全部 true；false → 触发 tuning pass（支柱 4 合并/重做检验）。
**示例 Example：** Boomerang 3.60 ∈ [3.27, 4.91] → true ✓。

### F10 — recoil_displacement（交 Tank Locomotion 消费）

`recoil_offset = recoil × RECOIL_SCALE × (−AimDirection)`

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| 后坐标量 | `recoil` | float | 0.20–0.80（逐武器） | 武器字段；每发 kick 强度 |
| 换算系数 | `RECOIL_SCALE` | float | **归 Tank Locomotion 所有** | 后坐→位移换算，本系统不拥有 |

**输出范围 Output range：** 位移向量，模长 [0.20 × RECOIL_SCALE, 0.80 × RECOIL_SCALE] = [1.2, 4.8]（实际阵容，RECOIL_SCALE=6；理论下限 0）。强度排序（设计意图）：Ricochet 0.20 < MG 0.25 < Boomerang 0.30 < Lob 0.40 < Shotgun 0.50 < Rail 0.80。
**示例 Example：** Rail 朝东开火 → recoil_offset = (−0.80 × RECOIL_SCALE, 0)，Tank Locomotion 在 Arena clamp 之前消费。

### 武器数据表 Weapon Data（命名常量——全系统单一事实源）

| 字段 | MG | Shotgun | Rail | Ricochet | Lob | Boomerang |
|---|---|---|---|---|---|---|
| `weapon_id` | `mg` | `shotgun` | `rail` | `ricochet` | `lob` | `boomerang` |
| `fire_mode` | auto | semi | semi | semi | semi | semi |
| `fire_interval` (s) | **0.11** 🔒 | 0.50 | 1.50 | 0.45 | 0.80 | 1.00 |
| `damage`（每弹丸/段） | **1** | 1 | 10 | 2 | 5 | 3 |
| `projectile_speed` (u/s) | **17** 🔒 | 13 | 30 | 16 | 12 | 14 |
| `projectiles_per_shot` | 1 | 4 | 1 | 1 | 1 | 1 |
| `spread_angle` (°) | 0 | 28 | 0 | 0 | 0 | 0 |
| `projectile_radius` (u) | 0.15 | 0.15 | 0.10 | 0.20 | 0.30 | 0.25 |
| `range` (u) | 25 | 12 | 40 | 45¹ | 18 | 18² |
| `behavior_flags` | — | spread, falloff | pierce³ | bounce:3 | arc, aoe | return |
| `aoe_radius` (u) | 0 | 0 | 0 | 0 | 3.0 | 0 |
| `recoil` | **0.25** 🔒 | 0.50 | 0.80 | 0.20 | 0.40 | 0.30 |
| `juice_class` | medium | heavy | heavy | medium | heavy | medium |

🔒 = 原型验证手感锚点，改动需重走手感验证。 ¹ 总路径长度（含弹跳段）。 ² 单程；往返 36u。 ³ pierce = 命中续飞不增伤（2026-07-28 决定；MVP 单 boss 下与命中即毁等价，为 Boss Variants 预留）。

### 派生事实 Derived Facts（钉死——不要"纠正"）

- **均衡带验证**：6 件现实 DPS ∈ [3.60, 4.42]，全部落入 [3.27, 4.91] ✓。超带天花板各自绑定**互斥**技巧条件（Shotgun 贴脸 5.95 / Ricochet 几何 6.66–7.55 / Rail 精度 6.0 / Boomerang 路径 4.8–6.0 / MG 高手 6.36）——不能同时贴脸又远距精确，无严格更优成立（支柱 3/4）。
- **TTK 结论**：1P @ 1000 HP = 3.77–4.63 min（平均 4.11）✓；**2P @ 1000 HP = 1.9–2.3 min ✗ 偏短**。
- **跨系统请求（→ Boss AI GDD）**：2P boss HP = **1500–1800**（1P 保持 1000）。依据：双人合 DPS ≈ 2×，需 HP ×1.5–1.8 才落 3–5 min。Boss AI 的玩家数缩放 hook（系统索引第 8 行已要求）是其落点；solo-scaling 应作用于攻击频率/telegraph 密度而非 HP。
- **Playtest 首要验证目标**：① MG 有效命中率 45% 假设（整个均衡带的带心）；② Shotgun 贴脸开火频率（<2 次/分破下带，>6 次/分破上带）；③ Ricochet 实测 E[hits] 分布（验证 P_k 假设）。

## 边界情况 Edge Cases

- **若 SwitchWeapon 与 Fire 的边沿发生在同一帧**：切换先结算——系统在每帧输入快照内先处理 `SwitchWeapon` 再处理 `Fire`，Fire 使用**新**武器；但新武器的 `fire_interval` 闸门照常适用（Stowed 期间一直在走表，可能仍在冷却 → 该帧无弹）。
- **若按住 Fire 不放时切换（auto → semi）**：held ≠ pressed-edge——切到 semi 武器后**不会**因按住而开火，必须重新按下。切回 auto 武器：按住即续射（受闸门限制）。无任何武器因切换而"白捡"一发。
- **若开火请求恰好落在 `t_last + fire_interval` 边界上**：允许开火（≥ 判定）——与 Arena 闭区间哲学一致，无边界死区。
- **若 Boomerang 所有者在弹体飞行中倒地或位移**：回程锚定所有者**当前**位置——倒地/位移改变回程轨迹是行为事实，不是漏洞。弹体生命周期（局结束/重试清理）归 Combat，按 Arena 重试规则执行。
- **若 Boomerang 多发并存达到稳态（~2.5 个在飞）**：无封顶——允许多发独立结算（2026-07-28 决定）。对象池容量归 Combat 计算（池需求 = Σ 各武器最大并发弹体数）。
- **若 Ricochet 弹跳次数耗尽**：直线续飞，直至 range 耗尽或 ±20 despawn——无额外行为、无伤害变化。
- **若 Ricochet 同帧命中角落（两墙）**：双轴反射一次结算——角落 =**一次**双反射，只消耗一次 bounce 计数。
- **若 Rail 穿透同一实体多帧（pierce 续飞）**：同一弹体对同一实体**只结算一次**伤害（per projectile per entity once）——防止穿透期间逐帧重复结算。多实体结算归 Combat。
- **若 Loadout 尝试选两件相同武器**：禁止——两件必须不同（不存在 MG+MG 叠加）。Loadout GDD 在 UI 层执行，本条为数据层规则背书。
- **若两名玩家选择完全相同的搭配**：允许——镜像装备池无独占，P1 与 P2 可选同样两件。
- **若武器数据在局中被外部修改（编辑器热重载）**：局内定义不可变（契约保证 1）——修改下一局才生效，运行时不重读定义。
- **若出现无效 `weapon_id`（数据损坏/未注册键）**：内容错误——loadout 校验时 debug assert 响亮失败，绝不静默回退默认武器（与 Arena `spawn_valid` 哲学一致）。
- **若解锁事件在局中发生（Loadout）**：只影响未来局——当前局的装备与武器定义不变。
- **若 Shotgun 弹丸因散布角度不同而先后越界**：每颗弹丸独立计 lifetime 与 despawn——扇形边缘弹丸先死是正常行为，无整批联动。
- **若在非局中状态收到 SwitchWeapon**（菜单、loadout 完成前）：忽略——无 Active/Stowed 可交换；装备状态机不在局中时不消费该 verb。

## 依赖 Dependencies

**上游（本系统需要什么）Upstream (what this system needs)：**

| 依赖 Dependency | 硬/软 Hard/Soft | 接口 Interface | 备注 Notes |
|---|---|---|---|
| Co-op Input | 软 Soft | `Fire`（held + pressed-edge）；`SwitchWeapon`（pressed-edge，Co-op Input 已于 2026-07-30 修订纳入） | 武器定义本身完整自足；无 `SwitchWeapon` 时双武器仅无法局中切换。5 种配置的绑定键位由 Co-op Input GDD 拥有与验证 |

**下游（什么需要本系统）Downstream (what needs this system)：**

| 依赖方 Dependent | 硬/软 Hard/Soft | 消费 Consumes | 投递 Delivery |
|---|---|---|---|
| Combat & Projectiles | 硬 Hard | 完整武器定义（开火/弹体/行为字段） | 装备与切换时缓存；每次开火读取 |
| Loadout & Unlocks | 硬 Hard | 武器池清单、身份字段、起始武器规则（MG 默认） | loadout 呈现时数据读取 |
| Juice / Game-Feel | 软 Soft | `juice_class` | 触发映射时数据读取 |
| HUD | 软 Soft | Active/Stowed 武器身份（图标/名） | 切换时数据读取 |
| Boss AI | 软 Soft（反向输入） | F2 `effective_dps` 测算 + 2P HP 请求（1500–1800） | 其 GDD 设计时引用——其玩家数缩放 hook 的数值依据 |
| PvP（Full Vision） | 软 Soft | 武器池清单 | 远期；当前无接口 |

**双向一致性 Bidirectional consistency：** 已对照 `design/gdd/systems-index.md` 验证——Combat（第 5 行）、Loadout（第 10 行）、PvP（第 21 行）已列出 Weapons Arsenal。**四行索引待修订（2026-07-28）**：
1. 第 3 行 Weapons Arsenal：Depends On += Co-op Input（软，`SwitchWeapon`）
2. 第 8 行 Boss AI：Depends On += Weapons Arsenal（软，DPS 测算/2P HP 依据）
3. 第 12 行 HUD：Depends On += Weapons Arsenal（软，武器身份展示）
4. 第 13 行 Juice：Depends On += Weapons Arsenal（软，`juice_class`）

## 调优旋钮 Tuning Knobs

| 旋钮 Knob | 默认值 Default | 安全范围 Safe Range | 过高 Too High | 过低 Too Low | 交互 Interacts With |
|---|---|---|---|---|---|
| MG `damage` | **1** | 1–2 | 带心抬升，全部武器相对偏弱→连锁调参；boss 死太快 | 战斗拖沓，1P 超 5 min | **全池标尺**——F2、F9 带心、2P HP 请求；🔒 改动触发全表重校 |
| MG `effective_hit_rate` 假设 | **0.45** | 0.35–0.55（playtest 校准） | 假设偏高 → 实测全池偏弱、boss 显肉 | 假设偏低 → 全池偏强、boss 秒倒 | 均衡带带心；playtest 首要验证目标 ① |
| `TOL`（均衡容差） | **0.20** | 0.15–0.25 | 带太宽，"无严格更优"失效 | 合法个性被误判出带，误触发重做 | F9 校验；支柱 4 执行条款 |
| Shotgun `FLOOR` | **0.7** | 0.5–0.8 | 远距无害，近距生态位死亡 | 远距过强，退化成中距武器（与 MG 重叠 → 支柱 4 检验） | F3；Shotgun 现实 DPS |
| Shotgun `spread_angle` / `pellets` | **28° / 4** | 20–35° / 3–5 | 近距也打不满，贴脸奖励消失 | 中距全中，生态位外溢 | F4；与 FLOOR 联动 |
| Rail `fire_interval` | **1.50s** | 1.20–2.00 | DPS 崩，"惩罚硬直"变成惩罚玩家 | 精度溢价消失，退化成高伤 MG | Rail 现实 DPS；与 damage 10 联动调 |
| Ricochet `bounce_count` | **3** | 2–4 | 几何精通回报爆炸，破带上界 | 个性消失（不弹跳的 Ricochet = 劣化 MG） | F7；`range` 45（总路径）需同步 |
| Lob `aoe_radius` | **3.0u** | 2.5–4.0 | 预判要求消失，变无脑武器 | 命中过难，生态位死亡 | F5/F6；落点行进时间 |
| Boomerang `P_return` 假设 | **0.50** | 0.30–0.70（playtest 校准） | 假设偏高 → 实测破下带 | 假设偏低 → 实测超带 | F8；playtest 验证目标 ③ 同族 |
| `weapon_pool_size` | **6（硬上限）** | — | 加第 7 件前必须先合并/移除——无"安全范围"，是支柱 4 红线 | — | 支柱 4；Loadout 解锁池 |

**跨系统旋钮引用 Cross-system knob references：**
- `RECOIL_SCALE`（后坐→位移换算）——**归 Tank Locomotion GDD 所有**；本系统只提供逐武器 `recoil` 标量（数据表）。
- Boss HP（1P 1000 / 2P 1500–1800 请求）——**归 Boss AI GDD 所有**；本系统提供 DPS 测算依据，不重复声明。
- 逐武器字段安全范围以**公式节武器数据表**为单一事实源，此处不复制——本表只列出影响跨武器均衡或跨系统契约的旋钮。

## 视觉/音频需求 Visual/Audio Requirements

- **武器弹体可辨性（支柱 2——强制）。** 6 件武器的弹体在最高弹幕密度下必须一眼可辨，且与 boss 弹幕零混淆——**颜色 + 形状双编码**（不只颜色，色盲安全）。设计检验沿用概念视觉原则：*在 50% 不透明度的截图中，能分清每件武器的弹体与 boss 弹幕吗？*
- **逐武器视觉签名**（方向性要求；具体美术归 `/art-bible` → `/asset-spec`）：

| 武器 | 视觉签名（一句话） |
|---|---|
| MG | 小而快的密集弹流——"泼水"感 |
| Shotgun | 一簇扇形散开的短寿命弹丸 |
| Rail | 极细的亮线/光束感弹体，带瞬时拖尾 |
| Ricochet | 旋转菱形，撞墙有明确的弹射闪光 |
| Lob | 最大最慢的圆弹，抛物线 + 落点预警圈（AoE 可读性，支柱 2） |
| Boomerang | 旋转刃体，去程/回程视觉相位可辨（玩家要读到"它在回来"） |

- **juice_class 契约。** 数据表中的 light/medium/heavy 等级是 Juice GDD 的映射输入；hit-stop 时长、震屏幅度等包络**归 Juice GDD 所有**。**高射速武器（MG）的 hit-stop 必须限频**（原型教训：rate-limit 0.3s）——本条为契约级要求。
- **炮口反馈。** 每次开火有炮口闪光，强度随 `juice_class`；数值不拥有。
- **音频。** 每件武器需要**独特开火音色**——合作可读性：不看屏也知道搭档在用哪件开火（支柱 1）。SFX 具体规格归 Audio GDD / Sound Designer；本系统只声明"每武器一个音色身份"的需求。

## UI 需求 UI Requirements

无拥有界面——Loadout 界面归 Loadout & Unlocks GDD，HUD 武器指示归 HUD GDD。本系统向它们提供身份数据并提出一项要求：**每件武器一个图标 + 一个主色**，在 loadout、HUD、弹体视觉三者间保持同一视觉语言（看到图标 = 认出弹体）；HUD 的 Active/Stowed 指示需要**两态**呈现（当前武器高亮，收起武器置灰）。

## 验收标准 Acceptance Criteria

*证据分类：本系统为数据系统——静态数据校验走 **[Smoke check]**（Config/Data，ADVISORY）；切换状态机与开火闸门为 **Logic** 类（自动化 BLOCKING）；行为结算类（19–26）测的是 Combat 的结算逻辑，标记 **[Automated integration — depends on Combat]**——**不计入本系统 Done 的 BLOCKING**，由 Combat GDD（⑤）设计时继承为其 BLOCKING（2026-07-28 裁决）；均衡测算公式 F4/F6/F7/F8 无离线工具实现，标 **[Playtest]**（Integration → documented playtest，ADVISORY）。纯数据系统无逐帧热路径，不设性能条（查询为 O(1) 引用返回；弹体模拟的性能预算归 Combat GDD）。*

**数据完整性（Config/Data → smoke check）：**
1. **[Smoke check]** **GIVEN** 武器池，**WHEN** 经 `WeaponDefinitions.AllIds` 枚举，**THEN** 数量 == 6 且 id 集合 == {mg, shotgun, rail, ricochet, lob, boomerang}（两条断言：计数 + 集合相等）。
2. **[Smoke check]** **GIVEN** 6 份武器定义，**WHEN** 按声明 schema 校验，**THEN** 每份恰好包含 14 个必填字段（weapon_id / display_name / tagline / fire_mode / fire_interval / damage / projectile_speed / projectiles_per_shot / spread_angle / projectile_radius / range / behavior_flags / aoe_radius / recoil / juice_class）——无缺失、无 schema 外字段。
3. **[Smoke check]** **GIVEN** 武器定义 schema，**WHEN** 检查 ammo / magazine / heat / reload 字段，**THEN** 不存在（规则 4：无限弹药、无换弹、无热度条）。
4. **[Smoke check]** **GIVEN** 武器定义 schema，**WHEN** 检查 quality / tier / rarity / affix / roll 字段，**THEN** 不存在（规则 5：无 RNG）。
5. **[Smoke check]** **GIVEN** 每份定义，**WHEN** 计算 lifetime = range ÷ speed，**THEN** 理论寿命上限 ∈ [0.9, 2.9]s（F1）。
6. **[Smoke check]** **GIVEN** 完整数据表，**WHEN** 逐字段对照本 GDD 公式节武器数据表，**THEN** 14 字段 × 6 武器 = 84 值精确匹配；其中 🔒 原型锚点（MG fire_interval 0.11 / speed 17 / recoil 0.25）改动必须触发手感重验证。
7. **[Smoke check]** **GIVEN** 6 件武器 recoil 值，**WHEN** 排序，**THEN** Ricochet 0.20 < MG 0.25 < Boomerang 0.30 < Lob 0.40 < Shotgun 0.50 < Rail 0.80（F10 设计意图强度排序）。
8. **[Smoke check]** **GIVEN** 新存档，**WHEN** 查询起始已解锁池，**THEN** 唯一已解锁 = {mg}（MG 默认起始；解锁状态归 Loadout，本条为数据层规则背书）。

**均衡（Logic — BLOCKING）：**
9. **[Automated property]** **GIVEN** 6 件武器与测试夹具硬编码的命中率假设（F2 表），**WHEN** 经均衡测算实现计算 effective_dps，**THEN** 全部落入 [3.27, 4.91]（F9 in_band ×6 = true）。
10. **[Automated]** **GIVEN** 均衡测算实现，**WHEN** 逐武器输出 effective_dps，**THEN** 与派生事实一致（±0.01）：MG 4.09 / Shotgun 4.42 / Rail 4.33 / Lob 4.06 / Ricochet 3.77 / Boomerang 3.60。

**切换规则（Logic — BLOCKING）：**
11. **[Automated, frame-stepped capture]** **GIVEN** Active=A、Stowed=B，**WHEN** SwitchWeapon pressed-edge，**THEN** 同帧交换：A→Stowed、B→Active。
12. **[Automated]** **GIVEN** B 开火后切为 Stowed，**WHEN** 经过 < fire_interval_B 后切回并尝试开火，**THEN** 拒绝（间隔未被切换重置）；**WHEN** 经过 ≥ fire_interval_B 后切回并尝试开火，**THEN** 允许（Stowed 期间冷却持续推进）。
13. **[Automated]** **GIVEN** SwitchWeapon 与 Fire 同帧边沿，**WHEN** 帧结算，**THEN** (a) 切换先生效、Fire 以**新**武器参数结算；(b) 若新武器仍在冷却，该帧无弹。
14. **[Automated]** **GIVEN** 按住 Fire 从 auto 切到 semi，**WHEN** 切换完成，**THEN** semi 武器不开火，直至下一次 pressed-edge；切回 auto 后按住即续射（受闸门限制）。
15. **[Automated]** **GIVEN** 开火请求时刻 t == t_last + fire_interval（精确相等），**WHEN** 结算，**THEN** 允许开火（≥ 判定，闭区间，无边界死区）。
16. **[Smoke check]** **GIVEN** loadout 向数据层提交 {mg, mg}，**WHEN** 数据层校验，**THEN** 拒绝——重复 id 在数据层即被拒，不依赖 UI（UI 层行为归 Loadout GDD）。
17. **[Smoke check]** **GIVEN** P1 与 P2 提交完全相同搭配，**WHEN** 数据层校验，**THEN** 允许——镜像装备池无独占。
18. **[Smoke check]** **GIVEN** 非局中状态（菜单/loadout 完成前），**WHEN** 收到 SwitchWeapon，**THEN** 忽略——无 Active/Stowed 可交换。

**行为结算（depends on Combat —— 不计入本系统 BLOCKING，Combat GDD 继承）：**
19. **[Automated integration — depends on Combat]** **GIVEN** Ricochet 弹体同时满足 |x| > 16 − r_proj 与 |y| > 16 − r_proj（角落），**WHEN** 反射结算，**THEN** 双轴反射一次、消耗一次 bounce 计数。
20. **[Automated integration — depends on Combat]** **GIVEN** Ricochet 弹跳 3 次耗尽，**WHEN** 继续飞行，**THEN** 沿最后反射方向直线飞行，直至 range 耗尽或 ±20 despawn（Arena F2）。
21. **[Automated integration — depends on Combat]** **GIVEN** Rail 弹体命中实体并穿透续飞，**WHEN** 后续帧，**THEN** 对**同一实体**不再结算伤害（per projectile per entity once）。
22. **[Automated integration — depends on Combat]** **GIVEN** Boomerang 到达 range 开始回程，**WHEN** 所有者位移，**THEN** 回程目标**逐帧**更新为所有者当前帧位置。
23. **[Automated integration — depends on Combat]** **GIVEN** Lob 落点中心到 boss 中心距离 r=1.5（aoe_radius=3.0），**WHEN** 结算，**THEN** aoe_mult = 0.75（F5）。
24. **[Automated integration — depends on Combat]** **GIVEN** Shotgun 弹丸行进 d=6（range=12, FLOOR=0.7），**WHEN** 结算，**THEN** falloff_mult = 0.65（F3）。
25. **[Automated integration — depends on Combat]** **GIVEN** Boomerang 持续开火（fire_interval 1.0s < 单程 1.29s），**WHEN** 达到稳态，**THEN** 多发独立结算、无封顶特例。
26. **[Automated integration — depends on Combat]** **GIVEN** Shotgun 多发弹丸散布角不同，**WHEN** 逐颗推进，**THEN** 每颗 lifetime 独立计算、独立 despawn——边缘先死，无整批联动。

**契约：**
27. **[Automated]** **GIVEN** 局已开始且定义已加载运行时缓存，**WHEN** 修改源数据文件，**THEN** 运行时查询返回值不变（缓存不刷新）；**WHEN** 新局开始，**THEN** 返回新值。
28. **[Automated]** **GIVEN** 无效 weapon_id（如 "plasma"）注入 loadout 提交或 `GetDefinition` 调用，**WHEN** 校验，**THEN** debug assert 响亮失败——无静默回退默认。
29. **[Automated integration]** **GIVEN** Combat 以同一 weapon_id 查询两次，**WHEN** 比较返回值，**THEN** 引用相等（同一实例，非副本）。
30. **[Automated integration]** **GIVEN** 存档/读档路径，**WHEN** 存档与读档，**THEN** 只存/读 weapon_id 枚举键，不存完整定义（契约保证 3）。

**Playtest 验证（Integration → documented playtest，ADVISORY）：**
31. **[Playtest]** **GIVEN** 完整 3 阶段 boss 战实测，**WHEN** 统计 MG 命中弹数 ÷ 名义射弹数，**THEN** 有效命中率落入 [0.35, 0.55]——验证 45% 带心假设（派生事实目标 ①）。
32. **[Playtest]** **GIVEN** 同上，**WHEN** 统计 d<3u 贴脸开火频率，**THEN** ∈ [2, 6] 次/分——验证 Shotgun 生态位假设（派生事实目标 ②）。
33. **[Playtest]** **GIVEN** 同上，**WHEN** 统计 Ricochet 每次开火实际穿越 boss 次数分布，**THEN** P_2+P_3 ≤ 0.35——验证 F7 假设（派生事实目标 ③）；显著超出则降 damage 或 bounce_count。

## 开放问题 Open Questions

| 问题 Question | 负责人 Owner | 目标 Target |
|---|---|---|
| `r_boss` 确认（`target_footprint` ≈ 4 依赖临时值 2.0；影响 F4 与 Shotgun 测算） | Boss AI GDD（#8） | Boss AI 撰写时 |
| 2P boss HP 请求落地（1500–1800；1P 保持 1000） | Boss AI GDD（#8）——其玩家数缩放 hook | Boss AI 撰写时 |
| ~~`RECOIL_SCALE` 换算系数~~ ✅ 2026-07-31 | ~~Tank Locomotion GDD（#4）~~ → 已落实 | ~~Tank Locomotion 撰写时~~ → 已完成（=6，F2/调优节） |
| ~~`SwitchWeapon` verb 与 5 种配置的默认绑定（修订 Co-op Input GDD）~~ ✅ 2026-07-30 | ~~Co-op Input GDD 修订~~ → 已落实 | ~~Combat GDD（⑤）设计之前~~ → 已完成 |
| 均衡测算工具是否实现（决定 F4/F6/F7/F8 能否进入自动化门禁） | `/create-architecture` → tools-programmer | 架构期 |
| Playtest 三指标验证（MG 命中率 / Shotgun 贴脸频率 / Ricochet 分布） | 2P co-op playtest（已推迟的验证里程碑） | Vertical Slice 之前 |
| 武器图标 + 主色视觉语言（6 件，loadout/HUD/弹体统一） | `/art-bible` → `/asset-spec` | art bible 批准时 |
| Ricochet 是否存在"黄金夹角"退化策略（反复多穿破带） | playtest → systems-designer | playtest 后 |
