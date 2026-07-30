# 合作输入 Co-op Input

> **状态 Status**：已设计 Designed（待评审 —— 在新会话中运行 `/design-review design/gdd/coop-input.md`）
> **作者 Author**：cupen + Claude (design-system skill)
> **最近更新 Last Updated**：2026-07-30
> **承载支柱 Implements Pillar**：支柱 1（合作即核心 / Cooperation is the core）；使能支柱 3（精通胜于数值 / Mastery over stats）
> **修订记录 Amendment**：2026-07-30 —— 应 Weapons Arsenal GDD（③）要求新增 verb `SwitchWeapon`（verb 集、默认绑定、下游契约、依赖、边界情况、验收标准同步）

## 概述 Overview

Co-op Input 是基础系统，负责把物理输入设备转换为游戏内设备无关的 verb 集（Move、Aim、Fire、Shield、Revive、SwitchWeapon，以及菜单导航）。它承担三项职责：**verb 抽象**——每个游戏动作只定义一次，下游系统（Tank Locomotion、Combat & Projectiles、Defensive Shield、Health/Down & Revive、Weapons Arsenal）只消费 verb，无需知道它们来自哪个物理设备；**设备路由**——在所有受支持的配置下，把已连接的设备分配给 Player 1 / Player 2 槽位（具体的配置集合——双手柄还是 keyboard-split（两人分半键盘）——是本 GDD 的核心开放问题，已在详细设计中解决）；以及**加入与冲突规则**——第二名玩家如何进入本地会话、设备争用如何裁定。

玩家永远不会直接与 Co-op Input 打交道；它工作正常时是隐形的。没有它，游戏会失去三样东西：下游系统将被迫硬编码设备检查（每新增一种设备配置都要改动四个系统的代码）；KBM 会腐化成二等兜底方案——这是不可接受的，因为 WebGL 的手柄支持并不稳定，按技术偏好 KBM 必须保持完全一等公民的体验；而未来的线上 netcode（Vertical Slice）也将没有干净的输入流可供同步。贯穿本 GDD 每一节的设计约束：**手柄是手感的主要目标；KBM 是同等完整的体验。**

## 玩家幻想 Player Fantasy

**直接层——"操作消失"。**玩家拿起任意一种设备，三十秒内就会彻底忘记输入的存在：心想*闪避*，坦克已经在移动；心想*护盾*，盾已瞬间立在它与光束之间。这种幻想不是"把控制器用得好"——而是格斗游戏那种纯粹的意念到动作：每次阵亡都是**自己认领的**（"我时机按错了"），而不是**可以甩锅的**（"输入吞了我的操作"）。这是支柱 3（精通胜于数值 / mastery over stats）的地基：只有当游戏忠实执行玩家双手的决定，精通才能成为成长轴。原型中最爽的时刻——花式走位躲弹反击与千钧一发之际开盾——正是这一层在*任何*受支持设备上（无论键盘还是手柄）都绝不能妨碍的东西。

**基础设施层——"递个手柄给朋友，就能开玩"。**情感锚点是 FC 记忆：两名玩家、一张沙发、一个屏幕、零设置仪式。第二名玩家抄起一个手柄（或接过半个键盘），按下一个键，就*进来了*——没有菜单迷宫，没有配置仪式。合作即核心（支柱 1）在第一发子弹射出之前就已经开始：一起玩的门槛必须低到"要不要试试这个 boss？"是一个 10 秒钟的"好啊"。玩家永远不该思考设备路由——它就是能用，对两个人都是，无论他们插着什么设备。

**参照系：** *Cuphead* 的沙发合作（二号玩家随时加入）、*Enter the Gungeon* 的输入即时性（意念 = 动作；死亡由自己认领），以及 FC《坦克大战 / Battle City》记忆本身（两辆坦克、一个键盘、即刻开局）。

## 详细设计 Detailed Design

### 核心规则 Core Rules

**玩家槽位 Player slots.** 游戏有且仅有两个玩家槽位：P1 与 P2。P1 在启动时被认领（第一个活跃设备）。P2 通过 join 认领。开一局需要 ≥1 个已分配槽位；游戏模式规则（solo 缩放还是 co-op）属于 Run Manager，不属于本系统。

**动词集 Verb set.** 所有游戏输入都表示为这组设备无关的 verb，按玩家索引。下游系统只消费 verb——**任何系统不得直接读取物理设备。**

