# 游戏概念 Game Concept：双坦合击 / Two-Tank Strike

*创建 Created: 2026-07-15*
*状态 Status: 已批准 Approved（2026-07-15 design-review）*
*概念扩展 Concept Expansion: 2026-07-31 — 加 D4 式 overworld 探索 + 地下层 boss-rush；MVP 重构；加支柱 5（lean；CD/AD 复核延后至 production 前）*

---

## 电梯演讲 Elevator Pitch

> 2 人本地合作 top-down 坦克动作冒险 —— 你和好友各从小而响亮的武器库中挑选武器，
> 在一座 **Diablo4 式可驾驶的开放区域大地图**上探索、打世界敌人、找到地下层入口，
> 然后下探**程序生成的房间序列**，在楼层末并肩攻克一只多阶段 boss 坦克。阵亡就
> 重开该地下层（房间重新生成），overworld 探索进度持久。就像你们从小玩到大的经典
> FC 合作坦克游戏，**并且**每局都要开车穿世界 + 用武器组合破解一只多阶段 boss ——
> 靠精通取胜，不靠刷数值。联机玩法在乐趣得到验证之后推出。
>
> *10 秒测试："你和好友开坦克，先在大地图上探索，再下到地下层并肩打一只大 boss，一遍又一遍，直到彻底掌握它。"*

---

## 核心身份 Core Identity

| 方面 Aspect | 细节 Detail |
| ---- | ---- |
| **类型 Genre** | 2D top-down 合作坦克动作冒险（overworld 探索 + 地下层 boss-rush roguelite） |
| **平台 Platform** | PC (Steam) + WebGL（浏览器） |
| **目标受众 Target Audience** | 中度至硬核合作动作游戏玩家，18–35 岁 —— 见玩家画像 |
| **玩家人数 Player Count** | 本地 2 人合作（MVP）；在线 2P 合作（post-MVP）；PvP（未来调味） |
| **会话时长 Session Length** | 30 分钟 – 2 小时（与朋友合作） |
| **商业化 Monetization** | 买断制 Premium（暂未配置） |
| **预估规模 Estimated Scope** | 大（约 2–4 个月 MVP，单人）—— MVP 含 overworld 区域 + 1 地下层；完整愿景为数月 |
| **对标作品 Comparable Titles** | Diablo 4（overworld+地下层结构）、Cuphead（boss-rush+精通）、Enter the Gungeon / Hades（房间 procgen+roguelite）、坦克大战 / Battle City (FC) |

---

## 核心幻想 Core Fantasy

FC 记忆成真 + 探索冒险：**两辆坦克，一个屏幕，先在一座可驾驶的大地图上并肩探索、
打世界敌人、发现地下层入口，再下探程序生成的房间序列，在楼层末攻克一个强大的多阶段 boss** ——
与朋友一起突破难关、合力击杀最终 boss 的合作凯旋，外加"我们一起摸清了这张地图"
的探索共有感。玩家能获得单人精通无法给予的"我们终于打过了"与"我们一起找到了
那条捷径"双重时刻，以及 *Borderlands* 式武器多样性（小规模）带来的配装乐趣，一切
都服务于**挑战与精通 + 探索有回报**，而非数值堆积。

这是对"为什么选这款而不是别的"的回答：与好友一起，对一个不断升级的对手展开
*合作式*精通，并在一张值得记住的大地图上共同探索。

---

## 独特卖点 Unique Hook

> **"像 Diablo4 的 overworld 探索 + FC 合作坦克，并且每局下探 procgen 地下层用小而
> 响亮的武器组合破解一只多阶段 boss —— 靠精通取胜，不靠刷数值。"**

- 一句话能讲清 ✓
- 对坦克品类而言真正新颖（多数坦克游戏是 deathmatch 或防守玩法；带 overworld 探索
  + boss-rush 地下层的合作坦克动作罕见）✓
- 与核心幻想相连（overworld 探索 + 地下层 boss 是合作凯旋的双高潮）✓
- 影响玩法，而不只是美学 ✓

---

## 玩家体验分析 Player Experience Analysis (MDA Framework)

