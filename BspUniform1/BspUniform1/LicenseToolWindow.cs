namespace LicenseServer
{
    using BspUniform1;
    using LibGit2Sharp;
    using System;
    using System.Windows.Forms;

    public partial class LicenseToolWindow : Form
    {
        
        public LicenseToolWindow()
        {
            InitializeComponent();
        }

        private void LicenseToolWindow_Load(object sender, EventArgs e)
        {
            
            var inited = License.Instance.IsInited();
            if (inited)
            {
                initBtn.Enabled = false;
            }
            else
            {
                initBtn.Enabled = true;
            }
            InternetAvailability internetAvailability = new InternetAvailability();
            if (internetAvailability.IsInternetAvailable())
            {
                updateLicense.Enabled = true;
                buttonLoad.Enabled = true;
            }
            else
            {
                updateLicense.Enabled = false;
                buttonLoad.Enabled = false;
                this.label3.Text = "网络不可用";
            }

            this.textBoxMachineCode.Text = Util.Instance.getMachineCode();
        }

        private void init_Click(object sender, EventArgs e)
        {
            License.Instance.init();
            initBtn.Enabled = false;
        }

        private void MergeLicense_Click(object sender, EventArgs e)
        {
            String branchName = this.textBoxMachineCode.Text;


            if (this.textBoxNewAdded.Text.Length == 0 || this.textBoxMachineCode.Text.Length == 0)
            {
                MessageBox.Show("Please input machine code and input new adding license count.");
                return;
            }
            
            int addedNum = int.Parse(this.textBoxNewAdded.Text);
            string result = License.Instance.MergeIncreaseNumToFile(branchName,addedNum);
            this.textBoxNewAdded.Text = License.Instance.NewAddedNum.ToString();
            this.textBoxCurrentLeftNum.Text = License.Instance.LeftNum.ToString();
            if (result == "success")
            {
                MessageBox.Show("新增成功");
            }
            else
            {
                MessageBox.Show("新增失败，未知错误");
            }
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            if (this.textBoxMachineCode.Text == "")
            {
                MessageBox.Show("请输入机器码");
                return;
            }

            License.Instance.SwitchToBranch(this.textBoxMachineCode.Text);
            this.textBoxNewAdded.Text = License.Instance.NewAddedNum.ToString();
            this.textBoxCurrentLeftNum.Text = License.Instance.LeftNum.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            License.Instance.UseLicense();
        }
    }
}
