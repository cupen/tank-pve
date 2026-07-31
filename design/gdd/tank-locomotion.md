# 坦克运动 Tank Locomotion

> **状态 Status**：已设计 Designed 待评审（lean 模式；systems-designer 咨询 D 节、qa-lead 咨询 J 节已纳入；creative-director / art-director / audio-director / CD-GDD-ALIGN 因 lean 延后至 production 前手动复核）
> **作者 Author**：cupen + Claude (design-system skill)
> **最近更新 Last Updated**：2026-07-31
> **承载支柱 Implements Pillar**：支柱 3（精通胜于数值 / Mastery over stats——手感是精通的地基）；支柱 2（公平可学 / Fair, learnable telegraphs——确定性移动让死亡由玩家认领）

## 概述 Overview

坦克运动是游戏的手感地基：把 Co-op Input 的二值 `Move` 与单位 `AimDirection` verb 转化为每帧的坦克世界状态（位置、速度、炮塔转轴 `aimOrigin`），并对外提供下游系统赖以建立的移动契约。它承担四项职责：**速度模型 velocity model**——以原型验证的加速度向二值目标速度 `velocityTarget = Move × moveSpeed`（D1 契约）收敛，帧率无关地积分出当前 velocity，移动的确定性由此而来（死亡由玩家认领，支柱 3）；**炮塔转轴产出 aimOrigin production**——按帧向 Co-op Input 的鼠标瞄准（F1/D5）与 Combat 提供炮塔转轴世界坐标，是"瞬时瞄准 + 弹道沿逻辑方向"契约的物理源头；**后坐消费 recoil consumption**——拥有后坐→位移换算系数 `RECOIL_SCALE`（Weapons Arsenal F10 等待本系统定值），把武器的逐发后坐标量并入本帧位移，在 Arena 位置 clamp 之前结算；以及**碰撞半径与坦克-坦克碰撞 collision**——确认并拥有玩家碰撞半径 `r`（Arena 临时 0.5 待本系统确认），并拥有 2P 坦克-坦克碰撞解算（在 Arena clamp 之前运行），使两面墙不会把活坦克挤穿。

玩家与它的交互是**主动且每帧持续**的——驾驶、闪避、走位、边退边射都是它的表面，而它正是原型 PROCEED 结论所验证的那个"手感本身"：概念文档把游戏手感列为成败攸关风险，原型最佳时刻"控制 tank 花式走位躲弹反击 + 千钧一发开盾"即核心幻想。没有它，整个游戏崩塌——手感死亡（概念最大风险坐实），且 Combat 的弹道原点、Dynamic Fit Camera 的跟随目标、Arena 的 clamp 输入将各自发明私有移动几何，velocity 不再是输入的纯函数，墙会带来 slide-boost 优势，死亡便不再由玩家自己认领。本系统**不拥有**：边界 clamp（归 Arena，位置-only）、瞄准方向计算（归 Co-op Input）、后坐标量（归 Weapons Arsenal 武器字段）、开火行为（归 Combat）——它只拥有"坦克如何从输入运动到世界"这一事实。

## 玩家幻想 Player Fantasy

**"心想，身动——每一发命中的子弹都是自己欠下的债。"** 玩家拿起手柄或按下键的瞬间，坦克就成为双手的延伸：心想*闪避*，履带已经在转向；心想*走位*，车身已经滑向那个 telegraph 的缺口。这不是"驾驶一个载具"的幻想——而是*自己就是那辆坦克*。敏捷街机的核心手感是**意念到动作的零摩擦**：响应在帧内落地，加速有重量但不发黏，停下需要预判半拍却不拖沓。玩家由此进入格斗游戏那种纯粹的操作心流——每次成功闪避都是"我读到了、我走了"，每次阵亡都是**自己认领的**（"我转向早了半拍"），绝不是**可以甩锅的**（"坦克发肉了"）。这是支柱 3（精通胜于数值 / mastery over stats）的物理地基：只有当游戏忠实执行玩家双手的决定——velocity 是输入的纯函数、墙不带来优势——精通才能成为成长轴。

**"它有重量，但重量是技巧，不是负担。"** 坦克不是瞬移——加速度让它带着动量，停下来需要预判。这种*重量*是设计意图而非缺陷：它让走位成为可精通的技巧（你提前规划路线，而不是临场瞬移脱险），让边退边射（kiting）成为值得练习的动词，让"被逼进角落"成为玩家一次闪避一次闪避欠下的债，而不是阴险的偷袭（支柱 2 应用于运动学）。确定性意味着同一输入永远产出同一轨迹——玩家在第二局、第十局面对同一 boss pattern 时，能用同一条走位线复现同一闪避，背板由此成立。手感承载敏捷街机身份（概念美学表 Sensation 优先级 3），而敏捷街机的"敏捷"必须先**可预测**，才有公平可言。

**参照系：** *Enter the Gungeon / Nuclear Throne* 的 twin-stick 闪避-射击精通循环（闪避是核心动词）、*Cuphead* 的帧精确响应（死亡永远由自己认领）、FC《坦克大战 / Battle City》记忆本身（两辆坦克、即刻操控）。原型 PROCEED 结论验证的正是这一层——"控制 tank 花式走位躲开子弹，并打出反击"是原型最佳时刻，即概念核心幻想的直接落地。

*注：lean 模式下未咨询 creative-director；进入 production 前手动复核。*

## 详细设计 Detailed Design

### 核心规则 Core Rules

1. **移动模型 Movement model（D1 契约）.** 每名玩家坦克每帧：`velocityTarget = Move × moveSpeed`，其中 `Move` 为 Co-op Input 的二值单位 verb（|Move| ∈ {0, 1}，D1）——故目标速度要么为零要么为满幅 `moveSpeed`，**绝无模拟量行走**；斜向（自由角或 8 向量化）|Move|=1，故**无对角加速**。当前 velocity 以恒定速率 `accel`（u/s²）向 velocityTarget 线性收敛：加速与减速**同一旋钮、对称**（2026-07-30 决定）——满速→0 与 0→满速耗时同为 `moveSpeed/accel` = 9/60 = **0.15 s**；方向反转（如东→西）velocity 穿越 0，反转耗时 `2×moveSpeed/accel` = **0.30 s**，此即"有重量"的来源。积分 dt-based、帧率无关，同一输入在 30/60/120 Hz 产出同一轨迹（确定性，支柱 2/3）。

2. **每帧求值顺序 Evaluation order（per frame, per tank）.** 严格依序，所有位置变更在帧末 clamp 前完成：(1) 相机更新（用各实体上一帧最终位置算本帧 zoom/ortho）；(2) 输入采样（D7：相机之后）→ Move、AimDirection、Fire 边沿；(3) velocity 向 velocityTarget 收敛（accel）；(4) 后坐冲量（若本帧开火，见规则 4）；(5) position 积分 `position += velocity × dt`；(6) 坦克-坦克碰撞解算（规则 6）；(7) Arena 位置 clamp（F1，位置-only，最后生效）；(8) `aimOrigin` = 本帧最终 position；Combat 弹道生成（aimOrigin + AimDirection）；渲染。clamp 永远最后——任何交互都不得在帧末把实体留在边界外（Arena 边界情况裁定）。

3. **炮塔转轴 aimOrigin（D5/F1 契约）.** `aimOrigin = 坦克中心 = 本帧最终位置`，每帧产出，供 Co-op Input 鼠标瞄准（F1）与 Combat 弹道原点消费。炮塔**无 body-facing 状态**——瞄准瞬时（D2，无转速）；车身朝向旋转仅为表现层装饰（归 Visual/Audio 节），**弹道永远沿逻辑 AimDirection 射出，绝不沿视觉炮管方向**。输入采样时（步骤 2）aimOrigin 取本帧开始位置（= 上一帧最终，因本帧运动尚未执行）——此时坦克视觉位置亦为该值（渲染在步骤 8），故鼠标瞄准无抖动；运动积分后（步骤 8）aimOrigin 更新为本帧最终位置，供本帧 Combat 弹道生成与下帧鼠标瞄准使用。

