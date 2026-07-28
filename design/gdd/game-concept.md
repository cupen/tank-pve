# 游戏概念 Game Concept：双坦合击 / Two-Tank Strike

*创建 Created: 2026-07-15*
*状态 Status: 已批准 Approved（2026-07-15 design-review）*

---

## 电梯演讲 Elevator Pitch

> 2 人本地合作 top-down 坦克 boss-rush —— 你和一位好友各自从小而响亮的武器库中
> 挑选武器，然后并肩对抗一只多阶段 boss 坦克，不断阵亡、不断重试，直到将其攻克。
> 就像你们从小玩到大的经典 FC 合作坦克游戏，**并且**每一局都要用武器组合破解
> 一只多阶段 boss —— 靠精通取胜，不靠刷数值。联机玩法在乐趣得到验证之后推出。
>
> *10 秒测试："你和好友开坦克，并肩打一只大 boss，一遍又一遍，直到彻底掌握它。"*

---

## 核心身份 Core Identity

| 方面 Aspect | 细节 Detail |
| ---- | ---- |
| **类型 Genre** | 2D top-down 合作 boss-rush 坦克动作（roguelite 重试循环） |
| **平台 Platform** | PC (Steam) + WebGL（浏览器） |
| **目标受众 Target Audience** | 中度至硬核合作动作游戏玩家，18–35 岁 —— 见玩家画像 |
| **玩家人数 Player Count** | 本地 2 人合作（MVP）；在线 2P 合作（post-MVP）；PvP（未来调味） |
| **会话时长 Session Length** | 30 分钟 – 2 小时（与朋友合作） |
| **商业化 Monetization** | 买断制 Premium（暂未配置） |
| **预估规模 Estimated Scope** | 大（9–12 个月，单人）—— **MVP 约 4–8 周交付**；完整愿景为数月 |
| **对标作品 Comparable Titles** | Cuphead, Enter the Gungeon, 坦克大战 / Battle City (FC) |

---

## 核心幻想 Core Fantasy

FC 记忆成真：**两辆坦克，一个屏幕，并肩推进、攻克一个强大的 boss** ——
与朋友一起突破难关、合力击杀最终 boss 的合作凯旋。玩家能获得单人精通
无法给予的"我们终于打过了"时刻，以及 *Borderlands* 式武器多样性（小规模）
带来的配装乐趣，一切都服务于**挑战与精通**，而非数值堆积。

这是对"为什么选这款而不是别的"的回答：与好友一起，对一个不断升级的
对手展开*合作式*精通。

---

## 独特卖点 Unique Hook

> **"像 FC 合作坦克游戏，并且每一局都用小而响亮的武器组合破解一只
> 多阶段 boss —— 靠精通取胜，不靠刷数值。"**

- 一句话能讲清 ✓
- 对坦克品类而言真正新颖（多数坦克游戏是 deathmatch 或防守玩法；
  很少有带 loadout 构筑的合作 *boss-rush*）✓
- 与核心幻想相连（boss 是合作凯旋的高潮）✓
- 影响玩法，而不只是美学 ✓

---

## 玩家体验分析 Player Experience Analysis (MDA Framework)

### 目标美学 Target Aesthetics（玩家感受到什么）

| 美学 Aesthetic | 优先级 Priority | 我们如何交付 How We Deliver It |
| ---- | ---- | ---- |
| **Sensation**（感官愉悦） | 3 | Juice：命中火花、屏幕震动、干脆的音效 —— 手感承载敏捷街机身份 |
| **Fantasy**（假想扮演） | 4 | 轻量 —— 你是与好友并肩作战的坦克驾驶员；非重度角色扮演 |
| **Narrative**（戏剧叙事） | N/A | 无剧情；"弧线"是单局内 boss 不断升级的阶段 |
| **Challenge**（挑战、精通） | **1** | 主导美学 —— 可学习的 telegraph、精通成长、无伤通关追求 |
| **Fellowship**（社交连接） | **2** | 合作凯旋；共同的胜利是情感锚点 |
| **Discovery**（探索发现） | 6 | 次要 —— 发现针对特定 boss 阶段的武器组合协同 |
| **Expression**（自我表达） | 5 | 次要 —— loadout 选择（哪 2 件武器）作为自我表达 |
| **Submission**（放松舒适） | N/A | 非放松向游戏 —— 以挑战为核心 |