### 目标美学 Target Aesthetics（玩家感受到什么）

| 美学 Aesthetic | 优先级 Priority | 我们如何交付 How We Deliver It |
| ---- | ---- | ---- |
| **Sensation**（感官愉悦） | 4 | Juice：命中火花、屏幕震动、干脆的音效 —— 手感承载敏捷街机身份 |
| **Fantasy**（假想扮演） | 5 | 轻量 —— 你是与好友并肩作战+探索的坦克驾驶员；非重度角色扮演 |
| **Narrative**（戏剧叙事） | N/A | 无剧情；"弧线"是单局内 boss 不断升级的阶段 + overworld 区域推进 |
| **Challenge**（挑战、精通） | **1** | 主导美学 —— 可学习的 telegraph、精通成长、无伤通关追求 |
| **Fellowship**（社交连接） | **2** | 合作凯旋 + 合作探索；共同的胜利与发现是情感锚点 |
| **Discovery**（探索发现） | **3** | overworld 探索、地下层 procgen 发现、武器组合协同发现（自原 6 升格）|
| **Expression**（自我表达） | 6 | 次要 —— loadout 选择 + 探索路线选择作为自我表达 |
| **Submission**（放松舒适） | N/A | 非放松向游戏 —— 以挑战 + 探索为核心 |

### 关键动态 Key Dynamics（涌现式玩家行为）

- 玩家在无人告知的情况下自发形成**交叉火力 / 钳形站位**习惯（地下层 boss 战）
- 尽管装备完全相同，玩家会**非正式地分工**（一人引诱，一人侧袭；overworld 一人探路一人殿后）
- 玩家**尝试武器组合**，寻找针对各 boss 阶段的协同
- 玩家为精通荣誉**追求无伤（零死亡）通关**
- 玩家在 overworld **自发记路、找捷径、判断风险-回报**（探索即精通，支柱 5 + 支柱 3）
- 玩家**讨论"那张地图里有什么"**——overworld 探索的共有发现成为合作谈资

### 核心机制 Core Mechanics（我们要构建的系统）

1. 敏捷街机坦克操控 —— 驾驶 + 瞄准 + 射击 + 闪避，带 juice（overworld + 地下层两层通用）
2. 本地 2 人合作 —— 相同装备（镜像协同 mirror coordination），救援窗口；overworld 合作探索
3. **Diablo4 式 overworld 大地图** —— bounded 手工开放区域，可驾驶探索；世界敌人、POI（资源/事件/营地）、地下层入口
4. **程序生成地下层** —— 房间序列自然连接，开车穿过；楼层间电梯/竖井；楼层末 boss
5. 带**可学习 telegraph** 的多阶段 boss —— 3 个逐级升级的阶段，每个阶段有
   **2–3 种不同的 telegraphed 攻击模式**（beam、螺旋弹幕、曲线/扩散弹幕
   —— 已在原型中验证）
6. 小型 loadout 系统 —— 约 6 件武器，每局选 2 件，每件都有鲜明的个性
7. Roguelite 地下层重试循环 —— 地下层内死→从入口重开（房间 re-procgen）；overworld 探索进度持久 + 武器池解锁
8. **防御护盾 Defensive shield**（右键爆发）—— 短暂无敌（约 1.2s，冷却约 3s），
   可挡 beam、吞噬子弹；在原型中脱颖而出的"极限求生"明星机制
9. **动态适配相机 Dynamic fit-camera** —— overworld 取景 + 地下层 boss 战取景；自然扩展到 2 人合作取景

> **原型验证过的调参 Prototype-validated tuning**（供 `/design-system` 的
> Tuning Knobs/Formulas 参考）：
> moveSpeed 9 · accel 60 · fireRate 0.11 · projectileSpeed 17 · recoil 0.25 ·
> telegraph 0.85s / beam 0.35s / cooldown 2.0s · shield 1.2s / 3s ·
> arena half 16 · camera fit-zoom (min 7/max 18)。
> 完整集合：`prototypes/tank-boss-feel-concept/REPORT.md`。
>
> ⚠️ **未验证（概念扩展新增风险）**：overworld 探索乐趣、地下层 procgen 房间质量
> 与连接自然度、世界敌人 telegraph 公平性 —— 各自需小型 prototype 验证后再投入生产。

