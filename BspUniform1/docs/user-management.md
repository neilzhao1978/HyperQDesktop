# User management and signature images

The settings screen opens `BspUniform1/UserEditor.cs` (用户管理). Add and edit use
`BspUniform1/AddUserForm.cs` / `AddUpdateUserForm` (新增用户 / 修改用户).
Their layouts are in the corresponding `.Designer.cs` files and their Chinese
strings are in `UserManagementResources.resx`.

- The list is read-only. Use Add, Edit, double-click, or Delete; changes save
  immediately after confirmation. Escape closes or cancels a dialog.
- **登录名 and 用户名 (2026-11-09):** every user has a 登录名 (column `登录名`), which
  is what the login form checks, case-insensitively, with the password. The 用户名
  (still the table's key) is the name shown: in the launcher, on signatures and in
  `session.xml`, in `login_log`, and in the analyzers' 操作人员 list. The form asks for
  both: the login name is required, at most 32 characters and unique ignoring case
  (also a unique `COLLATE NOCASE` index, `user_login_name`); the user name stays at
  most 64 characters and unique. `UserManagementData.EnsureLoginNameColumn` adds the
  column to an older table and gives every user without a login name their user name,
  so existing accounts log in as before; it runs at startup (`DbConn.EnsureUserTable`)
  and when the user editor opens. If two older user names differ only in case, both
  get their login name but the index is not created (a warning is logged) until one
  is changed. Editing your own account updates the logged-in name, and republishes
  the session when the user name or the signature changed.
- User images are optional. Choose accepts JPEG (`.jpg`, `.jpeg`, `.jfif`), PNG,
  BMP (`.bmp`, `.dib`), GIF (first frame) and TIFF (`.tif`, `.tiff`; first page),
  up to 50 MB. The extension must be one of these and the content decides, so a JPEG
  named `.png` is accepted. WebP and HEIC are not: GDI+ cannot decode them.
  Validation runs in the file picker's `FileOk` event, before it accepts the
  selection. Invalid files leave the picker open and retain the previous image.
- A chosen file opens in the signature editor 我的签名 (`SignatureImageForm`; the
  image work is in `SignatureEditSession`), and 编辑图片… reopens the current image.
  - Top: the photo with a frame, which starts around the detected signature. Drag it
    to move, drag a corner to resize, or draw a new one outside it.
  - Below: the cut-out of the framed part on a checkerboard, as it will be stored.
  - 笔迹浓淡: the cut-out threshold. Paper brightness is estimated per part of the
    image, so photo shadows go too; left keeps more ink, right removes more.
  - 替换签名 picks another file, 取消修改 returns to the state on opening, 橡皮擦 with
    撤销 (5 steps) removes marks. Erasing goes into a mask, not into the source
    photo, because white marks would raise the estimated paper brightness around them.
  - 关闭 keeps the previous image. Images above 2,400 px on the longest side are
    scaled to that for editing.
- 保存签名 stores the cut-out as a **transparent PNG strictly below 102,400 bytes**
  (`UserImageStore.EncodePng`: at most 1,200 px, scaled down further if needed). An
  existing PNG signature saved again with no change is kept as it is. A JPEG signature
  from an earlier version keeps working as it is, opaque, until it is saved again in
  the editor. The value only reaches the database when the user form is saved.
- Saving copies the validated bytes to `UserImages/<generated-id>.png` (`.jpg` for an
  older JPEG) beside the application's `user.db`. The folder is created on the first
  image save and needs write permission for the app.
- `LoginSession` publishes the signature as `signature.png` (or `signature.jpg`) and
  names it in `session.xml`. The print plugins take the name from there and place the
  picture by its content (`ReportSignature.Place`), so analyzers and launcher must be
  updated together: an older plugin would place a PNG as a JPEG.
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
