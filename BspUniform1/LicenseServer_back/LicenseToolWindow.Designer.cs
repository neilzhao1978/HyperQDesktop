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
            initBtn = new Button();
            textBoxMachineCode = new TextBox();
            updateLicense = new Button();
            label1 = new Label();
            textBoxCurrentLeftNum = new TextBox();
            label2 = new Label();
            label3 = new Label();
            button1 = new Button();
            label4 = new Label();
            textBoxNewAdded = new TextBox();
            SuspendLayout();
            // 
            // initBtn
            // 
            initBtn.Location = new Point(85, 185);
            initBtn.Margin = new Padding(4);
            initBtn.Name = "initBtn";
            initBtn.Size = new Size(88, 33);
            initBtn.TabIndex = 0;
            initBtn.Text = "初始化";
            initBtn.UseVisualStyleBackColor = true;
            //initBtn.Click += init_Click;
            // 
            // textBoxMachineCode
            // 
            textBoxMachineCode.Location = new Point(85, 13);
            textBoxMachineCode.Margin = new Padding(4);
            textBoxMachineCode.Multiline = true;
            textBoxMachineCode.Name = "textBoxMachineCode";
            textBoxMachineCode.Size = new Size(450, 80);
            textBoxMachineCode.TabIndex = 1;
            // 
            // updateLicense
            // 
            updateLicense.Location = new Point(207, 185);
            updateLicense.Margin = new Padding(4);
            updateLicense.Name = "updateLicense";
            updateLicense.Size = new Size(88, 33);
            updateLicense.TabIndex = 2;
            updateLicense.Text = "新增许可";
            updateLicense.UseVisualStyleBackColor = true;
            //updateLicense.Click += updateLicense_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(2, 108);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(68, 17);
            label1.TabIndex = 3;
            label1.Text = "许可剩余量";
            // 
            // textBoxCurrentLeftNum
            // 
            textBoxCurrentLeftNum.Location = new Point(85, 103);
            textBoxCurrentLeftNum.Margin = new Padding(4);
            textBoxCurrentLeftNum.Name = "textBoxCurrentLeftNum";
            textBoxCurrentLeftNum.Size = new Size(450, 23);
            textBoxCurrentLeftNum.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 17);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(44, 17);
            label2.TabIndex = 5;
            label2.Text = "机器码";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 232);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(392, 17);
            label3.TabIndex = 6;
            label3.Text = "新安装后先初始化，收到客户的机器码后，点击刷新，再更新点击更新。";
            // 
            // button1
            // 
            button1.Location = new Point(328, 185);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(88, 33);
            button1.TabIndex = 7;
            button1.Text = "加载";
            button1.UseVisualStyleBackColor = true;
            //button1.Click += button1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(2, 137);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(80, 17);
            label4.TabIndex = 8;
            label4.Text = "新增许可数量";
            // 
            // textBoxNewAdded
            // 
            textBoxNewAdded.Location = new Point(85, 134);
            textBoxNewAdded.Margin = new Padding(4);
            textBoxNewAdded.Name = "textBoxNewAdded";
            textBoxNewAdded.Size = new Size(450, 23);
            textBoxNewAdded.TabIndex = 9;
            // 
            // LicenseToolWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(540, 265);
            Controls.Add(textBoxNewAdded);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textBoxCurrentLeftNum);
            Controls.Add(label1);
            Controls.Add(updateLicense);
            Controls.Add(textBoxMachineCode);
            Controls.Add(initBtn);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(4);
            Name = "LicenseToolWindow";
            StartPosition = FormStartPosition.CenterParent;
            Text = "LicenseToolWindows";
            TopMost = true;
            //Load += LicenseTool_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button initBtn;
        private System.Windows.Forms.TextBox textBoxMachineCode;
        private System.Windows.Forms.Button updateLicense;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxCurrentLeftNum;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
        private Label label4;
        private TextBox textBoxNewAdded;
    }
}