4. **后坐消费 Recoil consumption（F10 契约，2026-07-30 决定）.** 开火事件（Combat 在步骤 2 检测 Fire 后、步骤 4 投递给本系统）携带该武器 `recoil` 标量与当前 `AimDirection`。本系统将其作为**速度冲量**应用：`velocity += recoil × RECOIL_SCALE × (-AimDirection)`（单位 u/s；`RECOIL_SCALE` 归本系统所有，值见公式/调优节）。冲量随后被 accel 模型拉回 velocityTarget——**连发下无净后漂移**，读起来像逐发 kick。在步骤 6（坦克-坦克碰撞）与步骤 7（Arena clamp）之前结算。F10 公式向量值不变；仅消费语义由本系统定为速度冲量（RECOIL_SCALE 单位 = u/s per recoil-unit）。

5. **碰撞半径 Collision radius.** 玩家 `r = 0.5` world u（确认 Arena 临时值，2026-07-30；归本系统所有）。作为调用参数喂给 Arena F1 clamp（合法范围 ±(16−0.5)=±15.5）与坦克-坦克碰撞解算。改动需与 Arena（spawn_valid 余量）联合评审。

6. **坦克-坦克碰撞 Tank-tank collision（2026-07-30 决定）.** 每帧对 2 名玩家坦克执行（步骤 6）：若两圆（半径各 r）重叠，沿圆心连线做**等量反向位置修正**至恰好不重叠（各推 Δ/2，Δ 为穿透深度），**无伤害、无反弹、无速度传递**——与 Arena 墙体"无反弹无伤害"哲学一致。所有玩家坦克无论倒地与否均视为实体（倒地坦克的身体仍是障碍——与 Arena"倒地坦克仍是受限实体"裁定一致；救援由 Health/Down & Revive 的救援半径旋钮保证 > 2r 即可贴近）。在 Arena clamp（步骤 7）之前运行——clamp 永远最后生效，绝不把坦克挤穿墙。

7. **帧率无关性 Frame-rate independence（规范性）.** velocity 模型为本系统唯一含 dt 的积分；同一输入脚本在 30/60/120 Hz 模拟，匹配时间戳上的位置在 1e-4 内一致（属性可测，见验收节）。Arena clamp 为纯位置函数（不含 dt，Arena F1 范性）——本系统尊重之：clamp 只改位置，velocity 完全归本系统所有，墙绝不改切向速度（无 slide-boost）。

### 状态与转换 States and Transitions

每名玩家坦克的运动状态（极简 2 态——MVP 无独立击退/眩晕态；后坐等外部冲量在 `Controllable` 内由 accel 模型自然恢复）：

| 状态 State | 含义 Meaning | 进入方式 Entered by | 退出方式 Exited by |
|---|---|---|---|
| `Controllable` | Move 驱动 velocityTarget；accel 模型运行；aimOrigin 实时；坦克-坦克碰撞 active | 局开始放置（Run Manager）；被救援（Health） | 倒地（Health）→ `Suppressed` |
| `Suppressed` | Move 被忽略；velocityTarget 强制 0 → 由 accel 模型减速至停（0.15 s）；aimOrigin 冻结于最后值；仍 Arena-clamped、仍坦克-坦克实体 | 倒地（Health） | 被救援（Health）→ `Controllable` |

局结束/重试由 Run Manager 处理（重放置到 Arena 出生点），非运动状态转换；暂停为全局 sim 冻结（Run Manager 停止 tick），本系统不被更新——两者均不进入 `Suppressed`。

### 与其他系统的交互 Interactions with Other Systems

**上游（本系统需要什么）Upstream：**

| 依赖 Dependency | 硬/软 Hard/Soft | 接口 Interface | 备注 Notes |
|---|---|---|---|
| Co-op Input | 硬 Hard | `Move`、`AimDirection`（每帧轮询快照，D7：相机更新之后采样） | 二值 Move（D1）、单位 AimDirection（D2，瞬时）——契约形状见 coop-input D1–D7 |
| Arena | 硬 Hard | `ClampToBounds(pos, r)`（F1，位置-only，移动后） | 本系统拥有 velocity，Arena 只 clamp 位置；clamp 最后生效 |
| Weapons Arsenal | 软 Soft（经 Combat 投递） | `recoil` 标量（逐武器 0.20–0.80），经 Combat 开火事件到达 | 本系统应用 `velocity += recoil × RECOIL_SCALE × (-Aim)`；RECOIL_SCALE 归本系统；F10 公式值不变 |

**下游（什么需要本系统）Downstream：**

| 依赖方 Dependent | 硬/软 Hard/Soft | 消费 Consumes | 投递 Delivery |
|---|---|---|---|
| Co-op Input（鼠标瞄准） | 软 Soft | `aimOrigin`（炮塔转轴世界坐标，每帧） | 轮询——仅 F1 鼠标方案需要；手柄/分半无需 |
| Combat & Projectiles | 硬 Hard | `aimOrigin`（弹道生成原点，本帧最终位置）；坦克位置（命中结算目标）；开火时投递 recoil 标量给本系统 | 每帧 / 开火事件 |
| Defensive Shield | 硬 Hard | 坦克位置（盾体生成原点 / 跟随） | 每帧 |
| Health, Down & Revive | 硬 Hard | 坦克位置（救援半径判定）；倒地/被救援事件 → 本系统状态切换 | 事件 + 每帧轮询 |
| Boss AI | 硬 Hard | 玩家坦克位置（目标选择） | 每帧 |
| Dynamic Fit Camera | 硬 Hard | 玩家坦克位置（1P/2P 取景输入） | 每帧 |
| Run Manager | 硬 Hard | 局开始触发放置（出生点来自 Arena）；局结束/重试重放置 | 局转换事件 |
| Juice / Game-Feel | 软 Soft | 移动事件（起步/急停/碰撞）供尘粒/震屏触发——可选 | 事件 |
| Online Co-op / Netcode (VS) | 硬 Hard | 每玩家 velocity + position 快照（可序列化、确定） | 每帧——VS 层 netcode 同步 |

**契约保证 Contract guarantees：** (1) velocity 是输入的纯函数（无墙 slide-boost、无外部速度污染，除 recoil 冲量与 Health 的状态切换）；(2) aimOrigin = 本帧最终位置（Combat 弹道与视觉炮口一致）；(3) 同一输入 30/60/120 Hz 产出同一轨迹（dt 无关）；(4) clamp 永远最后生效，实体绝不留在边界外。

> ✅ **双向一致性**：上游 Co-op Input D1/D2/D5/D7、Arena F1 velocity 所有权裁定、Weapons Arsenal F10 RECOIL_SCALE 归属均已对齐。下游 Combat/Shield/Health/Boss/Camera/Run Manager 待各自 GDD 设计时引用本契约——其中 Health 的倒地→`Suppressed`、Camera 的取景、Netcode 的快照是已知下游期望。

## 公式 Formulas

所有公式为行为层（不含 Unity 实现路径；Rigidbody2D velocity vs kinematic 手动积分属 ADR）。三个核心公式 + RECOIL_SCALE 定值 + 安全范围。公式空间的边界情况见边界情况节。

### F1 — velocity_integrate（恒定加速度收敛，dt 无关闭式）

`velocity_integrate` 公式定义为（每帧、每坦克，步骤 3）：