| Verb | 类型 Type | 消费方 Consumed by | 备注 Notes |
|---|---|---|---|
| `Move` | Vector2，连续 | Tank Locomotion | 已归一化、已过 deadzone |
| `AimDirection` | Vector2，世界空间，连续 | Tank Locomotion（炮塔）、Combat | 始终有效；绝不为零向量（保持上一方向） |
| `Fire` | Button，held + pressed-edge | Combat & Projectiles | 按住 = 连续开火；keyboard-split 中按住同时触发 strafe-lock |
| `Shield` | Button，pressed-edge | Defensive Shield | 边沿触发的爆发 |
| `Revive` | Button，held | Health, Down & Revive | 在倒地队友旁按住 |
| `SwitchWeapon` | Button，pressed-edge | Weapons Arsenal | 交换该玩家的 Active/Stowed 武器（每玩家独立，互不去重） |
| `Pause` | Button，pressed-edge | Run Manager | 任一玩家都可暂停 |
| `Navigate` / `Confirm` / `Cancel` | Vector2 / edge / edge | Loadout、Menus (VS) | 未分配设备上的 Confirm = Join |
| *（隐式）* `Join` | 设备活动事件 | Run Manager | 见加入规则 |

**受支持的配置 Supported configurations（全部五种，依据 2026-07-22 决定）：**

| 配置 Config | 玩家数 Players | P1 方案 P1 scheme | P2 方案 P2 scheme |
|---|---|---|---|
| Solo KBM | 1 | KBM | — |
| Solo Gamepad | 1 | Gamepad 1 | — |
| Co-op Dual Pad | 2 | Gamepad 1 | Gamepad 2 |
| Co-op Mixed | 2 | KBM | Gamepad 1 |
| Co-op Keyboard-Split | 2 | KB-left | KB-right（鼠标不绑定——双方装备对称） |

**默认绑定 Default bindings（MVP 固定；rebinding 随 VS 菜单到来）：**

| 方案 Scheme | Move | 瞄准 Aim | Fire（held） | Shield | Revive（held） | SwitchWeapon | Pause |
|---|---|---|---|---|---|---|---|
| KBM | WASD | 鼠标位置 | LMB | RMB | E | Q | Esc |
| Gamepad | 左摇杆 | 右摇杆 | RT | LT | A / ✕ | RB | Start |
| KB-left (P1) | WASD | aim-follows-move | Space | Left Shift | E | Q | Esc |
| KB-right (P2) | 方向键 | aim-follows-move | Enter | Right Shift | `/` | `.` | Esc |

*（分半绑定为临时默认值——必须笔记本安全（无小键盘）、避开 OS 保留组合键，并在 2P co-op playtest 中验证。已列为调优旋钮。）*

**各方案的瞄准模型 Aim models per scheme：**
1. **鼠标 Mouse**：`AimDirection = normalize(cursorWorld − tankPos)`，每帧计算。绝对定位，无需保持状态。
2. **手柄 Gamepad**：若右摇杆幅值 > deadzone，则 `AimDirection = normalize(stick)`；否则**保留最后非零方向**（摇杆回中后炮塔保持瞄准）。
3. **键盘分半（FC 模式）Keyboard-split (FC mode)**：`AimDirection` 跟随当前 `Move` 方向。**当 Fire 按住时，炮塔 strafe-lock** 在按下 Fire 瞬间捕获的方向；松开 Fire 后，炮塔恢复跟随移动。这在一块键盘上保住了边退边射（kiting）的可能。

**加入与冲突规则 Join & conflict rules：**
1. 仅在菜单/loadout 状态开放 join——**MVP 不支持局中 join**（一局 3–5 分钟）。
2. join 开放期间，未分配设备上的任意按键按下即认领下一个空槽位（并有可见的 "P2 joined" 反馈）。
3. 一个已绑定设备只驱动一个槽位；其输入对任何其他槽位无效（无串扰）。
4. 槽位争用先到先得；后来的设备被忽略，直到有槽位空出。
5. P2 可在 loadout 退出加入（unjoin；Cancel 释放槽位）。P1 不能 unjoin。
6. **局中手柄断连 Mid-run gamepad disconnect**：立即暂停本局并显示重连提示；重连后恢复游戏，或任一玩家可退回主菜单。（键盘没有可检测的断连——此规则仅适用于手柄。）

### 状态与转换 States and Transitions

**玩家槽位生命周期 Player slot lifecycle：**

| 状态 State | 含义 Meaning | 进入方式 Entered by | 退出方式 Exited by |
|---|---|---|---|
| `Unassigned` | 无设备绑定 | 启动（P2）、unjoin、退回主菜单 | 设备认领 → `AssignedIdle` |
| `AssignedIdle` | 设备已绑定，处于菜单/loadout | 认领、一局结束 | 开局 → `Active`；unjoin → `Unassigned` |
| `Active` | 局中，verb 持续流动 | 开局 | 一局结束 → `AssignedIdle`；手柄断连 → `Suspended` |
| `Suspended` | 局中设备丢失；本局已暂停 | 手柄断连 | 重连 → `Active`；退回主菜单 → `Unassigned` |

**炮塔瞄准（仅 keyboard-split）Turret aim (keyboard-split only)：** `FollowMove` →（Fire 按下）→ `StrafeLocked` →（Fire 松开）→ `FollowMove`。

