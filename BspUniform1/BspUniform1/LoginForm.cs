using System;
using System.Configuration;
using System.Data.SQLite;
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
        private PictureBox pictureBox1;
        private Label label1;
        private TextBox textBoxVerifyCode;
        private Button buttonGetVerifyCode;
        private TextBox textBoxTelNum;
        private CheckBox isLocalLogin;
        public string strUPassWord = "";



        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.button1 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxVerifyCode = new System.Windows.Forms.TextBox();
            this.buttonGetVerifyCode = new System.Windows.Forms.Button();
            this.textBoxTelNum = new System.Windows.Forms.TextBox();
            this.isLocalLogin = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.Highlight;
            this.button1.Location = new System.Drawing.Point(222, 189);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(256, 35);
            this.button1.TabIndex = 0;
            this.button1.Text = "登录";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1, -3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(179, 259);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(207, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "用户登录";
            // 
            // textBoxVerifyCode
            // 
            this.textBoxVerifyCode.Location = new System.Drawing.Point(222, 129);
            this.textBoxVerifyCode.Name = "textBoxVerifyCode";
            this.textBoxVerifyCode.PlaceholderText = "手机验证码";
            this.textBoxVerifyCode.Size = new System.Drawing.Size(256, 23);
            this.textBoxVerifyCode.TabIndex = 4;
            // 
            // buttonGetVerifyCode
            // 
            this.buttonGetVerifyCode.Location = new System.Drawing.Point(485, 129);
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
            this.textBoxTelNum.Location = new System.Drawing.Point(222, 75);
            this.textBoxTelNum.Name = "textBoxTelNum";
            this.textBoxTelNum.PlaceholderText = "请输入用户名";
            this.textBoxTelNum.Size = new System.Drawing.Size(256, 23);
            this.textBoxTelNum.TabIndex = 3;
            // 
            // isLocalLogin
            // 
            this.isLocalLogin.AutoSize = true;
            this.isLocalLogin.Checked = true;
            this.isLocalLogin.CheckState = System.Windows.Forms.CheckState.Checked;
            this.isLocalLogin.Location = new System.Drawing.Point(485, 75);
            this.isLocalLogin.Name = "isLocalLogin";
            this.isLocalLogin.Size = new System.Drawing.Size(75, 21);
            this.isLocalLogin.TabIndex = 6;
            this.isLocalLogin.Text = "本地登录";
            this.isLocalLogin.UseVisualStyleBackColor = true;
            this.isLocalLogin.Visible = false;
            this.isLocalLogin.CheckedChanged += new System.EventHandler(this.isLocalLogin_CheckedChanged);
            // 
            // LoginForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(608, 264);
            this.Controls.Add(this.isLocalLogin);
            this.Controls.Add(this.buttonGetVerifyCode);
            this.Controls.Add(this.textBoxVerifyCode);
            this.Controls.Add(this.textBoxTelNum);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "LoginForm";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.LoginForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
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
            string userDbPath = cfg.AppSettings.Settings["UserDb"].Value;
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
                this.textBoxVerifyCode.PlaceholderText = "请输入密码";
                this.buttonGetVerifyCode.Enabled = false;
            }
            else
            {
                this.textBoxVerifyCode.PasswordChar = (char)0;
                this.textBoxVerifyCode.PlaceholderText = "请输入验证码";
                this.buttonGetVerifyCode.Enabled = true;
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            setLoginShowSytle(this.isLocalLogin.Checked);
        }
    }

}