```
delta = velocityTarget − velocity
dist  = |delta|
step  = accel × dt                     # 本帧最大速度变化量
if dist == 0:                          # 已达目标
    Δpos = velocityTarget × dt
    velocity_new = velocityTarget
elif step >= dist:                     # 帧内中途到达目标
    dir  = delta / dist
    tau  = dist / accel                 # 加速耗时
    Δpos = velocity × tau + (dir × accel × tau² / 2) + velocityTarget × (dt − tau)
    velocity_new = velocityTarget
else:                                  # 整帧加速，未达目标
    dir  = delta / dist
    Δpos = velocity × dt + (dir × accel × dt² / 2)
    velocity_new = velocity + dir × step
position += Δpos
velocity  = velocity_new
```

**变量：**

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| 速度 | `velocity` | Vector2 (u/s) | \|·\| ≤ moveSpeed | 本帧起始速度 |
| 目标速度 | `velocityTarget` | Vector2 (u/s) | \|·\| ∈ {0, moveSpeed} | = Move × moveSpeed；二值（D1） |
| 收敛速率 | `accel` | float (u/s²) | 默认 60；安全 [40, 90] | 恒定收敛（加速=减速，对称） |
| 帧时间 | `dt` | float (s) | (0, dt_max]；dt_max=1/20 | sim 供给，Run Manager 钳制上限 |
| 位置 | `position` | Vector2 (world u) | Arena clamp 钳制 | 坦克中心，本帧起始 |
| 位移 | `Δpos` | Vector2 (world u) | 无界（步骤 7 Arena F1 钳制） | 本帧精确位移 |
| 新速度 | `velocity_new` | Vector2 (u/s) | \|·\| ≤ moveSpeed | 收敛后（步骤 4 recoil 前） |

**输出范围：** \|velocity_new\| ≤ moveSpeed——收敛步在目标处钳制，**无超调**。position 在公式内无界，由 Arena F1（步骤 7）钳至 ±(16−0.5)=±15.5。recoil（F2，步骤 4）可能短暂令 \|velocity\| > moveSpeed，下一帧收敛恢复——有意为之（见边界情况）。

**帧率无关性 / 确定性：** 每个分支是恒定加速度下区间 [t, t+dt] 的**闭式运动学精确积分**。velocityTarget 在一帧内为常量（仅帧边界随输入改变，D7），故逐帧精确积分的复合 = **真实连续轨迹**。任意时间戳采样 position 与 dt 无关（30/60/120 Hz 一致），误差 ≪ 1e-4。无随机种子、无时间相关状态——(position, velocity, velocityTarget, accel, dt) 的纯函数。状态 = position + velocity，可序列化供 netcode。

> ⚠️ **实现警示：** 朴素半隐式 Euler（`v += a·dt; p += v·dt`）**不满足** 1e-4——带 O(dt) 积分误差（60Hz ~0.075u、30Hz ~0.13u）。**禁止使用**；上述闭式为强制要求。

**反转耗时推导：** +moveSpeed → −moveSpeed，\|delta\|=2·moveSpeed，耗时 = 2·moveSpeed/accel = 2·9/60 = **0.30 s**。0→±moveSpeed 耗时 = moveSpeed/accel = **0.15 s**。反转自然穿越 0（else 分支无需特判）。

**示例（从静止加速，60Hz）：** velocity=(0,0), velocityTarget=(9,0)。帧 1：step=1<9 → Δpos=(0.00833,0)，velocity_new=(1,0)。9 帧后（t=0.15s）：velocity=(9,0)（达目标），position=(0.675,0) = 连续 0.5·accel·t²=0.5·60·0.0225=0.675 ✓。30Hz 与 60Hz 在 t=0.1333s 处 position 均为 (0.5333,0)——**匹配时间戳一致** ✓

### F2 — recoil_impulse（F10 消费为速度冲量）

`recoil_impulse` 公式定义为（步骤 4，开火事件触发）：

`velocity += recoil × RECOIL_SCALE × (-AimDirection)`

在步骤 3（收敛）之后、步骤 5（position 积分）之前应用。

**变量：**

| 变量 | 符号 | 类型 | 范围 | 说明 |
|---|---|---|---|---|
| 速度（冲量前） | `velocity` | Vector2 (u/s) | \|·\| ≤ moveSpeed | 步骤 3 输出 |
| 后坐标量 | `recoil` | float | 0.20–0.80（逐武器） | Weapons Arsenal 字段；强度序 Ricochet 0.20 < MG 0.25 < Boomerang 0.30 < Lob 0.40 < Shotgun 0.50 < Rail 0.80 |
| 后坐换算 | `RECOIL_SCALE` | float (u/s per recoil-unit) | 默认 **6**；安全 [4, 8] | 归本系统；武器标量→速度冲量 |
| 瞄准方向 | `AimDirection` | Vector2 (unit) | \|·\|=1，绝不为零 | 来自 Co-op Input（D2，瞬时） |
| 速度（冲量后） | `velocity` | Vector2 (u/s) | 可短暂超 moveSpeed | 扰动速度；下一帧收敛恢复 |

**输出范围：** 速度受冲量扰动，模长 recoil×RECOIL_SCALE ∈ [0.20×6, 0.80×6] = **[1.2, 4.8] u/s**（默认）。此处不钳制（下一帧收敛恢复）。连发**无净漂移**——所有 fire_interval 下 accel×fire_interval > recoil×RECOIL_SCALE，冲量在下一发前完全恢复（MG 最高 ROF：60×0.11=6.6 ≫ 1.5 冲量）。

**契约注：** 本式是 Weapons Arsenal **F10** 的消费。F10 表达式 `recoil × RECOIL_SCALE × (-AimDirection)` **不变**——仅消费语义（速度冲量，u/s）与 RECOIL_SCALE 值（6，单位 u/s per recoil-unit）归本系统。recoil×RECOIL_SCALE 单位 = (recoil-unit)×(u/s per recoil-unit) = u/s（速度）。

**RECOIL_SCALE 定值依据（默认 6）：** "MG 微妙顿挫" → 10–20% moveSpeed → [3.6, 7.2]；"Rail 大推" → 40–60% moveSpeed → [4.5, 6.75]；交集 [4.5, 6.75]，取 6。

**逐武器冲量（RECOIL_SCALE=6，moveSpeed=9）：**

| 武器 | recoil | 冲量 (u/s) | % moveSpeed | 手感 |
|---|---|---|---|---|
| Ricochet | 0.20 | 1.2 | 13% | 几不可察 |
| MG | 0.25 | 1.5 | 17% | 微妙顿挫 ✓ |
| Boomerang | 0.30 | 1.8 | 20% | 轻踢 |
| Lob | 0.40 | 2.4 | 27% | 中推 |
| Shotgun | 0.50 | 3.0 | 33% | 实踢 |
| Rail | 0.80 | 4.8 | 53% | 大推 ✓ |

**示例（MG，静止）：** velocity=(0,0), velocityTarget=(0,0), AimDirection=(1,0), recoil=0.25。开火 → velocity=(-1.5,0)；步骤 5 position +=(-0.025,0)；下帧收敛 3 帧（0.05s）恢复至 (0,0) ≪ fire_interval 0.11s——无漂移，读起来像顿挫 ✓

### F3 — tank_tank_separate（圆-圆推开）

`tank_tank_separate` 公式定义为（步骤 6，每帧对 2P 坦克对）：

```
delta = pos_b − pos_a
dist  = |delta|
min_dist = 2 × r
if dist > 0 and dist < min_dist:
    penetration = min_dist − dist
    n = delta / dist                # a 指向 b 的单位向量
    pos_a -= n × (penetration / 2)
    pos_b += n × (penetration / 2)
elif dist == 0:                     # 退化：完全重叠
    pos_a.x -= r;  pos_b.x += r    # 任意 +x 轴
# else: 无重叠，不变
```

