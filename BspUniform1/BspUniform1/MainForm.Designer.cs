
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.startBoying = new System.Windows.Forms.Button();
            this.startHyperQ = new System.Windows.Forms.Button();
            this.startSetting = new System.Windows.Forms.Button();
            this.help = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.labelDataPath = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // startBoying
            // 
            this.startBoying.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.startBoying.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.startBoying.Location = new System.Drawing.Point(43, 30);
            this.startBoying.Name = "startBoying";
            this.startBoying.Size = new System.Drawing.Size(216, 61);
            this.startBoying.TabIndex = 0;
            this.startBoying.Text = "心电工作站";
            this.startBoying.UseVisualStyleBackColor = true;
            this.startBoying.Click += new System.EventHandler(this.startEdan_Click);
            this.startBoying.MouseLeave += new System.EventHandler(this.startBoying_MouseLeave);
            this.startBoying.MouseHover += new System.EventHandler(this.startBoying_MouseHover);
            // 
            // startHyperQ
            // 
            this.startHyperQ.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.startHyperQ.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.startHyperQ.Location = new System.Drawing.Point(43, 119);
            this.startHyperQ.Name = "startHyperQ";
            this.startHyperQ.Size = new System.Drawing.Size(216, 61);
            this.startHyperQ.TabIndex = 1;
            this.startHyperQ.Text = "心电数据分析软件";
            this.startHyperQ.UseVisualStyleBackColor = true;
            this.startHyperQ.Click += new System.EventHandler(this.startHyperQ_Click);
            this.startHyperQ.MouseLeave += new System.EventHandler(this.startHyperQ_MouseLeave);
            this.startHyperQ.MouseHover += new System.EventHandler(this.startHyperQ_MouseHover);
            // 
            // startSetting
            // 
            this.startSetting.Enabled = false;
            this.startSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.startSetting.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.startSetting.Location = new System.Drawing.Point(43, 208);
            this.startSetting.Name = "startSetting";
            this.startSetting.Size = new System.Drawing.Size(216, 61);
            this.startSetting.TabIndex = 2;
            this.startSetting.Text = "设置";
            this.startSetting.UseVisualStyleBackColor = true;
            this.startSetting.Click += new System.EventHandler(this.startSetting_Click);
            this.startSetting.MouseLeave += new System.EventHandler(this.startSetting_MouseLeave);
            this.startSetting.MouseHover += new System.EventHandler(this.startSetting_MouseHover);
            // 
            // help
            // 
            this.help.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.help.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.help.Location = new System.Drawing.Point(43, 297);
            this.help.Name = "help";
            this.help.Size = new System.Drawing.Size(216, 61);
            this.help.TabIndex = 3;
            this.help.Text = "关于";
            this.help.UseVisualStyleBackColor = true;
            this.help.Click += new System.EventHandler(this.help_Click);
            this.help.MouseLeave += new System.EventHandler(this.help_MouseLeave);
            this.help.MouseHover += new System.EventHandler(this.help_MouseHover);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(351, 53);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(479, 294);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.help);
            this.panel1.Controls.Add(this.startSetting);
            this.panel1.Controls.Add(this.startHyperQ);
            this.panel1.Controls.Add(this.startBoying);
            this.panel1.Location = new System.Drawing.Point(12, 23);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(308, 391);
            this.panel1.TabIndex = 5;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label1);
            this.panel2.Location = new System.Drawing.Point(12, 427);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(830, 30);
            this.panel2.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(245, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(365, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Copyright © 2020 毕胜普生物科技有限公司. All rights reserved.";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(351, 353);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(479, 28);
            this.textBox1.TabIndex = 7;
            // 
            // labelDataPath
            // 
            this.labelDataPath.AutoSize = true;
            this.labelDataPath.Location = new System.Drawing.Point(351, 396);
            this.labelDataPath.Name = "labelDataPath";
            this.labelDataPath.Size = new System.Drawing.Size(92, 17);
            this.labelDataPath.TabIndex = 8;
            this.labelDataPath.Text = "当前数据路径：";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(857, 465);
            this.Controls.Add(this.labelDataPath);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HyperQ-I 运动负荷试验测试系统";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button startBoying;
        private System.Windows.Forms.Button startHyperQ;
        private System.Windows.Forms.Button startSetting;
        private System.Windows.Forms.Button help;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label labelDataPath;
    }
}

