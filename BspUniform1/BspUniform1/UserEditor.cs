using System;
using System.Configuration;
using System.Windows.Forms;
using System.Data.SQLite;
using System.IO;
using System.Data;
using System.Data.SqlClient;

namespace BspUniform1
{
    public partial class UserEditor : Form
    {
        private Button Add;
        private DataGridView dataGridView1;
        private Button cancle;
        private Label label1;
        private Button addUser;
        private Button deleteUser;
        private Button updateUser;
        private Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(UserEditor));

        public UserEditor()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Add = new System.Windows.Forms.Button();
            this.cancle = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.addUser = new System.Windows.Forms.Button();
            this.deleteUser = new System.Windows.Forms.Button();
            this.updateUser = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(1, 72);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 25;
            this.dataGridView1.Size = new System.Drawing.Size(321, 242);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dataGridView1_CellBeginEdit);
            this.dataGridView1.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellEndEdit);
            this.dataGridView1.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dataGridView1_RowsRemoved);
            this.dataGridView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
            // 
            // Add
            // 
            this.Add.Location = new System.Drawing.Point(12, 378);
            this.Add.Name = "Add";
            this.Add.Size = new System.Drawing.Size(116, 34);
            this.Add.TabIndex = 1;
            this.Add.Text = "保存";
            this.Add.UseVisualStyleBackColor = true;
            this.Add.Visible = false;
            this.Add.Click += new System.EventHandler(this.UserEditorAdd_Click);
            // 
            // cancle
            // 
            this.cancle.Location = new System.Drawing.Point(172, 378);
            this.cancle.Name = "cancle";
            this.cancle.Size = new System.Drawing.Size(111, 34);
            this.cancle.TabIndex = 4;
            this.cancle.Text = "退出";
            this.cancle.UseVisualStyleBackColor = true;
            this.cancle.Visible = false;
            this.cancle.Click += new System.EventHandler(this.cancle_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 20F);
            this.label1.Location = new System.Drawing.Point(101, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 35);
            this.label1.TabIndex = 20;
            this.label1.Text = "用户管理";
            // 
            // addUser
            // 
            this.addUser.Location = new System.Drawing.Point(12, 337);
            this.addUser.Name = "addUser";
            this.addUser.Size = new System.Drawing.Size(75, 23);
            this.addUser.TabIndex = 23;
            this.addUser.Text = "新增";
            this.addUser.UseVisualStyleBackColor = true;
            this.addUser.Click += new System.EventHandler(this.addUser_Click);
            // 
            // deleteUser
            // 
            this.deleteUser.Location = new System.Drawing.Point(107, 337);
            this.deleteUser.Name = "deleteUser";
            this.deleteUser.Size = new System.Drawing.Size(75, 23);
            this.deleteUser.TabIndex = 24;
            this.deleteUser.Text = "删除";
            this.deleteUser.UseVisualStyleBackColor = true;
            this.deleteUser.Click += new System.EventHandler(this.deleteUser_Click);
            // 
            // updateUser
            // 
            this.updateUser.Location = new System.Drawing.Point(208, 337);
            this.updateUser.Name = "updateUser";
            this.updateUser.Size = new System.Drawing.Size(75, 23);
            this.updateUser.TabIndex = 25;
            this.updateUser.Text = "修改";
            this.updateUser.UseVisualStyleBackColor = true;
            this.updateUser.Click += new System.EventHandler(this.updateUser_Click);
            // 
            // UserEditor
            // 
            this.ClientSize = new System.Drawing.Size(323, 376);
            this.Controls.Add(this.updateUser);
            this.Controls.Add(this.deleteUser);
            this.Controls.Add(this.addUser);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cancle);
            this.Controls.Add(this.Add);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "UserEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.UserEditor_FormClosed);
            this.Load += new System.EventHandler(this.UserEditor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private SQLiteConnection connection;
        private SQLiteDataAdapter dataAdapter;
        private DataTable mTable;

        private void UserEditorAdd_Click(object sender, EventArgs e)
        {
            bool isChanged = mTable.GetChanges() != null;

            Button btn = (Button)sender;
            try
            {
                if(isChanged)
                {
                    int changedRows = mTable.GetChanges().Rows.Count;
                    dataAdapter.Update(mTable.GetChanges());
                    mTable.AcceptChanges();
                    _log.Info("User list saved: " + changedRows + " changed row(s), by '" + Program.currentUser.TelNum + "'");
                    MessageBox.Show("保存成功。");
                }
            }
            catch (Exception ex)
            {
                _log.Error("Saving the user list failed", ex);
                MessageBox.Show(btn.Text + "操作失败！" + ex.Message);
            }
            finally
            {
                // btn.Enabled = false;
            }
        }


        private void UserEditor_Load(object sender, EventArgs e)
        {
            connection = new SQLiteConnection("Data Source=" + DbConn.DBFile);
            connection.Open();
            dataAdapter = new SQLiteDataAdapter("SELECT 用户名,密码, 角色 FROM user", connection);//读数据库
            mTable = new DataTable();

            SQLiteCommandBuilder scb = new SQLiteCommandBuilder(dataAdapter);
            dataAdapter.InsertCommand = scb.GetInsertCommand();
            dataAdapter.InsertCommand.Connection = connection;

            dataAdapter.UpdateCommand = scb.GetUpdateCommand();
            dataAdapter.UpdateCommand.Connection = connection;

            dataAdapter.DeleteCommand = scb.GetDeleteCommand();
            dataAdapter.DeleteCommand.Connection = connection;

            dataAdapter.Fill(mTable);
            dataGridView1.DataSource = mTable;
            dataGridView1.Columns[1].Visible = false;
        }

        private void UserEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            connection.Close();
        }

        private void cancle_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            bool isChanged = mTable.GetChanges() != null;
        }

        private void dataGridView1_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                bool containAdmin = false;
                foreach (DataGridViewRow n in dataGridView1.SelectedRows)
                {
                    containAdmin = n.Cells[0].Value.ToString().ToLower().Contains("admin");
                    if (containAdmin)
                    {
                        DialogResult result;
                        result = MessageBox.Show("选择删除了admin账号，确实要这么做吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.Yes)
                        {
                            dataGridView1.Rows.Remove(n);
                        }
                        else
                        {
                            e.Handled = true;
                        }
                    }
                    else
                    {
                        dataGridView1.Rows.Remove(n);
                    }
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void addUser_Click(object sender, EventArgs e)
        {
            AddUpdateUserForm addUserForm = new AddUpdateUserForm();
            addUserForm.setDataTable(this.mTable);
            addUserForm.setAdapter(this.dataAdapter);
            addUserForm.setRowIndex(-1);
            addUserForm.ShowDialog();
        }

        private void deleteUser_Click(object sender, EventArgs e)
        {
            int rowIndex = dataGridView1.CurrentCell.RowIndex;
            if(rowIndex < 0)
            {
                return;
            }
            string userName = dataGridView1.Rows[rowIndex].Cells[0].Value.ToString();

            if (MessageBox.Show("You are going to delete " + userName, "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Error) == DialogResult.OK)
            {
                dataGridView1.Rows.Remove(dataGridView1.Rows[rowIndex]);
                dataAdapter.Update(mTable.GetChanges());
                mTable.AcceptChanges();
                _log.Warn("User '" + userName + "' deleted by '" + Program.currentUser.TelNum + "'");
            }
        }

        private void updateUser_Click(object sender, EventArgs e)
        {
            int rowIndex = dataGridView1.CurrentCell.RowIndex;
            if (rowIndex < 0)
            {
                return;
            }

            AddUpdateUserForm addUserForm = new AddUpdateUserForm();
            addUserForm.Text = "修改用户";
            addUserForm.setDataTable(this.mTable);
            addUserForm.setAdapter(this.dataAdapter);
            addUserForm.setRowIndex(rowIndex);
            addUserForm.ShowDialog();
        }
    }
}