### 关键动态 Key Dynamics（涌现式玩家行为）

- 玩家在无人告知的情况下自发形成**交叉火力 / 钳形站位**习惯
- 尽管装备完全相同，玩家会**非正式地分工**（一人引诱，一人侧袭）
- 玩家**尝试武器组合**，寻找针对各 boss 阶段的协同
- 玩家为精通荣誉**追求无伤（零死亡）通关**

### 核心机制 Core Mechanics（我们要构建的系统）

1. 敏捷街机坦克操控 —— 驾驶 + 瞄准 + 射击 + 闪避，带 juice
2. 本地 2 人合作 —— 相同装备（镜像协同 mirror coordination），救援窗口
3. 带**可学习 telegraph** 的多阶段 boss —— 3 个逐级升级的阶段，每个阶段有
   **2–3 种不同的 telegraphed 攻击模式**（beam、螺旋弹幕、曲线/扩散弹幕
   —— 已在原型中验证）
4. 小型 loadout 系统 —— 约 6 件武器，每局选 2 件，每件都有鲜明的个性
5. Roguelite 重试循环 —— 局间重开 + 武器池解锁
6. **防御护盾 Defensive shield**（右键爆发）—— 短暂无敌（约 1.2s，冷却约 3s），
   可挡 beam、吞噬子弹；在原型中脱颖而出的"极限求生"明星机制
7. **动态适配相机 Dynamic fit-camera** —— 根据玩家↔boss 距离缩放，保持交战
   构图；自然扩展到 2 人合作取景

> **原型验证过的调参 Prototype-validated tuning**（供 `/design-system` 的
> Tuning Knobs/Formulas 参考）：
> moveSpeed 9 · accel 60 · fireRate 0.11 · projectileSpeed 17 · recoil 0.25 ·
> telegraph 0.85s / beam 0.35s / cooldown 2.0s · shield 1.2s / 3s ·
> arena half 16 · camera fit-zoom (min 7/max 18)。
> 完整集合：`prototypes/tank-boss-feel-concept/REPORT.md`。

---

## 玩家动机画像 Player Motivation Profile

### 满足的主要心理需求 Primary Psychological Needs Served

| 需求 Need | 本游戏如何满足 How This Game Satisfies It | 强度 Strength |
| ---- | ---- | ---- |
| **Autonomy**（自主、有意义的选择） | Loadout 选择（哪 2 件武器）、打法（激进 vs 引诱-惩罚）、站位决策 | 中–高 |
| **Competence**（胜任、技巧成长） | Boss 模式学习、操作提升、零死亡追求 | **核心** |
| **Relatedness**（连接、归属） | 合作凯旋 —— 共同的"我们打过了"时刻 | **核心**（合作模式） |

### 玩家类型吸引力 Player Type Appeal (Bartle Taxonomy)

- [x] **Achievers 成就者**（目标达成、成长）—— *途径：精通成长、武器解锁、无伤通关追求*
- [ ] **Explorers 探索者**（发现、秘密）—— *次要：武器组合发现*
- [x] **Socializers 社交者**（合作、共享体验）—— *途径：合作凯旋是情感锚点*
- [ ] **Killers/Competitors 杀手/竞争者**（支配、PvP）—— *次要：未来 PvP 模式服务他们；非 MVP*

### 心流设计 Flow State Design

- **上手曲线 Onboarding curve**：首次尝试使用带超长 telegraph 的教学阶段，
  教闪避 + 射击；boss 在升级前"让你喘口气"。
- **难度递增 Difficulty scaling**：Boss 阶段在机制上逐级升级；武器池扩大
  （更多选择 = 更深的精通，但更难平衡）。
- **反馈清晰度 Feedback clarity**：命中火花、阶段转换 sting、无歧义的伤害
  telegraph、明确的死亡原因（哪个模式击杀了你）。
- **失败恢复 Recovery from failure**：即时重试（roguelite）。死亡教会你一个
  模式。失败是**教育性的，而非惩罚性的** —— 几秒内即可重开。

---

## 核心循环 Core Loop

### 逐刻体验 Moment-to-Moment（30 秒）

