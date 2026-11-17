# VC++ runtime (x86, app-local)

Microsoft Visual C++ 2015-2022 redistributable DLLs, version 14.51.36247.0, x86.
Copied from C:\Windows\SysWOW64 on 2026-10-26 (installed by the Microsoft VC++ x86 redistributable).
The launcher project copies every DLL here into its exe folder (System\), so the 32-bit side tools
(bsp.exe, bsp_mi.exe, ...) need no VC++ redistributable installation. The launcher itself is x64
since 2026-11-16 and needs none. Until 2026-11-16 BSP_Engine_Algorithm.dll, AlgorithmInterface.dll
and BSPAccess.dll imported MSVCP140/VCRUNTIME140; all three are gone, and the set is for the launcher's side tools.
The Universal CRT (api-ms-win-crt-*, ucrtbase.dll) is part of Windows 10/11 and is not included.
To update: replace these files with the x86 set from a newer redistributable (all from one version).