# Main-menu button images

The captions on the main menu (报告预览, 打开测试, 监测历史, 设置) are **painted into
PNGs**, not drawn from a string table. The chain is:

```
UI\Controls\MainMenu.cs        printButton.Image = ResourcesUtils.GetImageByName(ButtonImages.PrintMenuItem(state))
BSPResources (libs\)           -> ResourceManager.GetResourceName("PrintMenuItem.Default", ...)
runtime\Resources\*.lang       <Image name="PrintMenuItem" state="Default" resourceName="PrintMenuItem_cn_white" />
Properties\Resources.resx      <data name="PrintMenuItem_cn_white" ...> — the PNG, BinaryFormatter-serialized
```

So the `.lang` file only maps a *logical* button state to a resource **name**; the
text itself lives in the exe's embedded `Properties.Resources`. Renaming a menu
button means regenerating three PNGs (`_white` = default, `_hover`, `_click`) —
the same-named `.lang` `<Label>` (e.g. `Print`) is a **message-box title** used
elsewhere and changing it does not touch the menu.

Unlike StressILSpy, this repo's `.lang` files are **plain XML** — the
`BSPResources.dll` in `libs\` does not decrypt them (Stress's build does, with a
hard-coded `"bspresources"` key). Edit them directly.

The PNGs in this folder are the generated replacements that were patched into the
resx, kept so the change is reviewable without decoding base64.

## Workflow

```bash
# 1. pull the current images out of the resx
powershell -NoProfile -File tools/ExtractMenuImages.ps1 \
  -Resx HyperQAnalysisRest/Properties/Resources.resx -OutDir <dir> \
  -Names PrintMenuItem_cn_white,PrintMenuItem_cn_hover,PrintMenuItem_cn_click

# 2. re-caption each one (keeps the original background and icon pixels,
#    re-centres the icon+caption group the way the shipped buttons are centred)
powershell -NoProfile -File tools/RebuildMenuButton.ps1 \
  -In <dir>/PrintMenuItem_cn_hover.png -Out <out>/PrintMenuItem_cn_hover.png \
  -Text "报告预览" -FontFamily "Microsoft YaHei" -FontSizePx 13 -AntiAlias

# 3. write them back into the resx (surgical: only those <value> elements change)
powershell -NoProfile -File tools/PatchResxImages.ps1 \
  -Resx HyperQAnalysisRest/Properties/Resources.resx -ImageDir <out> \
  -Names PrintMenuItem_cn_white,PrintMenuItem_cn_hover,PrintMenuItem_cn_click

# 4. after building, confirm the exe really carries them (32-bit PS — the exe is x86)
C:/Windows/SysWOW64/WindowsPowerShell/v1.0/powershell.exe -NoProfile -ExecutionPolicy Bypass \
  -File tools/DumpExeImage.ps1 -Exe bin/x86/Debug/net48/HyperQAnalysisRest.exe \
  -Name PrintMenuItem_cn_hover -Out <png>
```

## Notes that matter

- **Font.** The shipped Chinese captions were matched against the untouched
  `OpenMenuItem_cn_hover` (打开测试, the other four-character button) by re-rendering
  it and pixel-comparing. `Microsoft YaHei` at **13 px** with `AntiAliasGridFit`
  reproduces the anti-aliased strokes; SimSun/JhengHei at 13 px hit the same ink
  box but render as hard-edged bitmaps and look wrong next to the originals. This
  is a build-time asset step, so the font only has to exist on the machine doing
  the edit.
- **Layout.** Shipped buttons put the icon and caption 10 px apart and centre the
  pair in the 145 px button; `RebuildMenuButton.ps1` reproduces that, so a caption
  that changes length shifts the icon too (as it must — compare 打开测试).
- **Serialization.** Entries in `Properties\Resources.resx` are
  `mimetype="...object.binary.base64"`, i.e. a BinaryFormatter-serialized `Bitmap`.
  `ResXResourceWriter` would instead emit the `bytearray.base64` form, which does
  not match the mimetype already on the entry and makes the whole resx unreadable
  (`ResXResourceReader` then throws "The input stream is not a valid binary
  format"). `PatchResxImages.ps1` uses `BinaryFormatter` directly for that reason.
  Re-check with a full read of the resx after patching — all 106 entries should
  still deserialize as bitmaps.
- **`runtime\Resources\` is `!Exists`-seeded.** `EnsureRuntimeFolders` copies a
  `.lang` into the output only when it is not already there, so after editing one
  also copy it over `bin\x86\Debug\net48\Resources\` (and `bin\x86\HyperQ Rest\net48\Resources\`)
  or the running app keeps the old strings.

The same tooling and the Stress-side counterpart of these images live in
`E:\git\StressILSpy\tools\` (which additionally carries `LangCipher.ps1` for that
repo's encrypted `.lang` files).
