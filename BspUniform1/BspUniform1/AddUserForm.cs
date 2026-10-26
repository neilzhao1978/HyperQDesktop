using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BspUniform1
{
    public partial class AddUpdateUserForm : Form
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(AddUpdateUserForm));

        private DataTable m_dataTable;
        private SQLiteDataAdapter m_dataAdapter;
        private int USER_NAME_MAX_LENTH = 8;
        private int PASSWORD_MAX_LENTH = 8;

        private int rowIdToBeEdited = -1;

        public AddUpdateUserForm()
        {
            InitializeComponent();
        }

        public void setDataTable(DataTable dataTable)
        {
            m_dataTable = dataTable;
        }

        public void setAdapter(SQLiteDataAdapter dataAdapter)
        {
            m_dataAdapter = dataAdapter;
        }

        private void setUserName(string userName)
        {
            this.userName.Text = userName;
        }

        private void setRole(string role)
        {
            this.role.Text = role;
        }

        public void setRowIndex(int index)
        {
            rowIdToBeEdited = index;
        }

        private void text_TextChanged(object sender, EventArgs e)
        {
            this.hint.Text = "";
            this.addUserBtn.Enabled = false;
            string name = this.userName.Text.Trim();
            if (this.userName.Text.Trim().Length == 0)
            {
                this.hint.Text = "请输入名称。";
            }

            bool foundDuplicatedName = findUserInDataTable(name);
            bool isToAdd = this.rowIdToBeEdited == -1;
            if (foundDuplicatedName && isToAdd)
            {
                this.hint.Text += "名称重复。";
            }

            if(name.Length > USER_NAME_MAX_LENTH)
            {
                this.hint.Text += "用户名不能超过8个字符";
            }

            bool passwordDismatched = !this.password.Text.Equals(this.passwordConfirm.Text);
            if (passwordDismatched)
            {
                this.hint.Text += "两次密码不匹配。";
            }

            if (password.Text.Length > PASSWORD_MAX_LENTH)
            {
                this.hint.Text += "密码不能超过8个字符。";
            }

            bool noInputError = this.hint.Text.Trim().Length == 0;
            if (noInputError)
            {
                this.addUserBtn.Enabled = true;
                this.updateBtn.Enabled = true;
            }
        }

        private bool findUserInDataTable(string name)
        {
            foreach(DataRow r in m_dataTable.Rows)
            {
                bool found = r.ItemArray[0].ToString().Equals(name);
                if(found)
                {
                    return true;
                }
            }
            return false;
        }

        private void addUserBtn_Click(object sender, EventArgs e)
        {
            m_dataTable.Rows.Add(this.userName.Text, this.password.Text, this.role.Text);
            m_dataAdapter.Update(m_dataTable.GetChanges());
            m_dataTable.AcceptChanges();
            _log.Info("User '" + this.userName.Text + "' added with role " + this.role.Text + " by '" + Program.currentUser.TelNum + "'");
            MessageBox.Show("新增成功！");
            this.userName.Text = "";
            this.password.Text = "";
            this.passwordConfirm.Text = "";
            this.hint.Text = "";
        }

        private void closeAddUser_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {

            DataRow dataRowToUpdate = m_dataTable.Rows[rowIdToBeEdited];

            dataRowToUpdate.BeginEdit();
            dataRowToUpdate[0] = this.userName.Text;
            dataRowToUpdate[1] = this.password.Text;
            dataRowToUpdate[2] = this.role.Text;
            dataRowToUpdate.EndEdit();
            m_dataAdapter.Update(m_dataTable.GetChanges());
            m_dataTable.AcceptChanges();
            _log.Info("User '" + this.userName.Text + "' updated (role " + this.role.Text + ") by '" + Program.currentUser.TelNum + "'");
            this.Close();
            
        }

        private void AddUpdateUserForm_Load(object sender, EventArgs e)
        {
            bool isToUpdate = this.rowIdToBeEdited != -1;
            if (isToUpdate)
            {
                this.userName.Text = m_dataTable.Rows[rowIdToBeEdited].ItemArray[0].ToString().Trim();
                this.role.Text = m_dataTable.Rows[rowIdToBeEdited].ItemArray[2].ToString().Trim();
                this.updateBtn.Visible = true;
                this.addUserBtn.Visible = false;
            }
            else
            {
                this.updateBtn.Visible = false;
                this.addUserBtn.Visible = true;
            }
        }
    }
}
