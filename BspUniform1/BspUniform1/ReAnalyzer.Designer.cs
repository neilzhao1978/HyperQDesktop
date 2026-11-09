using System.Drawing;
using System.Windows.Forms;

namespace BspUniform1
{
    partial class ReAnalyzer
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // The analyzers' dialog colours (GUIUtils\DialogLayout): white content, a grey button bar
        // under a thin line, light grid lines.
        private static readonly Color ContentBack = Color.White;
        private static readonly Color BarBack = Color.FromArgb(240, 240, 240);
        private static readonly Color BarLine = Color.FromArgb(223, 223, 223);
        private static readonly Color GridLine = Color.FromArgb(229, 229, 229);
        private static readonly Color HintText = Color.FromArgb(109, 109, 109);

        /// <summary>
        /// 数据浏览分析 laid out like the analyzers' 打开测试 dialog: the search box and the filters
        /// on top of a white content area, the recordings in a plain grid (system headers, light
        /// row lines, full-row selection), and a grey bar with the data folder on the left and
        /// 打开 / 关闭 on the right. The control names ReAnalyzer.cs uses are unchanged.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.buttonRefresh = new System.Windows.Forms.Button();
            this.radioButtonTimeDesc = new System.Windows.Forms.RadioButton();
            this.radioButtonTimeAsc = new System.Windows.Forms.RadioButton();
            this.placeHolderFileName = new System.Windows.Forms.Label();
            this.textBoxFileName = new System.Windows.Forms.TextBox();
            this.checkBoxAnalyzed = new System.Windows.Forms.CheckBox();
            this.checkBoxUnanalyzed = new System.Windows.Forms.CheckBox();
            this.checkBoxStress = new System.Windows.Forms.CheckBox();
            this.checkBoxRest = new System.Windows.Forms.CheckBox();
            this.labelFileCount = new System.Windows.Forms.Label();
            this.labelDataFolder = new System.Windows.Forms.Label();
            this.buttonChangeFolder = new System.Windows.Forms.Button();
            this.buttonOpen = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            this.Font = SystemFonts.MessageBoxFont;
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.BackColor = ContentBack;
            this.ClientSize = new Size(780, 600);
            this.MinimumSize = new Size(640, 420);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MinimizeBox = true;
            this.ShowIcon = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Name = "ReAnalyzer";
            this.Text = "数据浏览分析";

            var layout = new TableLayoutPanel
            {
                Name = "layout", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4,
                Padding = Padding.Empty, Margin = Padding.Empty, BackColor = ContentBack
            };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // ---- search line: name filter, 重新加载, file count ----
            var searchLine = new FlowLayoutPanel
            {
                Name = "searchLine", AutoSize = true, Dock = DockStyle.Fill, WrapContents = false,
                Padding = new Padding(20, 18, 20, 4), Margin = Padding.Empty
            };
            this.textBoxFileName.Name = "textBoxFileName";
            this.textBoxFileName.Width = 260;
            this.textBoxFileName.Margin = new Padding(0, 1, 8, 0);
            this.textBoxFileName.TabIndex = 0;
            this.textBoxFileName.AccessibleName = "文件名";
            this.textBoxFileName.Click += new System.EventHandler(this.textBox1_Click);
            this.textBoxFileName.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            this.textBoxFileName.HandleCreated += new System.EventHandler(this.textBoxFileName_HandleCreated);
            // The hint is the box's cue banner now; the label stays for the code that toggles it.
            this.placeHolderFileName.Name = "placeHolderFileName";
            this.placeHolderFileName.Text = "请输入文件名";
            this.placeHolderFileName.Visible = false;
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Text = "重新加载";
            this.buttonRefresh.AutoSize = true;
            this.buttonRefresh.MinimumSize = new Size(88, 0);
            this.buttonRefresh.Margin = new Padding(0, 0, 12, 0);
            this.buttonRefresh.TabIndex = 1;
            this.buttonRefresh.UseVisualStyleBackColor = true;
            this.buttonRefresh.Click += new System.EventHandler(this.buttonRefresh_Click);
            this.labelFileCount.Name = "labelFileCount";
            this.labelFileCount.AutoSize = true;
            this.labelFileCount.ForeColor = HintText;
            this.labelFileCount.Margin = new Padding(0, 5, 0, 0);
            searchLine.Controls.Add(this.textBoxFileName);
            searchLine.Controls.Add(this.buttonRefresh);
            searchLine.Controls.Add(this.labelFileCount);
            layout.Controls.Add(searchLine, 0, 0);