在步骤 5（position 积分）之后、步骤 7（Arena clamp）之前。**不改 velocity**（无传递，契约）。

**变量：**

| 变量 | 符号 | 类型 | 范围 | 说明 |
|---|---|---|---|---|
| A 中心 | `pos_a` | Vector2 (world u) | Arena 钳制 | 积分后、clamp 前 |
| B 中心 | `pos_b` | Vector2 (world u) | Arena 钳制 | 积分后、clamp 前 |
| 碰撞半径 | `r` | float (world u) | 默认 **0.5**；安全 [0.4, 0.6] | 玩家半径（归本系统；喂 Arena F1） |
| 圆心距 | `dist` | float | ≥ 0 | \|delta\| |
| 半径和 | `min_dist` | float | 2r = 1.0 | — |
| 穿透深度 | `penetration` | float | [0, 2r] | max(0, min_dist − dist) |
| 分离法向 | `n` | Vector2 (unit) | \|·\|=1 | A 指向 B |
| 各坦克偏移 | `penetration/2` | float (world u) | [0, r] | 等量反向修正量 |

**输出范围：** 解算后 \|pos_b − pos_a\| ≥ 2r（至多接触）。各坦克最多位移 r（完全重叠：penetration=2r，各推 r）。**velocity 不变**——无反弹、无传递、无伤害（与 Arena 墙体哲学一致）。

**示例：** pos_a=(0,0), pos_b=(0.6,0), r=0.5。penetration=0.4, n=(1,0)。pos_a=(-0.2,0), pos_b=(0.8,0)。新 dist=1.0=2r，恰好接触 ✓

### 安全范围与 🔒 锚点

| 旋钮 | 默认 | 安全范围 | 过高 | 过低 | 交互 |
|---|---|---|---|---|---|
| moveSpeed | 9 u/s 🔒 | [6, 12] | Arena 显小，闪避琐碎化 telegraph（P3 死） | 发肉；闪避窗口 vs 弹速消失（P2 不公平死亡） | Arena H=16（cross 半场预算）；accel（重量比）；所有 boss telegraph 时序 |
| accel | 60 u/s² 🔒 | [40, 90] | 重量消失、瞬切（P3 死）；收敛压至 1–2 帧 | 停不下，发肉（P2 死）；recoil 恢复慢→漂移（须保 accel×fire_interval > recoil×RECOIL_SCALE） | moveSpeed（重量比 0.15s）；RECOIL_SCALE 恢复；多帧收敛手感 |
| RECOIL_SCALE | 6 (u/s/recoil-unit) | [4, 8] | Rail>6.4 (71%+)，推力扰定位（可推进 telegraph）；未来高 ROF 武器风险 | <4，MG<1.0 (11%) 不可察；Rail<3.2 (36%) 推力不足 | F10；recoil 恢复不变式 |
| r | 0.5 world u | [0.4, 0.6] | 坦克过大；spawn_valid 余量缩 | 碰撞过小，推开不明显 | Arena F1（合法范围 ±(16−r)）；tank_tank_separate |

**耦合注：** moveSpeed/accel = 0.15s 即原型验证的"重量"手感锚点。改任一旋钮即改此比；须成对调。🔒 改动需重走手感验证。

### 派生事实（钉死——不要"纠正"）

- 满速→0 与 0→满速耗时 = 0.15s；方向反转耗时 = 0.30s（重量来源）。
- MG 冲量 1.5 u/s（17%），0.05s 恢复 ≪ fire_interval 0.11s——无漂移。Rail 冲量 4.8 u/s（53%），0.08s 恢复，滑回 0.19u ≪ fire_interval 1.50s——无漂移。
- 向后开火可产生前冲速度超 moveSpeed（Rail 向后开 + 向前走 → 13.8 u/s 一帧尖峰）——下一帧收敛钳回。**有意涌现**（向后开火借力前冲 = 精通，P3），见边界情况。
- 坦克-坦克各最多位移 r=0.5；完全重叠各推 0.5。

## 边界情况 Edge Cases

**帧与时机 Frame & timing：**
- **若 dt 异常大（暂停恢复 / spiral-of-death / Alt-Tab 回切）**：闭式数学上对任意 dt 稳定（不发散），但大 dt（如 1s）会造成可见位置跳变（velocity×dt）。**裁定**：Run Manager 钳制 dt ≤ dt_max = 1/20 = 0.05s——超出则 clamp 或子步进。公式信任 sim 的 dt；dt 钳制是 sim 层（Run Manager）职责，非本公式。→ **跨系统请求：Run Manager 钳制 dt**。
- **若 dt = 0（同帧重算 / 暂停 tick）**：step = 0，无收敛，position 不变。公式幂等、稳定 ✓
- **若窗口失焦导致所有 held verb 复位（Co-op Input 边界情况）**：Move 归 0 → 本系统减速至停（0.15s），无卡住状态；重新聚焦后无残留速度。
- **若 velocity 恰在方向反转瞬间 = 0**：非边界情况——else 分支把 velocity 移向反符号 velocityTarget，自然穿越 0，无需特判。反转耗时 0.30s（F1 推导）。
- **若本帧 velocity 刚达目标且同帧开火**：步骤 3 收敛先钳至 velocityTarget，步骤 4 recoil 再扰动（如 (9,0)→recoil→(7.5,0)）。顺序正确（收敛→recoil），recoil 扰动的是已收敛值 ✓

**后坐 Recoil：**
- **若向后开火 + 向前移动（recoil 令 \|velocity\| > moveSpeed）**：如 velocity=(9,0)、AimDirection=(-1,0)、Rail 开火 → 冲量 (4.8,0) → velocity=(13.8,0)（153% moveSpeed）。一帧尖峰，下一帧收敛钳回 (9,0)。**有意涌现**——向后开火借力前冲是精通技巧（P3），文档化为预期行为，非 bug。
- **若多弹丸武器（Shotgun 4 弹）同帧开火**：recoil 按**每发**（每 fire_interval 一次冲量）结算，**非每弹丸**。本公式每次开火事件应用 1 冲量。→ **跨系统请求：Combat 须按 shot（非 pellet）投递开火事件**。
- **若 Suppressed（倒地）状态收到开火事件**：Suppressed 强制 velocityTarget=0；若 fire 事件到达（如倒地前按住 Fire），recoil 仍应用 → velocity += 冲量 → accel 拉回 0 → 倒地坦克短暂滑动。**裁定**：Combat/Health 须为倒地坦克**门控**开火事件（倒地能否开火归 Health GDD）；若否，Combat 不得向 Suppressed 坦克投递 fire。公式应用收到的任意冲量——门控在上游。→ **跨系统请求：Combat/Health 门控倒地开火**。
- **若 recoil 朝墙推（向墙开火，后坐推向墙）**：recoil 是速度冲量；步骤 5 position 积分后步骤 7 Arena clamp 钳回界内。recoil 不导致穿墙——clamp 最后生效。墙边开火安全 ✓

