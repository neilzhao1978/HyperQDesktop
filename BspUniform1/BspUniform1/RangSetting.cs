using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace BspUniform1
{
    public partial class RangeSetting : Form
    {
        public bool isChanged = false;
        public RangeSetting()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(MainForm.EXE_RANGE != this.numericUpDown1.Value)
            {
                isChanged = true;
            }
            this.DialogResult = DialogResult.OK;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            //this.numericUpDown1.Value;
        }
    }
}
