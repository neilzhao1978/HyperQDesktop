# Stress Exam XML Splitter

A standalone Windows Forms utility for splitting an AnnotatedECG stress recording
into **静息 / 运动 / 恢复**. Targets .NET Framework 4.8 and has no dependency on the
main BspUniform1 app, analyzer, license, database, or external NuGet packages.

## Build and run

From the repository root:

```powershell
dotnet build StressExamSplitter/StressExamSplitter.csproj -c Release
./StressExamSplitter/bin/Release/net48/StressExamSplitter.exe
```

An optional XML path can be passed as the single command-line argument. The
default AnyCPU build uses a 64-bit process on 64-bit Windows for large recordings.

1. Choose an XML file or drag it into the window.
2. The two timeline markers default to the exercise start/end offsets in the
   file. Drag either marker or enter its elapsed time in seconds. The slider
   supports arrow keys; Space switches the active marker, Shift speeds movement,
   and Home/End move it to its allowed limit. Reset restores the initial values.
3. Check the three phase durations and filenames, then click **导出三个 XML 文件**.
4. Outputs go directly beside the source: `<name>_rest.xml`, `<name>_exe.xml`,
   and `<name>_rec.xml`. Existing outputs require confirmation before replacement.

## XML and boundary behavior

- Reads the same main-series `component/series/component/sequenceSet/component/sequence/value/digits`
  data as `BspUniform1/FileExtractor.cs`. Supports the HL7 `urn:hl7-org:v3`
  namespace (any prefix) and unqualified AnnotatedECG elements.
- Reads the EDAN two-number exercise range in a root `effectiveTime` child value,
  as the old extractor does. Unlike the old code, whitespace and trailing
  comments do not affect detection. Missing or invalid ranges produce a visible
  warning and editable thirds; they are never silently treated as detected times.
- Uses `TIME_RELATIVE` / `TIME_ABSOLUTE` sampling increments in s, ms, or us.
  Without an increment it uses the old extractor's 1000 Hz convention and shows
  that assumption in the window. Invalid intervals and unsynchronized leads or
  sequences are rejected.
- Markers snap to sample boundaries, with at least one sample in every phase.
  The ranges are `[0, start)`, `[start, end)`, and `[end, sampleCount)`.
  No samples are lost or repeated, including samples at either marker. All of
  exercise is exported, without the old file-size threshold or duration limit.
- Copies patient information and other metadata unchanged. Recognized recording
  and series timestamps, absolute sample heads and scalar duration widths are
  adjusted for each segment. Every part is a resting recording, so every
  exercise range in the file becomes `0 0`, the root's and the copies in the series
  and derived series alike; the analyzers treat a non-zero onset as a stress test.
  Derived waveforms,
  annotations, and prior analysis are preserved as metadata, not recalculated.
- The source is never written. Three temporary outputs are completed before
  committing the result. Failed replacement rolls back earlier replacements;
  cleanup never deletes the source file. A failed rollback reports retained
  backup paths.

## Tests

The focused test project builds independently of the analyzer:

```powershell
dotnet test BspUniform1Tests/StressExamSplitter.Tests/StressExamSplitter.Tests.csproj
```

Tests generate synthetic recordings in temporary folders. They verify defaults,
custom boundaries, all-lead sample continuity, metadata timing, supported units,
format errors, overwrite/rollback, cancellation, marker limits, and the GUI flow.
Both the utility and its tests are included in `BspUniform1.sln`.
