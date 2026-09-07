
namespace BspUniform1
{
    partial class DataBrowser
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.buttonRefresh = new System.Windows.Forms.Button();
            this.placeHolderFileName = new System.Windows.Forms.Label();
            this.textBoxFileName = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.checkBoxAnalyzed = new System.Windows.Forms.CheckBox();
            this.radioButtonTimeDesc = new System.Windows.Forms.RadioButton();
            this.checkBoxUnanalyzed = new System.Windows.Forms.CheckBox();
            this.radioButtonTimeAsc = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.checkBoxStress = new System.Windows.Forms.CheckBox();
            this.checkBoxRest = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(3, 16);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dataGridView1.RowTemplate.Height = 23;
            this.dataGridView1.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.Size = new System.Drawing.Size(311, 807);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseDoubleClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.buttonRefresh);
            this.groupBox1.Controls.Add(this.placeHolderFileName);
            this.groupBox1.Controls.Add(this.textBoxFileName);
            this.groupBox1.Controls.Add(this.panel2);
            this.groupBox1.Controls.Add(this.panel3);
            this.groupBox1.Location = new System.Drawing.Point(0, 14);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(317, 87);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "搜索条件";
            // 
            // buttonRefresh
            // 
            this.buttonRefresh.Location = new System.Drawing.Point(12, 55);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new System.Drawing.Size(144, 25);
            this.buttonRefresh.TabIndex = 11;
            this.buttonRefresh.Text = "重加载文件列表";
            this.buttonRefresh.UseVisualStyleBackColor = true;
            this.buttonRefresh.Click += new System.EventHandler(this.buttonRefresh_Click);
            // 
            // placeHolderFileName
            // 
            this.placeHolderFileName.AutoSize = true;
            this.placeHolderFileName.BackColor = System.Drawing.Color.Transparent;
            this.placeHolderFileName.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.placeHolderFileName.Location = new System.Drawing.Point(16, 26);
            this.placeHolderFileName.Name = "placeHolderFileName";
            this.placeHolderFileName.Size = new System.Drawing.Size(79, 13);
            this.placeHolderFileName.TabIndex = 1;
            this.placeHolderFileName.Text = "请输入文件名";
            // 
            // textBoxFileName
            // 
            this.textBoxFileName.Location = new System.Drawing.Point(12, 22);
            this.textBoxFileName.Name = "textBoxFileName";
            this.textBoxFileName.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBoxFileName.Size = new System.Drawing.Size(144, 20);
            this.textBoxFileName.TabIndex = 0;
            this.textBoxFileName.Click += new System.EventHandler(this.textBox1_Click);
            this.textBoxFileName.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.checkBoxAnalyzed);
            this.panel2.Controls.Add(this.radioButtonTimeDesc);
            this.panel2.Controls.Add(this.checkBoxUnanalyzed);
            this.panel2.Controls.Add(this.radioButtonTimeAsc);
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Location = new System.Drawing.Point(347, 21);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(81, 49);
            this.panel2.TabIndex = 9;
            this.panel2.Visible = false;
            // 
            // checkBoxAnalyzed
            // 
            this.checkBoxAnalyzed.AutoSize = true;
            this.checkBoxAnalyzed.Checked = true;
            this.checkBoxAnalyzed.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxAnalyzed.Location = new System.Drawing.Point(3, 5);
            this.checkBoxAnalyzed.Name = "checkBoxAnalyzed";
            this.checkBoxAnalyzed.Size = new System.Drawing.Size(62, 17);
            this.checkBoxAnalyzed.TabIndex = 2;
            this.checkBoxAnalyzed.Text = "已分析";
            this.checkBoxAnalyzed.UseVisualStyleBackColor = true;
            this.checkBoxAnalyzed.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // radioButtonTimeDesc
            // 
            this.radioButtonTimeDesc.AutoSize = true;
            this.radioButtonTimeDesc.Checked = true;
            this.radioButtonTimeDesc.Location = new System.Drawing.Point(0, 27);
            this.radioButtonTimeDesc.Name = "radioButtonTimeDesc";
            this.radioButtonTimeDesc.Size = new System.Drawing.Size(73, 17);
            this.radioButtonTimeDesc.TabIndex = 7;
            this.radioButtonTimeDesc.TabStop = true;
            this.radioButtonTimeDesc.Text = "时间降序";
            this.radioButtonTimeDesc.UseVisualStyleBackColor = true;
            this.radioButtonTimeDesc.Visible = false;
            this.radioButtonTimeDesc.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // checkBoxUnanalyzed
            // 
            this.checkBoxUnanalyzed.AutoSize = true;
            this.checkBoxUnanalyzed.Checked = true;
            this.checkBoxUnanalyzed.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxUnanalyzed.Location = new System.Drawing.Point(3, 29);
            this.checkBoxUnanalyzed.Name = "checkBoxUnanalyzed";
            this.checkBoxUnanalyzed.Size = new System.Drawing.Size(62, 17);
            this.checkBoxUnanalyzed.TabIndex = 4;
            this.checkBoxUnanalyzed.Text = "未分析";
            this.checkBoxUnanalyzed.UseVisualStyleBackColor = true;
            this.checkBoxUnanalyzed.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // radioButtonTimeAsc
            // 
            this.radioButtonTimeAsc.AutoSize = true;
            this.radioButtonTimeAsc.Location = new System.Drawing.Point(0, 2);
            this.radioButtonTimeAsc.Name = "radioButtonTimeAsc";
            this.radioButtonTimeAsc.Size = new System.Drawing.Size(73, 17);
            this.radioButtonTimeAsc.TabIndex = 6;
            this.radioButtonTimeAsc.Text = "时间升序";
            this.radioButtonTimeAsc.UseVisualStyleBackColor = true;
            this.radioButtonTimeAsc.Visible = false;
            this.radioButtonTimeAsc.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(0, -3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(81, 49);
            this.panel1.TabIndex = 8;
            this.panel1.Visible = false;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.checkBoxStress);
            this.panel3.Controls.Add(this.checkBoxRest);
            this.panel3.Location = new System.Drawing.Point(198, 23);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(81, 52);
            this.panel3.TabIndex = 10;
            // 
            // checkBoxStress
            // 
            this.checkBoxStress.AutoSize = true;
            this.checkBoxStress.Checked = true;
            this.checkBoxStress.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxStress.Location = new System.Drawing.Point(3, 5);
            this.checkBoxStress.Name = "checkBoxStress";
            this.checkBoxStress.Size = new System.Drawing.Size(50, 17);
            this.checkBoxStress.TabIndex = 3;
            this.checkBoxStress.Text = "运动";
            this.checkBoxStress.UseVisualStyleBackColor = true;
            this.checkBoxStress.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // checkBoxRest
            // 
            this.checkBoxRest.AutoSize = true;
            this.checkBoxRest.Checked = true;
            this.checkBoxRest.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxRest.Location = new System.Drawing.Point(3, 31);
            this.checkBoxRest.Name = "checkBoxRest";
            this.checkBoxRest.Size = new System.Drawing.Size(50, 17);
            this.checkBoxRest.TabIndex = 5;
            this.checkBoxRest.Text = "静息";
            this.checkBoxRest.UseVisualStyleBackColor = true;
            this.checkBoxRest.CheckedChanged += new System.EventHandler(this.CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.dataGridView1);
            this.groupBox2.Location = new System.Drawing.Point(0, 107);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(317, 826);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            // 
            // DataBrowser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(318, 934);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "DataBrowser";
            this.Text = "数据浏览分析";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.RestReAnalyzer_Load);
            this.Shown += new System.EventHandler(this.DataBrowser_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label placeHolderFileName;
        private System.Windows.Forms.TextBox textBoxFileName;
        private System.Windows.Forms.RadioButton radioButtonTimeDesc;
        private System.Windows.Forms.RadioButton radioButtonTimeAsc;
        private System.Windows.Forms.CheckBox checkBoxRest;
        private System.Windows.Forms.CheckBox checkBoxUnanalyzed;
        private System.Windows.Forms.CheckBox checkBoxStress;
        private System.Windows.Forms.CheckBox checkBoxAnalyzed;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}