### 与其他系统的交互 Interactions with Other Systems

**上游 Upstream：** 无（基础系统）。

**下游契约 Downstream contract —— 所有消费方使用的接口：**

| 消费方 Consumer | 接收 Receives | 投递方式 Delivery | 时机 Timing |
|---|---|---|---|
| Tank Locomotion | `Move`、`AimDirection` | 轮询快照 | 每帧 |
| Combat & Projectiles | `Fire` held + pressed-edge | 轮询 + 事件 | 每帧 |
| Weapons Arsenal | `SwitchWeapon` pressed-edge；`Fire` held/edge（用于 fire_interval 闸门） | 事件 + 轮询 | 按下时 / 每帧 |
| Defensive Shield | `Shield` pressed-edge | 事件 | 按下时 |
| Health, Down & Revive | `Revive` held（按玩家） | 轮询 | 每帧 |
| Run Manager | `Pause` 边沿；`PlayerJoined` / `PlayerLeft` / `DeviceDisconnected` | 事件 | 发生时 |
| Loadout / Menus (VS) | `Navigate`、`Confirm`、`Cancel` | 事件 | 发生时 |
| Online Co-op / Netcode (VS) | 完整的按玩家 verb 流——**抽象接缝**：以上一切都是纯可序列化数据，netcode 同步 verb 而无需触碰设备 | — | — |

契约保证：(1) verb 按玩家索引；(2) 每帧一份一致的输入快照——同一帧内轮询两次的消费方看到完全相同的值；(3) `AimDirection` 绝不为零向量。

> ✅ **索引修订已落实 Index amendment applied（2026-07-22）**：系统索引中 Run Manager 的 Depends On 现已包含 Co-op Input（它消费 `Pause`/join 事件）。
> ✅ **修订已落实 Amendment applied（2026-07-30）**：应 Weapons Arsenal GDD（③）要求新增 verb `SwitchWeapon`；本 GDD 的 verb 集、默认绑定、下游契约、依赖、边界情况、验收标准均已同步。系统索引第 3 行 Depends On 已 += Co-op Input（软）。

## 公式 Formulas

### F1 — 鼠标瞄准方向 Mouse Aim Direction

`mouse_aim_direction` 公式定义为：

`cursorWorld = ScreenToWorld(cursorScreen); d = cursorWorld − aimOrigin; AimDirection = (|d| ≥ ε) ? d / |d| : AimDirection_prev`

**变量 Variables：**

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| 光标位置 | `cursorScreen` | Vector2 (px) | [0,0]–[screenW, screenH] | 本帧鼠标位置（屏幕像素） |
| 瞄准原点 | `aimOrigin` | Vector2 (world) | 竞技场边界内 | 玩家坦克的炮塔转轴，由 Tank Locomotion 每帧提供 |
| 光标世界坐标 | `cursorWorld` | Vector2 (world) | 无界 | 使用**当前帧**相机状态做屏幕→世界投影（fit-camera zoom 7–18 会逐帧改变该映射） |
| 偏移 | `d` | Vector2 (world) | 无界 | 光标相对坦克的偏移 |
| 死区半径 | `ε` | float (world u) | 0.03–0.1，默认 **0.05** | 坦克中心周围的保持半径，进入其中瞄准保持不动（原型验证值 ≈0.032） |
| 上一帧瞄准 | `AimDirection_prev` | Vector2 (unit) | \|·\|=1 | 上一帧的输出（retain-last） |

**输出范围 Output range：** 始终为单位长度，绝不为零；连续 360°。
**示例 Example：** ortho size 10，1920×1080；光标像素 (1440, 810) → `cursorWorld ≈ (8.89, 5.0)`；坦克位于 (3, 2) → `d = (5.89, 3.0)`，`|d| ≈ 6.61 ≥ 0.05` → `AimDirection ≈ (0.891, 0.454)`。光标位于 (3.01, 2.01) → `|d| ≈ 0.014 < ε` → 输出 `AimDirection_prev`（炮塔不抖动）。

### F2 — 手柄摇杆处理 Gamepad Stick Processing

`stick_preclamp` 公式（两个摇杆通用）定义为：

`s_c = (|s| > 1) ? s / |s| : s` —— 硬件在方形档圈（square-gate）斜方向上可能上报 |s| ≈ 1.1。

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| 原始摇杆 | `s` | Vector2 | \|s\| ∈ [0, ~1.1] | 原始摇杆读数 |
| 钳制后摇杆 | `s_c` | Vector2 | \|s_c\| ∈ [0, 1] | 预钳制后的摇杆 |
| Deadzone | `dz` | float | 0.15–0.25，默认 **0.20** | 共享径向 deadzone（滤掉廉价手柄 0.1–0.18 的磨损杆漂移；无指令漂移是不公平死亡的来源，支柱 2） |

