
namespace BspUniform1
{
    partial class Setting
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
            this.EdanPath = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxEdanPath = new System.Windows.Forms.TextBox();
            this.textBoxHyperQPath = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.HyperQPath = new System.Windows.Forms.Button();
            this.textBoxFilePath = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.filePathSetting = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // EdanPath
            // 
            this.EdanPath.Location = new System.Drawing.Point(363, 31);
            this.EdanPath.Name = "EdanPath";
            this.EdanPath.Size = new System.Drawing.Size(75, 23);
            this.EdanPath.TabIndex = 0;
            this.EdanPath.Text = "设置";
            this.EdanPath.UseVisualStyleBackColor = true;
            this.EdanPath.Click += new System.EventHandler(this.EdanPath_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(43, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "博英路径：";
            // 
            // textBoxEdanPath
            // 
            this.textBoxEdanPath.Location = new System.Drawing.Point(120, 31);
            this.textBoxEdanPath.Name = "textBoxEdanPath";
            this.textBoxEdanPath.Size = new System.Drawing.Size(237, 23);
            this.textBoxEdanPath.TabIndex = 2;
            // 
            // textBoxHyperQPath
            // 
            this.textBoxHyperQPath.Location = new System.Drawing.Point(120, 79);
            this.textBoxHyperQPath.Name = "textBoxHyperQPath";
            this.textBoxHyperQPath.Size = new System.Drawing.Size(237, 23);
            this.textBoxHyperQPath.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(43, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 17);
            this.label2.TabIndex = 4;
            this.label2.Text = "趋势图路径：";
            // 
            // HyperQPath
            // 
            this.HyperQPath.Location = new System.Drawing.Point(363, 79);
            this.HyperQPath.Name = "HyperQPath";
            this.HyperQPath.Size = new System.Drawing.Size(75, 23);
            this.HyperQPath.TabIndex = 3;
            this.HyperQPath.Text = "设置";
            this.HyperQPath.UseVisualStyleBackColor = true;
            this.HyperQPath.Click += new System.EventHandler(this.HyperQPath_Click);
            // 
            // textBoxFilePath
            // 
            this.textBoxFilePath.Location = new System.Drawing.Point(120, 132);
            this.textBoxFilePath.Name = "textBoxFilePath";
            this.textBoxFilePath.Size = new System.Drawing.Size(237, 23);
            this.textBoxFilePath.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(43, 138);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 17);
            this.label3.TabIndex = 7;
            this.label3.Text = "文件路径：";
            // 
            // filePathSetting
            // 
            this.filePathSetting.Location = new System.Drawing.Point(363, 132);
            this.filePathSetting.Name = "filePathSetting";
            this.filePathSetting.Size = new System.Drawing.Size(75, 23);
            this.filePathSetting.TabIndex = 6;
            this.filePathSetting.Text = "设置";
            this.filePathSetting.UseVisualStyleBackColor = true;
            this.filePathSetting.Click += new System.EventHandler(this.filePathSetting_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(322, 211);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(140, 17);
            this.label4.TabIndex = 9;
            this.label4.Text = "修改设置后请重启程序！";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(120, 177);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(112, 27);
            this.button1.TabIndex = 10;
            this.button1.Text = "保存";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(245, 177);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(112, 27);
            this.button2.TabIndex = 11;
            this.button2.Text = "取消";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Setting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(492, 237);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBoxFilePath);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.filePathSetting);
            this.Controls.Add(this.textBoxHyperQPath);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.HyperQPath);
            this.Controls.Add(this.textBoxEdanPath);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.EdanPath);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Setting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Setting";
            this.Load += new System.EventHandler(this.Setting_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button EdanPath;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxEdanPath;
        private System.Windows.Forms.TextBox textBoxHyperQPath;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button HyperQPath;
        private System.Windows.Forms.TextBox textBoxFilePath;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button filePathSetting;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}

