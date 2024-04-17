namespace LicenseServer
{
    using LibGit2Sharp;
    using System;
    using System.Windows.Forms;

    public partial class LicenseToolWindow1 : Form
    {

        public LicenseToolWindow1()
        {
            InitializeComponent();
        }

        private void LicenseTool_Load(object sender, EventArgs e)
        {
            /*
            var inited = License.Instance.IsInited();
            using (var repo = new Repository(absoluteRepoPath))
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
        }

        private void updateLicense_Click(object sender, EventArgs e)
        {
            int addedNum = int.Parse(this.textBoxNewAdded.Text);
            string result = License.Instance.IncreaseLeftNum(addedNum);
            if (result == "success")
            {
                MessageBox.Show("新增成功");
                return;
            }
            this.textBoxCurrentLeftNum.Text = License.Instance.LeftNum.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (this.textBoxMachineCode.Text == "")
            {
                MessageBox.Show("请输入机器码");
                return;
            }
            License.Instance.SwitchToBranch(this.textBoxMachineCode.Text);

            this.textBoxCurrentLeftNum.Text = License.Instance.LeftNum.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            return;
        }
    }
}
