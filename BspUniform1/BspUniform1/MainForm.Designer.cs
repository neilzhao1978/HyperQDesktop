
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
            this.startEdan = new System.Windows.Forms.Button();
            this.startHyperQ = new System.Windows.Forms.Button();
            this.startSetting = new System.Windows.Forms.Button();
            this.help = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // startEdan
            // 
            this.startEdan.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.startEdan.Location = new System.Drawing.Point(12, 12);
            this.startEdan.Name = "startEdan";
            this.startEdan.Size = new System.Drawing.Size(303, 85);
            this.startEdan.TabIndex = 0;
            this.startEdan.Text = "启动心电采集";
            this.startEdan.UseVisualStyleBackColor = true;
            this.startEdan.Click += new System.EventHandler(this.startEdan_Click);
            // 
            // startHyperQ
            // 
            this.startHyperQ.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.startHyperQ.Location = new System.Drawing.Point(323, 12);
            this.startHyperQ.Name = "startHyperQ";
            this.startHyperQ.Size = new System.Drawing.Size(303, 85);
            this.startHyperQ.TabIndex = 1;
            this.startHyperQ.Text = "启动HyperQ";
            this.startHyperQ.UseVisualStyleBackColor = true;
            this.startHyperQ.Click += new System.EventHandler(this.startHyperQ_Click);
            // 
            // startSetting
            // 
            this.startSetting.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.startSetting.Location = new System.Drawing.Point(12, 108);
            this.startSetting.Name = "startSetting";
            this.startSetting.Size = new System.Drawing.Size(303, 85);
            this.startSetting.TabIndex = 2;
            this.startSetting.Text = "设置";
            this.startSetting.UseVisualStyleBackColor = true;
            this.startSetting.Click += new System.EventHandler(this.startSetting_Click);
            // 
            // help
            // 
            this.help.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.help.Location = new System.Drawing.Point(323, 108);
            this.help.Name = "help";
            this.help.Size = new System.Drawing.Size(303, 85);
            this.help.TabIndex = 3;
            this.help.Text = "关于";
            this.help.UseVisualStyleBackColor = true;
            // 
            // HyperQ
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(635, 203);
            this.Controls.Add(this.help);
            this.Controls.Add(this.startSetting);
            this.Controls.Add(this.startHyperQ);
            this.Controls.Add(this.startEdan);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "HyperQ";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HyperQ";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button startEdan;
        private System.Windows.Forms.Button startHyperQ;
        private System.Windows.Forms.Button startSetting;
        private System.Windows.Forms.Button help;
    }
}

