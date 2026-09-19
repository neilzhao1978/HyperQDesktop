namespace LicenseGenerator
{
	partial class MainForm
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		private void InitializeComponent()
		{
			this.machineIdLabel = new System.Windows.Forms.Label();
			this.machineIdTextBox = new System.Windows.Forms.TextBox();
			this.decodedCaptionLabel = new System.Windows.Forms.Label();
			this.decodedLabel = new System.Windows.Forms.Label();
			this.testCountLabel = new System.Windows.Forms.Label();
			this.testCountUpDown = new System.Windows.Forms.NumericUpDown();
			this.unlimitedCheckBox = new System.Windows.Forms.CheckBox();
			this.generateButton = new System.Windows.Forms.Button();
			this.productKeyLabel = new System.Windows.Forms.Label();
			this.productKeyTextBox = new System.Windows.Forms.TextBox();
			this.copyButton = new System.Windows.Forms.Button();
			this.statusLabel = new System.Windows.Forms.Label();
			this.machineGroupBox = new System.Windows.Forms.GroupBox();
			this.localLicenseListView = new System.Windows.Forms.ListView();
			this.productColumn = new System.Windows.Forms.ColumnHeader();
			this.versionColumn = new System.Windows.Forms.ColumnHeader();
			this.testsLeftColumn = new System.Windows.Forms.ColumnHeader();
			this.keysAppliedColumn = new System.Windows.Forms.ColumnHeader();
			this.refreshButton = new System.Windows.Forms.Button();
			this.machineStatusLabel = new System.Windows.Forms.Label();
			this.footerLabel = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.testCountUpDown)).BeginInit();
			this.machineGroupBox.SuspendLayout();
			this.SuspendLayout();
			//
			// machineIdLabel
			//
			this.machineIdLabel.AutoSize = true;
			this.machineIdLabel.Location = new System.Drawing.Point(12, 18);
			this.machineIdLabel.Name = "machineIdLabel";
			this.machineIdLabel.Size = new System.Drawing.Size(67, 17);
			this.machineIdLabel.TabIndex = 0;
			this.machineIdLabel.Text = "身份识别号:";
			//
			// machineIdTextBox
			//
			this.machineIdTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
			this.machineIdTextBox.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.machineIdTextBox.Location = new System.Drawing.Point(150, 14);
			this.machineIdTextBox.Name = "machineIdTextBox";
			this.machineIdTextBox.Size = new System.Drawing.Size(422, 25);
			this.machineIdTextBox.TabIndex = 0;
			this.machineIdTextBox.TextChanged += new System.EventHandler(this.machineIdTextBox_TextChanged);
			//
			// decodedCaptionLabel
			//
			this.decodedCaptionLabel.AutoSize = true;
			this.decodedCaptionLabel.Location = new System.Drawing.Point(12, 52);
			this.decodedCaptionLabel.Name = "decodedCaptionLabel";
			this.decodedCaptionLabel.Size = new System.Drawing.Size(67, 17);
			this.decodedCaptionLabel.TabIndex = 2;
			this.decodedCaptionLabel.Text = "解析结果:";
			//
			// decodedLabel
			//
			this.decodedLabel.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.decodedLabel.Location = new System.Drawing.Point(150, 52);
			this.decodedLabel.Name = "decodedLabel";
			this.decodedLabel.Size = new System.Drawing.Size(422, 64);
			this.decodedLabel.TabIndex = 3;
			//
			// testCountLabel
			//
			this.testCountLabel.AutoSize = true;
			this.testCountLabel.Location = new System.Drawing.Point(12, 128);
			this.testCountLabel.Name = "testCountLabel";
			this.testCountLabel.Size = new System.Drawing.Size(91, 17);
			this.testCountLabel.TabIndex = 4;
			this.testCountLabel.Text = "增加测试次数:";
			//
			// testCountUpDown
			//
			this.testCountUpDown.Location = new System.Drawing.Point(150, 125);
			this.testCountUpDown.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
			this.testCountUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
			this.testCountUpDown.Name = "testCountUpDown";
			this.testCountUpDown.Size = new System.Drawing.Size(90, 23);
			this.testCountUpDown.TabIndex = 1;
			this.testCountUpDown.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.testCountUpDown.Value = new decimal(new int[] { 100, 0, 0, 0 });
			//
			// unlimitedCheckBox
			//
			this.unlimitedCheckBox.AutoSize = true;
			this.unlimitedCheckBox.Location = new System.Drawing.Point(255, 126);
			this.unlimitedCheckBox.Name = "unlimitedCheckBox";
			this.unlimitedCheckBox.Size = new System.Drawing.Size(75, 21);
			this.unlimitedCheckBox.TabIndex = 2;
			this.unlimitedCheckBox.Text = "不限次数";
			this.unlimitedCheckBox.UseVisualStyleBackColor = true;
			this.unlimitedCheckBox.CheckedChanged += new System.EventHandler(this.unlimitedCheckBox_CheckedChanged);
			//
			// generateButton
			//
			this.generateButton.Enabled = false;
			this.generateButton.Location = new System.Drawing.Point(150, 162);
			this.generateButton.Name = "generateButton";
			this.generateButton.Size = new System.Drawing.Size(130, 30);
			this.generateButton.TabIndex = 3;
			this.generateButton.Text = "生成密钥";
			this.generateButton.UseVisualStyleBackColor = true;
			this.generateButton.Click += new System.EventHandler(this.generateButton_Click);
			//
			// productKeyLabel
			//
			this.productKeyLabel.AutoSize = true;
			this.productKeyLabel.Location = new System.Drawing.Point(12, 214);
			this.productKeyLabel.Name = "productKeyLabel";
			this.productKeyLabel.Size = new System.Drawing.Size(67, 17);
			this.productKeyLabel.TabIndex = 8;
			this.productKeyLabel.Text = "产品密钥:";
			//
			// productKeyTextBox
			//
			this.productKeyTextBox.BackColor = System.Drawing.SystemColors.Window;
			this.productKeyTextBox.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.productKeyTextBox.Location = new System.Drawing.Point(150, 206);
			this.productKeyTextBox.Name = "productKeyTextBox";
			this.productKeyTextBox.ReadOnly = true;
			this.productKeyTextBox.Size = new System.Drawing.Size(300, 34);
			this.productKeyTextBox.TabIndex = 4;
			this.productKeyTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			//
			// copyButton
			//
			this.copyButton.Enabled = false;
			this.copyButton.Location = new System.Drawing.Point(462, 208);
			this.copyButton.Name = "copyButton";
			this.copyButton.Size = new System.Drawing.Size(110, 30);
			this.copyButton.TabIndex = 5;
			this.copyButton.Text = "复制";
			this.copyButton.UseVisualStyleBackColor = true;
			this.copyButton.Click += new System.EventHandler(this.copyButton_Click);
			//
			// statusLabel
			//
			this.statusLabel.Location = new System.Drawing.Point(150, 250);
			this.statusLabel.Name = "statusLabel";
			this.statusLabel.Size = new System.Drawing.Size(422, 48);
			this.statusLabel.TabIndex = 11;
			//
			// machineGroupBox
			//
			this.machineGroupBox.Controls.Add(this.localLicenseListView);
			this.machineGroupBox.Controls.Add(this.refreshButton);
			this.machineGroupBox.Controls.Add(this.machineStatusLabel);
			this.machineGroupBox.Location = new System.Drawing.Point(12, 304);
			this.machineGroupBox.Name = "machineGroupBox";
			this.machineGroupBox.Size = new System.Drawing.Size(560, 178);
			this.machineGroupBox.TabIndex = 12;
			this.machineGroupBox.TabStop = false;
			this.machineGroupBox.Text = "本机许可证";
			//
			// localLicenseListView
			//
			this.localLicenseListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
			this.productColumn,
			this.versionColumn,
			this.testsLeftColumn,
			this.keysAppliedColumn});
			this.localLicenseListView.FullRowSelect = true;
			this.localLicenseListView.GridLines = true;
			this.localLicenseListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
			this.localLicenseListView.Location = new System.Drawing.Point(10, 24);
			this.localLicenseListView.MultiSelect = false;
			this.localLicenseListView.Name = "localLicenseListView";
			this.localLicenseListView.Size = new System.Drawing.Size(430, 110);
			this.localLicenseListView.TabIndex = 0;
			this.localLicenseListView.UseCompatibleStateImageBehavior = false;
			this.localLicenseListView.View = System.Windows.Forms.View.Details;
			//
			// productColumn
			//
			this.productColumn.Text = "产品";
			this.productColumn.Width = 110;
			//
			// versionColumn
			//
			this.versionColumn.Text = "版本";
			this.versionColumn.Width = 80;
			//
			// testsLeftColumn
			//
			this.testsLeftColumn.Text = "剩余测试";
			this.testsLeftColumn.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.testsLeftColumn.Width = 100;
			//
			// keysAppliedColumn
			//
			this.keysAppliedColumn.Text = "已应用密钥";
			this.keysAppliedColumn.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.keysAppliedColumn.Width = 110;
			//
			// refreshButton
			//
			this.refreshButton.Location = new System.Drawing.Point(450, 24);
			this.refreshButton.Name = "refreshButton";
			this.refreshButton.Size = new System.Drawing.Size(100, 30);
			this.refreshButton.TabIndex = 1;
			this.refreshButton.Text = "刷新";
			this.refreshButton.UseVisualStyleBackColor = true;
			this.refreshButton.Click += new System.EventHandler(this.refreshButton_Click);
			//
			// machineStatusLabel
			//
			this.machineStatusLabel.Location = new System.Drawing.Point(10, 140);
			this.machineStatusLabel.Name = "machineStatusLabel";
			this.machineStatusLabel.Size = new System.Drawing.Size(540, 32);
			this.machineStatusLabel.TabIndex = 2;
			//
			// footerLabel
			//
			this.footerLabel.ForeColor = System.Drawing.SystemColors.GrayText;
			this.footerLabel.Location = new System.Drawing.Point(12, 490);
			this.footerLabel.Name = "footerLabel";
			this.footerLabel.Size = new System.Drawing.Size(560, 32);
			this.footerLabel.TabIndex = 13;
			this.footerLabel.Text = "B.S.P. 内部工具，请勿提供给客户。密钥同时绑定身份识别号和已应用密钥数量，请始终使用最新复制的身份识别号生成。";
			//
			// MainForm
			//
			this.AcceptButton = this.generateButton;
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(584, 530);
			this.Controls.Add(this.footerLabel);
			this.Controls.Add(this.machineGroupBox);
			this.Controls.Add(this.statusLabel);
			this.Controls.Add(this.copyButton);
			this.Controls.Add(this.productKeyTextBox);
			this.Controls.Add(this.productKeyLabel);
			this.Controls.Add(this.generateButton);
			this.Controls.Add(this.unlimitedCheckBox);
			this.Controls.Add(this.testCountUpDown);
			this.Controls.Add(this.testCountLabel);
			this.Controls.Add(this.decodedLabel);
			this.Controls.Add(this.decodedCaptionLabel);
			this.Controls.Add(this.machineIdTextBox);
			this.Controls.Add(this.machineIdLabel);
			this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "HyperQ 许可证生成器";
			((System.ComponentModel.ISupportInitialize)(this.testCountUpDown)).EndInit();
			this.machineGroupBox.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		#endregion

		private System.Windows.Forms.Label machineIdLabel;
		private System.Windows.Forms.TextBox machineIdTextBox;
		private System.Windows.Forms.Label decodedCaptionLabel;
		private System.Windows.Forms.Label decodedLabel;
		private System.Windows.Forms.Label testCountLabel;
		private System.Windows.Forms.NumericUpDown testCountUpDown;
		private System.Windows.Forms.CheckBox unlimitedCheckBox;
		private System.Windows.Forms.Button generateButton;
		private System.Windows.Forms.Label productKeyLabel;
		private System.Windows.Forms.TextBox productKeyTextBox;
		private System.Windows.Forms.Button copyButton;
		private System.Windows.Forms.Label statusLabel;
		private System.Windows.Forms.GroupBox machineGroupBox;
		private System.Windows.Forms.ListView localLicenseListView;
		private System.Windows.Forms.ColumnHeader productColumn;
		private System.Windows.Forms.ColumnHeader versionColumn;
		private System.Windows.Forms.ColumnHeader testsLeftColumn;
		private System.Windows.Forms.ColumnHeader keysAppliedColumn;
		private System.Windows.Forms.Button refreshButton;
		private System.Windows.Forms.Label machineStatusLabel;
		private System.Windows.Forms.Label footerLabel;
	}
}