            // ---- filter line: 排序, 状态, 类型 ----
            var filterLine = new FlowLayoutPanel
            {
                Name = "filterLine", AutoSize = true, Dock = DockStyle.Fill, WrapContents = true,
                Padding = new Padding(20, 4, 20, 10), Margin = Padding.Empty
            };
            ConfigureOption(this.radioButtonTimeDesc, "radioButtonTimeDesc", "时间降序", 2);
            this.radioButtonTimeDesc.Checked = true;
            this.radioButtonTimeDesc.TabStop = true;
            ConfigureOption(this.radioButtonTimeAsc, "radioButtonTimeAsc", "时间升序", 3);
            ConfigureOption(this.checkBoxAnalyzed, "checkBoxAnalyzed", "已分析", 4);
            ConfigureOption(this.checkBoxUnanalyzed, "checkBoxUnanalyzed", "未分析", 5);
            ConfigureOption(this.checkBoxStress, "checkBoxStress", "运动", 6);
            ConfigureOption(this.checkBoxRest, "checkBoxRest", "静息", 7);
            this.checkBoxAnalyzed.Checked = true;
            this.checkBoxUnanalyzed.Checked = true;
            this.checkBoxStress.Checked = true;
            this.checkBoxRest.Checked = true;
            filterLine.Controls.Add(CreateOptionGroup("sortOptions", "排序：", this.radioButtonTimeDesc, this.radioButtonTimeAsc));
            filterLine.Controls.Add(CreateOptionGroup("stateOptions", "状态：", this.checkBoxAnalyzed, this.checkBoxUnanalyzed));
            filterLine.Controls.Add(CreateOptionGroup("typeOptions", "类型：", this.checkBoxStress, this.checkBoxRest));
            layout.Controls.Add(filterLine, 0, 1);

