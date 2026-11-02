# Repository Guidelines

## Project Structure & Module Organization

This repository is a Visual Studio C# solution centered on `BspUniform1.sln`. The main WinForms application lives in `BspUniform1/` and targets `net48`. Root-level `.cs` and `.resx` files are legacy application files; prefer editing the project-scoped files under `BspUniform1/` when both exist. Tests are in `BspUniform1Tests/`. Supporting projects include `ECGConversion/`, `ECGViewer/`, `EcgDongshengWinForms/`, `LicenseServer/`, `HrOutput/`, `dataMasker/`, and `RamerDouglasPeuckerNetV2/`. UI images, templates, and localized resources are under `Resources/` and `BspUniform1/Resources/`. Configuration examples live in `Config/` and project `App.config` files.

## Build, Test, and Development Commands

- `dotnet restore BspUniform1.sln` restores NuGet packages for SDK-style projects.
- `dotnet build BspUniform1.sln -c Debug -p:Platform=x86` builds the solution for local debugging.
- `dotnet build BspUniform1.sln -c Release -p:Platform=x86` creates a release build matching the WinForms x86 target.
- `dotnet test BspUniform1Tests/BspUniform1Tests.csproj` runs the MSTest project.

Some project references point to sibling directories outside this repository, such as `..\CommonUtils` and `..\Persistence`; ensure those dependencies are available before building the full solution.

## Coding Style & Naming Conventions

Use C# conventions already present in the codebase: four-space indentation, braces on their own lines, PascalCase for types and public members, camelCase for local variables and parameters, and descriptive WinForms names such as `MainForm`, `Setting`, or `LicenseToolWindow`. Keep designer-generated changes in `.Designer.cs` files and user-facing strings/resources in `.resx` or resource folders. Avoid broad refactors when fixing isolated behavior.

## Testing Guidelines

Tests use MSTest with `[TestClass]` and `[TestMethod]`. Add tests under `BspUniform1Tests/` and name methods for the behavior being verified, for example `GetRestPeriodFile_ReturnsExpectedPart`. Replace scaffolded `Assert.Fail()` tests with real assertions before relying on the suite. Run `dotnet test BspUniform1Tests/BspUniform1Tests.csproj` before opening a pull request.

## Commit & Pull Request Guidelines

Recent history uses short, imperative commit messages such as `Add HIS connector and PDF settings` or `correct compile errors`. Keep commits focused and mention the affected area when useful. Pull requests should include a concise summary, build/test results, linked issues if applicable, and screenshots for WinForms UI changes. Call out configuration, database, license, or resource-template changes explicitly so reviewers can verify deployment impact.

## Security & Configuration Tips

Do not commit real credentials, license keys, patient data, or machine-specific paths. Treat `user.db`, app config files, generated `bin/` and `obj/` outputs, and packaged artifacts as sensitive unless the change intentionally updates a sample or template.

## External Database Notes

The Java backend MySQL connection targets host `wh.hyperq.xyz`, port `3306`, database `hyperq_back`, and username `root`. The JDBC URL options are `useTimezone=true`, `serverTimezone=GMT%2B8`, `useSSL=false`, `allowPublicKeyRetrieval=true`, and `characterEncoding=utf8`. Do not store the database password in repository files; obtain it from a secure local secret source when needed.
