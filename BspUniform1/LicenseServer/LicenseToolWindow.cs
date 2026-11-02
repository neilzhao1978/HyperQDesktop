namespace LicenseServer
{
    using LibGit2Sharp;
    using Org.BouncyCastle.Pqc.Crypto.Lms;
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
            /*using (var repo = new Repository(absoluteRepoPath))
            {
                Commands.Fetch(repo, "origin", new string[0], new FetchOptions { CredentialsProvider = credHandler }, "");

                var machinCode = Util.Instance.getMachineCode();
                // repo.CreateBranch(machinCode);   // Or repo.Branches.Add("develop", "HEAD");
                var branch = repo.Branches[machinCode];
                if (branch == null)
                {
                    // repository return null object when branch not exists
                    return "cannot find branch";
                }

                Branch currentBranch = Commands.Checkout(repo, branch);
            }
            */
        }

        private void init_Click(object sender, EventArgs e)
        {
            License.Instance.init();
            initBtn.Enabled = false;
        }

        private void addLicense_Click(object sender, EventArgs e)
        {
            String branchName = this.textBoxMachineCode.Text;

            if (this.textBoxNewAdded.Text.Length == 0 || this.textBoxMachineCode.Text.Length == 0)
            {
                MessageBox.Show("Please input machine code and input new adding license count.");
                return;
            }
            
            int addedNum = int.Parse(this.textBoxNewAdded.Text);
            string result = License.Instance.WriteIncreaseNumToFile(branchName,addedNum);

            MessageBox.Show(result == "success" ? "新增成功" : "新增失败，未知错误");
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
    }
}
