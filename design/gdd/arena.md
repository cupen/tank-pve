# 竞技场 Arena

> **状态 Status**：已设计 Designed（待评审 —— 在新会话中运行 `/design-review design/gdd/arena.md`）
> **作者 Author**：cupen + Claude (design-system skill)
> **最近更新 Last Updated**：2026-07-22
> **承载支柱 Implements Pillar**：支柱 2（公平可学 / Fair, learnable telegraphs——竞技场边缘与战斗相关，必须可读）；支柱 1 的舞台（合作即核心——两辆坦克，一个屏幕）

## 概述 Overview

竞技场是游戏唯一的有界舞台：一个半边长 **16 world units**（32×32）的正方形游戏空间，拥有其他所有系统都要据以执行的空间契约。它承担四项职责：**边界 bounds**——玩家坦克与 boss 都不能越出的可玩极限（位置 clamp 与墙面齐平；无反弹、无伤害）；**出生点 spawn points**——玩家与 boss 在开局及每次重试时进入的固定位置；**despawn 边距**——墙外（+4 单位）的弹体消亡区，使 boss 弹幕 pattern 终结于场地边缘而非计时器；以及**空间锚点 spatial anchors**——fit-camera 取景与 boss 攻击 pattern 编写所依据的参照点（中心、四墙、四角）。

玩家与竞技场的交互是被动的，但持续不断：它是"别被逼进角落"成为核心循环技巧的原因，其经原型验证的尺寸（从 9→16 扩大，因为 9 感觉局促）正是闪避紧张而公平的来源。没有它，核心循环就会崩塌——无限空间让一切 boss pattern 都能被轻易跑脱，支柱 3 的精通随之死亡——而相机、出生点、弹体寿命将各自发明私有几何。竞技场是整个游戏唯一的空间事实来源。

## 玩家幻想 Player Fantasy

**"一个房间，无处可藏——而你对它了如指掌。"** 玩家从不把竞技场当作一个系统来思考；他们感受到的是*压迫与许可*。许可：32 单位经验证的闪避空间——读懂的 telegraph 总有一条逃生路线，因此每次阵亡都由自己认领。压迫：boss 的 pattern 会驱赶人，不再盯着自己*位置*的玩家会感到墙在逼近——不是意外，而是自己一次闪避一次闪避欠下的债。这就是支柱 2 应用于空间：墙永远在你最后看到它的地方，一瞥可读；被逼入角落是公平的失败，绝不是阴险的偷袭。随着游玩 session 的推进，房间不再是个盒子，而成为*已知*空间——玩家会在无人告知的情况下自发形成惯用站位、逃生通道和避角习惯。竞技场的幻想，是在一个你已背下的房间里战斗的笃定自信——而 boss 正试图把这个房间从你身边夺走。

## 详细设计 Detailed Design

### 核心规则 Core Rules

1. **几何 Geometry.** 以世界原点 (0, 0) 为中心的正方形，半边长 **H = 16** world units（可玩区域：x, y ∈ [−16, +16]）。平坦开阔地面——**无障碍物、无危险区、无掩体**：boss 即关卡（概念内容量："1 arena"；反支柱：不做关卡设计）。
2. **边界执行（贴边 edge-flush，依据 2026-07-22 决定）.** 玩家坦克与 boss 不能离开可玩区域。每帧，每个受限实体的中心在两轴上被 clamp 到 ±(H − r)，其中 r 为实体碰撞半径（归 Tank Locomotion / Boss AI 所有；玩家临时默认 r = 0.5，待 Tank Locomotion 确认）。接触读起来像*贴着*墙：**无反弹、无伤害、无减速**——移动仅在被阻挡轴上停止；切向分量不受影响，因此**沿墙滑动可行**且手感干净。
3. **出生点 Spawn points（依据 2026-07-22 决定）.** P1 **(−4, −12)** · P2 **(+4, −12)** · Boss **(0, +8)**。所有实体在开局及每次重试时同时放置（Run Manager 触发放置）。玩家出生点相距 8 单位（≥ 2 个坦克宽度——不重叠）；boss 距每名玩家 20 单位——即其第一个 telegraph 之前的开局反应窗口。
4. **弹体 despawn（依据 2026-07-22 决定）.** 任何弹体（玩家或 boss）在 **|x| > H + M 或 |y| > H + M** 时 despawn，M = 4（严格大于 ±20）。Boss pattern 以飞出房间告终，绝不以计时器告终——已验证的螺旋扩散行为依赖于此。
5. **空间锚点 Spatial anchors.** 供 pattern 编写、相机与 HUD 使用的命名参照点：`Center` (0,0) · 墙中点 `N` (0,+16)、`S` (0,−16)、`E` (+16,0)、`W` (−16,0) · 角落 `NE` (+16,+16)、`NW`、`SE`、`SW` · HUD boss 条锚点 (0, **+16.6**)（原型验证位置，北墙）。
6. **角落压力是设计意图 Corner pressure is intended.** 角落是几何上压力最高的区域（两个被阻挡轴）。Boss pattern 可以把玩家往角落驱赶；逃脱是玩家的站位责任（"别被逼进角落"——核心循环用语）。不是 bug——是技巧。