---

## 玩家动机画像 Player Motivation Profile

### 满足的主要心理需求 Primary Psychological Needs Served

| 需求 Need | 本游戏如何满足 How This Game Satisfies It | 强度 Strength |
| ---- | ---- | ---- |
| **Autonomy**（自主、有意义的选择） | Loadout 选择（哪 2 件武器）、打法（激进 vs 引诱-惩罚）、站位决策、**overworld 路线/岔路选择**、地下层 procgen 路径 | 中–高 |
| **Competence**（胜任、技巧成长） | Boss 模式学习、操作提升、零死亡追求、**探索读图/记路技巧** | **核心** |
| **Relatedness**（连接、归属） | 合作凯旋 + 合作探索 —— 共同的"我们打过了" + "我们找到了"时刻 | **核心**（合作模式） |

### 玩家类型吸引力 Player Type Appeal (Bartle Taxonomy)

- [x] **Achievers 成就者**（目标达成、成长）—— *途径：精通成长、武器解锁、无伤通关追求*
- [x] **Explorers 探索者**（发现、秘密）—— *途径：overworld 探索、地下层 procgen 发现、捷径/秘密（自"次要"升**共同主要**）*
- [x] **Socializers 社交者**（合作、共享体验）—— *途径：合作凯旋 + 合作探索是情感锚点*
- [ ] **Killers/Competitors 杀手/竞争者**（支配、PvP）—— *次要：未来 PvP 模式服务他们；非 MVP*

### 心流设计 Flow State Design

- **上手曲线 Onboarding curve**：教学 = 带超长 telegraph 的世界敌人 + 第一地下层首房，
  教闪避 + 射击 + 开车探索；boss 在升级前"让你喘口气"。
- **难度递增 Difficulty scaling**：地下层房间/楼层推进 + boss 阶段在机制上逐级升级；
  武器池扩大（更多选择 = 更深的精通，但更难平衡）。
- **反馈清晰度 Feedback clarity**：命中火花、阶段转换 sting、无歧义的伤害
  telegraph、明确的死亡原因（哪个模式/哪个房间击杀了你）。
- **失败恢复 Recovery from failure**：地下层级 roguelite——死即重开该地下层（几秒内），
  overworld 进度不丢。失败是**教育性的，而非惩罚性的**。

---

## 核心循环 Core Loop

### 逐刻体验 Moment-to-Moment（30 秒）

**overworld**：驾驶坦克探索大地图 → 闪避/击杀世界敌人的 telegraphed 攻击（或对躲不掉的
那一记**开盾**硬抗）→ 发现 POI（资源/事件/营地/地下层入口）→ 与搭档分工（探路/殿后）。
**地下层**：开车穿过相连房间 → 清场或冲刺到下个门 → 管理站位/HP。**boss 房**（楼层末）：
驾驶 → 闪避 boss 的 telegraphed 攻击 → 命中弱点 → 与搭档形成交叉火力/侧翼包抄。
每辆坦克有独立 HP；一名玩家倒地 → 搭档可在窗口期内救援；
**双双倒地 → 重开该地下层**（房间 re-procgen，overworld 进度保留）。

### 短期循环 Short-Term（5–15 分钟）

overworld 探索段 → 下探一个地下层 → 清房间（procgen）→ 楼层末 boss 战（约 3–5 分钟，
原 boss-rush 核心，现作地下层高潮）→ **获胜**（带 loot/解锁回 overworld）或**阵亡**
（重开该地下层，房间重新生成；overworld 进度保留）。"再来一局"心理：每次地下层
死亡都教会你一个房间/boss 模式；你带着新的武器组合或更好的操作回来。

### 会话级循环 Session-Level（30–120 分钟）

早期会话 = 探索 overworld 一块、清第一个地下层、解锁武器。后期会话 = 推进到更深的
overworld 区域/地下层、尝试新组合、追求无伤（零死亡）。自然停止点 = 攻克一个地下层
或解锁新 overworld 区域。
回归钩子：*"我差点就清掉那个地下层了，下次走另一条岔路。"*

