# hyperq-analyze：HyperQ 新引擎最小运行包

由心电文件生成原 HyperQ Analyzer 格式的 `_bsp`。

```bash
pip install -r requirements.txt
python analyze A.XML a_bsp
```

- **输入**：
  - Edan XML，静息或运动。按 XML 里的 `exerciseTime` 自动判断：第 1 个数 > 0 为运动，否则为静息。
  - Schiller 格式（静息）：元数据 `*.xml`，同名的 `*.ful` 波形放在同一目录。
- **输出**：与原软件相同格式的 `_bsp`。静息为 UTF-8 带 BOM、每个属性一行；运动属性同行、不带 BOM。
- **配置**：默认值，见 `analyze/config.py`，取自现版本原软件实际使用的参数：
  - 静息：阈值 8、最少阳性导联 4、MaxQRS 200；
  - 运动：OnSet −100、OffSet 20、MaxQRS 119、相对 / 绝对下降 50 / 1、最少阳性导联 3、最少有效导联 9；
  - 工频 50 Hz。
- **依赖**：Python 3.10–3.13、numpy 2.2.6、numba 0.68.1。
  - numba 用于加速，不装结果完全相同，但单例要几十分钟；
  - 装了 numba，单例静息约 10 秒、运动约 30 秒。首次运行要编译，会更慢。

## 一致性

新引擎由原软件 `BSP_Engine_Algorithm.dll`（Rest 388b5346、Stress 42e42c8f）及应用层逐句移植。

用现版本原软件生成的 20 份 `_bsp`（10 位受检者，静息 + 运动）验证：生成的 `_bsp` 与原软件**逐行一致**。只有 UniqueId 和 Created / Modified 例外，它们每次生成都不同。

## 分析软件的引擎（2026-11-16）

C# 移植版（`csharp\`）同时编译成托管的 `AlgorithmInterface.dll`（`csharp\AlgorithmInterface\`），接口与原 C++/CLI 封装相同，
运动、静息两个分析软件及其命令行工具改用它，不再需要 `BSP_Engine_Algorithm.dll` 和 `hasp_windows_84934.dll`。2026-11-16 起整个软件改为 64 位（x64），静息版不再支持加密狗（其接口 `hasp_net_windows.dll` 只有 32 位版本），只用注册表软件许可。
详见 `csharp\README.md`。

## 目录

```
analyze/            入口（__main__.py）、默认配置、_bsp 写出、报告结论
analyze/pyhq/       引擎（逐句移植）
fixtures/           引擎运行时参数快照（与病例无关）
```