### 状态与转换 States and Transitions

竞技场在一局之内**无状态**——静态几何，无行为状态。生命周期（归 Run Manager 所有）：

| 状态 State | 含义 Meaning | 进入方式 Entered by | 退出方式 Exited by |
|---|---|---|---|
| `Unloaded` | 不在内存中 | 应用启动、一局拆除 | 一局设置 → `Active` |
| `Active` | 几何 + 锚点可查询；实体被 clamp | 一局设置 | 一局拆除 → `Unloaded` |

重试**不会**重新加载竞技场——只有实体位置重置到出生点。MVP 中竞技场数据在局与局之间不可变（只有一个竞技场）。

### 与其他系统的交互 Interactions with Other Systems

**上游 Upstream：** 无（基础系统）。

**下游契约 Downstream contract：**

| 消费方 Consumer | 接收 Receives | 投递方式 Delivery | 时机 Timing |
|---|---|---|---|
| Tank Locomotion | 边界 clamp：`ClampToBounds(pos, radius) → clampedPos`（或等价的边界数据） | 每实体每帧 | 移动后、渲染前 |
| Boss AI | 出生锚点 (0, +8)；clamp；供 pattern 编写的命名锚点 | 数据 + 同一 clamp | 每帧 / pattern 编写 |
| Combat & Projectiles | Despawn 测试：`OutsideDespawn(pos) → bool`（阈值 ±(H+M)） | 每弹体每帧 | 每帧 |
| Dynamic Fit Camera | 半边长 H（相机拥有保持取景在墙内的数学；Arena 提供 H） | 数据读取 | 每帧 |
| Run Manager | 出生点（P1/P2/Boss）；开局/重试时的实体放置 | 数据 + 放置调用 | 局的转换 |
| HUD | Boss 条锚点 (0, +16.6) | 数据读取 | 每次开局设置一次 |

契约保证：(1) 几何在一局内不可变；(2) clamp 幂等且确定——相同输入，相同输出，无历史；(3) 所有坐标为世界空间、原点居中——无逐场景偏移。

## 公式 Formulas

### F1 — clamp_to_bounds

`clamp_to_bounds` 公式定义为：

`clampedPos = (clamp(x, −(H − r), H − r), clamp(y, −(H − r), H − r))`

**变量 Variables：**

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| 实体位置 | `pos = (x, y)` | Vector2 (world u) | 有限 | 本帧实体中心，移动后、clamp 前 |
| 竞技场半边长 | `H` | float (world u) | **16**（固定，MVP） | 32 单位正方形边长的一半 |
| 碰撞半径 | `r` | float (world u) | 0 < r < H；玩家 **0.5**（临时——归 Tank Locomotion 所有）；boss ~2.0（归 Boss AI 所有，TBD） | 实体碰撞半径，一局内逐实体恒定 |
| Clamp 后位置 | `clampedPos` | Vector2 (world u) | x, y ∈ [−(H−r), +(H−r)] | 合法的实体中心位置 |

**输出范围 Output range：** 两个分量都在闭区间 [−(H−r), +(H−r)] 内。幂等：`clamp(clamp(p)) = clamp(p)`。无状态、确定——无历史。
**守卫 Guards：** 前置条件 **0 < r < H**——在内容验证时以 debug assert 强制；不做运行时静默修复（静默修复会使视觉与碰撞脱同步）。r ≤ 0 会让实体跑出房间；r ≥ H 会使合法区间塌缩/反转。
**示例 Example：** 玩家 r=0.5 → 合法范围 ±15.5；移动后 pos (17.2, −20.4) → clampedPos (15.5, −15.5)。Boss r=2.0 → ±14.0；pos (15.0, −8.0) → (14.0, −8.0)。

