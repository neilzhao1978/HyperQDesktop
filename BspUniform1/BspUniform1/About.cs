using System;
using System.Configuration;
using System.Data.SQLite;
using System.IO;
using System.Net;
using System.Windows.Forms;
//using Newtonsoft.Json;
//using RestSharp;

namespace BspUniform1
{
    public partial class About : Form
    {
        public About()
        {
            InitializeComponent();
        }

        public string strDataBaseName = "";
        public string strDataTableName = "";
        public string strUName = "";
        private Button btn1;
        private Button buttonFeatrueList;
        private TextBox productInfoTextBox;
        public string strUPassWord = "";



        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(About));
            this.btn1 = new System.Windows.Forms.Button();
            this.buttonFeatrueList = new System.Windows.Forms.Button();
            this.productInfoTextBox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btn1
            // 
            this.btn1.FlatAppearance.BorderSize = 0;
            this.btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn1.Image = global::BspUniform1.Properties.Resources.btn_about;
            this.btn1.Location = new System.Drawing.Point(73, 243);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(122, 42);
            this.btn1.TabIndex = 6;
            this.btn1.UseVisualStyleBackColor = true;
            this.btn1.Click += new System.EventHandler(this.btn1_Click);
            // 
            // buttonFeatrueList
            // 
            this.buttonFeatrueList.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.buttonFeatrueList.Location = new System.Drawing.Point(708, 294);
            this.buttonFeatrueList.Name = "buttonFeatrueList";
            this.buttonFeatrueList.Size = new System.Drawing.Size(28, 15);
            this.buttonFeatrueList.TabIndex = 7;
            this.buttonFeatrueList.UseVisualStyleBackColor = false;
            this.buttonFeatrueList.Click += new System.EventHandler(this.buttonFeatrueList_Click);
            // 
            // productInfoTextBox
            // 
            this.productInfoTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(210)))));
            this.productInfoTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.productInfoTextBox.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.productInfoTextBox.ForeColor = System.Drawing.Color.White;
            this.productInfoTextBox.Location = new System.Drawing.Point(33, 73);
            this.productInfoTextBox.Multiline = true;
            this.productInfoTextBox.Name = "productInfoTextBox";
            this.productInfoTextBox.ReadOnly = true;
            this.productInfoTextBox.Size = new System.Drawing.Size(340, 154);
            this.productInfoTextBox.TabIndex = 8;
            this.productInfoTextBox.TabStop = false;
            this.productInfoTextBox.Text = resources.GetString("productInfoTextBox.Text");
            // 
            // About
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(735, 308);
            this.Controls.Add(this.productInfoTextBox);
            this.Controls.Add(this.buttonFeatrueList);
            this.Controls.Add(this.btn1);
            this.Enabled = false;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "About";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "版本号：V1.0.0";
            this.Load += new System.EventHandler(this.About_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void About_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonFeatrueList_Click(object sender, EventArgs e)
        {
            string featureContent = "";

            try
            {
                using (var stream = System.Reflection.Assembly.GetExecutingAssembly()
                    .GetManifestResourceStream("BspUniform1.Resources.AddedFeatures.txt"))
                using (var reader = new System.IO.StreamReader(stream, System.Text.Encoding.UTF8))
                {
                    featureContent = reader.ReadToEnd();
                }
                // Normalize line endings for WinForms TextBox (handle both \n and \r\n)
                featureContent = featureContent.Replace("\r\n", "\n").Replace("\n", "\r\n");
            }
            catch
            {
                featureContent = "AddedFeatures.txt not found.";
            }

            Form dialog = new Form();
            dialog.Text = "Feature Additions";
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            dialog.MaximizeBox = false;
            dialog.MinimizeBox = false;
            dialog.ClientSize = new System.Drawing.Size(500, 350);

            TextBox textBox = new TextBox();
            textBox.Multiline = true;
            textBox.ReadOnly = true;
            textBox.ScrollBars = ScrollBars.Vertical;
            textBox.Text = featureContent;
            textBox.Location = new System.Drawing.Point(12, 12);
            textBox.Size = new System.Drawing.Size(476, 280);
            textBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            Button okButton = new Button();
            okButton.Text = "确定";
            okButton.Location = new System.Drawing.Point(200, 305);
            okButton.Size = new System.Drawing.Size(100, 30);
            okButton.Anchor = AnchorStyles.Bottom;
            okButton.Click += (s, args) => dialog.Close();

            dialog.Controls.Add(textBox);
            dialog.Controls.Add(okButton);
            dialog.ShowDialog(this);
        }
    }

}
