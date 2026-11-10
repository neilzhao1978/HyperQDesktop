using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace BspUniform1
{
    public partial class UserEditor : Form
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(UserEditor));

        private readonly string databaseFile;
        private readonly UserImageStore imageStore;
        private SQLiteConnection connection;
        private SQLiteDataAdapter dataAdapter;
        private DataTable mTable;

        public UserEditor() : this(DbConn.DBFile)
        {
        }

        internal UserEditor(string databaseFile)
        {
            this.databaseFile = databaseFile;
            imageStore = new UserImageStore(databaseFile);
            InitializeComponent();
        }

        private DataRow SelectedUser => (dataGridView1.CurrentRow?.DataBoundItem as DataRowView)?.Row;

        private void UserEditor_Load(object sender, EventArgs e)
        {
            try
            {
                connection = new SQLiteConnection(new SQLiteConnectionStringBuilder
                {
                    DataSource = databaseFile,
                    FailIfMissing = true
                }.ToString());
                connection.Open();
                UserManagementData.EnsureImagePathColumn(connection);
                UserManagementData.EnsureLoginNameColumn(connection);
                dataAdapter = UserManagementData.CreateAdapter(connection);
                mTable = new DataTable();
                dataAdapter.Fill(mTable);
                dataGridView1.DataSource = mTable;
                addUser.Enabled = true;
                RefreshSelection();
            }
            catch (Exception ex)
            {
                _log.Error("Loading the user list from " + databaseFile + " failed", ex);
                MessageBox.Show(this, string.Format(UserManagementResources.Get("LoadFailed"), ex.Message),
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshSelection()
        {
            DataRow row = SelectedUser;
            bool hasSelection = row != null && row.RowState != DataRowState.Deleted;
            updateUser.Enabled = hasSelection;
            deleteUser.Enabled = hasSelection;
            userCount.Text = string.Format(UserManagementResources.Get("UserCount"), mTable?.Rows.Count ?? 0);
            UserManagementStyle.SetPreview(imagePreview, null);
            selectedUserName.Text = hasSelection ? row["用户名"].ToString() : UserManagementResources.Get("NoSelection");
            selectedUserRole.Text = hasSelection ? UserRoles.DisplayName(row["角色"].ToString()) : "";
            imageStatus.Text = UserManagementResources.Get("NoImage");

            if (hasSelection)
            {
                string path = row[UserManagementData.ImagePathColumn].ToString();
                if (!string.IsNullOrWhiteSpace(path))
                {
                    try
                    {
                        UserManagementStyle.SetPreview(imagePreview, imageStore.LoadPreview(path));
                        imageStatus.Text = UserManagementResources.Get("ImageSet");
                    }
                    catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                        ex is ArgumentException || ex is NotSupportedException || ex is OutOfMemoryException ||
                        ex is System.Runtime.InteropServices.ExternalException)
                    {
                        imageStatus.Text = UserManagementResources.Get("ImageUnavailable");
                    }
                }
            }
        }

        private void addUser_Click(object sender, EventArgs e)
        {
            ShowUserDialog(null);
        }

        private void updateUser_Click(object sender, EventArgs e)
        {
            if (SelectedUser != null)
            {
                ShowUserDialog(SelectedUser);
            }
        }

        private void ShowUserDialog(DataRow row)
        {
            using (var dialog = new AddUpdateUserForm(imageStore))
            {
                dialog.setDataTable(mTable);
                dialog.setAdapter(dataAdapter);
                // A sorted grid index is not a DataTable row index. Use the bound DataRow.
                dialog.setRowIndex(row == null ? -1 : mTable.Rows.IndexOf(row));
                dialog.ShowDialog(this);
            }
            RefreshSelection();
            dataGridView1.Invalidate();
        }

        private void deleteUser_Click(object sender, EventArgs e)
        {
            DataRow row = SelectedUser;
            if (row == null)
            {
                return;
            }

            string name = row["用户名"].ToString();
            bool isAdmin = string.Equals(row["角色"].ToString(), "admin", StringComparison.OrdinalIgnoreCase) ||
                name.IndexOf("admin", StringComparison.OrdinalIgnoreCase) >= 0;
            string question = string.Format(UserManagementResources.Get(isAdmin ? "DeleteAdminConfirm" : "DeleteConfirm"), name);
            if (MessageBox.Show(this, question, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            string oldPath = row[UserManagementData.ImagePathColumn].ToString();
            try
            {
                row.Delete();
                dataAdapter.Update(new[] { row });
                row.AcceptChanges();
                UserManagementData.DeleteUnusedImage(mTable, imageStore, oldPath);
                _log.Warn("User '" + name + "' deleted by '" + Program.currentUser.TelNum + "'");
            }
            catch (Exception ex)
            {
                _log.Error("Deleting user '" + name + "' failed", ex);
                row.RejectChanges();
                MessageBox.Show(this, string.Format(UserManagementResources.Get("DeleteFailed"), ex.Message),
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            RefreshSelection();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            RefreshSelection();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "imageColumn")
            {
                e.Value = UserManagementResources.Get(string.IsNullOrWhiteSpace(Convert.ToString(e.Value)) ? "NoImage" : "ImageSet");
                e.FormattingApplied = true;
            }
            else if (dataGridView1.Columns[e.ColumnIndex].Name == "roleColumn")
            {
                e.Value = UserRoles.DisplayName(Convert.ToString(e.Value));
                e.FormattingApplied = true;
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                updateUser_Click(sender, e);
            }
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && SelectedUser != null)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                deleteUser_Click(sender, e);
            }
        }
    }
}