**规范性——velocity 所有权：** clamp 只映射**位置**；velocity 完全归 Tank Locomotion 的移动模型所有。墙绝不改变切向速度——在东墙输入斜向 (0.707, 0.707) 时以输入的切向分量（~6.36 u/s）滑动，无 slide-boost。墙绝不能带来优势（角落压力是设计好的风险梯度，规则 6），速度必须保持为输入的纯函数，死亡才能由玩家自己认领（支柱 3）。

**求值顺序 Evaluation order：** 每帧、每受限实体，移动后、渲染前执行。

### F2 — outside_despawn

`outside_despawn` 公式定义为：

`despawn = (|x| > H + M) OR (|y| > H + M)`

**变量 Variables：**

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| 弹体位置 | `pos = (x, y)` | Vector2 (world u) | 有限 | 本帧弹体中心，移动后 |
| 竞技场半边长 | `H` | float (world u) | **16** | 同 F1 |
| Despawn 边距 | `M` | float (world u) | M ≥ 0，默认 **4** | 墙外死亡区深度；必须大于最大弹体的视觉半径，使 despawn 绝不裁掉可见 sprite |
| Despawn 标记 | `despawn` | bool | {false, true} | true → Combat 本帧移除该弹体 |

**输出范围 Output range：** 布尔。有效阈值 **±20，严格 >**——坐标恰好 |coord| = 20.0 的弹体在该帧仍然存活（闭存活集，与 F1 的合法边界对称）。隧穿在构造上不可能：死亡区是无界外部——速度只改变弹体死在*哪里*，绝不改变*是否*死亡。在越界前折返场内的曲线弹合法地留在局中——这正是设计好的"pattern 以飞出房间告终"行为。
**守卫 Guards：** M ≥ 0（M < 0 会杀死场内可见弹体——内容错误，在验证时捕获）。有限位置由出生验证保证。
**示例 Example：** (20.3, 5.1) → despawn。(19.9, −20.0) → 存活（非严格 > 20）。一颗加速螺旋弹采样 19.6 → 20.0 → 20.5，在第三次采样死亡，约在墙外 4 单位、镜头之外。

**求值顺序 Evaluation order：** 每帧、每弹体，弹体移动后执行。

### F3 — spawn_valid

`spawn_valid` 谓词定义为：

`spawnValid = (|sx| ≤ H − r) AND (|sy| ≤ H − r)`

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| 出生位置 | `(sx, sy)` | Vector2 (world u) | 有限 | 来自出生表的候选出生点 |
| 碰撞半径 | `r` | float (world u) | 0 < r < H | 被放置实体的半径 |

**输出范围 Output range：** 布尔。由 **Run Manager** 在每次放置时消费（开局与重试）——校验失败的出生表条目是内容错误，不是运行时状况。
**示例 Example：** P1 (−4, −12)，r=0.5 → 4 ≤ 15.5 ∧ 12 ≤ 15.5 → **true**。

### 帧率无关性 Frame-Rate Independence（规范性）

三个公式都是纯逐帧位置函数——无 `dt`、无累积、精确 IEEE 比较。它们确定、对 VS 线上层的 netcode 安全，且可直接做属性测试（`clamp(clamp(p)) = clamp(p)`；`|coord| ≤ 20 → despawn = false`）。

### 命名常量 Named Constants（数据）

| 名称 Name | 值 Value | 单位 Unit | 消费方 Consumers |
|---|---|---|---|
| `arena_half_extent` (H) | **16** | world u | Tank Locomotion、Boss AI、Combat、Camera、Run Manager、HUD |
| `despawn_margin` (M) | **4** | world u | Combat |
| `spawn_p1` | (−4, −12) | world u | Run Manager |
| `spawn_p2` | (+4, −12) | world u | Run Manager |
| `spawn_boss` | (0, +8) | world u | Run Manager、Boss AI |
| 锚点 Anchors | Center (0,0) · N/S/E/W 中点 · 4 角 | world u | Boss AI（pattern 编写）、Camera |
| HUD boss 条锚点 | (0, **+16.6**) | world u | HUD——位于边距带内（16 < 16.6 < 20）：它是世界坐标中的 UI 叠加锚点，**不是**合法实体位置；不适用 clamp/despawn 语义 |

