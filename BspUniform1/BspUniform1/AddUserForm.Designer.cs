
namespace BspUniform1
{
    partial class AddUpdateUserForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.hint = new System.Windows.Forms.Label();
            this.role = new System.Windows.Forms.ComboBox();
            this.passwordConfirm = new System.Windows.Forms.TextBox();
            this.password = new System.Windows.Forms.TextBox();
            this.userName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.addUserBtn = new System.Windows.Forms.Button();
            this.closeAddUser = new System.Windows.Forms.Button();
            this.updateBtn = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.hint);
            this.panel1.Controls.Add(this.role);
            this.panel1.Controls.Add(this.passwordConfirm);
            this.panel1.Controls.Add(this.password);
            this.panel1.Controls.Add(this.userName);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(329, 193);
            this.panel1.TabIndex = 0;
            // 
            // hint
            // 
            this.hint.AutoSize = true;
            this.hint.ForeColor = System.Drawing.Color.Red;
            this.hint.Location = new System.Drawing.Point(59, 160);
            this.hint.Name = "hint";
            this.hint.Size = new System.Drawing.Size(0, 12);
            this.hint.TabIndex = 8;
            // 
            // role
            // 
            this.role.FormattingEnabled = true;
            this.role.Items.AddRange(new object[] {
            "admin",
            "doctor",
            "nurse",
            "other"});
            this.role.Location = new System.Drawing.Point(104, 120);
            this.role.Name = "role";
            this.role.Size = new System.Drawing.Size(202, 20);
            this.role.TabIndex = 7;
            this.role.Text = "admin";
            // 
            // passwordConfirm
            // 
            this.passwordConfirm.Location = new System.Drawing.Point(104, 88);
            this.passwordConfirm.Name = "passwordConfirm";
            this.passwordConfirm.Size = new System.Drawing.Size(202, 21);
            this.passwordConfirm.TabIndex = 6;
            this.passwordConfirm.UseSystemPasswordChar = true;
            this.passwordConfirm.TextChanged += new System.EventHandler(this.text_TextChanged);
            // 
            // password
            // 
            this.password.Location = new System.Drawing.Point(104, 55);
            this.password.Name = "password";
            this.password.Size = new System.Drawing.Size(202, 21);
            this.password.TabIndex = 5;
            this.password.UseSystemPasswordChar = true;
            this.password.TextChanged += new System.EventHandler(this.text_TextChanged);
            // 
            // userName
            // 
            this.userName.Location = new System.Drawing.Point(104, 22);
            this.userName.Name = "userName";
            this.userName.Size = new System.Drawing.Size(202, 21);
            this.userName.TabIndex = 4;
            this.userName.TextChanged += new System.EventHandler(this.text_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(59, 124);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 3;
            this.label4.Text = "角色：";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(35, 92);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 12);
            this.label3.TabIndex = 2;
            this.label3.Text = "密码确认：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(59, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "密码：";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(59, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "名称：";
            // 
            // addUserBtn
            // 
            this.addUserBtn.Enabled = false;
            this.addUserBtn.Location = new System.Drawing.Point(12, 211);
            this.addUserBtn.Name = "addUserBtn";
            this.addUserBtn.Size = new System.Drawing.Size(111, 38);
            this.addUserBtn.TabIndex = 1;
            this.addUserBtn.Text = "新增";
            this.addUserBtn.UseVisualStyleBackColor = true;
            this.addUserBtn.Click += new System.EventHandler(this.addUserBtn_Click);
            // 
            // closeAddUser
            // 
            this.closeAddUser.Location = new System.Drawing.Point(234, 211);
            this.closeAddUser.Name = "closeAddUser";
            this.closeAddUser.Size = new System.Drawing.Size(111, 38);
            this.closeAddUser.TabIndex = 2;
            this.closeAddUser.Text = "退出";
            this.closeAddUser.UseVisualStyleBackColor = true;
            this.closeAddUser.Click += new System.EventHandler(this.closeAddUser_Click);
            // 
            // updateBtn
            // 
            this.updateBtn.Enabled = false;
            this.updateBtn.Location = new System.Drawing.Point(123, 211);
            this.updateBtn.Name = "updateBtn";
            this.updateBtn.Size = new System.Drawing.Size(111, 38);
            this.updateBtn.TabIndex = 3;
            this.updateBtn.Text = "更新";
            this.updateBtn.UseVisualStyleBackColor = true;
            this.updateBtn.Click += new System.EventHandler(this.updateBtn_Click);
            // 
            // AddUpdateUserForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(355, 261);
            this.Controls.Add(this.updateBtn);
            this.Controls.Add(this.closeAddUser);
            this.Controls.Add(this.addUserBtn);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "AddUpdateUserForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "新增用户";
            this.Load += new System.EventHandler(this.AddUpdateUserForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox passwordConfirm;
        private System.Windows.Forms.TextBox password;
        private System.Windows.Forms.TextBox userName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button addUserBtn;
        private System.Windows.Forms.Button closeAddUser;
        private System.Windows.Forms.ComboBox role;
        private System.Windows.Forms.Label hint;
        private System.Windows.Forms.Button updateBtn;
    }
}