`move_binary` 公式（左摇杆，**二值化，依据 2026-07-22 决定**）定义为：

`Move = (|s_c| ≥ dz) ? s_c / |s_c| : (0, 0)`

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| 钳制后摇杆 | `s_c` | Vector2 | [0,1] | 预钳制后的左摇杆 |
| Deadzone | `dz` | float | 默认 0.20 | 同上 |
| Move 输出 | `Move` | Vector2 | **\|Move\| ∈ {0, 1}** | 零，或沿摇杆精确方向的满幅单位向量——绝不出现分数幅值 |

**输出范围 Output range：** \|Move\| ∈ {0, 1}；方向自由角 360°，速度二值（与键盘保持已验证的手感一致；支柱 3 的闪避确定性）。
**示例 Example：** 摇杆 (0.55, −0.35) → |s_c| ≈ 0.652 ≥ 0.20 → `Move ≈ (0.843, −0.537)`；磨损摇杆静止读数 (0.08, 0.05) → |s_c| ≈ 0.094 < 0.20 → `Move = (0,0)`。

`aim_gate` 公式（右摇杆）定义为：

`AimDirection = (|s_c| ≥ dz) ? s_c / |s_c| : AimDirection_prev`
`AimMagnitude = (|s_c| ≥ dz) ? clamp01((|s_c| − dz) / (1 − dz)) : 0` *（保留的副输出）*

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| 钳制后摇杆 | `s_c` | Vector2 | [0,1] | 预钳制后的右摇杆 |
| 上一帧瞄准 | `AimDirection_prev` | Vector2 (unit) | \|·\|=1 | deadzone 内 retain-last——摇杆回中时炮塔保持瞄准 |
| 瞄准幅值 | `AimMagnitude` | float | [0, 1] | 连续，deadzone 边界无跳变；**保留——MVP 无消费方，不属于保证契约** |

**输出范围 Output range：** `AimDirection` 始终单位长度、绝不为零，仅在 deadzone 外更新。
**示例 Example：** 摇杆 (0.55, −0.35) → `AimDirection ≈ (0.843, −0.537)`，`AimMagnitude ≈ 0.565`；摇杆松开回中 → 瞄准保持 (0.843, −0.537)。

### F3 — 键盘分半平移锁定 Keyboard-Split Strafe-Lock

`strafe_lock` 规则集定义为（每帧，仅键盘分半玩家）：

```
on Fire.pressedEdge:  state = StrafeLocked; aimLocked = (|Move| > 0) ? Move : AimDirection_prev
on Fire.released:     state = FollowMove
per frame:            StrafeLocked → AimDirection = aimLocked
                      FollowMove   → AimDirection = (|Move| > 0) ? Move : AimDirection_prev
```

| 变量 Variable | 符号 Symbol | 类型 Type | 范围 Range | 说明 Description |
|---|---|---|---|---|
| Move verb | `Move` | Vector2 | \|·\| ∈ {0,1} | 本帧来自该玩家半边键盘的移动（组合键已归一化） |
| 锁定状态 | `state` | enum | {FollowMove, StrafeLocked} | 炮塔瞄准子状态 |
| 锁定瞄准 | `aimLocked` | Vector2 (unit) | \|·\|=1 | 按下 Fire 瞬间捕获的方向 |

**输出范围 Output range：** 单位长度，绝不为零；FollowMove 下**量化为 8 个方向**（45° 步进）；StrafeLocked 期间恒定。
**示例 Example：** 按住 A+W → `Move ≈ (−0.707, 0.707)` → 瞄准左上；按下 Fire → 锁定 (−0.707, 0.707)；切换到 S（后退）→ `Move = (0,−1)` 但瞄准**保持**左上——边后退边向左上射击（kiting）。松开 Fire → 下一帧瞄准 = (0,−1)。

### 瞄准瞬转 Aim Snap（规范性，所有方案）

`AimDirection` 在所有方案上都**瞬时**变化——无转速、无 slew。已验证的原型就是瞬时旋转；kiting 时若存在有限 slew，后退的头几发会朝反方向射出，读起来就像输入延迟。若将来想要视觉上的炮塔旋转，其角速度**归 Tank Locomotion 所有（表现层），仅为装饰，弹道沿逻辑 `AimDirection` 射出**——绝不沿视觉炮管方向。

### 下游契约 Downstream Contract（规范性 —— Tank Locomotion / Combat GDD 必须遵守）