### 派生事实 Derived Facts（钉死——不要"纠正"）

- Boss↔玩家出生距离 = √416 ≈ **20.4**（从 (±4, −12) 到 (0, +8)）——开局反应窗口；行文中的"20 单位"是该值的取整。
- 最快弹体（24 u/s）在 16–20 边距带内驻留 **≥10 帧**。可见性说明：垂直方向上 despawn 在 fit-camera 的墙内取景下位于镜头之外；**水平方向在宽比例（16:9+）下边距带部分可见**，可以看到弹体在侧墙外消亡——已验证的原型观感，已接受（"飞出房间"）。取景规则归 Camera GDD；Arena 只拥有阈值。
- 出生一致性（已验证）：P1/P2 在 r=0.5 下距南侧 clamp 线有 3.5 单位余量；boss 在 r=2.0 下有 6.0 单位余量；boss 半径在 8.0 以内出生点都合法。

## 边界情况 Edge Cases

- **若实体正好位于 clamp 边界上**（|coord| = H − r）：位置**合法**——存活区域是闭区间，接触读起来像*贴着*墙，绝不是错误状态。
- **若坦克-坦克碰撞解算（Tank Locomotion 的领域）把坦克推过墙**：Arena clamp 在**所有位置变更之后**运行——移动、击退、碰撞解算——clamp 永远最后生效。任何交互都不得在帧末把实体留在边界外。
- **若输入斜向顶进角落**（两轴都被阻挡）：位置被钉在角落 clamp 点上，**零抖动**——clamp 幂等；velocity 仍归 Tank Locomotion 所有，玩家拨向别处时约 0.11 s 内重新指向（依 F1 的 velocity 所有权裁定）。
- **若弹体恰好位于 |coord| = 20.0**：该帧**存活**（F2 严格 `>`）。任何非零外向速度下，一两帧内就会越界——零测度事件，无成本。
- **若 boss pattern 在边距带内生成弹体**（16 < |pos| < 20）：**合法且存活**——这正是未来"子弹从屏外飞入" pattern 的基础。**若 pattern 在 ±20 之外生成弹体**：它在下一次 despawn 检查时消亡——按内容错误处理（pattern 编写 bug），在 Boss AI 评审中捕获，不是运行时特性。
- **若 boss 曲线弹在越过 ±20 前折返回场内**：**留在局中**——设计好的"pattern 以飞出房间告终"行为（F2），不是逃生漏洞。
- **若出生表条目之后被改到 clamp 区域外**：`spawn_valid`（F3）在放置时失败——在验证时作为**内容错误**暴露，绝不静默 clamp（静默修复会使出生视觉与意图脱同步）。
- **若上游 bug 产生 NaN 位置**：公式传播 NaN（clamp/比较为 false）；出生验证与 debug assert 在边界处暴露它。Arena 绝不静默修复 NaN——NaN 位置是调用方 bug，必须在 debug 构建中响亮地崩溃。
- **若径向效果（Shield 泡、救援半径）触及或越过墙**：**无交互**——墙只约束实体*中心*，不约束效果半径。墙边的护盾覆盖面积与场地中央相同。（归 Shield/Health GDD 所有；在此声明以防有人添加墙体效果裁剪。）
- **若 boss 的 clamp（r≈2.0 → ±14）使其中心无法到达墙中点锚点（±16）**：pattern 编写必须计入——锚点是*空间中的点*，不是 boss 保证可达的位置。归 Boss AI 所有；在此标记是因为锚点表暗示了它并不具备的可达性。
- **若宽比例相机（16:9+）露出两侧边距带**：已接受——弹体在侧墙外约 4 单位处可见地消亡，已验证的原型观感（"飞出房间"）。取景归 Camera GDD；Arena 只拥有 ±20 阈值。
- **若 pattern 进行中触发重试（双方玩家倒下而子弹仍在飞）**：遗留弹体是 **Combat/Run Manager 的清理**职责，在重置时处理——Arena 不持有逐局状态，自身不 despawn 任何东西。重试绝不重新加载 Arena 数据。
- **若倒地坦克的身体躺在墙边等待救援**：它仍是受限实体——clamp 对它与对活坦克完全一致。救援站位规则归 Health/Down & Revive；Arena 只保证身体绝不离开房间。

