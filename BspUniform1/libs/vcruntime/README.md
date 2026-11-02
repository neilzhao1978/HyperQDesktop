# VC++ runtime (x86, app-local)

Microsoft Visual C++ 2015-2022 redistributable DLLs, version 14.51.36247.0, x86.
Copied from C:\Windows\SysWOW64 on 2026-10-26 (installed by the Microsoft VC++ x86 redistributable).
The exe project copies every DLL here into the exe folder, so the deployment needs no
VC++ redistributable installation. BSP_Engine_Algorithm.dll, AlgorithmInterface.dll and
BSPAccess.dll import MSVCP140/VCRUNTIME140; the rest of the set is for the launcher's side tools.
The Universal CRT (api-ms-win-crt-*, ucrtbase.dll) is part of Windows 10/11 and is not included.
To update: replace these files with the x86 set from a newer redistributable (all from one version).