| # | 保证 Guarantee | 对消费方的影响 Consumer impact |
|---|---|---|
| D1 | 所有方案 **\|Move\| ∈ {0, 1}**，绝无分数 | `velocityTarget = Move × moveSpeed` 直接成立；无模拟量行走路径。模拟量移动将是跨两份 GDD 的契约变更 |
| D2 | `AimDirection` 单位长度、绝不为零、瞬时变化 | Combat 可在瞄准变化的同一帧沿其生成子弹；炮塔 slew 绝不卡开火 |
| D3 | 鼠标/手柄为自由角瞄准，键盘分半为 **8 向量化** | Combat/VFX 必须容忍 45°–180° 的瞬时瞄准跳变 |
| D4 | Strafe-lock 是 Co-op Input 的内部机制 | Combat 只消费 `Fire` + `AimDirection`；绝不在下游实现锁定逻辑 |
| D5 | `aimOrigin`（炮塔转轴）按玩家按帧提供 | Tank Locomotion 拥有转轴定义；Co-op Input 消费它 |
| D6 | `AimMagnitude` 为保留项、非保证 | MVP 任何系统不得依赖它；不计入 netcode 序列化承诺 |
| D7 | 输入采样在每帧**相机更新之后**执行 | fit-camera 逐帧 zoom 改变屏幕→世界映射；在相机更新前采样 = 一帧瞄准延迟（可感知的发黏）。两份 GDD 各记一行 |

## 边界情况 Edge Cases

- **若鼠标光标正好压在坦克上**（`|d| < ε`）：输出 `AimDirection_prev`。光标越过坦克中心时炮塔不转不抖。
- **若未按任何移动键时按下 Fire（keyboard-split）**：`aimLocked = AimDirection_prev`——一次空操作锁定；炮塔保持当前方向而不是骤变归零。站立开火永远安全。
- **若 FollowMove 中松开所有移动键（keyboard-split）**：`AimDirection` 保留最后值，与手柄摇杆回中行为一致——任何方案都不会输出零长度瞄准。
- **若 WebGL 光标移出浏览器画布**：浏览器上报画布内最后位置；瞄准保持在该边缘方向。已接受的行为——备选方案（瞄准中途冻结）手感更糟。
- **若手柄局中断连**：本局立即暂停，该槽位进入 `Suspended`，并显示重连提示。重连即恢复；任一玩家可退回主菜单。仅手柄规则——键盘不产生断连事件。
- **若手柄在菜单/loadout 中断连**：其槽位立即释放为 `Unassigned`；该槽位进行中的 loadout 选择被丢弃（重选流程归 Loadout 系统）。
- **若同一物理设备试图认领两个槽位**：第二次认领被忽略——一个设备只驱动一个槽位。任何槽位的争用都先到先得。
- **若两个槽位占满时第三个设备激活**：其输入对玩法无效（仅当有槽位空出时才可导航菜单——无排队、无观战输入）。
- **若两名玩家在同一帧按下 Pause**：每帧快照会对边沿去重——只触发一次暂停切换，绝不出现暂停+瞬间解除。任何重复的边沿 verb 同规则。
- **若 SwitchWeapon 与 Fire 的边沿同帧发生**：两者都随帧时间戳投递——Co-op Input 不裁定先后；解析顺序（切换先于 Fire）归 Weapons Arsenal GDD（其边界情况 1）。
- **若两名玩家同帧各按 SwitchWeapon**：按玩家独立投递，互不去重——`SwitchWeapon` 是按玩家 verb，区别于全局共享的 `Pause`（见上条）。
- **若 OS 上报 |stick| > 1（方形档圈斜方向）**：在 deadzone 处理之前预钳制到单位长度（F2 `stick_preclamp`）——斜向移动绝不快于正向。
- **若窗口失去焦点（Alt-Tab、浏览器切标签）**：所有 held verb 在当帧结束前复位为中性——重新聚焦后不会有卡住的 `Fire`/`Revive`。Run Manager 在失焦时自动暂停（暂停规则归它的 GDD；输入复位归本系统）。
- **若键盘分半中 P2 的手越界按到 P1 的键区**：不存在系统级防护——这是分半键盘的社交/硬件现实，通过选择空间上分离的键簇缓解（WASD+Space/Shift 对 方向键+Enter/RightShift）。
- **若键盘对同时按下发生鬼键（ghosting，廉价硬件）**：绑定键簇避开已知会鬼键的同列组合（在 2P playtest 中验证）；游戏绝不会把鬼键*误读*成另一个 verb——鬼键只是不注册，属于安全失败（无幻影移动）。
- **若 OS 鼠标指针速度/加速度设置不同**：无影响——鼠标瞄准用的是绝对光标*位置*，不是位移增量。OS 灵敏度对本系统不可见。
- **若没有队友倒地时按住 `Revive`**：如实上报为 held；是否空操作由 Health/Down & Revive 决定，不归本系统。输入绝不替消费方做判断。
- **若某个 verb 边沿需要缓冲（例如冷却就绪前 100ms 按下 Shield）**：所有 verb 边沿都携带帧时间戳，下游系统可实现 input-buffer 窗口。缓冲策略（时长、作用于哪些 verb）归消费方系统的 GDD——Co-op Input 只保证不丢任何边沿。