## 依赖 Dependencies

**上游（本系统需要什么）Upstream (what this system needs)：**

| 依赖 Dependency | 硬/软 Hard/Soft | 接口 Interface | 备注 Notes |
|---|---|---|---|
| — *（无——基础系统）* | — | — | 几何与锚点是自包含数据。实体碰撞半径 `r` 作为 clamp 查询的**调用方参数**传入（归 Tank Locomotion / Boss AI 所有），不是系统依赖。 |

**下游（什么需要本系统）Downstream (what needs this system)：**

| 依赖方 Dependent | 硬/软 Hard/Soft | 消费 Consumes | 投递 Delivery |
|---|---|---|---|
| Tank Locomotion | 硬 Hard | `ClampToBounds(pos, r)`（F1） | 每实体每帧，移动后 |
| Boss AI | 硬 Hard | `ClampToBounds`（F1）；`spawn_boss`；供 pattern 编写的命名锚点 | 数据 + 逐帧 clamp |
| Combat & Projectiles | 硬 Hard | `OutsideDespawn(pos)`（F2，阈值 ±20） | 每弹体每帧 |
| Dynamic Fit Camera | 硬 Hard | `arena_half_extent` H（取景规则输入——相机拥有数学） | 每帧数据读取 |
| Run Manager | 硬 Hard | `spawn_p1/p2/boss`；`spawn_valid`（F3）；放置触发 | 数据 + 局转换时验证 |
| HUD | 软 Soft | Boss 条锚点 (0, +16.6) | 开局设置时数据读取 |

**双向一致性 Bidirectional consistency：** 已对照 `design/gdd/systems-index.md` 验证——Tank Locomotion（第 4 行）、Boss AI（第 8 行）、Run Manager（第 11 行）已列出 Arena。**三行索引已修订（2026-07-22）**：Combat & Projectiles、Dynamic Fit Camera、HUD 现已将 Arena 列为依赖。

## 调优旋钮 Tuning Knobs

| 旋钮 Knob | 默认值 Default | 安全范围 Safe Range | 过高 Too High | 过低 Too Low | 交互 Interacts With |
|---|---|---|---|---|---|
| `arena_half_extent` (H) | **16** world u | 12–20 | Pattern 可被跑脱——紧张感（支柱 3）死亡；相机拉远，telegraph 在屏幕上缩小（支柱 2 可读性损失） | 闪避局促——不公平死亡（原型验证：9 太小） | **一切**——相机 zoom 范围、despawn 阈值（±(H+M) 自动跟随）、出生反应窗口、所有 boss pattern 调优都依据 H 编写。**只能与 Boss AI + Camera 联合评审后修改。** |
| `despawn_margin` (M) | **4** world u | 2–8 | 弹体在墙外可见地滞留；"飞出房间"读起来拖沓 | Despawn 裁掉可见 sprite——M 必须始终大于最大弹体视觉半径 | 弹体视觉尺寸（Combat/Juice） |
| 玩家出生点 | (±4, −12) | y ∈ [−14, −10]；间距 ≥ 4 | 出生点离 boss 太近 → 不公平开局，违反 20.4u 反应窗口 | 出生点重叠/间距 < 2 个坦克宽度 → 出生碰撞 | Boss 出生点（共同决定反应窗口） |
| Boss 出生点 | (0, +8) | y ∈ [+4, +10] | 太靠北 → pattern 到达玩家太晚，开局拖沓 | 太近 → 不公平开局 | 玩家出生点；Boss AI 的首次 telegraph 时机 |
| 墙体厚度（视觉） | 1.0 world u | 0.5–2.0 | 墙占据画面，地面感觉比 H 小 | 高速下墙不可读（支柱 2） | 仅美术方向——无玩法影响 |

**跨系统旋钮引用 Cross-system knob references：** 实体碰撞半径 `r`（玩家 ~0.5 临时，boss ~2.0 TBD）**归 Tank Locomotion / Boss AI GDD 所有**，作为调用时参数喂给 F1——不在此重复。

## 视觉/音频需求 Visual/Audio Requirements

