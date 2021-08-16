using System;
using System.Configuration;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Net;
using System.Windows.Forms;
using Newtonsoft.Json;
using RestSharp;

namespace BspUniform1
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        public string strDataBaseName = "";
        public string strDataTableName = "";
        public string strUName = "";
        private Button button1;
        private Label label1;
        private TextBox textBoxVerifyCode;
        private Button buttonGetVerifyCode;
        private TextBox textBoxTelNum;
        private CheckBox isLocalLogin;
        private PictureBox pictureBox2;
        private Button button2;
        private ImageList imageList1;
        private System.ComponentModel.IContainer components;
        private Panel panel1;
        private Panel panel2;
        private PictureBox pictureBox1;
        private PictureBox pictureBox3;
        public string strUPassWord = "";



        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxVerifyCode = new System.Windows.Forms.TextBox();
            this.buttonGetVerifyCode = new System.Windows.Forms.Button();
            this.textBoxTelNum = new System.Windows.Forms.TextBox();
            this.isLocalLogin = new System.Windows.Forms.CheckBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.button2 = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Image = global::BspUniform1.Properties.Resources.btn;
            this.button1.Location = new System.Drawing.Point(40, 254);
            this.button1.Margin = new System.Windows.Forms.Padding(0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(139, 39);
            this.button1.TabIndex = 0;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            this.button1.MouseLeave += new System.EventHandler(this.button1_MouseLeave);
            this.button1.MouseHover += new System.EventHandler(this.button1_MouseHover);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("微软雅黑 Light", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(40, 89);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(131, 31);
            this.label1.TabIndex = 2;
            this.label1.Text = "用 户 登 录";
            // 
            // textBoxVerifyCode
            // 
            this.textBoxVerifyCode.BackColor = System.Drawing.Color.WhiteSmoke;
            this.textBoxVerifyCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxVerifyCode.Font = new System.Drawing.Font("微软雅黑 Light", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.textBoxVerifyCode.Location = new System.Drawing.Point(31, 10);
            this.textBoxVerifyCode.Name = "textBoxVerifyCode";
            // this.textBoxVerifyCode.PlaceholderText = "手机验证码";
            this.textBoxVerifyCode.Size = new System.Drawing.Size(256, 16);
            this.textBoxVerifyCode.TabIndex = 4;
            // 
            // buttonGetVerifyCode
            // 
            this.buttonGetVerifyCode.Location = new System.Drawing.Point(409, 207);
            this.buttonGetVerifyCode.Name = "buttonGetVerifyCode";
            this.buttonGetVerifyCode.Size = new System.Drawing.Size(79, 23);
            this.buttonGetVerifyCode.TabIndex = 5;
            this.buttonGetVerifyCode.Text = "获取验证码";
            this.buttonGetVerifyCode.UseVisualStyleBackColor = true;
            this.buttonGetVerifyCode.Visible = false;
            this.buttonGetVerifyCode.Click += new System.EventHandler(this.button2_Click);
            // 
            // textBoxTelNum
            // 
            this.textBoxTelNum.BackColor = System.Drawing.Color.WhiteSmoke;
            this.textBoxTelNum.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxTelNum.Font = new System.Drawing.Font("微软雅黑 Light", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.textBoxTelNum.Location = new System.Drawing.Point(31, 9);
            this.textBoxTelNum.Name = "textBoxTelNum";
           // this.textBoxTelNum.PlaceholderText = "请输入用户名";
            this.textBoxTelNum.Size = new System.Drawing.Size(259, 16);
            this.textBoxTelNum.TabIndex = 3;
            // 
            // isLocalLogin
            // 
            this.isLocalLogin.AutoSize = true;
            this.isLocalLogin.Checked = true;
            this.isLocalLogin.CheckState = System.Windows.Forms.CheckState.Checked;
            this.isLocalLogin.Location = new System.Drawing.Point(413, 153);
            this.isLocalLogin.Name = "isLocalLogin";
            this.isLocalLogin.Size = new System.Drawing.Size(75, 21);
            this.isLocalLogin.TabIndex = 6;
            this.isLocalLogin.Text = "本地登录";
            this.isLocalLogin.UseVisualStyleBackColor = true;
            this.isLocalLogin.Visible = false;
            this.isLocalLogin.CheckedChanged += new System.EventHandler(this.isLocalLogin_CheckedChanged);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(37, 31);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(155, 55);
            this.pictureBox2.TabIndex = 8;
            this.pictureBox2.TabStop = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Transparent;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.Location = new System.Drawing.Point(192, 254);
            this.button2.Margin = new System.Windows.Forms.Padding(0);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(139, 39);
            this.button2.TabIndex = 10;
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            this.button2.MouseHover += new System.EventHandler(this.button2_MouseHover);
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "button01.png");
            this.imageList1.Images.SetKeyName(1, "button01_xuanfu.png");
            this.imageList1.Images.SetKeyName(2, "button02.png");
            this.imageList1.Images.SetKeyName(3, "button02_xuanfu.png");
            this.imageList1.Images.SetKeyName(4, "button02_xuanfu.png");
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.textBoxTelNum);
            this.panel1.Location = new System.Drawing.Point(40, 147);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(290, 34);
            this.panel1.TabIndex = 11;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::BspUniform1.Properties.Resources.yonghuming;
            this.pictureBox1.Location = new System.Drawing.Point(11, 10);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(14, 17);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.Controls.Add(this.pictureBox3);
            this.panel2.Controls.Add(this.textBoxVerifyCode);
            this.panel2.Location = new System.Drawing.Point(40, 196);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(290, 34);
            this.panel2.TabIndex = 12;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::BspUniform1.Properties.Resources.mima;
            this.pictureBox3.Location = new System.Drawing.Point(11, 11);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(14, 17);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox3.TabIndex = 13;
            this.pictureBox3.TabStop = false;
            // 
            // LoginForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(725, 345);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.isLocalLogin);
            this.Controls.Add(this.buttonGetVerifyCode);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LoginForm";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.LoginForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        RestClient client = new RestSharp.RestClient("https://hyperq.xyz:8443/");
        private void button2_Click(object sender, EventArgs e)
        {

            var requestGet = new RestRequest("web/api/security/sendMobileVerifyCode", Method.GET);
            requestGet.AddQueryParameter("teleNum", this.textBoxTelNum.Text.Trim()) ;
            IRestResponse response = client.Execute(requestGet);
            if (response.StatusCode != HttpStatusCode.OK)
            {
                MessageBox.Show("请求失败！");
                return;
            }
            var jsonReturnRoot = JsonConvert.DeserializeObject<JsonReturnRoot<String>>(response.Content);
            if (jsonReturnRoot.data[0].Equals("success"))
            {
                MessageBox.Show("短信发送成功！");
            }
            else
            {
                MessageBox.Show("短信发送失败！");
            }

        }

        private Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
        private void button1_Click(object sender, EventArgs e)
        {
            if (isLocalLogin.Checked)
            {
                LoginOffline();
            }
            else
            {
                LoginOnline();
            }
        }

        private void LoginOffline()
        {
            string userDbPath = "";
            if (cfg.AppSettings.Settings["UserDb"]==null)
            {
                userDbPath = @".\";
            } 
            else
            {
                userDbPath = cfg.AppSettings.Settings["UserDb"].Value;
            }
            string dbFile = userDbPath + Setting.DB_FILE_NAME;
            if (!File.Exists(dbFile))
            {
                MessageBox.Show("数据库不存在，请联系系统管理员！");
                this.DialogResult = DialogResult.Abort;
                return;
            }

            var connection = new SQLiteConnection("Data Source=" + dbFile);
            connection.Open();
            SQLiteCommand cmd = new SQLiteCommand();
            SQLiteDataReader sr = null;
            try
            {
                cmd.Connection = connection;
                string sql = @"SELECT * FROM user WHERE 用户名 like '{0}' and 密码 like '{1}' ";
                sql = string.Format(sql, this.textBoxTelNum.Text.Trim(), this.textBoxVerifyCode.Text.Trim() );
                cmd.CommandText = sql;
                sr = cmd.ExecuteReader();
                if (sr.HasRows)
                {
                    while (sr.Read())
                    {
                        Program.currentUser.TelNum = sr.GetString(0);
                        Program.currentUser.Role = sr.GetString(2);
                        this.DialogResult = DialogResult.OK;
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("验证错误！");
                }
            }
            catch (Exception e )
            {
                MessageBox.Show("读取本地用户出错，出错原因" + e.Message);
            }
            finally
            {
                //datareader 必须要先关闭，否则 commandText 不能赋值
                sr.Close();
                connection.Close();
            }
        }

        private void LoginOnline()
        {
            var requestPost = new RestRequest("web/api/UserService/loginWithVerifyCode", Method.POST);

            requestPost.AddQueryParameter("teleNum", this.textBoxTelNum.Text.Trim());
            requestPost.AddQueryParameter("verifyCode", this.textBoxVerifyCode.Text.Trim());

            IRestResponse response = client.Execute(requestPost);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                MessageBox.Show("请求失败！");
                return;
            }
            var jsonReturnRoot = JsonConvert.DeserializeObject<JsonReturnRoot<Datum>>(response.Content);

            if (jsonReturnRoot.success.Equals("false"))
            {
                MessageBox.Show("验证错误！");
                return;
            }

            bool isRoleDoctor = jsonReturnRoot.data[0].role.Equals("doctor");
            bool success = Boolean.Parse(jsonReturnRoot.success);
            if (success && isRoleDoctor)
            {
                this.DialogResult = DialogResult.OK;
                Program.currentUser.TelNum = this.textBoxTelNum.Text.Trim(); ;
                Program.currentUser.Role = jsonReturnRoot.data[0].role.Trim();
                this.Close();
            }
            else
            {
                MessageBox.Show("验证错误！");
            }
        }

        private void isLocalLogin_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox checkBox = (CheckBox)sender;
            bool localLogin = checkBox.Checked;
            setLoginShowSytle(localLogin);
        }

        private void setLoginShowSytle(bool localLogin)
        {
            if (localLogin)
            {
                this.textBoxVerifyCode.PasswordChar = '*';
                //this.textBoxVerifyCode.PlaceholderText = "请输入密码";
                this.buttonGetVerifyCode.Enabled = false;
            }
            else
            {
                this.textBoxVerifyCode.PasswordChar = (char)0;
                //this.textBoxVerifyCode.PlaceholderText = "请输入验证码";
                this.buttonGetVerifyCode.Enabled = true;
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            setLoginShowSytle(this.isLocalLogin.Checked);
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_MouseHover(object sender, EventArgs e)
        {
            this.button1.Image = Properties.Resources.btn_02;
        }

        private void button2_MouseHover(object sender, EventArgs e)
        {
            this.button2.Image = Properties.Resources.button02_xuanfu;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            this.button1.Image = Properties.Resources.btn;
        }
    }

}
