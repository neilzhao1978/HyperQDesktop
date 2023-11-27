namespace BspUniform1
{
    using System;
    using System.Windows.Forms;
    using HyperQAnalysis;
    public partial class LicenseToolWindow : Form
    {

        public LicenseToolWindow()
        {
            InitializeComponent();
        }

        private void LicenseTool_Load(object sender, EventArgs e)
        {
            var inited = License.Instance.IsInited();
            this.initBtn.Enabled = !inited;
            this.updateLicense.Enabled = inited;
            if (inited)
            {
                this.textBoxMachineCode.Text = Util.Instance.getMachineCode();
                this.textBox2.Text = License.Instance.LeftNum.ToString();
            }
        }

        private void init_Click(object sender, EventArgs e)
        {
            License.Instance.init();

            LicenseTool_Load(null,null);
        }

        private void updateLicense_Click(object sender, EventArgs e)
        {
            string updateReturn = License.Instance.UpdateLicense();
            if(updateReturn == "no new added license.")
            {
                MessageBox.Show(updateReturn);
                return;
            }
            this.textBox2.Text = License.Instance.LeftNum.ToString();
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            License.Instance.UseLicense();
            this.textBox2.Text = License.Instance.LeftNum.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DateTime dateTimeBegin = DateTime.Now;
            string bspFile;
            var x = "D:/testData/1.xml";
            TestManager.GetInstance().PrepareMetaData(x);
            TestManager.GetInstance().Run(x, x, null, 100, out bspFile);
            TimeSpan timeSpan = DateTime.Now - dateTimeBegin;
            MessageBox.Show("Time used:" + timeSpan.ToString());
            return;
        }
    }
}