## 依赖 Dependencies

**上游（本系统需要什么）Upstream (what this system needs)：**

| 依赖 Dependency | 硬/软 Hard/Soft | 接口 Interface | 备注 Notes |
|---|---|---|---|
| — *（无结构性依赖——基础系统）* | — | — | 从原始设备产出 verb；不依赖任何其他玩法系统即可运作 |
| Tank Locomotion *（软，仅鼠标方案）* | 软 Soft | `aimOrigin` 提供者——按槽位的世界坐标，每帧轮询 | 仅 F1 鼠标瞄准需要。手柄/分半方案无需它。经由接口；Co-op Input 绝不读取 Locomotion 内部——无循环 |
| Dynamic Fit Camera *（软）* | 软 Soft | 求值顺序契约（D7）：每帧相机先于输入采样更新 | 防止 zoom 改变屏幕→世界映射造成一帧瞄准延迟 |

**下游（什么需要本系统）Downstream (what needs this system)：**

| 依赖方 Dependent | 硬/软 Hard/Soft | 消费 Consumes | 投递 Delivery |
|---|---|---|---|
| Tank Locomotion | 硬 Hard | `Move`、`AimDirection` | 每帧轮询快照 |
| Combat & Projectiles | 硬 Hard | `Fire` held + edge | 轮询 + 事件 |
| Weapons Arsenal | 软 Soft | `SwitchWeapon` 边沿；`Fire` held/edge（fire_interval 闸门） | 事件 + 轮询 |
| Defensive Shield | 硬 Hard | `Shield` 边沿（+ 供其缓冲策略用的帧时间戳） | 事件 |
| Health, Down & Revive | 硬 Hard | `Revive` held（按玩家） | 轮询 |
| Run Manager | 硬 Hard | `Pause` 边沿；`PlayerJoined`/`PlayerLeft`/`DeviceDisconnected` 事件 | 事件 |
| Loadout & Unlocks | 硬 Hard | `Navigate`、`Confirm`、`Cancel`（loadout 界面）、`Join` 认领 | 事件 |
| Menus & Lobby UX (VS) | 硬 Hard | `Navigate`、`Confirm`、`Cancel` | 事件 |
| Online Co-op / Netcode (VS) | 硬 Hard | 完整按玩家 verb 流（序列化接缝，D1–D6 保证形状） | — |

**双向一致性 Bidirectional consistency：** 已对照 `design/gdd/systems-index.md` 验证——Tank Locomotion、Combat、Shield、Health、Netcode 各行均正确列出 Co-op Input。**两行索引已修订（2026-07-22）**：Run Manager 与 Menus & Lobby UX 现已将 Co-op Input 列为依赖。**2026-07-30 修订**：Weapons Arsenal（第 3 行）Depends On 已 += Co-op Input（软，`SwitchWeapon`）。

## 调优旋钮 Tuning Knobs

| 旋钮 Knob | 默认值 Default | 安全范围 Safe Range | 过高 Too High | 过低 Too Low | 交互 Interacts With |
|---|---|---|---|---|---|
| `dz`——手柄 deadzone | **0.20** | 0.15–0.25 | 吞掉有意的轻推输入；小幅度偏转时摇杆发肉发糊 | 磨损漂移漏入 → 无指令瞄准/移动（不公平死亡来源，支柱 2） | 两个摇杆共享；不与其他旋钮交互 |
| `ε`——鼠标瞄准死区半径 | **0.05** world u | 0.03–0.1 | 近距离精确瞄准发黏（瞄准在坦克附近"被吸住"） | 光标越过坦克中心时炮塔抖动 | 感知上随相机 zoom 缩放——fit-camera zoom 范围变化时需重新验证 |
| 键盘分半绑定（P1：WASD/Space/LShift/E · P2：方向键/Enter/RShift/`/`） | 如核心规则一节的默认绑定表所列 | 任意笔记本安全、OS 未保留的按键 | — | — | 必须在键盘上保持空间分离（鬼键 + 手部越界）；在 2P playtest 中验证 |

**跨系统旋钮引用 Cross-system knob references：** 无——尚无可依赖的 GDD。`moveSpeed`/`accel`（原型验证值 9 / 60）由 Tank Locomotion *消费*，将归其 GDD 所有，不在此重复。输入缓冲窗口归各消费系统（Shield 等）所有，依据边界情况中的时间戳保证。

## 视觉/音频需求 Visual/Audio Requirements

本系统不拥有任何视觉或音乐表面。仅一项触觉契约：