**坦克-坦克 Tank-tank：**
- **若两坦克出生点完全重叠（dist=0）**：F3 退化分支取 +x 轴，各推 r 分离。正常出生（P1(-4,-12)、P2(+4,-12)，相距 8u）永不触发。**注意**：Arena spawn_valid（F3）只校验边界，不校验 P1-P2 间距——若未来内容编辑使出生点重叠，仅退化回退处理（任意方向）。→ **跨系统请求：Run Manager 放置步骤加 \|spawn_p1 − spawn_p2\| ≥ 2r 断言**。
- **若坦克-坦克分离把坦克推进墙**：A 贴东墙 (x=15.5)，B 从左推入 A——等量反向分离把 A 推过墙 (15.7)、B 左移；Arena clamp 把 A 拉回 15.5，但此时 A、B 重新重叠 (15.5 vs 14.7, dist=0.8<1.0)。**裁定**：每帧迭代（分离→clamp）2 遍直至稳定（2 圆廉价）。不违反"clamp 最后"——每轮迭代内 clamp 仍最后；迭代是步骤 6+7 的内部细节。2P 仅一对圆，2 遍足够。
- **若活坦克推倒地坦克**：F3 对所有玩家坦克一视同仁——倒地坦克仍实体、仍可被等量反向推开。倒地身体可被搭档推动是**接受的行为**（可能涌现"把倒地队友推到掩体"的合作，或轻微干扰救援）。救援由 Health 救援半径旋钮保证 > 2r 即可贴近。playtest 若发现推倒地身体扰战，再议非对称（倒地不可推）。

**状态 State：**
- **若 Suppressed（倒地）时 Combat 查询 aimOrigin**：aimOrigin 冻结于倒地瞬间的最后值（倒地炮塔不瞄准）。倒地坦克本就不应开火（Health 门控，见上）；若 Combat 仍查询，得到冻结值——安全失败，不产生移动原点。

**数据完整性 Data integrity：**
- **若上游 bug 产生 NaN velocity/position**：公式传播 NaN（算术）；出生验证与 debug assert 在边界处暴露。与 Arena 哲学一致：NaN 是调用方 bug，debug 构建响亮崩溃，绝不静默 clamp。

## 依赖 Dependencies

**上游（本系统需要什么）Upstream：**

| 依赖 Dependency | 硬/软 Hard/Soft | 接口 Interface | 备注 Notes |
|---|---|---|---|
| Co-op Input | 硬 Hard | `Move`、`AimDirection`（每帧轮询快照，D7 相机之后） | 二值 Move（D1）、单位瞬时 AimDirection（D2）；契约见 coop-input D1–D7 |
| Arena | 硬 Hard | `ClampToBounds(pos, r)`（F1，位置-only，移动后） | 本系统拥 velocity，Arena 只 clamp 位置；clamp 最后 |
| Weapons Arsenal | 软 Soft（运行时，经 Combat 投递） | `recoil` 标量（逐武器 0.20–0.80），经 Combat 开火事件到达 | 运行时数据流，**非结构依赖**——避免在索引里制造 4↔3/4↔5 伪循环（与 Weapons Arsenal F10 "RECOIL_SCALE 归 Tank Loco" 的处理一致，未修订 row 4）；Combat 须按 shot 投递（边界情况） |

**下游（什么需要本系统）Downstream：**

| 依赖方 Dependent | 硬/软 Hard/Soft | 消费 Consumes | 投递 Delivery |
|---|---|---|---|
| Co-op Input（鼠标瞄准） | 软 Soft（运行时反馈） | `aimOrigin`（炮塔转轴，每帧） | 轮询——仅 F1 鼠标方案；运行时反馈，**非结构依赖**（coop-input GDD 已如此处理，row 1 保持 "—" 以保无环图） |
| Combat & Projectiles | 硬 Hard | `aimOrigin`（弹道原点）；坦克位置（命中目标）；投递 recoil 标量给本系统 | 每帧 / 开火事件 |
| Defensive Shield | 硬 Hard | 坦克位置（盾体原点 / 跟随） | 每帧 |
| Health, Down & Revive | 硬 Hard | 坦克位置（救援半径）；倒地/被救援事件 → 状态切换 | 事件 + 每帧轮询 |
| Boss AI | 硬 Hard | 玩家坦克位置（目标选择） | 每帧 |
| Dynamic Fit Camera | 硬 Hard | 玩家坦克位置（1P/2P 取景输入） | 每帧 |
| Run Manager | 硬 Hard | 局开始触发放置（出生点来自 Arena）；局结束/重试重置 position/velocity；暂停停止 tick；dt 钳制（dt_max=1/20，sim 层服务） | 局转换事件 + sim 层 |
| Juice / Game-Feel | 软 Soft | 移动事件（起步/急停/碰撞）——可选 | 事件 |
| Online Co-op / Netcode (VS) | 硬 Hard | 每玩家 velocity + position 快照（可序列化、确定） | 每帧——VS netcode 同步 |

**双向一致性 Bidirectional consistency：** 已对照 `design/gdd/systems-index.md` 验证——下游 Combat（第 5 行）、Shield（第 6 行）、Health（第 7 行）、Boss AI（第 8 行）、Camera（第 9 行）、Juice（第 13 行）均正确列出 Tank Locomotion 为依赖 ✓。两处运行时数据流（aimOrigin 反馈 → Co-op Input；recoil 标量 ← Weapons Arsenal 经 Combat）刻意**不**记为索引依赖，以保依赖图无环——与 coop-input GDD（aimOrigin 软依赖不修订 row 1）及 weapons-arsenal GDD（RECOIL_SCALE 归属不修订 row 4）的先例一致。

> ✅ **索引待修订（Phase 5d）**：第 11 行 Run Manager Depends On += **Tank Locomotion**（放置/重置/暂停 tick/dt 钳制）——Run Manager 尚未设计，其完整依赖列表 TBD，此为已发现的待入项。

## 调优旋钮 Tuning Knobs

本系统的四项可调值——`moveSpeed`、`accel`、`RECOIL_SCALE`、`r`——其默认值、安全范围、过高/过低后果与交互已在**公式节"安全范围与 🔒 锚点"表**中钉死，此处**不复制**（单一事实源，遵循 weapons-arsenal 先例）。本节给出设计师调参时所需的**元指导**：锁定/可调分类、耦合不变式、跨系统旋钮引用。

### 锁定 vs 可调 Locked vs tunable

| 旋钮 | 分类 | 调参门槛 |
|---|---|---|
| `moveSpeed` (9 u/s) | 🔒 锁定锚点 | 原型 PROCEED 验证值。改动须重走手感验证（对 boss telegraph 时序重新 playtest）。改它即改 Arena 半场预算、所有 boss pattern 调优、相机 zoom 范围——**只能与 Boss AI + Camera + Arena 联合评审后修改**。 |
| `accel` (60 u/s²) | 🔒 锁定锚点 | 原型 PROCEED 验证值。与 moveSpeed 成对（0.15s 重量比）；改任一即改此比，须成对调并重走手感验证。 |
| `RECOIL_SCALE` (6) | 可调（[4,8]） | 范围内可调，验证较轻：确认耦合不变式（下）仍成立即可。无需重走全量手感验证，但建议 playtest MG（微妙顿挫）与 Rail（大推）两极手感。 |
| `r` (0.5 world u) | 可调但须联评（[0.4,0.6]） | 改 r 即改 Arena 合法范围 ±(16−r)、tank-tank 分离、spawn_valid 余量——须与 Arena 联合评审。非手感锚点（碰撞几何，非运动手感）。 |

### 耦合不变式 Coupling invariants

调参时必须同时维持以下不变式（违反即引入 bug 行为）：

1. **重量比 Weight ratio.** `moveSpeed / accel = 0.15s`（满速↔0 耗时；反转 0.30s）。这是原型验证的"重量"手感锚点。改 moveSpeed 或 accel 须保持此比（或有意改手感并重走验证）。——见公式节"耦合注"。
2. **无后坐漂移 No recoil drift.** 对每件武器须成立 `accel × fire_interval > recoil × RECOIL_SCALE`（冲量在下一发前完全恢复）。最紧的是 MG（最高 ROF）：`60 × 0.11 = 6.6 ≫ 0.25 × RECOIL_SCALE`；即便 RECOIL_SCALE=8（上界）→ 2.0 ≪ 6.6 ✓。调高 RECOIL_SCALE 或调低 accel 时须重验此式对 MG 成立。
3. **半径→界内 Radius→bounds.** `r` 改动须同步 Arena F1 合法范围 `±(16−r)` 与 spawn_valid 余量——r 是喂给 Arena 的参数，Arena 不拥有它。

