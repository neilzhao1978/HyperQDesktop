# Call trace: `-edan -p -h` analysis run (XML → `_bsp` → auto-print)

Traces every call from process start to the generated result cache and printout for:

```
HyperQAnalysis.exe -edan -p -h "D:\testData\田大树-20260809-111952-43岁-男.xml"
```

The run parses the Edan XML, analyzes it with the native engine, writes
`D:\testData\田大树-20260809-111952-43岁-男_bsp`, auto-prints the report, and exits.
Line numbers refer to this repository's decompiled source (verified 2026-08).

## Phase 1 — Startup (`HyperQAnalysis/Program.cs`)

1. `Program.Main` (`Program.cs:60`) — loads `Resources\*.lang`, `BSPAppSettings.InitSettings()`,
   configures log4net from `HyperQAnalysis.exe.config`.
2. `args.Length > 1`, so: `autoPrintMode = true` (`-p`), `hiddenMode = true` (`-h`), and
   `args[0] == "-edan"` selects the Edan branch (`Program.cs:158`):
   - `TestManager.GetInstance().DeviceType = DeviceType.Edan`
   - `new HyperQWin(args.Last(), args.Last(), skipLicenseValidation: false, autoPrintMode, hiddenMode)`
     — both the "meta file" and "ecg file" ctor parameters are the **same** XML path
   - hidden mode moves the window off-screen (`Top/Left = -size`, no taskbar), then
     `Application.Run(MainWinHandle)`

## Phase 2 — Window construction kicks off analysis (`HyperQAnalysis/HyperQWin.cs`)

3. `HyperQWin` ctor (`HyperQWin.cs:80`) — stores `_patientMetaFile` / `_ecgFile` (`:108`),
   creates `HQGUIHandler` (a GUI data handler that self-registers with the event bus), and ends
   with `backgroundWorkerProcess.RunWorkerAsync()` (`:118`); the worker's `DoWork` is wired to
   `CalcAnalysisWork` (`:968`).
4. `CalcAnalysisWork` (`HyperQWin.cs:304`) — verifies the input file exists, computes the cache
   name via `StoreTests.GetFileName` (`StoreTests.cs:242`): file name minus `.xml` plus `_bsp`
   → `田大树-20260809-111952-43岁-男_bsp`.
   - **If that `_bsp` file already exists, it is loaded (`LoadTest`) and Phases 3–5 are skipped**
     — no license check, no re-analysis.
   - Otherwise → `CalcAnalysis(_patientMetaFile, _ecgFile, null)` (`:315`).

## Phase 3 — Metadata parse + license (`HyperQWin.cs:370` `CalcAnalysis`)

5. `TestManager.PrepareMetaData` (`TestManager.cs:71`) → `new TestMetaData(...)`
   (`TestMetaData.cs:30`) → `Devices.GetDeviceTypeFromXml` picks **`EdanMetaDataParser`**
   (`TestMetaDataParsers/EdanMetaDataParser.cs`) → `Parse` fills `AnalysisTestInfo`,
   `PatientInfo` (田大树, 43, male), `ClinicInfo`. Tests longer than 60 minutes are rejected
   (`ParseStatus.FileTooLong`).
6. License check (`HyperQWin.cs:398-415`), since `SkipLicenseValidation == false`:
   - `ChecksValidHasp` (`:531`) → `BSPLicense.IsHaspConnected()` → **false**
     (HASP dongle support removed 2026-08; licensing is registry-only)
   - → `ChecksValidSoftHasp` (`:521`) → `RegistryHelper.HasAvailableTests` reads the
     StringCipher-encrypted counter under `HKCU\Software\BSP\HyperQ Stress-emu`
   - → `RegistryHelper.UseTest` **decrements the counter** and returns the remaining count
     as `numberOfTests`.

## Phase 4 — The analysis engine (`TestManager.cs:90` `Run` → `HyperQAnalysis/DataManager.cs`)

7. `DataManager.Init(DeviceType.Edan)` (`DataManager.cs:77`) → `SetDevice` →
   `DAQDevice.CreateDAQDevice` creates **`EdanECGInterface`** (inside the binary
   `DAQInterface.dll`). The `DataManager` singleton ctor (`:65`) had already created
   `HyperQEngineAdaptor.GetInstance()` (the mixed-mode `AlgorithmInterface.dll` wrapper over
   the native `BSP_Engine_Algorithm.dll` engine) and the five data handlers — `HQHandler`,
   `HRHandler`, `AveECGHandler`, `ExerciseEcgHandler`, `LeadResultHandler` — each of which
   registers itself with `EventsManager` in the `BaseDataHandler` ctor.
