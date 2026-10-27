# Settings form

`BspUniform1/Setting.Designer.cs` uses the same colors and button styling as the
user-management forms. Chinese labels are stored in `BspUniform1/Setting.resx`.

The resizable form groups settings into applications, data and system connections,
and interface and users. Path fields expand with the window and retain full-path
tooltips. Smaller windows scroll the settings while the footer stays visible.
Enter activates Save; Escape cancels. Restore Defaults stays on the left, with
Cancel and Save on the right.

Existing configuration keys, defaults, file/folder selection handlers, user
management, and persistence logic in `Setting.cs` are unchanged. Restored defaults
are persisted only when Save is used. No database, license, deployment template,
or sample configuration changes are required.

![Settings form with demonstration paths](settings-form.png)

## Validation

- `dotnet build BspUniform1.sln -c Debug -p:Platform=x86 --no-restore` passed
  with 47 existing dependency and compiler warnings and no errors.
- `dotnet test BspUniform1Tests/BspUniform1Tests.csproj --no-restore` ran 20 tests:
  17 passed and the three existing `Assert.Fail()` placeholders in
  `FileSeparatorTests.cs` failed.
- An isolated WinForms smoke harness rendered the built form at default,
  minimum, and wider sizes. It checked all seven path fields and browse buttons,
  footer visibility, horizontal fit, expanding fields, Save/Cancel keyboard
  bindings, Restore Defaults, cancellation without persistence, saving the data
  path and interface type, and refreshing the main form's data-path label.
  Its executable configuration and demonstration paths were kept in a temporary
  directory; the application configuration and database were not used.
