using BspUniform1;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace BspUniform1Tests
{
    [TestClass]
    public class UserManagementTests
    {
        private string directory;
        private string databaseFile;
        private SQLiteConnection connection;
        private UserImageStore store;

        [TestInitialize]
        public void Initialize()
        {
            directory = Path.Combine(Path.GetTempPath(), "BspUserTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            databaseFile = Path.Combine(directory, "user.db");
            connection = new SQLiteConnection(new SQLiteConnectionStringBuilder
            {
                DataSource = databaseFile, Pooling = false
            }.ToString());
            connection.Open();
            Execute("CREATE TABLE [user] (用户名 TEXT PRIMARY KEY, 密码 TEXT, 角色 TEXT)");
            Execute("INSERT INTO [user] VALUES ('alice', 'secret', 'doctor')");
            store = new UserImageStore(databaseFile);
        }

        [TestCleanup]
        public void Cleanup()
        {
            connection?.Dispose();
            if (directory != null && Directory.Exists(directory))
            {
                Directory.Delete(directory, true);
            }
        }

        [TestMethod]
        public void EnsureImagePathColumn_PreservesExistingUsersAndCanRunTwice()
        {
            UserManagementData.EnsureImagePathColumn(connection);
            UserManagementData.EnsureImagePathColumn(connection);
            Assert.AreEqual("secret", Scalar("SELECT 密码 FROM [user] WHERE 用户名 = 'alice'"));
            Assert.AreEqual("", Scalar("SELECT ImagePath FROM [user] WHERE 用户名 = 'alice'"));
        }

        [TestMethod]
        public void EnsureLoginNameColumn_GivesExistingUsersTheirNameAndCanRunTwice()
        {
            Execute("INSERT INTO [user] VALUES (' Bob ', 'pw', 'nurse')");
            Assert.AreEqual(2, UserManagementData.EnsureLoginNameColumn(connection));
            Assert.AreEqual(0, UserManagementData.EnsureLoginNameColumn(connection));
            Assert.AreEqual("alice", Scalar("SELECT 登录名 FROM [user] WHERE 用户名 = 'alice'"));
            Assert.AreEqual("Bob", Scalar("SELECT 登录名 FROM [user] WHERE 用户名 = ' Bob '"));
            Assert.AreEqual("secret", Scalar("SELECT 密码 FROM [user] WHERE 用户名 = 'alice'"));
        }

        [TestMethod]
        public void EnsureLoginNameColumn_MakesLoginNamesUniqueIgnoringCase()
        {
            UserManagementData.EnsureLoginNameColumn(connection);
            Assert.ThrowsException<SQLiteException>(() =>
                Execute("INSERT INTO [user] (用户名, 密码, 角色, 登录名) VALUES ('Alice Two', 'pw', 'nurse', 'ALICE')"));
        }

        [TestMethod]
        public void EnsureLoginNameColumn_LeavesDuplicateNamesLoggable()
        {
            // Two older user names that differ only in case: both get a login name, no index.
            Execute("INSERT INTO [user] VALUES ('ALICE', 'pw', 'nurse')");
            Assert.AreEqual(2, UserManagementData.EnsureLoginNameColumn(connection));
            Assert.AreEqual("ALICE", Scalar("SELECT 登录名 FROM [user] WHERE 用户名 = 'ALICE'"));
        }

        [TestMethod]
        public void SaveUser_StoresLoginNameSeparatelyFromUserName()
        {
            WithUsers((table, adapter) =>
            {
                UserManagementData.SaveUser(table, adapter, null, "张医生", " zhang ", "pass", "doctor", false, null, store);
                Assert.AreEqual("zhang", Scalar("SELECT 登录名 FROM [user] WHERE 用户名 = '张医生'"));

                // Renaming keeps the login name; a login name given replaces it.
                DataRow row = table.Select("用户名 = '张医生'")[0];
                UserManagementData.SaveUser(table, adapter, row, "张主任", "", "doctor", false, null, store);
                Assert.AreEqual("zhang", Scalar("SELECT 登录名 FROM [user] WHERE 用户名 = '张主任'"));
                UserManagementData.SaveUser(table, adapter, row, "张主任", "zhangzr", "", "doctor", false, null, store);
                Assert.AreEqual("zhangzr", Scalar("SELECT 登录名 FROM [user] WHERE 用户名 = '张主任'"));
                Assert.AreEqual("pass", Scalar("SELECT 密码 FROM [user] WHERE 用户名 = '张主任'"));
            });
        }

        [TestMethod]
        public void SaveUser_WithoutLoginNameUsesTheUserNameForNewUsers()
        {
            WithUsers((table, adapter) =>
            {
                UserManagementData.SaveUser(table, adapter, null, "bob", "pass", "nurse", false, null, store);
                Assert.AreEqual("bob", Scalar("SELECT 登录名 FROM [user] WHERE 用户名 = 'bob'"));
            });
        }

        [TestMethod]
        public void ReadStored_AcceptsJpegAndReleasesSourceFile()
        {
            byte[] expected = CreateJpeg();
            string path = Path.Combine(directory, "source.JPEG");
            File.WriteAllBytes(path, expected);
            byte[] actual = UserImageStore.ReadStored(path);
            File.Delete(path);
            CollectionAssert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void ReadStored_RejectsAtOrAbove100Kilobytes()
        {
            string path = Path.Combine(directory, "large.jpg");
            foreach (int length in new[] { 100 * 1024, 100 * 1024 + 1 })
            {
                File.WriteAllBytes(path, new byte[length]);
                Assert.ThrowsException<InvalidDataException>(() => UserImageStore.ReadStored(path));
            }
        }

        [TestMethod]
        public void ReadStored_AcceptsValidJpegOneByteBelowLimit()
        {
            byte[] bytes = CreateJpeg();
            Array.Resize(ref bytes, 100 * 1024 - 1);
            string path = Path.Combine(directory, "boundary.jpg");
            File.WriteAllBytes(path, bytes);
            Assert.AreEqual(100 * 1024 - 1, UserImageStore.ReadStored(path).Length);
        }

        [TestMethod]
        public void ReadStored_RejectsEmptyCorruptAndRenamedPngFiles()
        {
            string path = Path.Combine(directory, "invalid.jpg");
            File.WriteAllBytes(path, new byte[0]);
            Assert.ThrowsException<InvalidDataException>(() => UserImageStore.ReadStored(path));
            File.WriteAllText(path, "not an image");
            Assert.ThrowsException<InvalidDataException>(() => UserImageStore.ReadStored(path));
            using (var image = new Bitmap(12, 12))
            {
                image.Save(path, ImageFormat.Png);
            }
            Assert.ThrowsException<InvalidDataException>(() => UserImageStore.ReadStored(path));
        }

        [TestMethod]
        public void ReadStored_RejectsOtherExtensionsEvenWithJpegContent()
        {
            string path = Path.Combine(directory, "image.png");
            File.WriteAllBytes(path, CreateJpeg());
            Assert.ThrowsException<InvalidDataException>(() => UserImageStore.ReadStored(path));
        }

        [TestMethod]
        public void EncodePng_ShrinksLargeImageBelowLimit()
        {
            using (var bitmap = new Bitmap(3000, 2000))
            {
                // Noise does not compress, so the first attempts are far above 100 KB.
                var random = new Random(1);
                for (int y = 0; y < bitmap.Height; y += 4)
                {
                    for (int x = 0; x < bitmap.Width; x += 4)
                    {
                        bitmap.SetPixel(x, y, Color.FromArgb(random.Next(256), random.Next(256), random.Next(256)));
                    }
                }
                byte[] bytes = UserImageStore.EncodePng(bitmap);
                Assert.IsTrue(UserImageStore.IsPng(bytes));
                Assert.IsTrue(bytes.Length < UserImageStore.MaximumImageBytes);
                using (Image preview = UserImageStore.CreatePreview(bytes))
                {
                    Assert.AreEqual(3, Math.Round(preview.Width * 2.0 / preview.Height));
                }
            }
        }

        [TestMethod]
        public void LoadEditable_RejectsContentThatIsNoImage()
        {
            string path = Path.Combine(directory, "large.jpg");
            File.WriteAllBytes(path, new byte[100 * 1024]);
            Assert.ThrowsException<InvalidDataException>(() => UserImageStore.LoadEditable(path));
        }

        [TestMethod]
        public void Save_KeepsAPngAsAPng()
        {
            byte[] bytes;
            using (var bitmap = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
            {
                bytes = UserImageStore.EncodePng(bitmap);
            }
            string saved = store.Save(bytes);
            Assert.AreEqual(".png", Path.GetExtension(saved));
            CollectionAssert.AreEqual(bytes, UserImageStore.ReadStored(store.ResolvePath(saved)));
            using (var preview = (Bitmap)store.LoadPreview(saved))
            {
                Assert.AreEqual(0, preview.GetPixel(5, 5).A);
            }
            store.TryDelete(saved);
            Assert.IsFalse(File.Exists(store.ResolvePath(saved)));
        }

        [TestMethod]
        public void Save_CopiesValidatedBytesToUniqueDefaultPaths()
        {
            byte[] bytes = CreateJpeg();
            string first = store.Save(bytes);
            string second = store.Save(bytes);
            Assert.AreNotEqual(first, second);
            Assert.IsFalse(Path.IsPathRooted(first));
            Assert.AreEqual(Path.Combine(directory, "UserImages"), Path.GetDirectoryName(store.ResolvePath(first)));
            CollectionAssert.AreEqual(bytes, File.ReadAllBytes(store.ResolvePath(first)));
            using (Image preview = store.LoadPreview(first))
            {
                Assert.AreEqual(32, preview.Width);
                File.Delete(store.ResolvePath(first));
            }
        }

        [TestMethod]
        public void TryDelete_DoesNotDeleteSourceFilesOutsideManagedFolder()
        {
            string source = Path.Combine(directory, Guid.NewGuid().ToString("N") + ".jpg");
            File.WriteAllBytes(source, CreateJpeg());
            store.TryDelete(source);
            Assert.IsTrue(File.Exists(source));
            string managed = store.Save(CreateJpeg());
            store.TryDelete(managed);
            Assert.IsFalse(File.Exists(store.ResolvePath(managed)));
        }

        [TestMethod]
        public void SaveUser_AddsImageAndReloadsPersistedPath()
        {
            WithUsers((table, adapter) =>
            {
                UserManagementData.SaveUser(table, adapter, null, " bob ", "pass", "nurse", true, CreateJpeg(), store);
                string path = Scalar("SELECT ImagePath FROM [user] WHERE 用户名 = 'bob'");
                Assert.IsTrue(File.Exists(store.ResolvePath(path)));
                Assert.AreEqual("pass", Scalar("SELECT 密码 FROM [user] WHERE 用户名 = 'bob'"));
                adapter.Fill(table);
                Assert.AreEqual(path, table.Rows.Find("bob")["ImagePath"]);
            });
        }

        [TestMethod]
        public void SaveUser_EmptyEditPasswordPreservesPasswordAndImage()
        {
            WithUsers((table, adapter) =>
            {
                UserManagementData.SaveUser(table, adapter, table.Rows[0], "alice", "", "nurse", true, CreateJpeg(), store);
                string path = table.Rows[0]["ImagePath"].ToString();
                UserManagementData.SaveUser(table, adapter, table.Rows[0], "alicia", "", "doctor", false, null, store);
                Assert.AreEqual("secret", Scalar("SELECT 密码 FROM [user] WHERE 用户名 = 'alicia'"));
                Assert.AreEqual(path, Scalar("SELECT ImagePath FROM [user] WHERE 用户名 = 'alicia'"));
                Assert.IsTrue(File.Exists(store.ResolvePath(path)));
            });
        }

        [TestMethod]
        public void SaveUser_ReplacesAndRemovesOldImageAfterSaving()
        {
            WithUsers((table, adapter) =>
            {
                DataRow row = table.Rows[0];
                UserManagementData.SaveUser(table, adapter, row, "alice", "", "doctor", true, CreateJpeg(), store);
                string first = row["ImagePath"].ToString();
                UserManagementData.SaveUser(table, adapter, row, "alice", "newpass", "doctor", true, CreateJpeg(), store);
                string second = row["ImagePath"].ToString();
                Assert.IsFalse(File.Exists(store.ResolvePath(first)));
                Assert.IsTrue(File.Exists(store.ResolvePath(second)));
                Assert.AreEqual("newpass", Scalar("SELECT 密码 FROM [user] WHERE 用户名 = 'alice'"));
                UserManagementData.SaveUser(table, adapter, row, "alice", "", "doctor", true, null, store);
                Assert.AreEqual("", Scalar("SELECT ImagePath FROM [user] WHERE 用户名 = 'alice'"));
                Assert.IsFalse(File.Exists(store.ResolvePath(second)));
            });
        }

        [TestMethod]
        public void SaveUser_DatabaseFailureRestoresRowAndOriginalImage()
        {
            WithUsers((table, adapter) =>
            {
                DataRow row = table.Rows[0];
                UserManagementData.SaveUser(table, adapter, row, "alice", "", "doctor", true, CreateJpeg(), store);
                string originalPath = row["ImagePath"].ToString();
                Execute("CREATE TRIGGER reject_update BEFORE UPDATE ON [user] BEGIN SELECT RAISE(ABORT, 'test failure'); END");
                Assert.ThrowsException<SQLiteException>(() => UserManagementData.SaveUser(table, adapter, row,
                    "changed", "changed", "nurse", true, CreateJpeg(), store));
                Assert.AreEqual("alice", row["用户名"]);
                Assert.AreEqual("secret", row["密码"]);
                Assert.AreEqual(originalPath, row["ImagePath"]);
                Assert.AreEqual(originalPath, Scalar("SELECT ImagePath FROM [user] WHERE 用户名 = 'alice'"));
                Assert.AreEqual(1, Directory.GetFiles(store.DefaultDirectory).Length);
                Assert.IsTrue(File.Exists(store.ResolvePath(originalPath)));
            });
        }

        [TestMethod]
        public void SaveUser_FailedInsertRemovesNewRowAndCopiedImage()
        {
            WithUsers((table, adapter) =>
            {
                Execute("CREATE TRIGGER reject_insert BEFORE INSERT ON [user] BEGIN SELECT RAISE(ABORT, 'test failure'); END");
                Assert.ThrowsException<SQLiteException>(() => UserManagementData.SaveUser(table, adapter, null,
                    "bob", "pass", "nurse", true, CreateJpeg(), store));
                Assert.AreEqual(1, table.Rows.Count);
                Assert.AreEqual(0, Directory.GetFiles(store.DefaultDirectory).Length);
                Assert.AreEqual("1", Scalar("SELECT COUNT(*) FROM [user]"));
            });
        }

        [TestMethod]
        public void EditForm_RejectsDuplicateRenameAndMismatchedPassword()
        {
            WithUsers((table, adapter) =>
            {
                UserManagementData.SaveUser(table, adapter, null, "bob", "pass", "nurse", false, null, store);
                RunSta(() =>
                {
                    using (var form = new AddUpdateUserForm(store))
                    {
                        form.setDataTable(table);
                        form.setAdapter(adapter);
                        form.setRowIndex(0);
                        form.Show();
                        var name = (TextBox)form.Controls.Find("userName", true)[0];
                        var password = (TextBox)form.Controls.Find("password", true)[0];
                        var confirm = (TextBox)form.Controls.Find("passwordConfirm", true)[0];
                        var save = (Button)form.Controls.Find("saveUserButton", true)[0];
                        Assert.IsTrue(save.Enabled);
                        name.Text = "bob";
                        Assert.IsFalse(save.Enabled);
                        name.Text = "alice";
                        password.Text = "newpass";
                        Assert.IsFalse(save.Enabled);
                        confirm.Text = "newpass";
                        Assert.IsTrue(save.Enabled);
                        form.Close();
                    }
                });
            });
        }

        [TestMethod]
        public void EditForm_CancelPreservesStoredImageAndPassword()
        {
            WithUsers((table, adapter) =>
            {
                UserManagementData.SaveUser(table, adapter, table.Rows[0], "alice", "", "doctor", true, CreateJpeg(), store);
                string originalPath = table.Rows[0]["ImagePath"].ToString();
                RunSta(() =>
                {
                    using (var form = new AddUpdateUserForm(store))
                    {
                        form.setDataTable(table);
                        form.setAdapter(adapter);
                        form.setRowIndex(0);
                        form.Show();
                        ((Button)form.Controls.Find("removeImageButton", true)[0]).PerformClick();
                        ((TextBox)form.Controls.Find("password", true)[0]).Text = "changed";
                        form.Close();
                    }
                });
                Assert.AreEqual("secret", Scalar("SELECT 密码 FROM [user] WHERE 用户名 = 'alice'"));
                Assert.AreEqual(originalPath, Scalar("SELECT ImagePath FROM [user] WHERE 用户名 = 'alice'"));
                Assert.IsTrue(File.Exists(store.ResolvePath(originalPath)));
            });
        }

        [TestMethod]
        public void UserEditor_EmptyTableDisablesEditAndDelete()
        {
            Execute("DELETE FROM [user]");
            RunSta(() =>
            {
                using (var form = new UserEditor(databaseFile))
                {
                    form.Show();
                    Assert.IsTrue(((Button)form.Controls.Find("addUser", true)[0]).Enabled);
                    Assert.IsFalse(((Button)form.Controls.Find("updateUser", true)[0]).Enabled);
                    Assert.IsFalse(((Button)form.Controls.Find("deleteUser", true)[0]).Enabled);
                    form.Close();
                }
            });
        }

        [TestMethod]
        public void UserEditor_EditAfterSortingUsesSelectedUser()
        {
            WithUsers((table, adapter) =>
            {
                UserManagementData.SaveUser(table, adapter, null, "bob", "pass", "nurse", false, null, store);
                RunSta(() =>
                {
                    using (var form = new UserEditor(databaseFile))
                    using (var timer = new System.Windows.Forms.Timer { Interval = 50 })
                    {
                        form.Show();
                        var grid = (DataGridView)form.Controls.Find("dataGridView1", true)[0];
                        grid.Sort(grid.Columns["userNameColumn"], System.ComponentModel.ListSortDirection.Descending);
                        grid.CurrentCell = grid.Rows[0].Cells[0];
                        Assert.AreEqual("bob", grid.CurrentCell.Value);
                        Exception failure = null;
                        timer.Tick += (sender, args) =>
                        {
                            foreach (Form child in form.OwnedForms)
                            {
                                if (child is AddUpdateUserForm)
                                {
                                    timer.Stop();
                                    try
                                    {
                                        Assert.AreEqual("bob", ((TextBox)child.Controls.Find("userName", true)[0]).Text);
                                    }
                                    catch (Exception ex) { failure = ex; }
                                    finally { child.Close(); }
                                    break;
                                }
                            }
                        };
                        timer.Start();
                        ((Button)form.Controls.Find("updateUser", true)[0]).PerformClick();
                        if (failure != null)
                        {
                            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
                        }
                        form.Close();
                    }
                });
            });
        }

        private void WithUsers(Action<DataTable, SQLiteDataAdapter> action)
        {
            UserManagementData.EnsureImagePathColumn(connection);
            UserManagementData.EnsureLoginNameColumn(connection);
            using (SQLiteDataAdapter adapter = UserManagementData.CreateAdapter(connection))
            using (var table = new DataTable())
            {
                adapter.Fill(table);
                action(table, adapter);
            }
        }

        private static byte[] CreateJpeg()
        {
            using (var bitmap = new Bitmap(32, 24))
            using (var graphics = Graphics.FromImage(bitmap))
            using (var stream = new MemoryStream())
            {
                graphics.Clear(Color.SteelBlue);
                bitmap.Save(stream, ImageFormat.Jpeg);
                return stream.ToArray();
            }
        }

        private void Execute(string sql)
        {
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        private string Scalar(string sql)
        {
            using (var command = new SQLiteCommand(sql, connection))
            {
                return Convert.ToString(command.ExecuteScalar());
            }
        }

        private static void RunSta(Action action)
        {
            Exception failure = null;
            var thread = new Thread(() =>
            {
                try { action(); }
                catch (Exception ex) { failure = ex; }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            if (!thread.Join(TimeSpan.FromSeconds(20)))
            {
                Assert.Fail("Form verification did not finish within 20 seconds.");
            }
            if (failure != null)
            {
                System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
            }
        }
    }
}
