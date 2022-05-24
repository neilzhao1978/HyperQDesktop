using System;
using System.Configuration;
using System.Windows.Forms;
using System.Data;
using Microsoft.Data.Sqlite;

namespace BspUniform1
{
    public partial class UserEditor : Form
    {
        private System.ComponentModel.IContainer components;
        private Button Add;
        private DataGridView dataGridView1;
        private Button cancle;
        private Label label1;
        private Label label2;
        private Label label3;
        private Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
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
            this.Add.Location = new System.Drawing.Point(12, 320);
            this.Add.Name = "Add";
            this.Add.Size = new System.Drawing.Size(141, 56);
            this.Add.TabIndex = 1;
            this.Add.Text = "保存";
            this.Add.UseVisualStyleBackColor = true;
            this.Add.Click += new System.EventHandler(this.UserEditorAdd_Click);
            // 
            // cancle
            // 
            this.cancle.Location = new System.Drawing.Point(163, 320);
            this.cancle.Name = "cancle";
            this.cancle.Size = new System.Drawing.Size(141, 56);
            this.cancle.TabIndex = 4;
            this.cancle.Text = "退出";
            this.cancle.UseVisualStyleBackColor = true;
            this.cancle.Click += new System.EventHandler(this.cancle_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(101, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 35);
            this.label1.TabIndex = 20;
            this.label1.Text = "用户管理";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 390);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(251, 20);
            this.label2.TabIndex = 21;
            this.label2.Text = "提示：点击左侧全选，按delete键实现删除。";
            this.label2.UseCompatibleTextRendering = true;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(26, 410);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(296, 17);
            this.label3.TabIndex = 22;
            this.label3.Text = "双击空白单元，新增用户。双击数据单元，修改内容。";
            // 
            // UserEditor
            // 
            this.ClientSize = new System.Drawing.Size(323, 430);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cancle);
            this.Controls.Add(this.Add);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "UserEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.UserEditor_FormClosed);
            this.Load += new System.EventHandler(this.UserEditor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private DataTable mTable;

        private void UserEditorAdd_Click(object sender, EventArgs e)
        {
            bool isChanged = mTable.GetChanges() != null;

            Button btn = (Button)sender;

            SqliteTransaction sqliteTransaction = null;

            try
            {
                if(isChanged)
                {
                    //dataAdapter.Update(mTable.GetChanges());
                    if (DbHelper.GetInstance().Connection.State == ConnectionState.Closed)
                    {
                        DbHelper.GetInstance().Connection.Open();
                    }
                    mTable.AcceptChanges();

                    SqliteConnection sqliteConnection = DbHelper.GetInstance().Connection;
                    sqliteTransaction = sqliteConnection.BeginTransaction();
                    SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
                    sqliteCommand.CommandText = "DELETE FROM UserInfo;";
                    sqliteCommand.ExecuteNonQuery();

                    DataTableToSQLite dataTableToSQLite = new DataTableToSQLite(mTable);
                    dataTableToSQLite.ImportToSqliteBatch(mTable, sqliteConnection);

                    // make the modify time changed.
                    sqliteTransaction.Commit();
                    DbHelper.GetInstance().UpdateLicenseInfo(0);
                    DbHelper.GetInstance().Connection.Close();
                    MessageBox.Show("保存成功。");
                }
            }
            catch (Exception ex)
            {
                sqliteTransaction.Rollback();
                MessageBox.Show(btn.Text + "操作失败！" + ex.Message);
            }
            finally
            {
                // btn.Enabled = false;
            }
        }

        private void UserEditor_Load(object sender, EventArgs e)
        {
            if(DbHelper.GetInstance().Connection.State == ConnectionState.Closed)
            {
                DbHelper.GetInstance().Connection.Open();
            }
            SqliteCommand sqliteCommand = new SqliteCommand ("SELECT Name, Password,Role FROM userInfo", DbHelper.GetInstance().Connection);
            SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
            mTable = new DataTable();
            mTable.Load(sqliteDataReader);
            dataGridView1.DataSource = mTable;
            DbHelper.GetInstance().Connection.Close();
        }

        private void UserEditor_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void cancle_Click(object sender, EventArgs e)
        {
            if (DbHelper.GetInstance().Connection.State == ConnectionState.Open)
            {
                DbHelper.GetInstance().Connection.Close();
            }
            this.Close();
        }

        private void dataGridView1_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            // this.Add.Enabled = true;
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            bool isChanged = mTable.GetChanges() != null;
            // this.Add.Enabled = isChanged;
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
    }
}
