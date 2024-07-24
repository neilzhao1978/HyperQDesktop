using System.Drawing;
using System.Windows.Forms;

namespace LicenseServer
{
    partial class LicenseToolWindow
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
            this.initBtn = new System.Windows.Forms.Button();
            this.textBoxMachineCode = new System.Windows.Forms.TextBox();
            this.updateLicense = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxCurrentLeftNum = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.buttonLoad = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxNewAdded = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // initBtn
            // 
            this.initBtn.Location = new System.Drawing.Point(73, 131);
            this.initBtn.Name = "initBtn";
            this.initBtn.Size = new System.Drawing.Size(75, 23);
            this.initBtn.TabIndex = 0;
            this.initBtn.Text = "初始化";
            this.initBtn.UseVisualStyleBackColor = true;
            this.initBtn.Click += new System.EventHandler(this.init_Click);
            // 
            // textBoxMachineCode
            // 
            this.textBoxMachineCode.Location = new System.Drawing.Point(73, 9);
            this.textBoxMachineCode.Multiline = true;
            this.textBoxMachineCode.Name = "textBoxMachineCode";
            this.textBoxMachineCode.Size = new System.Drawing.Size(386, 58);
            this.textBoxMachineCode.TabIndex = 1;
            // 
            // updateLicense
            // 
            this.updateLicense.Location = new System.Drawing.Point(350, 131);
            this.updateLicense.Name = "updateLicense";
            this.updateLicense.Size = new System.Drawing.Size(75, 23);
            this.updateLicense.TabIndex = 2;
            this.updateLicense.Text = "合并";
            this.updateLicense.UseVisualStyleBackColor = true;
            this.updateLicense.Click += new System.EventHandler(this.MergeLicense_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(2, 76);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 12);
            this.label1.TabIndex = 3;
            this.label1.Text = "许可剩余量";
            // 
            // textBoxCurrentLeftNum
            // 
            this.textBoxCurrentLeftNum.Location = new System.Drawing.Point(73, 73);
            this.textBoxCurrentLeftNum.Name = "textBoxCurrentLeftNum";
            this.textBoxCurrentLeftNum.ReadOnly = true;
            this.textBoxCurrentLeftNum.Size = new System.Drawing.Size(386, 21);
            this.textBoxCurrentLeftNum.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 5;
            this.label2.Text = "机器码";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 164);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(365, 12);
            this.label3.TabIndex = 6;
            this.label3.Text = "新安装后先初始化。申请时，将机器码发给后客服，等待客服完成。";
            // 
            // buttonLoad
            // 
            this.buttonLoad.Location = new System.Drawing.Point(206, 131);
            this.buttonLoad.Name = "buttonLoad";
            this.buttonLoad.Size = new System.Drawing.Size(75, 23);
            this.buttonLoad.TabIndex = 7;
            this.buttonLoad.Text = "加载";
            this.buttonLoad.UseVisualStyleBackColor = true;
            this.buttonLoad.Click += new System.EventHandler(this.buttonLoad_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 98);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 12);
            this.label4.TabIndex = 8;
            this.label4.Text = "新增数量";
            // 
            // textBoxNewAdded
            // 
            this.textBoxNewAdded.Location = new System.Drawing.Point(73, 95);
            this.textBoxNewAdded.Name = "textBoxNewAdded";
            this.textBoxNewAdded.ReadOnly = true;
            this.textBoxNewAdded.Size = new System.Drawing.Size(386, 21);
            this.textBoxNewAdded.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 185);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(425, 12);
            this.label5.TabIndex = 10;
            this.label5.Text = "客服增加许可后，点加载，确认新增数量与申请数一致，再点合并，更新到本地";
            // 
            // LicenseToolWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(463, 216);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBoxNewAdded);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.buttonLoad);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxCurrentLeftNum);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.updateLicense);
            this.Controls.Add(this.textBoxMachineCode);
            this.Controls.Add(this.initBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "LicenseToolWindow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "LicenseToolWindows";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.LicenseToolWindow_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button initBtn;
        private System.Windows.Forms.TextBox textBoxMachineCode;
        private System.Windows.Forms.Button updateLicense;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxCurrentLeftNum;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonLoad;
        private Label label4;
        private TextBox textBoxNewAdded;
        private Label label5;
    }
}