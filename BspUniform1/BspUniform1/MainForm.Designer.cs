
namespace BspUniform1
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.startBoying = new System.Windows.Forms.Button();
            this.startHyperQ = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.批量分析静息期高频ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.分析恢复期高频ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.数据批量导出ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.数据批量分析ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.静息数据批量导出ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hyperQ趋势图ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.startSetting = new System.Windows.Forms.Button();
            this.help = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.buttonPrint = new System.Windows.Forms.Button();
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem9 = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.labelDataPath = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.冠脉狭窄诊断ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.contextMenuStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // startBoying
            // 
            this.startBoying.FlatAppearance.BorderSize = 0;
            this.startBoying.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.startBoying.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F);
            this.startBoying.Image = global::BspUniform1.Properties.Resources.bt01;
            this.startBoying.Location = new System.Drawing.Point(26, 16);
            this.startBoying.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.startBoying.Name = "startBoying";
            this.startBoying.Size = new System.Drawing.Size(211, 54);
            this.startBoying.TabIndex = 0;
            this.startBoying.UseVisualStyleBackColor = true;
            this.startBoying.Click += new System.EventHandler(this.startEdan_Click);
            this.startBoying.MouseLeave += new System.EventHandler(this.startBoying_MouseLeave);
            this.startBoying.MouseHover += new System.EventHandler(this.startBoying_MouseHover);
            // 
            // startHyperQ
            // 
            this.startHyperQ.ContextMenuStrip = this.contextMenuStrip1;
            this.startHyperQ.FlatAppearance.BorderSize = 0;
            this.startHyperQ.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.startHyperQ.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F);
            this.startHyperQ.Image = global::BspUniform1.Properties.Resources.bt02;
            this.startHyperQ.Location = new System.Drawing.Point(26, 78);
            this.startHyperQ.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.startHyperQ.Name = "startHyperQ";
            this.startHyperQ.Size = new System.Drawing.Size(211, 53);
            this.startHyperQ.TabIndex = 1;
            this.startHyperQ.UseVisualStyleBackColor = true;
            this.startHyperQ.Click += new System.EventHandler(this.startHyperQ_Click);
            this.startHyperQ.MouseClick += new System.Windows.Forms.MouseEventHandler(this.startHyperQ_MouseClick);
            this.startHyperQ.MouseLeave += new System.EventHandler(this.startHyperQ_MouseLeave);
            this.startHyperQ.MouseHover += new System.EventHandler(this.startHyperQ_MouseHover);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem2,
            this.批量分析静息期高频ToolStripMenuItem,
            this.toolStripMenuItem3,
            this.分析恢复期高频ToolStripMenuItem,
            this.数据批量导出ToolStripMenuItem,
            this.数据批量分析ToolStripMenuItem,
            this.静息数据批量导出ToolStripMenuItem,
            this.hyperQ趋势图ToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(192, 180);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(191, 22);
            this.toolStripMenuItem2.Text = "分析静息期高频";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.toolStripMenuItem2_Click);
            // 
            // 批量分析静息期高频ToolStripMenuItem
            // 
            this.批量分析静息期高频ToolStripMenuItem.Name = "批量分析静息期高频ToolStripMenuItem";
            this.批量分析静息期高频ToolStripMenuItem.Size = new System.Drawing.Size(191, 22);
            this.批量分析静息期高频ToolStripMenuItem.Text = "批量分析静息期高频";
            this.批量分析静息期高频ToolStripMenuItem.Click += new System.EventHandler(this.批量分析静息期高频ToolStripMenuItem_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(191, 22);
            this.toolStripMenuItem3.Text = "分析运动期高频";
            this.toolStripMenuItem3.Click += new System.EventHandler(this.toolStripMenuItem3_Click);
            // 
            // 分析恢复期高频ToolStripMenuItem
            // 
            this.分析恢复期高频ToolStripMenuItem.Name = "分析恢复期高频ToolStripMenuItem";
            this.分析恢复期高频ToolStripMenuItem.Size = new System.Drawing.Size(191, 22);
            this.分析恢复期高频ToolStripMenuItem.Text = "分析恢复期高频";
            this.分析恢复期高频ToolStripMenuItem.Click += new System.EventHandler(this.toolStripMenuItem4_Click);
            // 
            // 数据批量导出ToolStripMenuItem
            // 
            this.数据批量导出ToolStripMenuItem.Name = "数据批量导出ToolStripMenuItem";
            this.数据批量导出ToolStripMenuItem.Size = new System.Drawing.Size(191, 22);
            this.数据批量导出ToolStripMenuItem.Text = "运动数据批量导出";
            this.数据批量导出ToolStripMenuItem.Click += new System.EventHandler(this.ExportAllStressDataToolStripMenuItem_Click);
            // 
            // 数据批量分析ToolStripMenuItem
            // 
            this.数据批量分析ToolStripMenuItem.Name = "数据批量分析ToolStripMenuItem";
            this.数据批量分析ToolStripMenuItem.Size = new System.Drawing.Size(191, 22);
            this.数据批量分析ToolStripMenuItem.Text = "数据批量分析";
            this.数据批量分析ToolStripMenuItem.Click += new System.EventHandler(this.batchAnalyseToolStripMenuItem_Click);
            // 
            // 静息数据批量导出ToolStripMenuItem
            // 
            this.静息数据批量导出ToolStripMenuItem.Name = "静息数据批量导出ToolStripMenuItem";
            this.静息数据批量导出ToolStripMenuItem.Size = new System.Drawing.Size(191, 22);
            this.静息数据批量导出ToolStripMenuItem.Text = "静息数据批量导出";
            this.静息数据批量导出ToolStripMenuItem.Click += new System.EventHandler(this.ExportAllRestDataToolStripMenuItem_Click);
            // 
            // hyperQ趋势图ToolStripMenuItem
            // 
            this.hyperQ趋势图ToolStripMenuItem.Name = "hyperQ趋势图ToolStripMenuItem";
            this.hyperQ趋势图ToolStripMenuItem.Size = new System.Drawing.Size(191, 22);
            this.hyperQ趋势图ToolStripMenuItem.Text = "HyperQ趋势图";
            this.hyperQ趋势图ToolStripMenuItem.Click += new System.EventHandler(this.hyperQ趋势图ToolStripMenuItem_Click);
            // 
            // startSetting
            // 
            this.startSetting.Enabled = false;
            this.startSetting.FlatAppearance.BorderSize = 0;
            this.startSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.startSetting.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F);
            this.startSetting.Image = global::BspUniform1.Properties.Resources.bt03;
            this.startSetting.Location = new System.Drawing.Point(26, 196);
            this.startSetting.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.startSetting.Name = "startSetting";
            this.startSetting.Size = new System.Drawing.Size(211, 54);
            this.startSetting.TabIndex = 2;
            this.startSetting.UseVisualStyleBackColor = true;
            this.startSetting.Click += new System.EventHandler(this.startSetting_Click);
            this.startSetting.MouseLeave += new System.EventHandler(this.startSetting_MouseLeave);
            this.startSetting.MouseHover += new System.EventHandler(this.startSetting_MouseHover);
            // 
            // help
            // 
            this.help.FlatAppearance.BorderSize = 0;
            this.help.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.help.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F);
            this.help.Image = global::BspUniform1.Properties.Resources.bt04;
            this.help.Location = new System.Drawing.Point(26, 258);
            this.help.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.help.Name = "help";
            this.help.Size = new System.Drawing.Size(211, 55);
            this.help.TabIndex = 3;
            this.help.UseVisualStyleBackColor = true;
            this.help.Click += new System.EventHandler(this.help_Click);
            this.help.MouseLeave += new System.EventHandler(this.help_MouseLeave);
            this.help.MouseHover += new System.EventHandler(this.help_MouseHover);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.buttonPrint);
            this.panel1.Controls.Add(this.help);
            this.panel1.Controls.Add(this.startSetting);
            this.panel1.Controls.Add(this.startHyperQ);
            this.panel1.Controls.Add(this.startBoying);
            this.panel1.Location = new System.Drawing.Point(10, 5);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(264, 324);
            this.panel1.TabIndex = 5;
            // 
            // buttonPrint
            // 
            this.buttonPrint.ContextMenuStrip = this.contextMenuStrip2;
            this.buttonPrint.FlatAppearance.BorderSize = 0;
            this.buttonPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonPrint.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F);
            this.buttonPrint.Image = global::BspUniform1.Properties.Resources.bt05;
            this.buttonPrint.Location = new System.Drawing.Point(26, 139);
            this.buttonPrint.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonPrint.Name = "buttonPrint";
            this.buttonPrint.Size = new System.Drawing.Size(211, 50);
            this.buttonPrint.TabIndex = 4;
            this.buttonPrint.UseVisualStyleBackColor = true;
            this.buttonPrint.Click += new System.EventHandler(this.buttonPrint_Click);
            this.buttonPrint.MouseLeave += new System.EventHandler(this.buttonPrint_MouseLeave);
            this.buttonPrint.MouseHover += new System.EventHandler(this.buttonPrint_MouseHover);
            // 
            // contextMenuStrip2
            // 
            this.contextMenuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem9,
            this.冠脉狭窄诊断ToolStripMenuItem});
            this.contextMenuStrip2.Name = "contextMenuStrip1";
            this.contextMenuStrip2.Size = new System.Drawing.Size(181, 70);
            // 
            // toolStripMenuItem9
            // 
            this.toolStripMenuItem9.Name = "toolStripMenuItem9";
            this.toolStripMenuItem9.Size = new System.Drawing.Size(180, 22);
            this.toolStripMenuItem9.Text = "数据浏览分析";
            this.toolStripMenuItem9.Click += new System.EventHandler(this.toolStripMenuItem9_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.DarkGray;
            this.label1.Location = new System.Drawing.Point(472, 341);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(231, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Copyright © 2020 毕胜普生物科技有限公司. ";
            // 
            // labelDataPath
            // 
            this.labelDataPath.AutoSize = true;
            this.labelDataPath.ForeColor = System.Drawing.Color.DarkGray;
            this.labelDataPath.Location = new System.Drawing.Point(1, 341);
            this.labelDataPath.Name = "labelDataPath";
            this.labelDataPath.Size = new System.Drawing.Size(91, 13);
            this.labelDataPath.TabIndex = 8;
            this.labelDataPath.Text = "当前数据路径：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.DarkGray;
            this.label2.Location = new System.Drawing.Point(193, 341);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 13);
            this.label2.TabIndex = 10;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Location = new System.Drawing.Point(0, 333);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 12, 0);
            this.statusStrip1.Size = new System.Drawing.Size(735, 22);
            this.statusStrip1.TabIndex = 9;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // 冠脉狭窄诊断ToolStripMenuItem
            // 
            this.冠脉狭窄诊断ToolStripMenuItem.Name = "冠脉狭窄诊断ToolStripMenuItem";
            this.冠脉狭窄诊断ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.冠脉狭窄诊断ToolStripMenuItem.Text = "冠脉狭窄诊断";
            this.冠脉狭窄诊断ToolStripMenuItem.Click += new System.EventHandler(this.冠脉狭窄诊断ToolStripMenuItem_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::BspUniform1.Properties.Resources.bg;
            this.ClientSize = new System.Drawing.Size(735, 355);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.labelDataPath);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.statusStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "主窗口";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.contextMenuStrip1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.contextMenuStrip2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button startBoying;
        private System.Windows.Forms.Button startHyperQ;
        private System.Windows.Forms.Button startSetting;
        private System.Windows.Forms.Button help;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelDataPath;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem 分析恢复期高频ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 数据批量导出ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 数据批量分析ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 静息数据批量导出ToolStripMenuItem;
        private System.Windows.Forms.Button buttonPrint;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem9;
        private System.Windows.Forms.ToolStripMenuItem hyperQ趋势图ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 批量分析静息期高频ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 冠脉狭窄诊断ToolStripMenuItem;
    }
}

