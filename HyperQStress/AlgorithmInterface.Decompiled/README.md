# AlgorithmInterface.dll — decompiled source (REFERENCE ONLY, does not compile)

This folder holds the ilspycmd 8.2 (`-lv CSharp7_3`) output for the deployment
binary `AlgorithmInterface.dll` (v1.0.7936.34612, x86). Unlike every other
project in this solution, this output **cannot be rebuilt into a working DLL**,
which is why it is kept as browsable reference source and is NOT a buildable
project. The solution keeps referencing the binary at `libs\AlgorithmInterface.dll`.

## Why it cannot be rebuilt

`AlgorithmInterface.dll` is a **mixed-mode C++/CLI assembly** (CorFlags 0x10,
ILONLY = false, native entry point), not a pure .NET assembly:

- The managed API (`AlgorithmInterface.HyperQEngineAdaptor`, `ECGData`,
  `SegmentData`, `RCQData`, ...) is a thin layer of IL over **native x86 C++
  code embedded in the DLL itself** ("IJW" interop). `<Module>.cs` shows 57
  thunks marked `[DllImport("")] [MethodImpl(Unmanaged, MethodCodeType.Native)]`
  — their bodies are compiled machine code that ILSpy cannot express in C#.
- 113 native global data items are emitted only as
  `/* Not supported: data(...) */` placeholders.
- The output includes C++ RTTI descriptors, CRT startup machinery
  (`<CrtImplementationDetails>`), and raw C types (`_iobuf`, `_GUID`,
  `HWAVEOUT__`, `std::`), none of which are valid C#. The generated project
  does not even parse (C-style function-pointer signatures), let alone link.
- The embedded native code imports **`BSP_Engine_Algorithm.dll`** (itself a
  mixed-mode C++/CLI DLL whose algorithm classes are IL — see
  `BSP_Engine_Algorithm.Decompiled\`) plus `WINMM.dll`, calling C++ member functions via
  `thiscall` — vtable-level interop that has no C# equivalent.

Rebuilding this DLL requires the original C++/CLI sources and the
`BSP_Engine_Algorithm` headers, which are not recoverable from the binary.

## What is useful here

- `AlgorithmInterface/` — the managed API surface the C# projects call
  (`HyperQEngineAdaptor` is the entry point used by `DataManager` and the
  data handlers). Method bodies show how managed calls marshal into the
  native structs.
- `BspAlgorithm.cs`, `SegmentDataStruct.cs`, `RCQSummary.cs`, `STSummary.cs`,
  `CAvgEcg.cs`, `ICMILead.cs`, `ICMISummary.cs`, `TestInfo.cs`,
  `Arrhythmia.cs`, `STParams.cs` — the native struct layouts exchanged with
  the engine.
- `-Module-.cs` — the full list of native function signatures the wrapper
  calls (search for `MethodCodeType.Native`).

`AlgorithmInterface.csproj.reference-only` is the ILSpy-generated project file,
renamed so it can never be added to the solution or built by accident.
