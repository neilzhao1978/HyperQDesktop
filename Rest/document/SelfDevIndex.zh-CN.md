# SelfDevIndex —— “自研指数”

[`SelfDevIndex.cs`](SelfDevIndex.cs) 的说明文档。该指数是从 PrintPlugin 的 Excel
报告中“自研指数”一行（`RestMedicalAnalysisForm.CalculateNewHFMIo`）移植而来，
被引入 Rest 工程后，可作为自定义的每导联相对 ICMI 使用。

## 用途与调用位置

对于某一条 ECG 导联，该指数衡量该导联**高频 QRS 包络（envelope）**被“压凹”的
程度——即包络各波峰之间的凹陷/波谷面积有多大，并以包络整体幅度做归一化。指数越大，
表示低幅区（RAZ，Reduced-Amplitude Zone）越明显，而这正是 HyperQ 用来关联心肌缺血
的形态学特征。

它由 `HQHandler.CalcRelICMIFromEnvelope(lead, …)` 调用，在 `CalcICMIAlg` 中**仅当
启用 `USE_CUSTOM_ICMI` 时**（见 `bsp.properties` / `BSPAppSettings.UseCustomICMI`）
对每条导联执行一次。它的返回值会**替换原生引擎的相对 ICMI**，因此成为决定导联
阈值/临界着色以及阳性/阴性诊断所依据的数值（与 `HQ_RAZ_THRESHOLD` 和
`HQ_BORDERLINE` 比较）。

## 输入

来自 `HQHandler.GetEnvData(lead)` 的导联包络——长度为 `HF_DATA_LEN`（500）的包络
数组，其中超出范围的采样（`|v| > 100`）会被钳位为 0。这与 PrintPlugin 报告所读取的
数据源完全相同，因此其数值与 Excel“自研指数”一行完全一致。

## 公式

$$
\text{index} \;=\; \frac{\text{DentArea}(E)}{\sum E}\times 100
$$

其中 `E` 为去除首尾零采样后的包络，`∑E` 为其各采样之和，`DentArea` 为总的水平凹陷
面积（见下文）。

## 算法（`SelfDevIndex.Compute`）

1. **去除首尾零值**（`TrimZeroEdges`）：删除等于 `0` 的前导与末尾采样，提取出有效
   包络。若无剩余 → 返回 `0`。
2. **求和**：对裁剪后的采样求和。若和为 `0` → 返回 `0`（避免除零）。
3. **凹陷面积** = `Dent.CalculateTotalArea(E, sigma = 2.0)`（见下文）。
4. 返回 `(float)(dentArea / sum * 100)`。

## 凹陷面积（`Dent.CalculateTotalArea`）

在裁剪后的包络上运算，默认参数如下：

| 参数 | 默认值 | 含义 |
|---|---|---|
| `sigma` | `2.0` | 高斯平滑宽度 |
| `minAbsoluteAmplitude` | `0.1` | 波峰高度必须超过此值 |
| `minRelativeDepth` | `0.1` | 波谷下降幅度须 ≥ 盖顶高度的 10% |
| `minWidthSamples` | `5` | 两波峰之间至少相距 5 个采样 |
| `maxPeakRatio` | `4.0` | 两波峰高度之比须在 4 倍以内 |

步骤：

1. **高斯平滑**（`ApplyGaussianSmoothing`）：用半径为 `ceil(4·sigma)` 的归一化高斯核
   进行卷积（`sigma=2` 时半径为 8），并在数组边界处做钳位。平滑用于去除采样噪声，
   从而只识别真实的波峰/波谷。
2. **寻找波峰**（`FindPeaks`）：既是局部极大值、又超过 `minAbsoluteAmplitude` 的点。
3. **识别凹陷**（`IdentifyDents`）：对每一对相邻波峰 `(left, right)`：
   - 若两峰高度相差超过 `maxPeakRatio`（一个峰远高于另一个）则跳过。
   - 若两峰间距小于 `minWidthSamples` 则跳过。
   - 找出两峰之间的波谷（最小值）。令 `lid = min(leftHeight, rightHeight)`
     （盖顶高度）。
   - 若 `lid − valley < lid · minRelativeDepth`（下降过浅→视为噪声）则跳过。
   - **扫描区间**：从较低的那个波峰向较高的一侧延伸，直到包络首次回升到 `lid`
     以上，以此界定水平“盖顶”的跨度。
   - **面积** = 在扫描区间内对 `max(0, lid − envelope[k])` 求和——即水平盖顶线与其
     下方包络曲线之间所围成的面积。
4. **总面积** = 所有凹陷面积之和。

直观理解：在相邻两峰中较矮者的高度处画一条水平线（“盖顶”），凹陷面积就是这条线与
其下方包络凹陷之间所夹的区域。若存在多个凹陷（多对波峰），则将各面积相加。

## 边界情况

- 空输入、全零包络或和为零 → `0`。
- 单个波峰（内部无波谷）→ 没有波峰对 → `0`。
- 波谷过浅、过窄，或位于高度差异过大的两峰之间 → 被过滤掉（贡献为 `0`）。
- 长度远小于平滑核的极短包络可能被平滑成单个团块而得到 `0`；而真实包络（裁剪后的
  QRS 区段）足够长，`sigma=2` 可保留真正的凹陷。

## 合理性数值

在约 200 个采样的合成包络上验证：

| 包络 | 指数 |
|---|---|
| 两个波峰（约 10）且波谷较深 | ≈ 55.5 |
| 单个平滑波峰（无波谷） | 0 |
| 两个波峰且波谷较浅（下降约 18%） | ≈ 5.3 |

## 来源 / 说明

- 移植自 PrintPlugin 的 `WaveTools/DentAreaCalculator.cs`（`Dent`）与
  `RestMedicalAnalysisForm.TrimZeroEdges`；绘图部分（`SavePlot`、ScottPlot）未移植——
  只需要面积计算。
- 移植保留了原代码的修正：在凹陷识别前先对数据平滑（`IdentifyDents` 接收平滑后的
  数组）。
- 此处的数值未经临床标定；由阈值（`HQ_RAZ_THRESHOLD`、`HQ_BORDERLINE`）决定该指数
  如何映射到阳性/临界/阴性。