### 跨系统旋钮引用 Cross-system knob references

以下旋钮**不归本系统所有**，仅引用其源 GDD：

- **`dt_max`（dt 钳制上限 = 1/20 = 0.05s）** → **Run Manager GDD**（sim 层职责）。本系统信任 sim 供给的 dt；dt 钳制非本公式职责（见边界情况"dt 异常大"）。Run Manager 尚未设计（见依赖节"索引待修订"），此为已知待入项。
- **逐武器 `recoil` 标量（0.20–0.80）** → **Weapons Arsenal GDD** 数据表。本系统经 Combat 开火事件消费，应用 `velocity += recoil × RECOIL_SCALE × (-Aim)`（F2/F10）。强度序见公式节 F2 表。

## 视觉/音频需求 Visual/Audio Requirements

本系统是运动手感系统——视觉/音频的核心职责是**让运动可读、让坦克像坦克**，而非装饰。所有视觉包络（粒子量、震屏幅度、hit-stop）归 Juice GDD；SFX 具体规格归 Audio GDD / Sound Designer；美术身份（颜色、剪影、线宽）归 `/art-bible`。本系统只声明**它产生的事件与表现层契约**。

**视觉 Visual：**

- **车身朝向 Hull facing（表现层装饰，规则 3）.** 坦克剪影 = 履带车身 hull + 炮塔 turret，分离绘制以读起来"像坦克"（区别于 generic 圆形射击体）：
  - **炮塔 turret**：瞬时朝向 `AimDirection`（D2 瞄准瞬转规范性，无转速）——弹道沿逻辑 AimDirection 射出，炮塔视觉与之一致，零延迟。
  - **车身 hull**：朝向**当前 velocity 方向**（非输入方向——velocity 经 accel 平滑，方向反转时自然穿越 0，避免瞬切抖动），带短时间常数平滑（建议 ~0.05s）给"重量"感。hull 朝向**绝不影响** gameplay（命中、弹道、碰撞均用逻辑位置/方向，非视觉）。仅当 `|velocity| > ε`（约 0.5 u/s）时更新朝向；静止时保持最后方向（与 AimDirection 静止 retain-last 一致）。
- **履带动画 Tread animation.** 履带按 `|velocity| / moveSpeed` 比例滚动（速度可感参照，支撑闪避判断——见 Arena "地面移动参照"）。停转 = 静止；满速 = 满速滚。履带是"坦克"身份的关键视觉签名，非可选装饰。
- **移动事件触发（喂 Juice）Movement event triggers.** 本系统产出以下事件供 Juice / Game-Feel 消费（包络归 Juice）：
  - `MoveStart`——从静止到移动的帧（尘粒起步 puff）
  - `MoveStop`——从移动到静止的帧（急停 skid 尘粒；非每帧触发，仅在 0→满速减速完成时）
  - `TankTankBump`——坦克-坦克碰撞解算触发分离时（轻微震屏 + 碰撞尘粒；无伤害，故视觉须"软"——非受击 feedback）
- **后坐视觉 Recoil visual.** F2 冲量产生时，车身有一个**视觉后仰 lurch**（与冲量反向，强度随 `recoil × RECOIL_SCALE`），是逐发 kick 的可读性来源。视觉 lurch 归 Juice（包络）；本系统只保证冲量事件可被 Juice 读到。Rail 的大推须有显著 lurch；MG 的微妙顿挫须有极轻 lurch（不喧宾夺主）。

**音频 Audio：**

本系统不拥有音频表面（引擎音/环境音归 Audio GDD），但声明以下运动音频**事件需求**（具体 SFX 规格、混音归 Audio GDD / Sound Designer）：

- **引擎/履带音 Engine/tread sound**：音调/音量随 `|velocity| / moveSpeed` 缩放——静止近静音，满速满响。是"速度可感"的听觉参照（与履带动画双编码，支柱 2 可读性）。coop-input 的触觉（rumble）与本音频是同一"速度感"的三个通道（视觉履带 + 听觉引擎 + 触觉震动）。
- **起步/急停音 Start/stop SFX**：与 MoveStart/MoveStop 事件同步——起步短促履带咬合声，急停短促 skid/screech。非持续循环，仅事件触发。
- **碰撞音 Collision SFX**：与 TankTankBump 同步——软闷 thud（非受击音；无伤害故不触发受击 SFX）。

*注：lean 模式下未咨询 art-director / audio-director；车身朝向平滑时间常数（~0.05s）、履带滚动映射、后坐 lurch 包络均为设计师建议值，进入 production 前由 art-director / audio-director 复核，并入 `/art-bible`。*

📌 **Asset Spec** — Visual/Audio requirements are defined. After the art bible is approved, run `/asset-spec system:tank-locomotion` to produce per-asset visual descriptions (hull/turret sprite, tread animation frames, dust particle, etc.) from this section.

## UI 需求 UI Requirements

无拥有界面——本系统是纯运动学，不渲染任何玩家面向的 UI。HUD 的最小集合（HP、boss HP、shield CD、revive prompt、phase sting，见 systems-index MVP 范围裁定）均不含运动状态显示；速度/方向不是玩家需读的 HUD 信息（速度感由视觉履带 + 听觉引擎承担，见视觉/音频节）。

本系统向 HUD 提供的数据：玩家坦克位置（供任何位置派生的 HUD 元素——目前无；未来若加 minimap/距离指示，位置来自此处）。

**Debug overlay（QA 专用，非玩家 UI）.** 验收标准（Section J）所需的逐帧读数——`velocity` 向量、`position`、`velocityTarget`、收敛分支——经开发用 debug overlay 可视化，仅供 QA/手感调试，非发行构建。这与 coop-input/arena 的 debug overlay 约定一致。

## 验收标准 Acceptance Criteria

*证据分类：本系统为 **Logic** 类系统——自动化单元/集成测试是 BLOCKING 门禁。第 39 条为 Visual/Feel → 截图 + 负责人签核（ADVISORY，证据存于 `production/qa/evidence/`）。"Debug overlay"（Section I）提供 `velocity` / `position` / `velocityTarget` / 收敛分支 的逐帧读数，是多项准则的验证通道。性能条覆盖热路径（每帧、每坦克的 F1/F2/F3 求值）。*

