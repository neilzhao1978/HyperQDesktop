# Repository Guidelines

## Project Structure & Module Organization

This repository is a decompiled/source-reconstructed .NET Framework Windows Forms solution for the Stress HyperQ analyzer. The root solution is `HyperQAnalysis.sln`.

- `HyperQAnalysis/` contains the main WinForms app, UI, handlers, settings, printouts, and metadata parsers.
- `HyperQAnalysisCli/` contains the headless batch analyzer.
- `Persistence/`, `CommonUtils/`, `License/`, `GUIUtils/`, `BSPResources/`, and `DAQInterface/` are supporting class-library projects.
- `PrintPlugin/` is the report/Excel print plugin and the only non-SDK-style project with NuGet `PackageReference`s.
- `AlgorithmInterface.Decompiled/` and `BSPAccess.Decompiled/` are reference-only decompiled sources; do not treat them as buildable projects.
- `runtime/` is the tracked runtime template copied into `bin/` after builds. `libs/` holds vendored binary references. `tools/` holds PowerShell helpers for resource/image updates.

## Build, Test, and Development Commands

- `msbuild HyperQAnalysis.sln -restore -p:Configuration=Debug -p:Platform=x86` builds the solution and restores PrintPlugin packages.
- `msbuild HyperQAnalysis.sln -restore -p:Configuration=Release -p:Platform=x86` creates a release build.
- `bin\x86\Debug\net48\HyperQAnalysis.exe` runs the GUI after a successful Debug build.
- `bin\x86\Debug\net48\HyperQAnalysisCli.exe <file-or-folder>` runs batch analysis from the CLI.

Use Visual Studio 2022/MSBuild. The application is x86 because it depends on native/mixed-mode engine components; avoid launching outputs outside `bin\x86\...\net48`.

## Coding Style & Naming Conventions

Use C# 7.3 and match the surrounding decompiled style. Keep WinForms namespaces aligned with folder paths so designer resources keep stable manifest names. Preserve existing indentation and avoid broad cleanup of decompiler-generated locals such as `text2`, `flag`, or `num3` unless refactoring is explicitly requested.

## Testing Guidelines

There are currently no automated test projects or test framework references. Validate changes by building the full solution and running the affected GUI or CLI path. For resource changes, follow `tools/README.md` and verify the rebuilt executable uses the updated resources.

## Commit & Pull Request Guidelines

Recent commits use short imperative subjects, for example `Store the Resources.*.lang files as plain XML`. Keep commits focused and describe user-visible behavior or build/runtime impact. Pull requests should include a concise summary, validation steps, linked issues when available, and screenshots or sample outputs for UI, report, or resource changes.

## Security & Configuration Tips

Do not commit generated `bin/`, `obj/`, `.vs/`, logs, or local user files. Keep runtime dependencies in `runtime/` intentional: missing `Resources/`, templates, native DLLs, or config files can cause silent startup failures.
