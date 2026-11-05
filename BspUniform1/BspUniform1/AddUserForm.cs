using System;
using System.ComponentModel;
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
            string error = "";
            if (name.Length == 0)
            {
                error = UserManagementResources.Get("EnterName");
            }
            else if (name.Length > 64)
            {
                error = UserManagementResources.Get("NameTooLong");
            }
            else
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
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = UserManagementResources.Get("ImageDialogTitle");
                dialog.Filter = UserManagementResources.Get("ImageFilter");
                dialog.CheckFileExists = true;
                dialog.Multiselect = false;
                dialog.RestoreDirectory = true;
                byte[] candidateBytes = null;
                Bitmap editable = null;
                long originalBytes = 0;
                // FileOk runs before the dialog accepts a choice; cancellation keeps the picker open.
                dialog.FileOk += delegate(object dialogSender, CancelEventArgs args)
                {
                    try
                    {
                        Cursor = Cursors.WaitCursor;
                        candidateBytes = UserImageStore.ReadSignature(dialog.FileName, out originalBytes);
                        editable = UserImageStore.LoadEditable(dialog.FileName);
                    }
                    catch (Exception ex) when (IsImageException(ex))
                    {
                        args.Cancel = true;
                        MessageBox.Show(this, string.Format(UserManagementResources.Get("ImageReadFailed"), ex.Message),
                            Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    finally
                    {
                        Cursor = Cursors.Default;
                    }
                };

                bool chosen = dialog.ShowDialog(this) == DialogResult.OK && candidateBytes != null && editable != null;
                using (editable)
                {
                    byte[] editedBytes;
                    if (!chosen || !EditSignature(editable, out editedBytes))
                    {
                        return;
                    }
                    string fileName = Path.GetFileName(dialog.FileName);
                    if (editedBytes != null)
                    {
                        UseEditedImage(editedBytes);
                        return;
                    }

                    SetSelectedImage(candidateBytes);
                    bool converted = originalBytes != candidateBytes.Length;
                    bool png = string.Equals(Path.GetExtension(fileName), ".png", StringComparison.OrdinalIgnoreCase);
                    imageStatus.Text = string.Format(UserManagementResources.Get(png ? "ImageConverted" : converted ? "ImageShrunk" : "ImageSelected"),
                        fileName, candidateBytes.Length / 1024d, originalBytes / 1024d);
                    if (converted)
                    {
                        _log.Info("Signature image " + fileName + " re-encoded from " +
                            originalBytes + " to " + candidateBytes.Length + " bytes");
                    }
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
                byte[] editedBytes;
                using (Bitmap editable = UserImageStore.CreateEditable(imagePreview.Image))
                {
                    if (EditSignature(editable, out editedBytes) && editedBytes != null)
                    {
                        UseEditedImage(editedBytes);
                    }
                }
            }
            catch (Exception ex) when (IsImageException(ex))
            {
                MessageBox.Show(this, string.Format(UserManagementResources.Get("ImageReadFailed"), ex.Message),
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // False when the editor was cancelled. editedBytes stays null when it was closed with
        // nothing changed, so that the caller keeps the image it has.
        private bool EditSignature(Bitmap image, out byte[] editedBytes)
        {
            editedBytes = null;
            using (var editor = new SignatureImageForm(image))
            {
                if (editor.ShowDialog(this) != DialogResult.OK)
                {
                    return false;
                }
                if (editor.Edited)
                {
                    Cursor = Cursors.WaitCursor;
                    try
                    {
                        using (Bitmap result = editor.CreateResult())
                        {
                            editedBytes = UserImageStore.ShrinkJpeg(result);
                        }
                    }
                    finally
                    {
                        Cursor = Cursors.Default;
                    }
                }
                return true;
            }
        }

        private void UseEditedImage(byte[] bytes)
        {
            SetSelectedImage(bytes);
            imageStatus.Text = string.Format(UserManagementResources.Get("ImageEdited"), bytes.Length / 1024d);
            _log.Info("Signature image edited, " + bytes.Length + " bytes");
        }

        private void SetSelectedImage(byte[] bytes)
        {
            Image preview = UserImageStore.CreatePreview(bytes);
            selectedImageBytes = bytes;
            imageChanged = true;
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
            try
            {
                // The database keeps the role code; the box shows its Chinese name.
                string roleCode = ((UserRole)role.SelectedItem).Code;
                UserManagementData.SaveUser(m_dataTable, m_dataAdapter, editedRow,
                    userName.Text, password.Text, roleCode, imageChanged, selectedImageBytes, imageStore);
                _log.Info("User '" + userName.Text.Trim() + "' " + action + " (role " + roleCode + ") by '" + Program.currentUser.TelNum + "'");
                // A new signature of the logged-in user signs the reports from now on.
                if (imageChanged && editedRow != null &&
                    string.Equals(userName.Text.Trim(), Program.currentUser.TelNum, StringComparison.OrdinalIgnoreCase))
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

        private static bool IsImageException(Exception ex)
        {
            // InvalidDataException (UserImageStore's size/format rejection) is not an IOException.
            return ex is InvalidDataException || ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException ||
                ex is NotSupportedException || ex is OutOfMemoryException || ex is System.Runtime.InteropServices.ExternalException;
        }
    }
}