### 长期成长 Long-Term Progression

- **精通 Mastery**（主要）：背板 boss 模式 + 地下层房间布局直觉 + overworld 路线记忆
  —— 符合"挑战与精通"的主要成长轴。
- **选项增长 Options growth**（次要）：解锁更多武器（同一小池）→ 更多配装组合。
- **探索进度 Exploration progress**：解锁新 overworld 区域（遍历门/boss 清）。
- **长期目标 Long-term goal**：通关完整 overworld + 全地下层 + 全 boss 阶段阶梯 →
  解锁困难 / 最终形态。"完成" = 全部武器解锁 + 全区域/地下层/形态通关。

### 留存钩子 Retention Hooks

- **好奇 Curiosity**：下一张地下层房间、下个 overworld POI、未尝试过的武器组合
- **投入 Investment**：已解锁的武器、已探索的区域、来之不易的精通自豪感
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

> **概念扩展注（2026-07-31）**：本支柱现贯穿**全游戏**——boss、地下层敌人、
> **overworld 世界敌人**都受可学 telegraph 约束，不只 boss。

### Pillar 3: 精通胜于数值 / Mastery over stats

玩家成长来自技巧与知识（模式、站位、组合理解、探索读图），绝不来自刷数值。
boss 不会因为你"刷过"而变弱。

*设计检验*：更好的操作 vs 更好的装备 —— 我们奖励前者。任何"数值检验"
式的解法都是设计失败。

### Pillar 4: 小而锋利的武器池 / Small, sharp arsenal

武器数量少，每件都有鲜明的个性和明确的适用场景。不存在"严格更优"的
重叠。MVP 硬性上限约 6 件。

*设计检验*：如果两件武器的最佳使用场景重叠，合并或重做其中一件。

### Pillar 5: 世界值得探索 / The world rewards curiosity

每个探索行为（岔路/隐藏/未标记 POI）都有实在回报（资源/解锁/捷径/情报），
不是填充。

*设计检验*：玩家走岔路会觉得浪费吗？会就砍掉岔路或给回报。

> **张力检验（支柱之间必须相互拉扯）：** P1（合作）vs P3（个人精通）——
> 合作必须*放大*精通，而非取代它。P2（公平）vs P3（挑战）—— telegraph
> 必须公平*但*毫不留情。P3（精通）vs P4（武器池）—— 获胜的是玩家，
> 不是配装。**P5（探索要回报）vs P3（精通胜于数值）—— 探索产出必须是
> 选项（武器/捷径/情报），不是数值，否则退化成刷宝违反 P3。P5 vs P4 ——
> 探索解锁的是同一小池里的武器，不是无限掉落。P5 vs P1 —— 探索机制须
> 两人更有趣（如双坦遍历门、共享发现）。**

### 反支柱 Anti-Pillars（本游戏不是什么）

- **NOT 数值刷宝 / RNG stat-stick grinding**：要 *Borderlands/Diablo* 式的
  **多样性**，但不要 RNG 数值装备刷取 —— 那违反支柱 3（精通胜于数值）。
  探索产出是**选项**（武器/捷径/情报），不是数值。
- **NOT PvP 模式（MVP）**：会让平衡工作量翻倍并分散焦点；核心是 PvE 合作。
  PvP 是未来的调味，不属于 MVP。
- **NOT BotW 式无缝无限开放世界**：bounded 手工开放区域 overworld（Diablo4 式）
  + 地下层结构化房间序列 OK；但无缝自由漫游的无限手工密度开放世界会撑爆单人
  预算。*（修订自原"NOT 关卡探索/open-world exploration"——2026-07-31 概念扩展
  放行有界开放区域 + 结构化地下层；原反支柱理由"关卡设计撑爆数周预算"针对的是
  开放世界手工密度，有界区域 + procgen 地下层不违反该理由。）*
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

