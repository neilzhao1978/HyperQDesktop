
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
            this.startBoying = new System.Windows.Forms.Button();
            this.startHyperQ = new System.Windows.Forms.Button();
            this.startSetting = new System.Windows.Forms.Button();
            this.help = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.labelDataPath = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // startBoying
            // 
            this.startBoying.FlatAppearance.BorderSize = 0;
            this.startBoying.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.startBoying.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.startBoying.Image = global::BspUniform1.Properties.Resources.bt01;
            this.startBoying.Location = new System.Drawing.Point(43, 30);
            this.startBoying.Name = "startBoying";
            this.startBoying.Size = new System.Drawing.Size(216, 61);
            this.startBoying.TabIndex = 0;
            this.startBoying.UseVisualStyleBackColor = true;
            this.startBoying.Click += new System.EventHandler(this.startEdan_Click);
            this.startBoying.MouseLeave += new System.EventHandler(this.startBoying_MouseLeave);
            this.startBoying.MouseHover += new System.EventHandler(this.startBoying_MouseHover);
            // 
            // startHyperQ
            // 
            this.startHyperQ.FlatAppearance.BorderSize = 0;
            this.startHyperQ.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.startHyperQ.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.startHyperQ.Image = global::BspUniform1.Properties.Resources.bt02;
            this.startHyperQ.Location = new System.Drawing.Point(43, 119);
            this.startHyperQ.Name = "startHyperQ";
            this.startHyperQ.Size = new System.Drawing.Size(216, 61);
            this.startHyperQ.TabIndex = 1;
            this.startHyperQ.UseVisualStyleBackColor = true;
            this.startHyperQ.Click += new System.EventHandler(this.startHyperQ_Click);
            this.startHyperQ.MouseLeave += new System.EventHandler(this.startHyperQ_MouseLeave);
            this.startHyperQ.MouseHover += new System.EventHandler(this.startHyperQ_MouseHover);
            // 
            // startSetting
            // 
            this.startSetting.Enabled = false;
            this.startSetting.FlatAppearance.BorderSize = 0;
            this.startSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.startSetting.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.startSetting.Image = global::BspUniform1.Properties.Resources.bt03;
            this.startSetting.Location = new System.Drawing.Point(43, 208);
            this.startSetting.Name = "startSetting";
            this.startSetting.Size = new System.Drawing.Size(216, 61);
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
            this.help.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.help.Image = global::BspUniform1.Properties.Resources.bt04;
            this.help.Location = new System.Drawing.Point(43, 297);
            this.help.Name = "help";
            this.help.Size = new System.Drawing.Size(216, 61);
            this.help.TabIndex = 3;
            this.help.UseVisualStyleBackColor = true;
            this.help.Click += new System.EventHandler(this.help_Click);
            this.help.MouseLeave += new System.EventHandler(this.help_MouseLeave);
            this.help.MouseHover += new System.EventHandler(this.help_MouseHover);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.help);
            this.panel1.Controls.Add(this.startSetting);
            this.panel1.Controls.Add(this.startHyperQ);
            this.panel1.Controls.Add(this.startBoying);
            this.panel1.Location = new System.Drawing.Point(12, 23);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(308, 391);
            this.panel1.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.DarkGray;
            this.label1.Location = new System.Drawing.Point(471, 447);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(365, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Copyright © 2020 毕胜普生物科技有限公司. All rights reserved.";
            // 
            // labelDataPath
            // 
            this.labelDataPath.AutoSize = true;
            this.labelDataPath.ForeColor = System.Drawing.Color.DarkGray;
            this.labelDataPath.Location = new System.Drawing.Point(1, 446);
            this.labelDataPath.Name = "labelDataPath";
            this.labelDataPath.Size = new System.Drawing.Size(92, 17);
            this.labelDataPath.TabIndex = 8;
            this.labelDataPath.Text = "当前数据路径：";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Location = new System.Drawing.Point(0, 443);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(857, 22);
            this.statusStrip1.TabIndex = 9;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.DarkGray;
            this.label2.Location = new System.Drawing.Point(225, 446);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 17);
            this.label2.TabIndex = 10;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::BspUniform1.Properties.Resources.bg;
            this.ClientSize = new System.Drawing.Size(857, 465);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.labelDataPath);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.statusStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HyperQ-I 运动负荷试验测试系统";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panel1.ResumeLayout(false);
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
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.Label label2;
    }
}