- **墙体可读性（支柱 2——强制）.** 墙必须在每个 fit-camera zoom（ortho 7–18）下与地面一眼可辨，并通过视觉识别测试：*在 50% 不透明度的截图中可识别为边界*。边界必须读起来**连续无断口**——没有玩家可能误认作出口的缺口、接缝或装饰性断开。
- **地面移动参照.** 地面带一层微妙、低对比的网格或纹理，使移动*速度*一瞥可感（闪避判断是核心技巧——光秃秃的地面会杀死速度感）。硬约束：地面细节必须始终**低于** telegraph/子弹对比度，并遵守识别规则——*若某个细节无助于可读性或 juice，就砍掉*。绝不使用花哨纹理。
- **配色 Palette.** 按概念的色彩哲学，冷色 = 竞技场/安全（暖色 = 玩家/危险）。墙比地面更冷/暗一级；boss 阶段配色切换可为竞技场染色以示意升级（给 Boss AI/Juice 的钩子，不归此所有）。
- **边距带 Margin band.** 墙外区域读起来像*房间之外*——更暗、虚空感、显然不是可玩空间。这支撑了宽比例下已验证的"子弹飞出房间" despawn 观感。
- **音频 Audio：** 无——竞技场不拥有音频表面（环境音/音乐归 Audio GDD）。

## UI 需求 UI Requirements

无。Boss 条锚点 (0, +16.6) 是交给 HUD 的空间数据——boss 条本身归 HUD GDD 所有。

## 验收标准 Acceptance Criteria

*证据分类：**Logic** 类系统——自动化单元/集成测试是 BLOCKING 门禁。第 22 条为 Visual/Feel → 截图 + 负责人签核（ADVISORY，证据存于 `production/qa/evidence/`）。*

**几何与数据（规则 1、5）Geometry & data：**
1. **GIVEN** 竞技场，**WHEN** 测量可玩区域，**THEN** 恰好为 32×32 world units，中心在 (0,0)。
2. **[Automated parameterization]** **GIVEN** 注入 H=8 的 test-double，**WHEN** 公式求值，**THEN** clamp 边界 = ±7.5，despawn 阈值 = ±12，spawn_valid 边界 = 7.5——证明 H 是所有消费方的单一来源。
3. **[Smoke check]** **GIVEN** 当前竞技场场景，**WHEN** 扫描，**THEN** 墙内除受限实体外不存在任何 collider/trigger volume（无障碍物、无危险区、无掩体）。
4. **GIVEN** 锚点表，**WHEN** 查询，**THEN** Center=(0,0)，N=(0,+16)，S=(0,−16)，E=(+16,0)，W=(−16,0)，角落=(±16,±16)，boss 条锚点=(0,+16.6)，精确——且 boss 条锚点满足 16 < 16.6 < 20，作为 UI 叠加位置**不适用 clamp/despawn 语义**。

**边界与 clamp（规则 2，F1）Bounds & clamp：**
5. **GIVEN** 玩家 r=0.5，**WHEN** 移动将在任一轴超过 ±15.5，**THEN** 帧末位置在该轴恰好为 ±15.5（贴边 edge-flush）。
6. **GIVEN** boss r=2.0 位于 (15.0, −8.0)，**WHEN** clamp，**THEN** 结果恰好为 (14.0, −8.0)——非默认半径被遵守。
7. **[Automated property]** **GIVEN** 1000 个任意位置，**WHEN** clamp 应用两次，**THEN** 结果与单次应用相同（幂等）。
8. **[Automated integration — clamp wins last]** **GIVEN** 一个外部位置变更（击退 / 坦克-坦克碰撞解算）会把坦克置于 ±(H−r) 之外，**WHEN** 帧结束，**THEN** 位置在 ±(H−r) 之内——clamp 在所有位置变更之后运行。
9. **[Automated]** **GIVEN** 验证时 r=0 或 r≥H，**WHEN** 内容验证运行，**THEN** debug assert 触发——绝不做运行时静默修复。
10. **[Automated]** **GIVEN** NaN 位置输入，**WHEN** 公式在 debug 构建中求值，**THEN** assert/crash 触发，位置绝不静默修复或 clamp 成合法值。
11. **GIVEN** 坦克在东墙，斜向输入 (0.707, 0.707)、测试 moveSpeed 9.0，**WHEN** 逐帧推进，**THEN** 切向速度等于输入切向分量（9/√2 ≈ 6.36 ±1e-3），且东侧位置在每个接触帧都钉在恰好 15.5——位置绝不越过墙，绝不反弹。
12. **[Automated]** **GIVEN** 坦克被斜向顶进角落，**WHEN** 输入保持，**THEN** 位置每帧逐位一致（1e-6 内）——零抖动。
13. **GIVEN** 任意时长的墙体接触，**WHEN** 接触持续，**THEN** 不造成伤害，除被阻挡分量外无速度惩罚。