> **概念扩展注（2026-07-31）**：上述可读性原则（高对比剪影、telegraph 清晰、
> 平涂无繁杂纹理）**扩展到 overworld 世界敌人 + 地下层敌人**——公平 telegraph
> （支柱 2）贯穿全游戏，不只是 boss。overworld 大地图需额外的"地标志/导航可读性"
> 原则（玩家开车时能一眼读出岔路、POI、危险区），具体在 `/art-bible` 定。

---

## 灵感与参考 Inspiration and References

| 参考 Reference | 我们借鉴什么 What We Take | 我们的不同 What We Do Differently | 为何重要 Why It Matters |
| ---- | ---- | ---- | ---- |
| **坦克大战 / Battle City (FC)** | 2 人 top-down 坦克合作；情感源头记忆 | 合作 boss-rush + overworld 探索，而非基地防守 | 怀旧钩子同时也是受众信号（CN 市场） |
| **Cuphead** | Boss-rush + 精通 + 合作 | 坦克题材、overworld+地下层、武器组合 loadout | 验证 boss-rush+精通+合作有大受众 |
| **Enter the Gungeon / Nuclear Throne** | Twin-stick 闪避-射击精通循环 + 房间 procgen roguelite | 合作 + overworld 层，非纯程序化关卡 | 验证闪避精通 + 房间 roguelite 这一核心动词 |
| **Hades** | 房间序列 procgen + roguelite 重试 + 节奏 | 坦克题材、overworld 探索层、无叙事 | 验证房间 roguelite + 重试心理 |
| **Diablo 4** | 开放区域 overworld + 实例化地下层结构 | 坦克题材、roguelite 地下层、小武器池（非刷宝） | 验证 overworld+地下层双结构 |
| **Helldivers** | 合作 + 站位 + 友伤张力 | 单 boss + overworld 聚焦 | 验证合作站位的吸引力 |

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
| **目前在玩的游戏 Current games they play** | 合作动作、roguelite、twin-stick shooter、动作 RPG（如 Cuphead, Gungeon, Hades, Diablo 4, Helldivers） |
| **他们在寻找什么 What they're looking for** | 紧凑的**合作坦克冒险**体验 —— "我们打过了" + "我们找到了"时刻 |
| **什么会劝退他们 What would turn them away** | 强制 PvP、RNG 数值刷取、无单人选项、强制长会话、探索变走廊填充 |

---

## 技术考量 Technical Considerations

| 考量 Consideration | 评估 Assessment |
| ---- | ---- |
| **推荐引擎 Recommended Engine** | **Unity 2022.3 LTS**（已配置；`docs/engine-reference/unity/VERSION.md`） |
| **关键技术挑战 Key Technical Challenges** | (1) **WebGL + 实时多人传输** —— WebRTC/WebSocket。(2) Netcode 模型选择。(3) Boss AI 质量。(4) **Game feel / juice**。(5) **overworld 大地图**（手工区域 + 世界边界 + WebGL 性能）。(6) **地下层 procgen 房间生成 + 自然连接**。(7) **世界敌人 telegraph 公平性**。 |
| **美术风格 Art Style** | 2D 干净矢量 / 平涂（overworld + 地下层 + boss 三场景视觉一致） |
| **美术管线复杂度 Art Pipeline Complexity** | 中—高 —— overworld 区域手工 + 地下层房间素材 + boss；平涂风格降动画帧数；juice 通过旋转/挤压实现 |
| **音频需求 Audio Needs** | 中等 —— juice SFX + boss 阶段蓄力音乐 sting + **overworld 环境音** + 轻量自适应分层 |
| **网络 Networking** | MVP：**仅本地同机合作**。完整愿景：client-server / 中继模型，**WebGL 兼容**。**模型决策推迟到 `/create-architecture`。** |
| **内容量 Content Volume** | MVP：1 个 overworld 区域 + 1 个地下层（~6–10 房间，1–2 楼层）+ 1 只 boss（3 阶段）+ 约 6 件武器。后续层级扩展区域/地下层/boss。 |
| **程序化系统 Procedural Systems** | **地下层房间 procgen**（新增）；overworld 手工；boss 手工 |

---

## 风险与开放问题 Risks and Open Questions

### 设计风险 Design Risks

