# SQLite for the print plugin

`System.Data.SQLite.dll` (1.0.118, the net46 build) and its native engine `x64\SQLite.Interop.dll` (the net46 build; `x86\` until the suite moved to x64 on 2026-11-16), from the NuGet package `Stub.System.Data.SQLite.Core.NetFramework` 1.0.118. They are byte-identical to the copies the launcher (BspUniform1) ships, so both processes use the same SQLite on the same `user.db`.

The print plugin reads the launcher's medicine list (table `medicine` in `user.db`) for the 48小时内用药 field (`PrintPlugin\MedicineCatalog.cs`). It references the managed DLL with `Private=false`; the exe project copies both files next to the exe: `System.Data.SQLite.dll` beside it and `SQLite.Interop.dll` in `x64\`, where System.Data.SQLite looks for its native engine in a 64-bit process.

SQLite is public domain (https://www.sqlite.org/copyright.html). The same files are in the Stress analyzer's `libs\sqlite\`.
