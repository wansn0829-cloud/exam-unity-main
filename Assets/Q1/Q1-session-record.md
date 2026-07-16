# Q1 代码 Review 会话记录

## 元信息
- **项目**:exam-unity-main
- **范围**:Q1 —— 10×10 可控随机颜色矩阵
- **时间**:2026-07-15 ~ 2026-07-16
- **运行模型**:glm-5.1(经 Claude Code)
- **涉及文件**:
  - [Assets/Q1/Q1.cs](Assets/Q1/Q1.cs)
  - [Assets/Q1/GridFactory.cs](Assets/Q1/GridFactory.cs)
  - [Assets/Q1/ColorPlanner.cs](Assets/Q1/ColorPlanner.cs)
- **结论**:核心概率计算逻辑正确;识别并修复 5 个问题(详见 [Q1-review.json](Q1-review.json))。

---

## 时间线

### 1. 开场:模型确认
- 用户询问当前所用模型 → 确认为 **glm-5.1**(基础/Pro 版本环境未标注)。

### 2. Q1 计算逻辑整体 Review
- 用户请求 review Q1 的计算逻辑。
- 读取 Q1.cs / GridFactory.cs / ColorPlanner.cs,逐条核对题目要求与代码。
- **总体结论**:坐标映射、X/Y 归属、同色加成、概率和=1 均正确。识别出 5 个问题(1 高危 bug、2 潜在 bug、1 语义歧义、1 重复代码)。

### 3. 问题 1:JudgeGridVaild 边界判断
- **用户**:先改 1。
- **分析**:原判断用 `m_gridArray.Length`(=100,网格总数)而非单边边长(10),仅因 m/n 天然落在 [0,9] 才碰巧正确。
- **方案**:引入字段 `gridFactor`,在 `ColorCalculate` 开头 `gridFactor = factor`;判断改为 `x>=0 && x<gridFactor && y>=0 && y<gridFactor`。不改 10 个调用点,改动最小。
- **改动**:ColorPlanner.cs 三处(加字段、赋值、改判断)。

### 4. 问题 2:概率归一化(多轮讨论)
- **用户**:问"先归一化再采样"含义。
- **解释**:`Math.Clamp(p,0,1)` 只压单个值,不保证五色和=1;出口应改为 `p[i] = w[i] / Σw`。给 A(出口归一)/ B(输入校验)两案。
- **用户**:选 A → 实现出口归一(拷贝→求和→÷sum→PickIndex)。
- **用户**:质疑出口 `Math.Max(w,0)` 冗余(值必 ≥0) → 确认冗余并删除。
- **用户**:问 Kind 1 clamp(锚点色)是否也该删。
- **分析**:去掉可让越界忠实反映加成比例(X=0.9/Y=0.2 时左色 73.3% 而非被 cap 成 71.4%)。
- **用户**:选"权重制取向" → 删除 Kind 1 clamp。
- **负输入讨论**:去掉 Kind 1 后允许负输入会使权重为负 → 加回 `Math.Max(w,0)` 兜底(此时不再冗余)。
- **用户**:问 Kind 2 clamp(其余色)是否保留 → 分析下限与 Math.Max 重复、上限不可达 → 删除。
- **最终链路**:锚点色裸权重(base+加成)、其余色裸 `(1−Σ锚点)/k`、出口 `Math.Max` 兜负 + ÷sum 归一。

### 5. 问题 4 / 规则 c (Z) 语义
- **用户**:Z 不要累加,认定基准概率就是 20%。
- 进入 plan mode,我提方案 `(float)1/colorCount + zFactor`。
- **用户**:认为"重新声明 base"像硬编码,拒绝;**自行改为相对抵消**:`colorChanceDic[topColor] = colorChanceDic[topColor] - yFactor - xFactor + zFactor`(代数 = base+Z,且 DRY)。
- **我**:确认正确(同色 ⇒ block1/2 必已加 Y、X ⇒ 抵消精确),加注释说明意图。

### 6. 问题 3:factor 去硬编码
- plan mode,方案:`int factor = 10` → `int factor` + Init 里 `factor = info.width`。
- 实现,GridFactory.cs 两处。10×10 行为不变,改尺寸自动正确。

### 7. 问题 5:合并 4 个重复分支
- plan mode,方案:抽 `RedistributeOthers(params Color[] keepColors)` helper(`keepColors.Length` 天然当除数),4 分支塌缩为 4 个一行调用;顺带 `topValid/leftValid/sameColor` 提前算一次,删 Debug.Log 与残缺注释。
- **用户**:想先看代码 → 展示完整重构后的 ColorCalculate + helper。
- **AskUserQuestion**:Debug.Log 删/留 → 用户选**删**。
- 实现:约 50 行 → 8 行,纯结构重构,五类格子概率公式逐项等价。

### 8. 分布验证方法讨论
- **用户**:如何抽样核对颜色分布。
- **解释关键陷阱**:链式生成 + 邻居随机 → 不能数原始频率,应数**匹配率**(P(本格==某邻色)= 基准+加成)。
- 给两法:① 蒙特卡洛 VerifyDistribution + V 热键;② 打日志看概率数组。
- **用户**:做法 1 试试 → 加入 VerifyDistribution + Update(V)。
- **用户**:把 V 去掉 → 删 Update。
- **用户**:VerifyDistribution 也删 → 删除。正式逻辑无调试残留。

### 9. 汇总产物
- 生成 [Q1-review.json](Q1-review.json):5 个问题结构化(id/title/category/severity/file/problem/rootCause/solution/status + keyDecisions)。
- 生成本会话记录(本文件)。

---

## 关键决策一览
| 决策点 | 选择 | 理由 |
|---|---|---|
| 问题 2 修法 | 出口归一(A) | 集中、正常情况零影响、越界自动收敛 |
| 概率取向 | 权重制(去 Kind 1/2 clamp) | 越界忠实反映加成比例 |
| 负权重兜底 | 保留 Math.Max(w,0) | 允许负输入时必需 |
| 规则 c (Z) | 非累加 = 基准+Z | 字面解读,用户自行用相对抵消实现 |
| Debug.Log | 删除 | 调试残留 |
| 验证代码 | 加后删 | 用完即清,无残留 |

---

## 本次会话产生的代码改动(汇总)
- **ColorPlanner.cs**:
  - 新增字段 `gridFactor`,边界校验改为按边长。
  - 出口增加归一化(Math.Max 兜负 + ÷sum)。
  - 去掉 Kind 1 / Kind 2 clamp(权重制)。
  - 规则 c 同色分支改为 `base+Z`(用户实现)+ 注释。
  - 新增 `RedistributeOthers` helper,4 分支合并;`topValid/leftValid/sameColor` 提前算;删 Debug.Log 与残缺注释。
- **GridFactory.cs**:`factor` 去硬编码,改由 `info.width` 派生。
- **Q1.cs**:无正式逻辑改动(验证用的 Update 已删除)。

## 产物清单
- [Q1-review.json](Q1-review.json) —— 5 个问题的结构化 JSON。
- [Q1-session-record.md](Q1-session-record.md) —— 本会话记录。

## 待办 / 未覆盖
- Q2、Q3 尚未 review(用户曾打开 Q3.cs,但未提出 review 请求)。