- **单 boss 显得单薄** —— *缓解：3 阶段 + overworld 探索 + 地下层 procgen 多样性。*
- **单人玩家没有搭档** —— *开放问题：bot 搭档或单人缩放难度。*
- **核心循环撑不起 30 分钟以上会话** —— boss-rush 部分已原型验证；**overworld 探索乐趣未验证（新风险）**。
- **overworld 探索变走廊/填充**（违反支柱 5）—— *缓解：小型 prototype 验证探索乐趣；每个岔路必须有回报。*
- **地下层 procgen 房间质量 + 连接自然度** —— *需 prototype 验证生成器。*
- **世界敌人 telegraph 公平性**（支柱 2 扩展到 boss 之外）—— *需世界敌人设计 + 验证。*

### 技术风险 Technical Risks

- **WebGL + 实时 netcode 传输** —— WebRTC/WebSocket 约束；Unity WebGL 构建体积/性能。
- **Boss AI 质量** —— 多阶段 boss 是最难做*好*的 AI。
- **Game feel** —— 如果坦克开起来/打起来不爽，其他一切都无意义。
- **overworld 大地图性能**（WebGL + 大区域 + 世界敌人密度）。
- **地下层 procgen 生成器质量** —— 房间布局/连接/难度的可控性。

### 市场风险 Market Risks

- **boss-rush + overworld 探索混合品类的受众** —— 需要合作钩子来脱颖而出。
- 付费纯合作 tank 游戏的受众可能偏小众；WebGL 降低合作邀请摩擦。

### 范围风险 Scope Risks

- **MVP 从 4–8 周拉到约 2–4 个月**（overworld 区域 + 地下层生成 + 世界敌人 + boss +
  两层相机/run-state，单人）。*缓解：原型优先；overworld 探索 + 地下层 procgen
  各自 prototype 验证后再投入生产。*

### 开放问题 Open Questions

- **Netcode 模型** —— 权威服务器+预测 vs rollback？*在 `/create-architecture`（ADR）中回答。*
- **单人玩法 Solo play** —— bot 搭档还是单人缩放难度？
- **Boss 多样性策略** —— MVP = 单一升级；阶梯属于完整愿景。
- **合作（2P）验证** —— 按用户决定推迟（2026-07-15）。1P 手感已验证；合作涌现乐趣
  + overworld 合作探索未验证。Production 前通过 2P 原型或 vertical slice 验证。
- **overworld 区域规模/密度/世界敌人种数** → **Overworld World GDD** 决定。
- **地下层房间数/楼层数/procgen 规则** → **Dungeon Generation GDD** 决定。
- **遍历能力门是否进 MVP** → 当前 MVP 切片**不含**；Overworld World GDD 决定是否纳入。

---

## MVP 定义 MVP Definition

**核心假设 Core hypothesis**：*两名玩家觉得"overworld 探索 + 地下层 boss-rush"的
合作坦克冒险足够有趣，愿意进行 30 分钟以上的重试会话。*

**MVP 必需 Required for MVP**：
1. 本地 2 人合作（同机，2 套输入）—— 证明核心乐趣
2. 敏捷街机坦克手感（驾驶 + 射击 + 闪避）**带 juice**
3. **1 个 overworld 区域**（手工 bounded 开放区域，可驾驶；1–2 种世界敌人 telegraphed；
   1 个地下层入口；2–3 POI：资源拾取 / 1 事件 / 1 营地检查点）
4. **1 个 procgen 地下层**（~6–10 房间，1–2 楼层，自然连接开车穿过；楼层末 boss）
5. 一只带 **3 个逐级升级阶段**的 boss，每阶段有 **2–3 种 telegraphed 攻击模式**
   （原型已验证：beam、螺旋、曲线/扩散）
6. **防御护盾 Defensive shield**（右键爆发）—— 原型验证过的明星机制
7. 约 6 件个性鲜明的武器；每局选 2 件
8. **地下层 roguelite 重试**（死→重开地下层，房间 re-procgen；overworld 探索进度持久）
   + 武器池解锁

