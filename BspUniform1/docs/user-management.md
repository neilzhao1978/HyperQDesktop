# User management and signature images

The settings screen opens `BspUniform1/UserEditor.cs` (用户管理). Add and edit use
`BspUniform1/AddUserForm.cs` / `AddUpdateUserForm` (新增用户 / 修改用户).
Their layouts are in the corresponding `.Designer.cs` files and their Chinese
strings are in `UserManagementResources.resx`.

- The list is read-only. Use Add, Edit, double-click, or Delete; changes save
  immediately after confirmation. Escape closes or cancels a dialog.
- User images are optional. Choose accepts actual JPEG or PNG content matching a
  `.jpg`, `.jpeg` or `.png` extension, up to 50 MB. Everything is stored as a JPEG
  **strictly below 102,400 bytes**, because the print plugins place the signature
  as one: an upright JPEG under the limit is kept byte for byte; anything else is
  re-encoded and scaled down if needed, and PNG transparency becomes white.
  Validation runs in the file picker's `FileOk` event, before it accepts the
  selection. Invalid files leave the picker open and retain the previous image.
- A chosen file opens in the signature editor (`SignatureImageForm`; the image
  work is in `SignatureEditSession`), and 编辑图片… reopens the current image: drag
  to crop, 自动裁边, 去除背景 with a strength slider (paper brightness is estimated
  per part of the image, so photo shadows go too), erase with a brush, 撤销 (5
  steps) and 还原. The editor shows the result on white, as it prints. Cancel keeps
  the previous image; closing it with no edit keeps the chosen file as described
  above. Images above 2,400 px on the longest side are scaled to that for editing.
- The selected file is previewed in memory. Saving copies its validated bytes to
  `UserImages/<generated-id>.jpg` beside the application's `user.db`. The folder
  is created on the first image save and needs write permission for the app.
- Opening User Management adds `ImagePath TEXT NOT NULL DEFAULT ''` to an older
  SQLite `user` table if needed. Existing account fields are preserved. The
  database stores a relative image path, so deploy/back up `UserImages` together
  with `user.db`. No template or application configuration changes are needed.
- Cancel leaves the account and stored image unchanged. Replacing/removing an
  image or deleting a user cleans up the previous managed file only after the
  database change succeeds. A failed save restores the row and removes the new
  copy. Source files are never removed.
- When editing, leave both password boxes empty to retain the existing password.
  A supplied new password must match its confirmation. Username and password
  limits remain eight characters.

Build with `dotnet build BspUniform1.sln -c Debug -p:Platform=x86`. Run the new
regression tests with:

```powershell
dotnet test BspUniform1Tests/BspUniform1Tests.csproj --filter FullyQualifiedName~UserManagementTests
```

The test project targets x86 to match the WinForms app. Tests use temporary
databases and generated images, never the application's existing `user.db`.
The full suite also includes three pre-existing `FileSeparatorTests` scaffolds
that call `Assert.Fail()`.
