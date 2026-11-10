using System.Drawing;
using System.Windows.Forms;

namespace BspUniform1
{
    partial class AddUpdateUserForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label titleLabel;
        private Label subtitleLabel;
        private TextBox loginName;
        private TextBox userName;
        private TextBox password;
        private TextBox passwordConfirm;
        private ComboBox role;
        private Label passwordHelp;
        private Label hint;
        private PictureBox imagePreview;
        private Label imageStatus;
        private Label imageDestination;
        private Button chooseImageButton;
        private Button editImageButton;
        private Button removeImageButton;
        private Button saveUserButton;
        private Button cancelButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                UserManagementStyle.SetPreview(imagePreview, null);
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Font = new Font("Microsoft YaHei UI", 9F);
            this.ForeColor = UserManagementStyle.Text;
            this.BackColor = UserManagementStyle.Background;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(880, 664);
            this.MinimumSize = new Size(880, 704);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddUpdateUserForm";
            this.Text = UserManagementResources.Get("AddTitle");

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));

            var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = Padding.Empty };
            titleLabel = new Label
            {
                Text = Text, Font = new Font(Font.FontFamily, 19F, FontStyle.Bold),
                ForeColor = UserManagementStyle.Accent, AutoSize = true, Location = new Point(24, 12)
            };
            subtitleLabel = new Label
            {
                Text = UserManagementResources.Get("AddSubtitle"), AutoSize = true,
                ForeColor = UserManagementStyle.Muted, Location = new Point(26, 53)
            };
            header.Controls.Add(titleLabel);
            header.Controls.Add(subtitleLabel);
            layout.Controls.Add(header, 0, 0);

            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(20), Margin = Padding.Empty
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47));

            var account = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, BackColor = Color.White, ColumnCount = 2, RowCount = 10,
                Padding = new Padding(18), Margin = new Padding(0, 0, 12, 0)
            };
            account.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88));
            account.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            account.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            account.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            account.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            account.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            account.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            account.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            account.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            account.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            account.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            account.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var accountTitle = new Label
            {
                Text = UserManagementResources.Get("AccountDetails"), AutoSize = true,
                Font = new Font(Font, FontStyle.Bold), Dock = DockStyle.Fill
            };
            account.Controls.Add(accountTitle, 0, 0);
            account.SetColumnSpan(accountTitle, 2);
            loginName = new TextBox { Name = "loginName", Dock = DockStyle.Fill, TabIndex = 0 };
            userName = new TextBox { Name = "userName", Dock = DockStyle.Fill, TabIndex = 1 };
            password = new TextBox { Name = "password", Dock = DockStyle.Fill, UseSystemPasswordChar = true, TabIndex = 2 };
            passwordConfirm = new TextBox { Name = "passwordConfirm", Dock = DockStyle.Fill, UseSystemPasswordChar = true, TabIndex = 3 };
            role = new ComboBox
            {
                Name = "role", Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, TabIndex = 4
            };
            role.Items.AddRange(UserRoles.Standard);
            role.SelectedIndex = 0;
            // 登录名 (typed at login) first, then 用户名 (the name shown and printed).
            account.Controls.Add(CreateFieldLabel("LoginName"), 0, 1);
            account.Controls.Add(loginName, 1, 1);
            var loginNameHelp = new Label
            {
                Text = UserManagementResources.Get("LoginNameHelp"), ForeColor = UserManagementStyle.Muted,
                Dock = DockStyle.Fill, AutoSize = true
            };
            account.Controls.Add(loginNameHelp, 1, 2);
            account.Controls.Add(CreateFieldLabel("UserName"), 0, 3);
            account.Controls.Add(userName, 1, 3);
            var nameHelp = new Label
            {
                Text = UserManagementResources.Get("NameHelp"), ForeColor = UserManagementStyle.Muted,
                Dock = DockStyle.Fill, AutoSize = true
            };
            account.Controls.Add(nameHelp, 1, 4);
            account.Controls.Add(CreateFieldLabel("Password"), 0, 5);
            account.Controls.Add(password, 1, 5);
            account.Controls.Add(CreateFieldLabel("PasswordConfirm"), 0, 6);
            account.Controls.Add(passwordConfirm, 1, 6);
            passwordHelp = new Label
            {
                Text = UserManagementResources.Get("PasswordHelp"), ForeColor = UserManagementStyle.Muted,
                Dock = DockStyle.Fill, AutoSize = true
            };
            account.Controls.Add(passwordHelp, 0, 7);
            account.SetColumnSpan(passwordHelp, 2);
            account.Controls.Add(CreateFieldLabel("Role"), 0, 8);
            account.Controls.Add(role, 1, 8);
            hint = new Label { Name = "hint", Dock = DockStyle.Fill, ForeColor = Color.Firebrick, AutoSize = true };
            account.Controls.Add(hint, 0, 9);
            account.SetColumnSpan(hint, 2);
            loginName.TextChanged += this.text_TextChanged;
            userName.TextChanged += this.text_TextChanged;
            password.TextChanged += this.text_TextChanged;
            passwordConfirm.TextChanged += this.text_TextChanged;
            role.SelectedIndexChanged += this.text_TextChanged;
            body.Controls.Add(account, 0, 0);

            var imageCard = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, BackColor = Color.White, ColumnCount = 1, RowCount = 6,
                Padding = new Padding(18), Margin = Padding.Empty
            };
            imageCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            imageCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            imageCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            imageCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            imageCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            imageCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            imageCard.Controls.Add(new Label
            {
                Text = UserManagementResources.Get("UserImage"), Font = new Font(Font, FontStyle.Bold),
                AutoSize = true, Dock = DockStyle.Fill
            }, 0, 0);
            imageCard.Controls.Add(new Label
            {
                Text = UserManagementResources.Get("ImageHelp"), ForeColor = UserManagementStyle.Muted,
                AutoSize = true, Dock = DockStyle.Fill
            }, 0, 1);
            imagePreview = new PictureBox
            {
                Name = "imagePreview", Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = UserManagementStyle.Background, BorderStyle = BorderStyle.FixedSingle,
                AccessibleName = UserManagementResources.Get("UserImage"), TabStop = false
            };
            imageCard.Controls.Add(imagePreview, 0, 2);
            imageStatus = new Label
            {
                Text = UserManagementResources.Get("NoImage"), Dock = DockStyle.Fill, AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft, ForeColor = UserManagementStyle.Muted
            };
            imageCard.Controls.Add(imageStatus, 0, 3);
            var imageActions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = Padding.Empty };
            chooseImageButton = new Button { Name = "chooseImageButton", Text = UserManagementResources.Get("ChooseImage"), TabIndex = 0 };
            editImageButton = new Button { Name = "editImageButton", Text = UserManagementResources.Get("EditImage"), Enabled = false, TabIndex = 1 };
            removeImageButton = new Button { Name = "removeImageButton", Text = UserManagementResources.Get("RemoveImage"), Enabled = false, TabIndex = 2 };
            UserManagementStyle.StyleButton(chooseImageButton);
            UserManagementStyle.StyleButton(editImageButton);
            UserManagementStyle.StyleButton(removeImageButton);
            chooseImageButton.Click += this.chooseImageButton_Click;
            editImageButton.Click += this.editImageButton_Click;
            removeImageButton.Click += this.removeImageButton_Click;
            imageActions.Controls.Add(chooseImageButton);
            imageActions.Controls.Add(editImageButton);
            imageActions.Controls.Add(removeImageButton);
            imageCard.Controls.Add(imageActions, 0, 4);
            imageDestination = new Label { Dock = DockStyle.Fill, AutoEllipsis = true, ForeColor = UserManagementStyle.Muted };
            imageCard.Controls.Add(imageDestination, 0, 5);
            body.Controls.Add(imageCard, 1, 0);
            layout.Controls.Add(body, 0, 1);

            var footer = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, BackColor = Color.White,
                Padding = new Padding(20, 12, 20, 10), Margin = Padding.Empty, WrapContents = false
            };
            cancelButton = new Button { Text = UserManagementResources.Get("Cancel"), DialogResult = DialogResult.Cancel, TabIndex = 1 };
            saveUserButton = new Button { Name = "saveUserButton", Text = UserManagementResources.Get("Add"), Enabled = false, TabIndex = 0 };
            UserManagementStyle.StyleButton(cancelButton);
            UserManagementStyle.StyleButton(saveUserButton, true);
            saveUserButton.Click += this.saveUserButton_Click;
            footer.Controls.Add(cancelButton);
            footer.Controls.Add(saveUserButton);
            layout.Controls.Add(footer, 0, 2);
            this.AcceptButton = saveUserButton;
            this.CancelButton = cancelButton;
            this.Controls.Add(layout);
            this.Load += this.AddUpdateUserForm_Load;
            this.ResumeLayout(false);
        }

        private Label CreateFieldLabel(string resourceName)
        {
            return new Label
            {
                Text = UserManagementResources.Get(resourceName), Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft, AutoSize = true
            };
        }
    }
}