**明确不在 MVP 中 Explicitly NOT in MVP**（推迟）：
- 在线多人（排第二位，乐趣验证之后）
- PvP 模式
- 多 overworld 区域 / 多地下层 / 多 boss
- RNG 掉落 / 深度 meta 成长
- 遍历能力门（开放 —— Overworld World GDD 决定）
- 单人 bot 搭档（开放 —— 也许）

### 范围层级 Scope Tiers（预算/时间紧缩时）

| 层级 Tier | 内容 Content | 功能 Features | 时间线 Timeline（单人估算） |
| ---- | ---- | ---- | ---- |
| **MVP** | 1 个 overworld 区域 + 1 地下层 + 1 boss（3 阶段）+ ~6 武器 | 本地 2P 合作 overworld 探索 + 地下层 boss-rush + 地下层 roguelite 重试 | 约 2–4 个月（自原 4–8 周拉长）|
| **Vertical Slice** | + 在线合作（PC/WebGL）、UI/菜单、1–2 件新武器 + 1 新 overworld 区域、打磨 | + netcode、大厅、基础成长 | +4–6 周 |
| **Alpha** | + 更多 overworld 区域/地下层/boss 变体、更多武器、难度模式、遍历能力门 | + 困难模式、单人 bot 搭档、遍历门 | +6–10 周 |
| **Full Vision** | 完整 overworld 大地图、小型 boss 阶梯（3–4 形态）、完整武器名册、在线 + PvP 调味、meta 成长 | + PvP 模式（调味）、meta 成长 | +3–6 个月 |

> **时间线诚实声明 Timeline honesty**：MVP 自原"数周"拉到约 2–4 个月——overworld
> 区域 + 地下层 procgen + 世界敌人 + 两层相机/run-state 是实质新增工作。与 `/start`
> 管线一致：原型/MVP → 验证 → vertical slice → production。overworld 探索 + 地下层
> procgen 各自需 prototype 验证再投入生产。

---

## 后续步骤 Next Steps

推荐路径：**原型优先（Path B）** —— 敏捷街机坦克手感是成败关键（已 PROCEED）；
**概念扩展新增两项未验证**（overworld 探索乐趣、地下层 procgen），各自需小型 prototype。

1. `/setup-engine` 配置 **Unity**（已完成）
2. `/prototype tank-boss-feel` —— 已完成，PROCEED
3. **新增 prototype（待办）**：
   - `/prototype overworld-exploration` —— 验证 overworld 探索乐趣（开车穿世界 +
     POI 发现 + 世界敌人），1–3 天 throwaway
   - `/prototype dungeon-procgen` —— 验证地下层房间 procgen + 连接自然度，1–3 天 throwaway
4. `/art-bible` —— 视觉身份（含 overworld 导航可读性原则）
5. **`/map-systems` 重跑或扩展** —— 加入 4 新系统（Overworld World、World Enemies、
   Dungeon Generation、Dungeon Descent）+ 标注既有系统重新映射（Arena→地下层房间+boss 场；
   Tank Loco→两层开车；Combat→世界+地下层+boss 敌人；Run Manager→跨层 run；Camera→两层取景）
6. `/design-system [system]` —— 按依赖顺序撰写各系统 GDD（既有 4 份 + 4 新系统 + 其余）
7. `/create-architecture` —— 主架构蓝图 + 必需 ADR 清单（netcode 模型 + overworld/dungeon-gen 架构）
8. `/architecture-decision (×N)` → `/architecture-review` → `/gate-check`
9. `/vertical-slice` —— 在投入 sprint 前验证生产就绪度

- [x] `/setup-engine` (Unity)
- [x] `/prototype tank-boss-feel` (PROCEED)
- [ ] `/prototype overworld-exploration`（新——验证探索乐趣）
- [ ] `/prototype dungeon-procgen`（新——验证 procgen）
- [ ] `/art-bible`
- [ ] `/map-systems`（扩展：+4 新系统 + 既有重新映射）
- [ ] `/design-system` ×N（既有 4 + 4 新 + 其余）
- [ ] `/create-architecture` → `/architecture-decision` → `/architecture-review` → `/gate-check`
- [ ] `/vertical-slice` → `/playtest-report` → `/create-epics` → `/create-stories` → `/sprint-plan`