驾驶坦克 → 闪避 boss 的 telegraphed 攻击（或对躲不掉的那一记**开盾**硬抗）→
命中弱点 → 与搭档形成交叉火力/侧翼包抄 → 管理站位（别被逼入死角，别挡住
搭档的射线）。**护盾**（右键，有冷却）是极限救场 —— 开盾时机是核心技巧。
每辆坦克有独立 HP；一名玩家倒地 → 搭档可在窗口期内救援；
**双双倒地 → 本局结束**。

### 短期循环 Short-Term（5–15 分钟）

一局 = 一次 boss 挑战（约 3–5 分钟）：从已解锁的武器池中选 2 件武器 →
进入竞技场 → 逐阶段与 boss 战斗 → **获胜**（推进到下一形态 / 解锁新内容）
或**阵亡**（重试）。"再来一局"心理：每次死亡都教会你一个 boss 模式；
你带着新的武器组合或更好的操作回来。

### 会话级循环 Session-Level（30–120 分钟）

早期会话 = 学习 boss、解锁武器。后期会话 = 向阶段阶梯更深处推进、尝试新组合、
追求无伤（零死亡）通关。自然停止点 = 攻克当前阶段或完成整个阶梯。
回归钩子：*"我差点就用 shotgun+rail 组合打过第 3 阶段了。"*

### 长期成长 Long-Term Progression

- **精通 Mastery**（主要）：背板 boss 模式、提升操作、追求零死亡通关
  —— 符合"挑战与精通"的主要成长轴。
- **选项增长 Options growth**（次要）：解锁更多武器 → 更多配装组合。
- **长期目标 Long-term goal**：通关完整 boss 阶段阶梯 → 解锁困难 / 最终形态。
  "完成" = 全部武器解锁 + 全部形态通关。

### 留存钩子 Retention Hooks

- **好奇 Curiosity**：下一个 boss 阶段、未尝试过的武器组合
- **投入 Investment**：已解锁的武器、来之不易的精通自豪感
- **社交 Social**：合作搭档的承诺（"明天老时间？"）
- **精通 Mastery**：无伤通关追求

---

## 游戏支柱 Game Pillars

### Pillar 1: 合作即核心 / Cooperation is the core

每个 boss 机制必须*两名玩家一起解决时更有趣*，而不是"两个人在同一个
房间里各玩各的"。

*设计检验*：如果一个机制在单人与合作下玩法完全相同，要么重新设计让合作
有所助益，要么砍掉它。

### Pillar 2: 公平可学 / Fair, learnable telegraphs

玩家受到的每一次命中都来自清晰、可学习的 telegraph。你被打中是因为判断
失误，绝不是因为猝不及防。

*设计检验*：一个从未见过此攻击的玩家，能否在 telegraph 窗口内合理反应？
如果不能，修 telegraph —— 别削伤害。

### Pillar 3: 精通胜于数值 / Mastery over stats

玩家成长来自技巧与知识（模式、站位、组合理解），绝不来自刷数值。
boss 不会因为你"刷过"而变弱。

*设计检验*：更好的操作 vs 更好的装备 —— 我们奖励前者。任何"数值检验"
式的解法都是设计失败。

### Pillar 4: 小而锋利的武器池 / Small, sharp arsenal

武器数量少，每件都有鲜明的个性和明确的适用场景。不存在"严格更优"的
重叠。MVP 硬性上限约 6 件。

*设计检验*：如果两件武器的最佳使用场景重叠，合并或重做其中一件。

> **张力检验（支柱之间必须相互拉扯）：** P1（合作）vs P3（个人精通）——
> 合作必须*放大*精通，而非取代它。P2（公平）vs P3（挑战）—— telegraph
> 必须公平*但*毫不留情。P3（精通）vs P4（武器池）—— 获胜的是玩家，
> 不是配装。

### 反支柱 Anti-Pillars（本游戏不是什么）

- **NOT 数值刷宝 / RNG stat-stick grinding**：要 *Borderlands/Diablo* 式的
  **多样性**，但不要 RNG 数值装备刷取 —— 那违反支柱 3（精通胜于数值）。
- **NOT PvP 模式（MVP）**：会让平衡工作量翻倍并分散焦点；核心是 PvE 合作。
  PvP 是未来的调味，不属于 MVP。
- **NOT 关卡探索 / open-world level exploration**：Boss-rush 的张力来自
  "一个敌人，不断升级"。关卡设计会撑爆数周的预算。
- **NOT 角色分工 / class-role asymmetry**：违反镜像协同；相同装备才让本项目
  可构建*且*让合作纯粹。

