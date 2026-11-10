using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BspUniform1
{
    public partial class AddUpdateUserForm : Form
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(AddUpdateUserForm));

        private DataTable m_dataTable;
        private SQLiteDataAdapter m_dataAdapter;
        private DataRow editedRow;
        private int rowIdToBeEdited = -1;
        private readonly UserImageStore imageStore;
        private byte[] selectedImageBytes;
        private bool imageChanged;
        private bool imageIsCutout;

        public AddUpdateUserForm() : this(new UserImageStore(DbConn.DBFile))
        {
        }

        internal AddUpdateUserForm(UserImageStore imageStore)
        {
            this.imageStore = imageStore;
            InitializeComponent();
            imageDestination.Text = string.Format(UserManagementResources.Get("ImageDestination"), imageStore.DefaultDirectory);
        }

        public void setDataTable(DataTable dataTable)
        {
            m_dataTable = dataTable;
        }

        public void setAdapter(SQLiteDataAdapter dataAdapter)
        {
            m_dataAdapter = dataAdapter;
        }

        public void setRowIndex(int index)
        {
            rowIdToBeEdited = index;
        }

        private void AddUpdateUserForm_Load(object sender, EventArgs e)
        {
            if (rowIdToBeEdited >= 0)
            {
                editedRow = m_dataTable.Rows[rowIdToBeEdited];
            }

            bool isEdit = editedRow != null;
            Text = UserManagementResources.Get(isEdit ? "EditTitle" : "AddTitle");
            titleLabel.Text = Text;
            subtitleLabel.Text = UserManagementResources.Get(isEdit ? "EditSubtitle" : "AddSubtitle");
            saveUserButton.Text = UserManagementResources.Get(isEdit ? "Save" : "Add");
            passwordHelp.Text = UserManagementResources.Get(isEdit ? "EditPasswordHelp" : "PasswordHelp");

            if (isEdit)
            {
                loginName.Text = Convert.ToString(editedRow[UserManagementData.LoginNameColumn]).Trim();
                userName.Text = editedRow["用户名"].ToString().Trim();
                UserRole existingRole = UserRoles.Find(editedRow["角色"].ToString());
                if (!role.Items.Contains(existingRole))
                {
                    role.Items.Add(existingRole);
                }
                role.SelectedItem = existingRole;
                string path = editedRow[UserManagementData.ImagePathColumn].ToString();
                if (!string.IsNullOrWhiteSpace(path))
                {
                    removeImageButton.Enabled = true;
                    try
                    {
                        UserManagementStyle.SetPreview(imagePreview, imageStore.LoadPreview(path));
                        imageStatus.Text = UserManagementResources.Get("ImageSet");
                        editImageButton.Enabled = true;
                        imageIsCutout = string.Equals(Path.GetExtension(path), ".png", StringComparison.OrdinalIgnoreCase);
                    }
                    catch (Exception ex) when (IsImageException(ex))
                    {
                        imageStatus.Text = UserManagementResources.Get("ImageUnavailable");
                    }
                }
            }
            ValidateInput();
        }

        private void text_TextChanged(object sender, EventArgs e)
        {
            ValidateInput();
        }

        private bool ValidateInput()
        {
            if (saveUserButton == null || m_dataTable == null)
            {
                return false;
            }

            string name = userName.Text.Trim();
            string login = loginName.Text.Trim();
            string error = "";
            if (login.Length == 0)
            {
                error = UserManagementResources.Get("EnterLoginName");
            }
            else if (login.Length > UserManagementData.MaxLoginNameLength)
            {
                error = UserManagementResources.Get("LoginNameTooLong");
            }
            else
            {
                foreach (DataRow row in m_dataTable.Rows)
                {
                    if (row != editedRow && row.RowState != DataRowState.Deleted &&
                        string.Equals(Convert.ToString(row[UserManagementData.LoginNameColumn]).Trim(), login, StringComparison.OrdinalIgnoreCase))
                    {
                        error = UserManagementResources.Get("DuplicateLoginName");
                        break;
                    }
                }
            }

            if (error.Length == 0 && name.Length == 0)
            {
                error = UserManagementResources.Get("EnterName");
            }
            else if (error.Length == 0 && name.Length > 64)
            {
                error = UserManagementResources.Get("NameTooLong");
            }
            else if (error.Length == 0)
            {
                foreach (DataRow row in m_dataTable.Rows)
                {
                    if (row != editedRow && row.RowState != DataRowState.Deleted &&
                        string.Equals(row["用户名"].ToString().Trim(), name, StringComparison.OrdinalIgnoreCase))
                    {
                        error = UserManagementResources.Get("DuplicateName");
                        break;
                    }
                }
            }

            if (error.Length == 0 && password.Text != passwordConfirm.Text)
            {
                error = UserManagementResources.Get("PasswordMismatch");
            }
            if (error.Length == 0 && password.Text.Length > 8)
            {
                error = UserManagementResources.Get("PasswordTooLong");
            }
            if (error.Length == 0 && role.SelectedIndex < 0)
            {
                error = UserManagementResources.Get("SelectRole");
            }
            hint.Text = error;
            saveUserButton.Enabled = error.Length == 0;
            return error.Length == 0;
        }

        private void chooseImageButton_Click(object sender, EventArgs e)
        {
            using (Bitmap editable = SignatureImageForm.ChooseFile(this))
            {
                if (editable != null)
                {
                    EditSignature(editable, false);
                }
            }
        }

        private void editImageButton_Click(object sender, EventArgs e)
        {
            if (imagePreview.Image == null)
            {
                return;
            }
            try
            {
                using (Bitmap editable = UserImageStore.CreateEditable(imagePreview.Image))
                {
                    EditSignature(editable, imageIsCutout);
                }
            }
            catch (Exception ex) when (IsImageException(ex))
            {
                MessageBox.Show(this, string.Format(UserManagementResources.Get("ImageReadFailed"), ex.Message),
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Takes the editor's cut-out, unless it was closed without saving. keepIfUnchanged: an
        // existing cut-out saved again with no change stays as it is, because cutting out a
        // cut-out thins its edges. An older JPEG signature does become a cut-out this way.
        private void EditSignature(Bitmap image, bool keepIfUnchanged)
        {
            using (var editor = new SignatureImageForm(image))
            {
                if (editor.ShowDialog(this) != DialogResult.OK || (keepIfUnchanged && !editor.Edited))
                {
                    return;
                }
                Cursor = Cursors.WaitCursor;
                try
                {
                    byte[] bytes;
                    using (Bitmap result = editor.CreateResult())
                    {
                        bytes = UserImageStore.EncodePng(result);
                    }
                    SetSelectedImage(bytes);
                    imageStatus.Text = string.Format(UserManagementResources.Get("ImageEdited"), bytes.Length / 1024d);
                    _log.Info("Signature image cut out, " + bytes.Length + " bytes");
                }
                catch (Exception ex) when (IsImageException(ex))
                {
                    MessageBox.Show(this, string.Format(UserManagementResources.Get("ImageReadFailed"), ex.Message),
                        Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
        }

        private void SetSelectedImage(byte[] bytes)
        {
            Image preview = UserImageStore.CreatePreview(bytes);
            selectedImageBytes = bytes;
            imageChanged = true;
            imageIsCutout = true;
            UserManagementStyle.SetPreview(imagePreview, preview);
            removeImageButton.Enabled = true;
            editImageButton.Enabled = true;
        }

        private void removeImageButton_Click(object sender, EventArgs e)
        {
            selectedImageBytes = null;
            imageChanged = true;
            UserManagementStyle.SetPreview(imagePreview, null);
            imageStatus.Text = UserManagementResources.Get("NoImage");
            removeImageButton.Enabled = false;
            editImageButton.Enabled = false;
        }

        private void saveUserButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }

            string action = editedRow == null ? "added" : "updated";
            // Is this the logged-in user's own account? Known by the login name it had.
            bool self = editedRow != null && string.Equals(Convert.ToString(editedRow[UserManagementData.LoginNameColumn]).Trim(),
                Program.currentUser.LoginName ?? "", StringComparison.OrdinalIgnoreCase);
            string oldName = editedRow == null ? "" : editedRow["用户名"].ToString().Trim();
            try
            {
                // The database keeps the role code; the box shows its Chinese name.
                string roleCode = ((UserRole)role.SelectedItem).Code;
                UserManagementData.SaveUser(m_dataTable, m_dataAdapter, editedRow,
                    userName.Text, loginName.Text, password.Text, roleCode, imageChanged, selectedImageBytes, imageStore);
                _log.Info("User '" + userName.Text.Trim() + "' (login name '" + loginName.Text.Trim() + "') " + action
                    + " (role " + roleCode + ") by '" + Program.currentUser.TelNum + "'");
                // The logged-in user's own new name or signature shows and signs from now on.
                bool renamed = self && !string.Equals(oldName, userName.Text.Trim(), StringComparison.Ordinal);
                if (self)
                {
                    Program.currentUser.TelNum = userName.Text.Trim();
                    Program.currentUser.LoginName = loginName.Text.Trim();
                }
                if (self && (imageChanged || renamed))
                {
                    Program.currentUser.ImagePath = editedRow[UserManagementData.ImagePathColumn].ToString();
                    LoginSession.Refresh(Program.currentUser);
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _log.Error("User '" + userName.Text.Trim() + "' could not be " + action, ex);
                MessageBox.Show(this, string.Format(UserManagementResources.Get("SaveFailed"), ex.Message),
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal static bool IsImageException(Exception ex)
        {
            // InvalidDataException (UserImageStore's size/format rejection) is not an IOException.
            return ex is InvalidDataException || ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException ||
                ex is NotSupportedException || ex is OutOfMemoryException || ex is System.Runtime.InteropServices.ExternalException;
        }
    }
}