- **按槽位的手柄震动通道 Per-slot gamepad rumble channel**：触觉输出按玩家槽位寻址——P1 附近的事件绝不能震 P2 的手柄。震动的*触发与包络*由 Juice / Game-Feel GDD 规定；Co-op Input 只保证设备层能把触觉反馈路由到正确槽位的设备（且不会路由到别处），适用于 Dual-Pad 与 Mixed 配置。触觉开关 + 强度是 VS 菜单层的设置项。

## UI 需求 UI Requirements

Co-op Input 不拥有任何渲染——HUD/Menus 负责绘制这些表面——但它**拥有状态与事件**，支撑以下必备提示，HUD GDD 必须包含它们：

| 表面 Surface | 触发（归本系统）Trigger (owned here) | 内容 Content |
|---|---|---|
| **Join 提示** | join 开放状态 + 存在空槽位 | "按任意键加入"，带设备类型图标（手柄/键盘） |
| **槽位-设备指示器** | 槽位已分配（`AssignedIdle`/`Active`） | 低调的常驻 P1/P2 图标，显示哪个设备驱动哪个槽位（loadout 界面） |
| **"P2 joined" 确认** | `PlayerJoined` 事件 | 短暂闪烁 + 槽位指示器更新 |
| **重连提示** | `DeviceDisconnected`（局中 → `Suspended`） | 居中提示「P2 手柄已断连——重新连接以继续 · [Confirm] 退回主菜单」 |
| **分方案操作提示** | 槽位已认领的方案 | loadout 界面的 verb 提示（Fire/Shield/Revive）按方案渲染——手柄 glyph 或键帽 |

## 验收标准 Acceptance Criteria

*证据分类（依据测试标准）：本系统属于 **Logic** 类——自动化单元/集成测试是 BLOCKING 门禁。第 10 条（绑定）属于 Config/Data → smoke check。"Debug overlay" = 多条标准所需的仅供开发使用的 AimDirection/Move 读数。*

**瞄准——鼠标 Aim — mouse (F1)：**
1. **GIVEN** KBM 方案，ε=0.05，**WHEN** 光标静止在距坦克 >ε world units 处，**THEN** debug overlay 的 `AimDirection` 与 `normalize(cursorWorld − tankPos)` 相等，逐分量误差 ±0.01。
2. **GIVEN** 光标位于坦克中心约 3 px 内（1080p，默认 zoom），**WHEN** 鼠标保持不动逐帧推进，**THEN** `AimDirection` 逐帧完全一致——无抖动、无自转。

**瞄准——手柄 Aim — gamepad (F2.2)：**
3. **GIVEN** 手柄，dz=0.20，**WHEN** 右摇杆推过 dz 后松开回中，**THEN** `AimDirection` 无限期保持最后非零方向。*（同时覆盖键盘分半静止 retain-last。）*

**移动处理 Move processing (F2)：**
4. **[Automated property]** **GIVEN** 任意方案，**WHEN** 采样 1000 帧任意模拟输入，**THEN** 每帧 |Move| ∈ {0, 1±1e-6}——绝无分数（含键盘组合键、归一化斜向与摇杆）。
5. **[Automated]** **GIVEN** 模拟摇杆上报 |s|=1.1（方形档圈斜向，经 debug override 注入），**WHEN** 采样，**THEN** |Move| ≤ 1+1e-6。

**键盘分半瞄准 Keyboard-split aim (F3, D3)：**
6. **GIVEN** keyboard-split P1 按住 W+D，**WHEN** 逐帧推进，**THEN** `AimDirection` = (0.707, 0.707)±0.01——且全部 8 种组合键下，瞄准始终是 8 个量化 45° 方向之一。
7. **GIVEN** keyboard-split，按住 Fire 向左上移动，**WHEN** 移动切换为向下，**THEN** `AimDirection` 在 Fire 松开前每帧保持左上；松开后下一帧的 `AimDirection` = 当前移动方向。
8. **GIVEN** keyboard-split 静止状态，**WHEN** 按下 Fire，**THEN** `AimDirection` 保持先前值——无骤变归零。

**瞄准瞬转（所有方案）Aim snap (all schemes)：**
9. **[Automated, frame-stepped capture]** **GIVEN** 任意方案，**WHEN** 瞄准目标变化 ≥45°，**THEN** 逐帧捕获显示新旧方向之间零中间值。

**绑定（Config/Data smoke check）Bindings：**
10. **GIVEN** 各方案默认表（KBM：WASD/mouse/LMB/RMB/E/Q/Esc · Gamepad：LStick/RStick/RT/LT/A/RB/Start · KB-left：WASD/Space/LShift/E/Q/Esc · KB-right：方向键/Enter/RShift/`/`/./Esc），**WHEN** 逐一触发每个绑定，**THEN** 被绑定的 verb——且只有它——触发。*（Shield/Revive/SwitchWeapon 绑反将无法通过此检查。）*