> *（在线多人最初在"首款游戏 + 数周"的假设下被列为反支柱。用户懂 netcode，
> 因此在线玩法重新回到**范围内** —— 但排在第二位：先在本地证明乐趣，
> 再加网络。保留的反支柱是关于开发顺序，而非功能排除。）*

---

## 视觉身份锚点 Visual Identity Anchor（Lean 种子 —— 完整身份见 `/art-bible`）

- **视觉方向 Visual direction**：干净矢量 / Clean Vector / Flat
- **一句话视觉规则 One-line visual rule**：*"可读性高于装饰 —— 每颗子弹、
  每个 telegraph、每次命中都必须一眼可辨，因为公平战斗（支柱 2）依赖玩家
  瞬间读懂画面。"*
- **支撑原则 Supporting principles**：
  1. **高对比度剪影 High-contrast silhouettes** —— 坦克、boss、子弹在竞技场
     背景下呈现为可区分的形状。*设计检验：在 50% 不透明度的截图中，你能
     分清敌我双方和子弹吗？*
  2. **Telegraph 清晰度 Telegraph clarity** —— boss 攻击前摇使用无歧义的
     形状/颜色/闪光，绝不用细微动作。*设计检验：首次游玩的玩家能在
     telegraph 窗口内识别危险区域。*
  3. **平涂上色，无繁杂纹理 Flat shading, no busy texture** —— 减少视觉噪音，
     让高速战斗保持可读。*设计检验：如果一个细节无助于可读性或 juice，
     砍掉它。*
- **色彩哲学 Color philosophy**：有限的高饱和度调色板；暖色 = 玩家/危险，
  冷色 = 竞技场/安全；boss 阶段转换时切换调色板以信号化升级。
  *（完整调色板在 `/art-bible` 中定义。）*

---

## 灵感与参考 Inspiration and References

| 参考 Reference | 我们借鉴什么 What We Take | 我们的不同 What We Do Differently | 为何重要 Why It Matters |
| ---- | ---- | ---- | ---- |
| **坦克大战 / Battle City (FC)** | 2 人 top-down 坦克合作；情感源头记忆 | 合作 boss-rush，而非基地防守 | 怀旧钩子同时也是受众信号（CN 市场） |
| **Cuphead** | Boss-rush + 精通 + 合作 | 坦克题材、武器组合 loadout | 验证 boss-rush+精通+合作有大受众 |
| **Enter the Gungeon / Nuclear Throne** | Twin-stick 闪避-射击精通循环 | 合作 + boss 聚焦，而非程序化关卡 | 验证闪避精通这一核心动词 |
| **Helldivers** | 合作 + 站位 + 友伤张力 | 单 boss 聚焦 | 验证合作站位的吸引力 |

**非游戏灵感 Non-game inspirations**：FC 时代"两个好友对抗机器"的街机
精神；经典投币合作机台的合作凯旋。

---

## 目标玩家画像 Target Player Profile

| 属性 Attribute | 细节 Detail |
| ---- | ---- |
| **年龄段 Age range** | 18–35 |
| **游戏经验 Gaming experience** | 中度至硬核 |
| **可用时间 Time availability** | 与朋友进行 30 分钟–2 小时的合作会话（工作日晚较短，周末较长） |
| **平台偏好 Platform preference** | 以 PC (Steam) 为主；WebGL 用于低摩擦的合作邀请 |
| **目前在玩的游戏 Current games they play** | 合作动作、roguelite、twin-stick shooter（如 Cuphead, Gungeon, Helldivers） |
| **他们在寻找什么 What they're looking for** | 紧凑的**合作 boss 精通**体验 —— "我们打过了"时刻 |
| **什么会劝退他们 What would turn them away** | 强制 PvP、RNG 数值刷取、无单人选项、强制长会话 |

---

## 技术考量 Technical Considerations