**速度模型与帧率无关（规则 1, 7, F1）Velocity model & frame-rate independence：**
1. **[Automated]** **GIVEN** 坦克静止 velocity=(0,0)、velocityTarget=(9,0)（moveSpeed=9, accel=60, 60Hz），**WHEN** 逐帧推进 9 帧（t=0.15s），**THEN** velocity 恰为 (9,0)（达目标，无超调），position=(0.675,0) ±1e-4——与连续闭式 0.5·accel·t²=0.675 一致（派生事实钉死值）。
2. **[Automated property]** **GIVEN** 同一固定输入脚本（含起步、急停、反转），**WHEN** 分别以 30/60/120 Hz 模拟，**THEN** 匹配时间戳上的 position 与 velocity 均一致（误差 ≤ 1e-4）——帧率无关性，支柱 2/3（契约保证 3）。
3. **[Automated]** **GIVEN** 从静止加速到 (9,0) 的 60Hz 模拟，**WHEN** 采样 t=0.1333s 处的 position，**THEN** 为 (0.5333,0) ±1e-4——与 30Hz 在同时间戳匹配（派生事实钉死值，F1 示例）。
4. **[Automated]** **GIVEN** velocity=(9,0)、velocityTarget 翻转为 (-9,0)（反转），**WHEN** 逐帧推进，**THEN** velocity 自然穿越 0（else 分支无需特判），反转完成（velocity=(-9,0)）耗时 0.30s ±1e-3——"重量"锚点（0→满速 0.15s × 2）。
5. **[Automated]** **GIVEN** velocity=(9,0)、velocityTarget=(0,0)（急停），**WHEN** 推进，**THEN** velocity 到 (0,0) 耗时 0.15s ±1e-3（加速=减速对称，同一旋钮）。
6. **[Automated property]** **GIVEN** 任意 velocity 与任意 velocityTarget（|·|∈{0,9}）、无 recoil，**WHEN** 经 F1 求值，**THEN** |velocity_new| ≤ moveSpeed（收敛步在目标处钳制，无超调）——recoil 扰动例外见准则 21。
7. **[Automated negative test]** **GIVEN** 朴素半隐式 Euler（`v += a·dt; p += v·dt`）实现，**WHEN** 与闭式 F1 对比同一输入 60Hz 跑 1s，**THEN** 位置偏差 > 1e-4（~0.075u）——**禁止实现**的回归保护（F1 实现警示）。
8. **[Automated property]** **GIVEN** 任意输入脚本，**WHEN** 1000 帧模拟，**THEN** velocity 始终是 (position, velocity, velocityTarget, accel, dt) 的纯函数——无隐藏状态、无随机种子、无时间相关分支（netcode 可序列化前提，契约保证 1）。

**求值顺序与 clamp-last（规则 2, 7）Evaluation order & clamp-last：**
9. **[Automated integration — clamp wins last]** **GIVEN** 一个外部位置变更（recoil 冲量 / 坦克-坦克分离）会把坦克置于 ±(16−0.5)=±15.5 之外，**WHEN** 帧结束，**THEN** 位置在 ±15.5 内——Arena clamp（步骤 7）在所有位置变更之后运行，clamp 永远最后生效。
10. **[Automated]** **GIVEN** 任意帧序列，**WHEN** 检查求值顺序，**THEN** 步骤 3（velocity 收敛）→ 步骤 4（recoil 冲量）→ 步骤 5（position 积分）→ 步骤 6（坦克-坦克）→ 步骤 7（Arena clamp）→ 步骤 8（aimOrigin 更新）严格依序——clamp 绝不在 recoil/积分前生效。
11. **[Automated]** **GIVEN** 坦克位于东墙（x=15.5）以斜向 (0.707, 0.707) 输入移动（moveSpeed=9），**WHEN** 逐帧推进，**THEN** 切向速度 = 输入切向分量（9/√2 ≈ 6.36 ±1e-3），东侧位置每接触帧钉在 15.5——**无 slide-boost**（velocity 是输入的纯函数，墙不改切向速度，契约保证 1）。
12. **[Automated]** **GIVEN** 坦克被斜向顶进角落（两轴被阻），**WHEN** 输入保持，**THEN** position 每帧逐位一致（1e-6 内）——零抖动，clamp 幂等。
13. **[Automated]** **GIVEN** dt=0（同帧重算 / 暂停 tick），**WHEN** F1 求值，**THEN** step=0、velocity 不变、position 不变——公式幂等、稳定（边界情况"dt=0"）。
14. **[Automated]** **GIVEN** dt 异常大（如 1.0s，模拟暂停恢复 / spiral-of-death / Alt-Tab 回切），**WHEN** sim 层（Run Manager）已钳制 dt ≤ dt_max=0.05s，**THEN** 本系统收到 dt ≤ 0.05；**GIVEN** sim 未钳制而 dt=1.0 直达本公式，**THEN** 公式数学上不发散但产生可见跳变——准则失败时归 sim 层（Run Manager）bug，非本系统（跨系统请求；边界情况"dt 异常大"）。

**炮塔转轴 aimOrigin（规则 3, D5）Turret pivot aimOrigin：**
15. **[Automated integration]** **GIVEN** 本帧坦克移动（非零 velocity），**WHEN** 步骤 8 完成，**THEN** aimOrigin == 本帧最终 position（Combat 弹道原点与视觉炮口一致，契约保证 2）；**GIVEN** 步骤 2 输入采样时刻，**THEN** aimOrigin == 上一帧最终 position（鼠标瞄准无抖动，D7 契约）。
16. **[Automated]** **GIVEN** Suppressed 状态（倒地），**WHEN** Combat 查询 aimOrigin，**THEN** 返回倒地瞬间冻结的最后值——安全失败，不产生移动原点（边界情况"Suppressed 查询 aimOrigin"）。
17. **[Automated]** **GIVEN** 瞄准方向变化（AimDirection 新值），**WHEN** 同帧 Combat 生成弹道，**THEN** 弹道沿逻辑 AimDirection 射出——炮塔无 body-facing 状态、无转速（D2 瞬时）；车身 hull 朝向（视觉装饰）**绝不影响**弹道方向（规则 3）。

**后坐消费（规则 4, F2/F10）Recoil consumption：**
18. **[Automated]** **GIVEN** velocity=(0,0)、velocityTarget=(0,0)、AimDirection=(1,0)、MG 开火（recoil=0.25, RECOIL_SCALE=6, 60Hz），**WHEN** 步骤 4 求值，**THEN** velocity=(-1.5,0)（MG 冲量 1.5 u/s = 17% moveSpeed）；步骤 5 position += (-0.025,0)；下帧收敛 3 帧（0.05s）恢复至 (0,0) ≪ fire_interval 0.11s——无漂移（派生事实）。
19. **[Automated]** **GIVEN** velocity=(0,0)、Rail 开火（recoil=0.80, RECOIL_SCALE=6），**WHEN** 求值，**THEN** velocity=(-4.8,0)（Rail 冲量 4.8 u/s = 53% moveSpeed）。
20. **[Automated property]** **GIVEN** 6 件武器（recoil 0.20–0.80）各自以其 fire_interval 连发 10 发，**WHEN** 模拟，**THEN** 每发冲量在下一发前完全恢复至 velocityTarget——`accel × fire_interval > recoil × RECOIL_SCALE` 对所有武器成立（无后坐漂移不变式；MG 最紧：60×0.11=6.6 ≫ 0.25×6=1.5）。
21. **[Automated — intentional emergent]** **GIVEN** velocity=(9,0)（向前满速）、AimDirection=(-1,0)（向后）、Rail 开火，**WHEN** 步骤 4 求值，**THEN** velocity=(13.8,0)（153% moveSpeed 一帧尖峰）；**WHEN** 下一帧收敛，**THEN** velocity 钳回 (9,0)——**有意涌现**（向后开火借力前冲 = 精通技巧，支柱 3），文档化为预期行为，非 bug（派生事实）。
22. **[Automated]** **GIVEN** Shotgun 开火（4 弹丸，recoil=0.50），**WHEN** 同帧开火事件，**THEN** 应用 **1 次** 冲量（按 shot，非按 pellet）——Combat 须按 shot 投递开火事件（跨系统请求；边界情况"多弹丸武器"）。
23. **[Automated — recoil into wall safe]** **GIVEN** 坦克贴东墙（x=15.5）向东开火（recoil 推向 +x，即向墙），**WHEN** 步骤 4 冲量 + 步骤 5 积分 + 步骤 7 clamp，**THEN** 帧末位置 x=15.5（clamp 钳回）——recoil 不导致穿墙（边界情况"recoil 朝墙推"）。

