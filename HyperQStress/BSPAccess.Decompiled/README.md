# BSPAccess.dll — decompiled source (REFERENCE ONLY, does not compile)

ilspycmd 8.2 (`-lv CSharp7_3 -usepdb`) output for the deployment binary
`BSPAccess.dll` (v1.0.7830.32133, x86, built 2021-06-09), decompiled together
with its matching deployment `BSPAccess.pdb`, so managed locals carry their
original names. Like `AlgorithmInterface.dll` (see
`AlgorithmInterface.Decompiled\README.md`), this is a **mixed-mode C++/CLI
assembly** (CorFlags 0x10, ILONLY = false): its managed API wraps native x86
code embedded in the DLL itself, so this output **cannot be rebuilt into a
working DLL**. It is kept as browsable reference source; the projects keep
referencing the binary at `libs\BSPAccess.dll`.

## What this DLL is

The native USB acquisition-hardware access layer for B.S.P.'s **HAD** device
family: FTDI-based device I/O (open/close, sampling setup, sample streaming,
revision/error queries). Consumed by the `DAQInterface` project's
`DAQInterface.HAD.*` classes (`HADECGInterface` calls `BSPAccess.Open`,
`GetFtdiVersion`, `GetRevision`, `GetError`, ...). It is required at compile
time by `DAQInterface`; at runtime it only matters when acquiring from real
HAD hardware — file-based analysis (Edan/Schiller/... readers) never touches
it.

## What is useful here

- `BSPAccess/` — the managed API namespace: `Driver` (the main device entry
  point), `DeviceSetup` (+ `SamplingRate`), `DeviceRevision`, `Status`,
  `SampleStatus`, `FtdiModemStatusWord`, `FtdiVersionNumbers`, error-code
  enums (`ImErrorCode`, `SamErrorCode`).
- Root-level enums (`DeviceErrorCodes`, `ETaskType`, `FtdiStatus`, ...) —
  interop value definitions.
- `-Module-.cs` — the native function signatures the wrapper thunks into
  (20 `MethodCodeType.Native` entries).

Everything under `-CppImplementationDetails-`, `-CrtImplementationDetails-`,
`-A0x...` (per-TU anonymous namespaces), `std/`, and `vc/` is C++/CLI
compiler machinery emitted by ILSpy for completeness — not valid C#.

`BSPAccess.csproj.reference-only` is the ILSpy-generated project file, renamed
so it can never be added to the solution or built by accident.

Note: `MortaraAccess.dll` (the other device-access binary, 2009) ships with
no PDB anywhere in the deployment, so a same-quality reference decompilation
of it was not produced.