8. `DataManager.RunECGAnalysis(patientFile, ecgFile, startTime, numberOfTests)`
   (`DataManager.cs:102`):
   1. Engine setup: `SetParam(ES_ENERGY_FACTOR)`, `StartTest(pacemakerDetector)`,
      `SetOnlineDisplay(false)`.
   2. `EdanECGInterface.FileName = <xml>` / `StartTime` (`:143`), then
      `_ecgDevice.StartDevice()` — logs `EdanECGInterface - Processing File: ...` and parses
      the waveform XML.
   3. Worker thread runs `AnalysisWork` (`:309`): loop of `_ecgDevice.Read(...)` →
      `_transf.Convert(...)` → `_hyperQEngine.SetData(ecgData)`; every 10 s of samples
      (`ES_ANALYSIS_SEGMENT_DURATION`) → `RunEngineAnalysis` (`:342`):
      `_hyperQEngine.GetAnalyzedData()` (**native C++ computation** in BSP_Engine_Algorithm)
      returns a `SegmentData`, wrapped in an `AnalyzedDataEvent` and **published on
      `EventsManager`** (`:352`).
   4. `EventsManager.Publish` (`Events/EventsManager.cs:28`) fans each event out to every
      registered handler's `UpdateData`: `HQHandler` (HyperQ/RMS trend), `HRHandler`
      (heart-rate trend), `AveECGHandler` (averaged beats), `ExerciseEcgHandler`,
      `LeadResultHandler`, and `HQGUIHandler` (graphs).
   5. `SetProgressWin` (`:269`) skips the `ProgressWin` dialog in hidden mode (`:282`).
   6. After `thread.Join()`: `StopDevice()`, `_aveECGHandler.Foo()`, then `RepeatAnalysis`
      (`:262`) — passes `StartStress` / `StartRecovery` / algorithm target HR to the engine
      via `SetTestInfo` and calls `HQHandler.RecalculateData()`, a second scoring pass with
      the exercise phases known.

## Phase 5 — Writing the `_bsp` file (`TestManager.cs:110` → `StoreTests.cs:24`)

9. Back in `TestManager.Run`: `HQHandler.SaveLongAveECGData()`,
   `ExerciseECG.calculate_excercise_ecg_parameters()`, `LeadResults.update_lead_results()`,
   then **`StoreTests.Save(...)`**:
   - `bspFile = Path.Combine(<xml dir>, GetFileName(xml))` (`StoreTests.cs:39`) →
     **`D:\testData\田大树-20260809-111952-43岁-男_bsp` is created here** (`:40`)
   - one `XmlWriter` document `<HyperQTest>` containing, in order: `AnalysisTestInfos`,
     `PatientInfos`, `ClinicInfos`, `HQTrends`, `HRTrends`, `LongAveECGDatas`,
     `StressTestHistorys`, `LeadResults`, `ExerciseEcgs` — each section serialized by the
     object's own `Export(xmlWriter)`.
10. `BSPLicense.TestPerformed()` (`TestManager.cs:119`) — no-op since the registry counter was
    already consumed in Phase 3; then the "Analysis completed, results saved to ..." log.

## Phase 6 — Tail: auto-print and exit (because of `-p` and `-h`)

11. Back in `CalcAnalysisWork` (`HyperQWin.cs:335`):
    - `AutoPrintMode` → `PrintAnalysis()` → `PrintManager` loads `PrintPlugin.dll` →
      `MedicalAnalysisForm.AutoPrint()` → exports `reports\田大树_20260809_111952.xlsx`
      (name = patient + test start time) and prints the ECG page plus the rendered report
      pages as **one** print job (`PrintForm.Execute(ContinuationPrintDocument)`).
    - `HiddenMode` → `Invoke(Close())` (`:343`) → `Application.Run` returns → process exits.

## Binary boundaries

Steps inside `DAQInterface.dll` (Edan XML reading) and
`AlgorithmInterface.dll` / `BSP_Engine_Algorithm.dll` (the signal processing itself) are
binary-only; this trace shows their call surface. For the engine wrapper's internals see
`AlgorithmInterface.Decompiled\README.md`.
