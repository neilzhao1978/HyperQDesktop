namespace PdfMerger
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.TableLayoutPanel folderLayout;
        private System.Windows.Forms.Label lblFolder;
        private System.Windows.Forms.TextBox txtFolder;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.FlowLayoutPanel filterPanel;
        private System.Windows.Forms.Label lblDateFilter;
        private System.Windows.Forms.CheckBox chkToday;
        private System.Windows.Forms.CheckBox chkYesterday;
        private System.Windows.Forms.CheckBox chkOtherDates;
        private System.Windows.Forms.Button btnSelectAll;
        private System.Windows.Forms.Button btnClearSelection;
        private System.Windows.Forms.DataGridView dgvFiles;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSelected;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFileName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreationTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSize;
        private System.Windows.Forms.TableLayoutPanel orderLayout;
        private System.Windows.Forms.Label lblMergeOrder;
        private System.Windows.Forms.TextBox txtSelectedFiles;
        private System.Windows.Forms.TableLayoutPanel orderButtonLayout;
        private System.Windows.Forms.Button btnMoveUp;
        private System.Windows.Forms.Button btnMoveDown;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.TableLayoutPanel actionLayout;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnMerge;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.folderLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblFolder = new System.Windows.Forms.Label();
            this.txtFolder = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.filterPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDateFilter = new System.Windows.Forms.Label();
            this.chkToday = new System.Windows.Forms.CheckBox();
            this.chkYesterday = new System.Windows.Forms.CheckBox();
            this.chkOtherDates = new System.Windows.Forms.CheckBox();
            this.btnSelectAll = new System.Windows.Forms.Button();
            this.btnClearSelection = new System.Windows.Forms.Button();
            this.dgvFiles = new System.Windows.Forms.DataGridView();
            this.colSelected = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colFileName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCreationTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.orderLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblMergeOrder = new System.Windows.Forms.Label();
            this.txtSelectedFiles = new System.Windows.Forms.TextBox();
            this.orderButtonLayout = new System.Windows.Forms.TableLayoutPanel();
            this.btnMoveUp = new System.Windows.Forms.Button();
            this.btnMoveDown = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.actionLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnMerge = new System.Windows.Forms.Button();
            this.rootLayout.SuspendLayout();
            this.folderLayout.SuspendLayout();
            this.filterPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFiles)).BeginInit();
            this.orderLayout.SuspendLayout();
            this.orderButtonLayout.SuspendLayout();
            this.actionLayout.SuspendLayout();
            this.SuspendLayout();
            //
            // rootLayout
            //
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this.folderLayout, 0, 0);
            this.rootLayout.Controls.Add(this.filterPanel, 0, 1);
            this.rootLayout.Controls.Add(this.dgvFiles, 0, 2);
            this.rootLayout.Controls.Add(this.orderLayout, 0, 3);
            this.rootLayout.Controls.Add(this.actionLayout, 0, 4);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(12, 12);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.RowCount = 5;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 132F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.rootLayout.Size = new System.Drawing.Size(936, 696);
            this.rootLayout.TabIndex = 0;
            //
            // folderLayout
            //
            this.folderLayout.ColumnCount = 4;
            this.folderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.folderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.folderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.folderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.folderLayout.Controls.Add(this.lblFolder, 0, 0);
            this.folderLayout.Controls.Add(this.txtFolder, 1, 0);
            this.folderLayout.Controls.Add(this.btnBrowse, 2, 0);
            this.folderLayout.Controls.Add(this.btnRefresh, 3, 0);
            this.folderLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.folderLayout.Location = new System.Drawing.Point(0, 0);
            this.folderLayout.Margin = new System.Windows.Forms.Padding(0);
            this.folderLayout.Name = "folderLayout";
            this.folderLayout.RowCount = 1;
            this.folderLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.folderLayout.Size = new System.Drawing.Size(936, 40);
            this.folderLayout.TabIndex = 0;
            //
            // lblFolder
            //
            this.lblFolder.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblFolder.AutoSize = true;
            this.lblFolder.Location = new System.Drawing.Point(0, 12);
            this.lblFolder.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblFolder.Name = "lblFolder";
            this.lblFolder.Size = new System.Drawing.Size(41, 16);
            this.lblFolder.TabIndex = 0;
            this.lblFolder.Text = "文件夹";
            //
            // txtFolder
            //
            this.txtFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFolder.Location = new System.Drawing.Point(52, 8);
            this.txtFolder.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.txtFolder.Name = "txtFolder";
            this.txtFolder.ReadOnly = true;
            this.txtFolder.Size = new System.Drawing.Size(700, 23);
            this.txtFolder.TabIndex = 1;
            //
            // btnBrowse
            //
            this.btnBrowse.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnBrowse.Location = new System.Drawing.Point(760, 5);
            this.btnBrowse.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(80, 30);
            this.btnBrowse.TabIndex = 2;
            this.btnBrowse.Text = "浏览...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRefresh.Location = new System.Drawing.Point(852, 5);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(80, 30);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // filterPanel
            //
            this.filterPanel.Controls.Add(this.lblDateFilter);
            this.filterPanel.Controls.Add(this.chkToday);
            this.filterPanel.Controls.Add(this.chkYesterday);
            this.filterPanel.Controls.Add(this.chkOtherDates);
            this.filterPanel.Controls.Add(this.btnSelectAll);
            this.filterPanel.Controls.Add(this.btnClearSelection);
            this.filterPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filterPanel.Location = new System.Drawing.Point(0, 40);
            this.filterPanel.Margin = new System.Windows.Forms.Padding(0);
            this.filterPanel.Name = "filterPanel";
            this.filterPanel.Padding = new System.Windows.Forms.Padding(0, 7, 0, 5);
            this.filterPanel.Size = new System.Drawing.Size(936, 44);
            this.filterPanel.TabIndex = 1;
            this.filterPanel.WrapContents = false;
            //
            // lblDateFilter
            //
            this.lblDateFilter.AutoSize = true;
            this.lblDateFilter.Margin = new System.Windows.Forms.Padding(0, 7, 10, 0);
            this.lblDateFilter.Name = "lblDateFilter";
            this.lblDateFilter.Size = new System.Drawing.Size(65, 16);
            this.lblDateFilter.TabIndex = 0;
            this.lblDateFilter.Text = "日期筛选";
            //
            // chkToday
            //
            this.chkToday.AutoSize = true;
            this.chkToday.Checked = true;
            this.chkToday.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkToday.Margin = new System.Windows.Forms.Padding(0, 5, 16, 0);
            this.chkToday.Name = "chkToday";
            this.chkToday.Size = new System.Drawing.Size(51, 20);
            this.chkToday.TabIndex = 1;
            this.chkToday.Text = "今天";
            this.chkToday.UseVisualStyleBackColor = true;
            this.chkToday.CheckedChanged += new System.EventHandler(this.DateFilter_CheckedChanged);
            //
            // chkYesterday
            //
            this.chkYesterday.AutoSize = true;
            this.chkYesterday.Margin = new System.Windows.Forms.Padding(0, 5, 16, 0);
            this.chkYesterday.Name = "chkYesterday";
            this.chkYesterday.Size = new System.Drawing.Size(51, 20);
            this.chkYesterday.TabIndex = 2;
            this.chkYesterday.Text = "昨天";
            this.chkYesterday.UseVisualStyleBackColor = true;
            this.chkYesterday.CheckedChanged += new System.EventHandler(this.DateFilter_CheckedChanged);
            //
            // chkOtherDates
            //
            this.chkOtherDates.AutoSize = true;
            this.chkOtherDates.Margin = new System.Windows.Forms.Padding(0, 5, 24, 0);
            this.chkOtherDates.Name = "chkOtherDates";
            this.chkOtherDates.Size = new System.Drawing.Size(75, 20);
            this.chkOtherDates.TabIndex = 3;
            this.chkOtherDates.Text = "其他日期";
            this.chkOtherDates.UseVisualStyleBackColor = true;
            this.chkOtherDates.CheckedChanged += new System.EventHandler(this.DateFilter_CheckedChanged);
            //
            // btnSelectAll
            //
            this.btnSelectAll.Location = new System.Drawing.Point(308, 7);
            this.btnSelectAll.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSelectAll.Name = "btnSelectAll";
            this.btnSelectAll.Size = new System.Drawing.Size(80, 28);
            this.btnSelectAll.TabIndex = 4;
            this.btnSelectAll.Text = "全选";
            this.btnSelectAll.UseVisualStyleBackColor = true;
            this.btnSelectAll.Click += new System.EventHandler(this.btnSelectAll_Click);
            //
            // btnClearSelection
            //
            this.btnClearSelection.Location = new System.Drawing.Point(396, 7);
            this.btnClearSelection.Margin = new System.Windows.Forms.Padding(0);
            this.btnClearSelection.Name = "btnClearSelection";
            this.btnClearSelection.Size = new System.Drawing.Size(80, 28);
            this.btnClearSelection.TabIndex = 5;
            this.btnClearSelection.Text = "清除选择";
            this.btnClearSelection.UseVisualStyleBackColor = true;
            this.btnClearSelection.Click += new System.EventHandler(this.btnClearSelection_Click);
            //
            // dgvFiles
            //
            this.dgvFiles.AllowUserToAddRows = false;
            this.dgvFiles.AllowUserToDeleteRows = false;
            this.dgvFiles.AllowUserToResizeRows = false;
            this.dgvFiles.AutoGenerateColumns = false;
            this.dgvFiles.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvFiles.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvFiles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFiles.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSelected,
            this.colFileName,
            this.colCreationTime,
            this.colSize});
            this.dgvFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFiles.Location = new System.Drawing.Point(0, 84);
            this.dgvFiles.Margin = new System.Windows.Forms.Padding(0);
            this.dgvFiles.MultiSelect = true;
            this.dgvFiles.Name = "dgvFiles";
            this.dgvFiles.RowHeadersVisible = false;
            this.dgvFiles.RowTemplate.Height = 27;
            this.dgvFiles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFiles.Size = new System.Drawing.Size(936, 432);
            this.dgvFiles.TabIndex = 2;
            this.dgvFiles.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFiles_CellDoubleClick);
            this.dgvFiles.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFiles_CellValueChanged);
            this.dgvFiles.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvFiles_CurrentCellDirtyStateChanged);
            //
            // colSelected
            //
            this.colSelected.DataPropertyName = "Selected";
            this.colSelected.HeaderText = "选择";
            this.colSelected.Name = "colSelected";
            this.colSelected.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colSelected.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSelected.Width = 54;
            //
            // colFileName
            //
            this.colFileName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colFileName.DataPropertyName = "FileName";
            this.colFileName.HeaderText = "文件名";
            this.colFileName.MinimumWidth = 180;
            this.colFileName.Name = "colFileName";
            this.colFileName.ReadOnly = true;
            this.colFileName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colCreationTime
            //
            this.colCreationTime.DataPropertyName = "CreationTime";
            this.colCreationTime.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss";
            this.colCreationTime.HeaderText = "产生时间";
            this.colCreationTime.Name = "colCreationTime";
            this.colCreationTime.ReadOnly = true;
            this.colCreationTime.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCreationTime.Width = 165;
            //
            // colSize
            //
            this.colSize.DataPropertyName = "Size";
            this.colSize.HeaderText = "大小";
            this.colSize.Name = "colSize";
            this.colSize.ReadOnly = true;
            this.colSize.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSize.Width = 90;
            //
            // orderLayout
            //
            this.orderLayout.ColumnCount = 3;
            this.orderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.orderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.orderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.orderLayout.Controls.Add(this.lblMergeOrder, 0, 0);
            this.orderLayout.Controls.Add(this.txtSelectedFiles, 1, 0);
            this.orderLayout.Controls.Add(this.orderButtonLayout, 2, 0);
            this.orderLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.orderLayout.Location = new System.Drawing.Point(0, 516);
            this.orderLayout.Margin = new System.Windows.Forms.Padding(0);
            this.orderLayout.Name = "orderLayout";
            this.orderLayout.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.orderLayout.RowCount = 1;
            this.orderLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.orderLayout.Size = new System.Drawing.Size(936, 132);
            this.orderLayout.TabIndex = 3;
            //
            // lblMergeOrder
            //
            this.lblMergeOrder.AutoSize = true;
            this.lblMergeOrder.Location = new System.Drawing.Point(0, 12);
            this.lblMergeOrder.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.lblMergeOrder.Name = "lblMergeOrder";
            this.lblMergeOrder.Size = new System.Drawing.Size(53, 16);
            this.lblMergeOrder.TabIndex = 0;
            this.lblMergeOrder.Text = "合并顺序";
            //
            // txtSelectedFiles
            //
            this.txtSelectedFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSelectedFiles.Location = new System.Drawing.Point(76, 8);
            this.txtSelectedFiles.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.txtSelectedFiles.Multiline = true;
            this.txtSelectedFiles.Name = "txtSelectedFiles";
            this.txtSelectedFiles.ReadOnly = true;
            this.txtSelectedFiles.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSelectedFiles.Size = new System.Drawing.Size(804, 116);
            this.txtSelectedFiles.TabIndex = 1;
            //
            // orderButtonLayout
            //
            this.orderButtonLayout.ColumnCount = 1;
            this.orderButtonLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.orderButtonLayout.Controls.Add(this.btnMoveUp, 0, 0);
            this.orderButtonLayout.Controls.Add(this.btnMoveDown, 0, 1);
            this.orderButtonLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.orderButtonLayout.Location = new System.Drawing.Point(888, 8);
            this.orderButtonLayout.Margin = new System.Windows.Forms.Padding(0);
            this.orderButtonLayout.Name = "orderButtonLayout";
            this.orderButtonLayout.RowCount = 2;
            this.orderButtonLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.orderButtonLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.orderButtonLayout.Size = new System.Drawing.Size(48, 80);
            this.orderButtonLayout.TabIndex = 2;
            //
            // btnMoveUp
            //
            this.btnMoveUp.Enabled = false;
            this.btnMoveUp.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F);
            this.btnMoveUp.Location = new System.Drawing.Point(4, 0);
            this.btnMoveUp.Margin = new System.Windows.Forms.Padding(4, 0, 0, 6);
            this.btnMoveUp.Name = "btnMoveUp";
            this.btnMoveUp.Size = new System.Drawing.Size(40, 34);
            this.btnMoveUp.TabIndex = 0;
            this.btnMoveUp.Text = "↑";
            this.toolTip.SetToolTip(this.btnMoveUp, "向上移动");
            this.btnMoveUp.UseVisualStyleBackColor = true;
            this.btnMoveUp.Click += new System.EventHandler(this.btnMoveUp_Click);
            //
            // btnMoveDown
            //
            this.btnMoveDown.Enabled = false;
            this.btnMoveDown.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F);
            this.btnMoveDown.Location = new System.Drawing.Point(4, 40);
            this.btnMoveDown.Margin = new System.Windows.Forms.Padding(4, 0, 0, 6);
            this.btnMoveDown.Name = "btnMoveDown";
            this.btnMoveDown.Size = new System.Drawing.Size(40, 34);
            this.btnMoveDown.TabIndex = 1;
            this.btnMoveDown.Text = "↓";
            this.toolTip.SetToolTip(this.btnMoveDown, "向下移动");
            this.btnMoveDown.UseVisualStyleBackColor = true;
            this.btnMoveDown.Click += new System.EventHandler(this.btnMoveDown_Click);
            //
            // actionLayout
            //
            this.actionLayout.ColumnCount = 2;
            this.actionLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.actionLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.actionLayout.Controls.Add(this.lblStatus, 0, 0);
            this.actionLayout.Controls.Add(this.btnMerge, 1, 0);
            this.actionLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actionLayout.Location = new System.Drawing.Point(0, 648);
            this.actionLayout.Margin = new System.Windows.Forms.Padding(0);
            this.actionLayout.Name = "actionLayout";
            this.actionLayout.RowCount = 1;
            this.actionLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.actionLayout.Size = new System.Drawing.Size(936, 48);
            this.actionLayout.TabIndex = 4;
            //
            // lblStatus
            //
            this.lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(0, 16);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(141, 16);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "共 0 个文件，已选择 0 个。";
            //
            // btnMerge
            //
            this.btnMerge.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnMerge.Enabled = false;
            this.btnMerge.Location = new System.Drawing.Point(814, 7);
            this.btnMerge.Margin = new System.Windows.Forms.Padding(0);
            this.btnMerge.Name = "btnMerge";
            this.btnMerge.Size = new System.Drawing.Size(122, 34);
            this.btnMerge.TabIndex = 1;
            this.btnMerge.Text = "合并选中 PDF";
            this.btnMerge.UseVisualStyleBackColor = true;
            this.btnMerge.Click += new System.EventHandler(this.btnMerge_Click);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 720);
            this.Controls.Add(this.rootLayout);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "MainForm";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PDF 合并工具";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.rootLayout.ResumeLayout(false);
            this.folderLayout.ResumeLayout(false);
            this.folderLayout.PerformLayout();
            this.filterPanel.ResumeLayout(false);
            this.filterPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFiles)).EndInit();
            this.orderLayout.ResumeLayout(false);
            this.orderLayout.PerformLayout();
            this.orderButtonLayout.ResumeLayout(false);
            this.actionLayout.ResumeLayout(false);
            this.actionLayout.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
