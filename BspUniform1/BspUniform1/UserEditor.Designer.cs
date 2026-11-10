using System.Drawing;
using System.Windows.Forms;

namespace BspUniform1
{
    partial class UserEditor
    {
        private DataGridView dataGridView1;
        private Button addUser;
        private Button deleteUser;
        private Button updateUser;
        private Label userCount;
        private Label selectedUserName;
        private Label selectedUserRole;
        private PictureBox imagePreview;
        private Label imageStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                UserManagementStyle.SetPreview(imagePreview, null);
                dataAdapter?.Dispose();
                connection?.Dispose();
                mTable?.Dispose();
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
            this.ClientSize = new Size(860, 580);
            this.MinimumSize = new Size(780, 540);
            this.Name = "UserEditor";
            this.Text = UserManagementResources.Get("ManageTitle");
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimizeBox = false;

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = Padding.Empty };
            header.Controls.Add(new Label
            {
                Text = Text, Font = new Font(Font.FontFamily, 19F, FontStyle.Bold),
                ForeColor = UserManagementStyle.Accent, Location = new Point(24, 12), AutoSize = true
            });
            header.Controls.Add(new Label
            {
                Text = UserManagementResources.Get("ManageSubtitle"), ForeColor = UserManagementStyle.Muted,
                Location = new Point(26, 53), AutoSize = true
            });
            layout.Controls.Add(header, 0, 0);

            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(20), Margin = Padding.Empty
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 236));
            var list = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
                BackColor = Color.White, Padding = new Padding(14), Margin = new Padding(0, 0, 16, 0)
            };
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            list.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            userCount = new Label { Dock = DockStyle.Fill, Font = new Font(Font, FontStyle.Bold), AutoSize = true };
            list.Controls.Add(userCount, 0, 0);
            dataGridView1 = new DataGridView
            {
                Name = "dataGridView1", Dock = DockStyle.Fill, AutoGenerateColumns = false,
                ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false, MultiSelect = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = UserManagementStyle.Background, EnableHeadersVisualStyles = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ColumnHeadersHeight = 38,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            };
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = UserManagementStyle.Background;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = UserManagementStyle.Muted;
            UserManagementStyle.StyleGridHeader(dataGridView1);
            dataGridView1.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dataGridView1.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 237, 251);
            dataGridView1.DefaultCellStyle.SelectionForeColor = UserManagementStyle.Text;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 254);
            dataGridView1.RowTemplate.Height = 38;
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "userNameColumn", DataPropertyName = "用户名", HeaderText = UserManagementResources.Get("UserName"), FillWeight = 30
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "loginNameColumn", DataPropertyName = UserManagementData.LoginNameColumn,
                HeaderText = UserManagementResources.Get("LoginName"), FillWeight = 26
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "roleColumn", DataPropertyName = "角色", HeaderText = UserManagementResources.Get("Role"), FillWeight = 20
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "imageColumn", DataPropertyName = UserManagementData.ImagePathColumn,
                HeaderText = UserManagementResources.Get("UserImage"), FillWeight = 24
            });
            dataGridView1.SelectionChanged += this.dataGridView1_SelectionChanged;
            dataGridView1.CellFormatting += this.dataGridView1_CellFormatting;
            dataGridView1.CellDoubleClick += this.dataGridView1_CellDoubleClick;
            dataGridView1.KeyDown += this.dataGridView1_KeyDown;
            list.Controls.Add(dataGridView1, 0, 1);
            list.Controls.Add(new Label
            {
                Text = UserManagementResources.Get("SelectionHelp"), Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft, ForeColor = UserManagementStyle.Muted, AutoSize = true
            }, 0, 2);
            body.Controls.Add(list, 0, 0);

            var previewCard = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6,
                BackColor = Color.White, Padding = new Padding(18), Margin = Padding.Empty
            };
            previewCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            previewCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            previewCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            previewCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            previewCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            previewCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            previewCard.Controls.Add(new Label
            {
                Text = UserManagementResources.Get("UserImage"), Dock = DockStyle.Fill,
                Font = new Font(Font, FontStyle.Bold), AutoSize = true
            }, 0, 0);
            selectedUserName = new Label { Dock = DockStyle.Fill, AutoEllipsis = true, Font = new Font(Font, FontStyle.Bold) };
            selectedUserRole = new Label { Dock = DockStyle.Fill, ForeColor = UserManagementStyle.Muted };
            previewCard.Controls.Add(selectedUserName, 0, 1);
            previewCard.Controls.Add(selectedUserRole, 0, 2);
            imagePreview = new PictureBox
            {
                Name = "imagePreview", Dock = DockStyle.Fill, BackColor = UserManagementStyle.Background,
                BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom,
                AccessibleName = UserManagementResources.Get("UserImage"), TabStop = false
            };
            previewCard.Controls.Add(imagePreview, 0, 3);
            imageStatus = new Label
            {
                Dock = DockStyle.Fill, AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = UserManagementStyle.Muted
            };
            previewCard.Controls.Add(imageStatus, 0, 4);
            previewCard.Controls.Add(new Label
            {
                Text = UserManagementResources.Get("ImageHelp"), Dock = DockStyle.Fill, ForeColor = UserManagementStyle.Muted
            }, 0, 5);
            body.Controls.Add(previewCard, 1, 0);
            layout.Controls.Add(body, 0, 1);

            var footer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.White,
                Padding = new Padding(20, 12, 20, 10), Margin = Padding.Empty
            };
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = Padding.Empty };
            addUser = new Button { Name = "addUser", Text = UserManagementResources.Get("Add"), Enabled = false, TabIndex = 0 };
            updateUser = new Button { Name = "updateUser", Text = UserManagementResources.Get("Edit"), Enabled = false, TabIndex = 1 };
            deleteUser = new Button { Name = "deleteUser", Text = UserManagementResources.Get("Delete"), Enabled = false, TabIndex = 2 };
            UserManagementStyle.StyleButton(addUser, true);
            UserManagementStyle.StyleButton(updateUser);
            UserManagementStyle.StyleButton(deleteUser);
            deleteUser.ForeColor = Color.Firebrick;
            addUser.Click += this.addUser_Click;
            updateUser.Click += this.updateUser_Click;
            deleteUser.Click += this.deleteUser_Click;
            actions.Controls.Add(addUser);
            actions.Controls.Add(updateUser);
            actions.Controls.Add(deleteUser);
            footer.Controls.Add(actions, 0, 0);
            var closeButton = new Button
            {
                Text = UserManagementResources.Get("Close"), DialogResult = DialogResult.Cancel,
                Anchor = AnchorStyles.Top | AnchorStyles.Right, TabIndex = 1
            };
            UserManagementStyle.StyleButton(closeButton);
            closeButton.Click += delegate { Close(); };
            footer.Controls.Add(closeButton, 1, 0);
            layout.Controls.Add(footer, 0, 2);
            this.CancelButton = closeButton;
            this.Controls.Add(layout);
            this.Load += this.UserEditor_Load;
            this.ResumeLayout(false);
        }
    }
}