**碰撞与坦克-坦克（规则 5, 6, F3）Collision & tank-tank：**
24. **[Automated]** **GIVEN** pos_a=(0,0)、pos_b=(0.6,0)、r=0.5，**WHEN** F3 求值，**THEN** penetration=0.4、n=(1,0)、pos_a=(-0.2,0)、pos_b=(0.8,0)、新 dist=1.0=2r（F3 示例钉死值）。
25. **[Automated property]** **GIVEN** 任意重叠的两圆（dist ∈ [0, 2r)），**WHEN** F3 求值，**THEN** 解算后 |pos_b − pos_a| ≥ 2r（至多接触），各坦克位移 ≤ r（完全重叠时各推 r=0.5）。
26. **[Automated]** **GIVEN** F3 求值前后，**WHEN** 比较 velocity，**THEN** velocity 不变——无反弹、无速度传递、无伤害（与 Arena 墙体哲学一致，规则 6）。
27. **[Automated — degenerate full overlap]** **GIVEN** pos_a == pos_b（dist=0，完全重叠退化），**WHEN** F3 求值，**THEN** 取 +x 轴，pos_a.x -= r、pos_b.x += r（各推 0.5），新 dist=1.0=2r——退化分支安全（边界情况"出生点完全重叠"）。
28. **[Automated — into-wall 2-pass]** **GIVEN** A 贴东墙 (x=15.5)、B 从左推入 A 致分离把 A 推过墙 (x=15.7)，**WHEN** 步骤 6 分离 + 步骤 7 clamp 迭代 2 遍，**THEN** 稳定后两坦克均在界内且不重叠——clamp 仍在每轮迭代内最后生效（边界情况"坦克-坦克分离推入墙"）。
29. **[Automated]** **GIVEN** 活坦克推倒地坦克（Suppressed），**WHEN** F3 求值，**THEN** 倒地坦克被等量反向推开（与活坦克一视同仁，仍实体，规则 6）——倒地身体可被搭档推动是接受的行为；救援由 Health 救援半径旋钮保证 > 2r 即可贴近。
30. **[Automated]** **GIVEN** r=0.5，**WHEN** 喂给 Arena F1，**THEN** 合法范围 = ±(16−0.5)=±15.5（规则 5；与 Arena GDD 准则 5 对齐）。

**状态机与 Suppressed（状态表）State machine & Suppressed：**
31. **[Automated]** **GIVEN** Controllable 状态坦克被 Health 标记倒地，**WHEN** 状态切换为 Suppressed，**THEN** velocityTarget 强制 0，velocity 由 accel 模型减速至停（0.15s ±1e-3），aimOrigin 冻结于最后值——仍 Arena-clamped、仍坦克-坦克实体。
32. **[Automated — Suppressed fire gating]** **GIVEN** Suppressed 坦克，**WHEN** fire 事件到达（如倒地前按住 Fire），**THEN** Combat/Health 须门控（倒地能否开火归 Health GDD）；**GIVEN** 门控未触发而 recoil 到达 Suppressed 坦克，**THEN** 公式应用冲量 → velocity 短暂滑动 → accel 拉回 0——门控在上游，公式应用收到的任意冲量（跨系统请求；边界情况"Suppressed 收到开火事件"）。

**跨系统契约与边界情况 Cross-system contracts & edge cases：**
33. **[Automated property]** **GIVEN** 任意输入脚本，**WHEN** 30/60/120 Hz 模拟，**THEN** 匹配时间戳上的 clamp 后 position 一致（1e-4 内）——clamp 是纯位置函数（不含 dt），帧率无关性贯穿本系统 + Arena（契约保证 3）。
34. **[Automated]** **GIVEN** 窗口失焦致所有 held verb 复位（Co-op Input 边界情况），**WHEN** Move 归 0，**THEN** 坦克减速至停（0.15s）无卡住状态；重新聚焦后无残留速度（边界情况"窗口失焦"）。
35. **[Automated]** **GIVEN** NaN velocity/position 输入（上游 bug 注入），**WHEN** 公式在 debug 构建中求值，**THEN** assert/crash 触发——绝不静默 clamp 成合法值（与 Arena 哲学一致，边界情况"NaN"）。
36. **[Automated]** **GIVEN** Run Manager 放置步骤，**WHEN** 校验 spawn_p1 与 spawn_p2，**THEN** |spawn_p1 − spawn_p2| ≥ 2r=1.0 断言触发——退化分支仅作回退，正常出生（P1(-4,-12)、P2(+4,-12) 相距 8u）永不触发（跨系统请求；边界情况"出生点完全重叠"）。
37. **[Smoke check]** **GIVEN** 运行时常量配置，**WHEN** 读取，**THEN** moveSpeed=9、accel=60、RECOIL_SCALE=6、r=0.5、dt_max=0.05 精确匹配本 GDD 公式节；其中 🔒 锁定锚点（moveSpeed、accel）改动须触发手感重验证（调优节"锁定 vs 可调"）。
38. **[Automated perf]** **GIVEN** CI runner，**WHEN** 每帧运行 2× F1（2P）+ 1× F3（1 对）+ 偶发 F2 冲量，**THEN** 100 次运行中位处理耗时 ≤ 0.05 ms/帧（2P 热路径预算）。

**视觉/手感（ADVISORY）Visual/Feel：**
39. **[Visual/Feel — ADVISORY]** **GIVEN** 坦克移动起步/急停/坦克-坦克碰撞，**WHEN** 截图与录屏，**THEN** 车身 hull 朝向跟随 velocity 方向（非输入方向，短时间常数 ~0.05s 平滑），履带按 |velocity|/moveSpeed 比例滚动，后坐 lurch 与 recoil×RECOIL_SCALE 强度相关——负责人签核（证据存于 `production/qa/evidence/`）。

## 开放问题 Open Questions

| 问题 Question | 负责人 Owner | 目标 Target |
|---|---|---|
| ~~玩家碰撞半径 r（临时 0.5，arena/weapons-arsenal 待确认）~~ ✅ 2026-07-31 | ~~Tank Locomotion GDD（#4）~~ → 已落实 | ~~本 GDD 撰写时~~ → 已完成（r=0.5，规则 5/F3） |
| ~~`RECOIL_SCALE` 换算系数（weapons-arsenal 请求）~~ ✅ 2026-07-31 | ~~Tank Locomotion GDD（#4）~~ → 已落实 | ~~本 GDD 撰写时~~ → 已完成（=6，F2/调优节） |
| Rigidbody2D velocity vs kinematic 手动积分——F1 闭式要求手动 kinematic 积分（非 Unity 物理积分器），具体实现路径属 ADR | `/architecture-decision` → technical-director / lead-programmer | 架构期（`/create-architecture` 后、Vertical Slice 前） |
| `dt_max` = 1/20 = 0.05s 钳制值确认（本 GDD 假设值；sim 层归 Run Manager） | Run Manager GDD（#11） | Run Manager 撰写时 |
| Combat 开火事件须按 shot（非 pellet）投递；倒地开火门控（与 Health 联合） | Combat GDD（⑤）/ Health GDD（⑦） | Combat/Health 撰写时 |
| Netcode 模型（权威服务器+预测 vs rollback）——影响 velocity+position 快照契约（VS 层下游） | `/create-architecture` ADR（项目级开放问题，见 game-concept） | 架构期 |
| 车身朝向平滑时间常数 ~0.05s / 履带滚动映射 / 后坐 lurch 包络（lean 下设计师建议值） | art-director / audio-director | art bible 批准时 / production 前 |
| 倒地坦克是否可推（对称 vs 非对称）——playtest 验证"推倒地队友到掩体"合作涌现 vs "扰救援"干扰 | playtest → systems-designer | playtest 后 |
| lean 模式延后的咨询：creative-director（B 节）、art-director + audio-director（H 节）、CD-GDD-ALIGN（Phase 5） | 手动复核 | production 前 |