| 考量 Consideration | 评估 Assessment |
| ---- | ---- |
| **推荐引擎 Recommended Engine** | **Unity**（用户选定）。⚠️ 仓库中 pin 的 `docs/engine-reference/godot/VERSION.md` 对本项目已**过时** —— `/setup-engine` 将配置 Unity + Unity 参考文档，并更新 `CLAUDE.md` / `technical-preferences.md`。 |
| **关键技术挑战 Key Technical Challenges** | (1) **WebGL + 实时多人传输** —— WebGL 无法打开原生 UDP/ENet；需要 WebRTC/WebSocket 传输。(2) Netcode 模型选择（权威服务器 + 客户端预测/插值 vs rollback）。(3) Boss AI 质量。(4) **Game feel / juice** —— 成败关键。 |
| **美术风格 Art Style** | 2D 干净矢量 / 平涂 |
| **美术管线复杂度 Art Pipeline Complexity** | 中 —— 定制 2D 平涂；单人可完成（平涂风格所需动画帧更少；juice 通过旋转/挤压实现） |
| **音频需求 Audio Needs** | 中等 —— juice SFX + boss 阶段蓄力音乐 sting；轻量自适应分层 |
| **网络 Networking** | MVP：**仅本地同机合作**。完整愿景：client-server / 中继模型，**WebGL 兼容**（候选：**Photon Fusion** —— 成熟、对中继友好、WebGL 表现稳；或 Netcode for GameObjects + WebSocket 适配器）。**模型决策推迟到 `/create-architecture`。** |
| **内容量 Content Volume** | MVP：1 只 boss（3 阶段）、约 6 件武器、1 个竞技场。后续层级扩展。 |
| **程序化系统 Procedural Systems** | 无 —— 手工打造 boss 阶段 |

---

## 风险与开放问题 Risks and Open Questions

### 设计风险 Design Risks

- **单 boss 显得单薄 Single boss feels thin** —— 整个游戏押在一场战斗上。
  *缓解：3 个逐级升级的阶段 + 武器组合多样性 + 无伤通关追求。*
- **单人玩家没有搭档 Solo player has no partner** —— 本地合作需要 2 个人；
  可达性风险。*开放问题：bot 搭档或单人缩放难度（设计阶段）。*
- **核心循环可能撑不起 30 分钟以上的会话 Core loop may not sustain sessions >30 min**
  —— 如果多样性不足。*已通过原型验证。*

### 技术风险 Technical Risks

- **WebGL + 实时 netcode 传输** —— WebRTC/WebSocket 约束；Unity WebGL
  构建体积/性能；netcode 模型选择。
- **Boss AI 质量** —— 多阶段 boss 是最难做*好*的 AI，而它就是整个游戏。
- **Game feel** —— 如果坦克开起来/打起来不爽，其他一切都无意义。
  *优先做原型验证。*

### 市场风险 Market Risks

- **Boss-rush 是已知但小众的品类** —— 需要合作钩子来脱颖而出。
- **付费纯合作 boss 游戏的受众可能偏小众**；WebGL（浏览器）降低了合作
  邀请的摩擦，有所帮助。

### 范围风险 Scope Risks

- **"数周" + WebGL + boss AI + juice + Unity 学习曲线（首款游戏）** ——
  即使有 netcode 技能，MVP 时间线也很紧。*缓解：原型优先路径；将在线玩法
  完全移出 MVP。*

### 开放问题 Open Questions

- **Netcode 模型 Netcode model** —— 权威服务器+预测 vs rollback？
  *在 `/create-architecture`（ADR）中回答。*
- **单人玩法 Solo play** —— bot 搭档还是单人缩放难度？*在 `/map-systems`
  或各系统 GDD 中回答。*
- **Boss 多样性策略 Boss variety strategy** —— 单一升级 boss vs 小型阶梯？
  *MVP = 单一升级；阶梯属于完整愿景。*
- **合作（2P）验证 Co-op (2P) validation** —— **按用户决定推迟（2026-07-15）。**
  1P 手感已验证（原型：PROCEED），但合作的涌现乐趣（镜像协同、交叉火力、
  救援）未验证。作为待办跟踪，**不是**当前阻塞项。在 Production 前通过
  2P 原型或 vertical slice 验证。重启时：设计合作专属机制（救援、2P 相机
  取景、友伤规则）—— 动态适配相机已可扩展到 2 名玩家 + boss 的取景。

---

## MVP 定义 MVP Definition

**核心假设 Core hypothesis**：*两名玩家觉得合作 boss 精通足够有趣，愿意
进行 30 分钟以上的重试会话。*