**出生（规则 3，F3）Spawns：**
14. **GIVEN** 开局，**WHEN** 实体放置，**THEN** P1=(−4,−12)，P2=(+4,−12)，Boss=(0,+8)，三次放置发生在同一放置步骤，且 boss↔玩家距离 = 20.4 ±0.1。
15. **[Automated]** **GIVEN** 出生表，**WHEN** 放置验证运行，**THEN** 所有条目对其实体半径返回合法；**GIVEN** 一个故意破坏的条目 (99, 0)，**THEN** 验证响亮失败（内容错误 + debug assert）——绝不静默 clamp。*（M ≥ 0 验证并入此族。）*
16. **GIVEN** 一次重试，**WHEN** 重置完成，**THEN** 实体位于出生点，且 Arena 实例引用在重试前后完全相同（重载计数 == 0）。

**Despawn（规则 4，F2）：**
17. **GIVEN** 弹体位于 (20.3, 5.1)，**WHEN** despawn 检查运行，**THEN** 它当帧 despawn；**GIVEN** (19.9, −20.0)，**THEN** 它保持存活（严格 >，恰好 20 存活）。
18. **GIVEN** 玩家发射与 boss 发射的弹体，**WHEN** 各自越过 ±20，**THEN** 两者按完全相同的规则 despawn——无按所有者区分。
19. **[Automated negative test]** **GIVEN** 一个脚本化弹体逼近阈值（到达 |x|=19.8）后折返回场内，**WHEN** 逐帧推进，**THEN** 它绝不 despawn——保护"pattern 以飞出房间告终"免受未来 proximity/寿命型 despawn 破坏。
20. **[Automated]** **GIVEN** boss 弹体生成于 (18, 0)（边距带），**WHEN** 检查，**THEN** 它保持存活并被模拟；**GIVEN** 生成于 (21, 0) 的弹体，**THEN** 它在下一次检查 despawn，且 debug 构建中触发一条**运行时内容错误日志**（指明 pattern + 坐标）。

**跨领域 Cross-cutting：**
21. **[Automated]** **GIVEN** 固定输入脚本，**WHEN** 以 30/60/120 Hz 模拟，**THEN** 匹配时间戳上的 clamp 位置在 1e-4 内一致，despawn 判定在时间戳采样轨迹上一致（帧率无关性）。
22. **[Visual/Feel — ADVISORY]** **GIVEN** ortho 7 与 ortho 18 下的竞技场，**WHEN** 以 50% 不透明度截图，**THEN** 评审者可识别墙体边界（负责人签核；证据存于 `production/qa/evidence/`）。
23. **[Automated perf]** **GIVEN** CI runner，**WHEN** 每帧运行 3× `ClampToBounds` + 500× `OutsideDespawn`，**THEN** 100 次运行中位处理耗时 ≤ 0.05 ms/帧。

## 开放问题 Open Questions

| 问题 Question | 负责人 Owner | 目标 Target |
|---|---|---|
| ~~玩家碰撞半径确认（临时 0.5）~~ ✅ 2026-07-31 | ~~Tank Locomotion GDD（#4）~~ → 已落实 | ~~Tank Locomotion 撰写时~~ → 已完成（r=0.5，规则 5/F3） |
| Boss 碰撞半径（假定 ~2.0——驱动其 clamp 与 pattern 触及范围） | Boss AI GDD（#8） | Boss AI 撰写时 |
| 最终墙体/地面处理——配色、网格密度、阶段染色钩子 | `/art-bible` → 更新本节 | art bible 批准时 |
| 边距带 despawn VFX——熄灭还是撞击闪光 | Juice / Game-Feel GDD（#13） | Juice GDD 撰写时 |
| Boss Variants 落地后的多竞技场策略（每 boss 一个竞技场？换皮？） | Boss Variants / Ladder GDD | Alpha 层 |