            // ---- the recordings ----
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Dock = DockStyle.Fill;
            this.dataGridView1.Margin = new Padding(20, 0, 20, 16);
            this.dataGridView1.TabIndex = 8;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.BackgroundColor = ContentBack;
            this.dataGridView1.BorderStyle = BorderStyle.FixedSingle;
            this.dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView1.GridColor = GridLine;
            this.dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.EnableHeadersVisualStyles = true;
            this.dataGridView1.RowTemplate.Height = 26;
            this.dataGridView1.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            this.dataGridView1.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
            this.dataGridView1.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
            this.dataGridView1.Columns.Add(new DataGridViewButtonColumn
            {
                Name = REANALYZE_COLUMN, Text = REANALYZE_COLUMN, UseColumnTextForButtonValue = true
            });
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_1);
            this.dataGridView1.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseDoubleClick);
            this.dataGridView1.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dataGridView1_DataBindingComplete);
            this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            this.dataGridView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
            layout.Controls.Add(this.dataGridView1, 0, 2);

            // ---- button bar: data folder on the left, 打开 / 关闭 on the right ----
            var bar = new TableLayoutPanel
            {
                Name = "buttonBar", Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 6, RowCount = 1,
                BackColor = BarBack, Padding = new Padding(20, 12, 20, 12), Margin = Padding.Empty
            };
            // Caption, folder (as wide as its text, FitDataFolderLabel), 变更, free room, 打开, 关闭.
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bar.Resize += (s, e) => FitDataFolderLabel();
            bar.Paint += (s, e) =>
            {
                using (var pen = new Pen(BarLine))
                {
                    e.Graphics.DrawLine(pen, 0, 0, bar.Width, 0);
                }
            };
            bar.Controls.Add(new Label { Text = "数据位置", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 0, 10, 0) }, 0, 0);
            this.labelDataFolder.Name = "labelDataFolder";
            this.labelDataFolder.AutoEllipsis = true;
            this.labelDataFolder.Dock = DockStyle.Fill;
            this.labelDataFolder.TextAlign = ContentAlignment.MiddleLeft;
            this.labelDataFolder.Margin = new Padding(0, 0, 8, 0);
            bar.Controls.Add(this.labelDataFolder, 1, 0);
            ConfigureBarButton(this.buttonChangeFolder, "buttonChangeFolder", "变更", 8);
            this.buttonChangeFolder.Margin = new Padding(0, 0, 12, 0);
            this.buttonChangeFolder.Click += new System.EventHandler(this.buttonChangeFolder_Click);
            bar.Controls.Add(this.buttonChangeFolder, 2, 0);
            ConfigureBarButton(this.buttonOpen, "buttonOpen", "打开", 9);
            this.buttonOpen.Enabled = false;
            this.buttonOpen.Click += new System.EventHandler(this.buttonOpen_Click);
            ConfigureBarButton(this.buttonClose, "buttonClose", "关闭", 10);
            this.buttonClose.Margin = new Padding(8, 0, 0, 0);
            this.buttonClose.DialogResult = DialogResult.Cancel;
            this.buttonClose.Click += new System.EventHandler(this.button1_Click);
            bar.Controls.Add(this.buttonOpen, 4, 0);
            bar.Controls.Add(this.buttonClose, 5, 0);
            layout.Controls.Add(bar, 0, 3);

            this.Controls.Add(layout);
            this.CancelButton = this.buttonClose;
            this.Load += new System.EventHandler(this.RestReAnalyzer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
        }

        private static void ConfigureOption(ButtonBase option, string name, string text, int tabIndex)
        {
            option.Name = name;
            option.Text = text;
            option.AutoSize = true;
            option.Margin = new Padding(0, 0, 14, 0);
            option.TabIndex = tabIndex;
            option.UseVisualStyleBackColor = true;
        }

        // A caption ("排序：") and its options on one line; the groups wrap on a narrow window.
        private FlowLayoutPanel CreateOptionGroup(string name, string caption, params Control[] options)
        {
            var group = new FlowLayoutPanel
            {
                Name = name, AutoSize = true, WrapContents = false, Margin = new Padding(0, 0, 24, 0)
            };
            group.Controls.Add(new Label { Text = caption, AutoSize = true, ForeColor = HintText, Margin = new Padding(0, 3, 4, 0) });
            foreach (Control option in options)
            {
                if (option is CheckBox)
                {
                    ((CheckBox)option).CheckedChanged += new System.EventHandler(this.CheckedChanged);
                }
                else if (option is RadioButton)
                {
                    ((RadioButton)option).CheckedChanged += new System.EventHandler(this.CheckedChanged);
                }
                group.Controls.Add(option);
            }
            return group;
        }

        private static void ConfigureBarButton(Button button, string name, string text, int tabIndex)
        {
            button.Name = name;
            button.Text = text;
            button.MinimumSize = new Size(88, 28);
            button.AutoSize = true;
            button.Margin = Padding.Empty;
            button.TabIndex = tabIndex;
            button.UseVisualStyleBackColor = true;
        }

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label placeHolderFileName;
        private System.Windows.Forms.TextBox textBoxFileName;
        private System.Windows.Forms.RadioButton radioButtonTimeDesc;
        private System.Windows.Forms.RadioButton radioButtonTimeAsc;
        private System.Windows.Forms.CheckBox checkBoxRest;
        private System.Windows.Forms.CheckBox checkBoxUnanalyzed;
        private System.Windows.Forms.CheckBox checkBoxStress;
        private System.Windows.Forms.CheckBox checkBoxAnalyzed;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Label labelFileCount;
        private System.Windows.Forms.Label labelDataFolder;
        private System.Windows.Forms.Button buttonChangeFolder;
        private System.Windows.Forms.Button buttonOpen;
        private System.Windows.Forms.Button buttonClose;
    }
}