**MVP 必需 Required for MVP**：
1. 本地 2 人合作（同机，2 套输入）—— 证明核心乐趣
2. 敏捷街机坦克手感（驾驶 + 射击 + 闪避）**带 juice**
3. 一只带 **3 个逐级升级阶段**的 boss，每阶段有 **2–3 种 telegraphed 攻击
   模式**（原型已验证：beam、螺旋、曲线/扩散）
4. **防御护盾 Defensive shield**（右键爆发）—— 原型验证过的明星机制
5. 约 6 件个性鲜明的武器；每局选 2 件
6. Roguelite 重试循环（重开 + 武器池解锁）

**明确不在 MVP 中 Explicitly NOT in MVP**（推迟）：
- 在线多人（排第二位，乐趣验证之后）
- PvP 模式
- 多 boss / 多关卡
- RNG 掉落 / 深度 meta 成长
- 单人 bot 搭档（开放 —— 也许）

### 范围层级 Scope Tiers（预算/时间紧缩时）

| 层级 Tier | 内容 Content | 功能 Features | 时间线 Timeline（首款游戏估算） |
| ---- | ---- | ---- | ---- |
| **MVP** | 1 只 boss（3 阶段）、1 个竞技场、约 6 件武器 | 本地 2P 合作核心循环 + roguelite 重试 | 约 4–8 周 |
| **Vertical Slice** | + 在线合作（PC/WebGL）、UI/菜单、1–2 件新武器、打磨 | + netcode、大厅、基础成长 | +4–6 周 |
| **Alpha** | + 1–2 个 boss 变体、更多武器、难度模式 | + 困难模式、单人 bot 搭档 | +6–10 周 |
| **Full Vision** | 小型 boss 阶梯（3–4 形态）、完整武器名册、在线 + PvP 调味 | + PvP 模式（调味）、meta 成长 | +3–6 个月 |

> **时间线诚实声明 Timeline honesty**：用户承诺"几周 = MVP/原型时间范围"。
> 完整愿景（在线 + WebGL + boss 多样性 + PvP）是数月。这与 `/start`
> 管线一致：原型/MVP → 验证 → vertical slice → production。

---

## 后续步骤 Next Steps

推荐路径：**原型优先（Path B）** —— 敏捷街机坦克手感是成败关键，必须在
撰写任何 GDD 之前验证。

1. 运行 `/setup-engine` 配置 **Unity**（替换过时的 Godot 参考，填充 Unity
   版本感知参考文档，更新 `CLAUDE.md` + `technical-preferences.md`）
2. 运行 `/prototype tank-boss-feel` —— 一次性 1–3 天构建：验证坦克带 juice
   地驾驶/射击/闪避，对抗一个 boss 阶段，**本地 2P**。**这是整个项目中
   最重要的单项验证。**
3. **如果原型 PROCEED**（好玩）：运行 `/art-bible`，然后继续下面 Path A 的
   第 5–10 步，用原型经验指导 GDD 撰写
4. **如果原型 PIVOT**：带着经验回到 `/brainstorm`，重塑概念
5. 完成完整设计 + 架构后：构建 `/vertical-slice`，在投入 sprint 前验证
   生产就绪度

**Path A（设计优先）第 5–10 步**（原型 proceed 之后）：
6. `/map-systems` —— 将概念拆解为系统（combat、movement、networking、
   boss AI、loadout、roguelite 循环……），映射依赖、分配优先级、创建
   系统索引
7. `/design-system [system]` —— 按依赖顺序撰写各系统 GDD
8. `/create-architecture` —— 主架构蓝图 + 必需 ADR 清单（**netcode 模型**
   ADR 在此清单上 —— WebGL 传输是关键输入）
9. `/architecture-decision (×N)` —— 必需 ADR 清单上每项一个 ADR
10. `/architecture-review` —— 初始化 TR 注册表 + 需求追踪矩阵
    （Pre-Production 门禁前必需）
11. `/gate-check` —— 在投入 production 前验证就绪度

- [ ] 获得 creative-director 的概念批准 *（已跳过 —— Lean 模式）*
- [ ] `/setup-engine` (Unity)
- [ ] **`/prototype tank-boss-feel`** —— 在任何 GDD 之前验证手感
- [ ] 如果 PROCEED：`/art-bible` → `/map-systems` → `/design-system` →
      `/create-architecture` → `/architecture-decision` → `/architecture-review`
- [ ] `/vertical-slice` → `/playtest-report` → `/create-epics` → `/create-stories`
      → `/sprint-plan`