**槽位与加入 Slots & join：**
11. **GIVEN** 全新启动位于菜单，**WHEN** 两个不同设备先后激活，**THEN** 第一个驱动 P1，第二个认领 P2，且 "P2 joined" 确认 + 槽位指示器可见更新。
12. **GIVEN** 一局进行中，**WHEN** 未分配设备按下任意键，**THEN** 无槽位被认领且无任何玩法 verb 变化。
13. **GIVEN** P2 已在 loadout 分配，**WHEN** P2 按住 Cancel 退出加入，**THEN** 槽位指示器清空、join 提示重新出现、该设备可重新认领。
14. **GIVEN** P1 位于 loadout，**WHEN** P1 设备触发 Cancel-unjoin，**THEN** 无任何状态变化——P1 不能 unjoin。
15. **GIVEN** 两槽占满且第三设备被忽略，**WHEN** P2 退出加入，**THEN** 先前被忽略的设备可认领空出的槽位。

**争用 Contention：**
16. **GIVEN** 两槽占满，**WHEN** 第三设备激活，**THEN** 两个槽位上均产生零 verb 变化。
17. **GIVEN** P1 手柄已绑定，**WHEN** P1 在 join 窗口期乱按，**THEN** P1 设备不能同时认领 P2 且 P1 的 verb 不受影响。

**断连 Disconnects：**
18. **GIVEN** 进行中的双手柄对局，**WHEN** P2 手柄断连，**THEN** 本局暂停且重连提示立即出现；**[Automated]** 暂停在事件后 1 帧内落地；**WHEN** 手柄重连，**THEN** 恢复成功且 P2 的 verb 重新流动。
19. **GIVEN** P2 手柄已在 loadout 认领，**WHEN** 其断连，**THEN** 槽位立即释放为 `Unassigned`、指示器清空、P2 进行中的选择被丢弃。

**事件与边沿 Events & edges：**
20. **[Automated, injected edges]** **GIVEN** 两名玩家，**WHEN** 同一帧按下 Pause，**THEN** 恰好发生一次暂停切换。
21. **[Automated]** **GIVEN** 一个边沿 verb（Shield），**WHEN** 按下+松开发生在同一帧内，**THEN** 该边沿仍随其帧时间戳投递——不丢边沿。
22. **GIVEN** Fire/Move/Revive 处于 held，**WHEN** 窗口失焦，**THEN** 所有 held verb 读数为中性；重新聚焦后无卡住的 held 状态。

**跨系统契约（D1–D7）Cross-system contracts：**
23. **[Automated property]** **GIVEN** 任意方案，**WHEN** 采样 1000 帧任意输入，**THEN** `AimDirection` 为单位长度（1±1e-6）且绝不为 (0,0)。
24. **[Automated integration]** **GIVEN** Tank Locomotion 与 Combat 在同一帧轮询同一 verb，**THEN** 两者观测到完全相同的值。
25. **[Automated]** **GIVEN** fit-camera 本帧 zoom 已变化，**WHEN** 采样鼠标瞄准，**THEN** 其使用新的屏幕→世界映射——无一帧瞄准延迟。
26. **[Automated]** **GIVEN** 坦克正在移动，**WHEN** 采样鼠标瞄准，**THEN** `aimOrigin` 等于坦克当前帧位置。

**性能 Performance：**
27. **[Automated]** **GIVEN** 低配 PC 与 WebGL 开发构建，**WHEN** 两名玩家在 600 帧内提供最大量同时输入，**THEN** 平均输入处理耗时 ≤ 0.1 ms/帧（p95 ≤ 0.2 ms），以 profiler marker 计量。

**武器切换 Weapon switch（2026-07-30 修订新增）：**
28. **[Automated]** **GIVEN** 两名玩家同帧各按 `SwitchWeapon`，**WHEN** 边沿投递，**THEN** 两者按玩家独立投递、互不去重——`SwitchWeapon` 是按玩家 verb，区别于全局共享的 `Pause`（见准则 20 的去重语义）。

## 开放问题 Open Questions

| 问题 Question | 负责人 Owner | 目标 Target |
|---|---|---|
| 键盘分半默认绑定——在真机上验证键簇舒适度与鬼键 | 2P co-op playtest（已推迟的验证里程碑） | Vertical Slice 之前 |
| WebGL 手柄现实核查——浏览器/手柄可靠性矩阵；"手柄为主"在 Web 端是否成立？ | WebGL build spike | Vertical Slice |
| MVP 震动范围——无，还是轻度（命中/护盾）？ | Juice / Game-Feel GDD（设计顺序第 13） | Juice GDD 撰写时 |
| 菜单到来后的 rebinding 范围——逐 verb 全量重映射还是预设布局 | Menus & Lobby UX GDD（VS 层） | Vertical Slice 设计期 |
| 手柄 glyph 策略——Xbox vs PlayStation vs Switch 提示图 | HUD / Menus GDD | Vertical Slice |
