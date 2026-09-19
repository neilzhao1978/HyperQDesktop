using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using License;

namespace LicenseGenerator
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
			UpdateDecodedInfo();
			ReadLocalLicenses();
		}

		private void refreshButton_Click(object sender, EventArgs e)
		{
			ReadLocalLicenses();
		}

		// Fills the "This machine" list from the registry of the current
		// Windows user, one row per product and licensed version.
		private void ReadLocalLicenses()
		{
			localLicenseListView.BeginUpdate();
			localLicenseListView.Items.Clear();
			try
			{
				List<LocalLicense> licenses = LocalLicenseReader.Read();
				foreach (LocalLicense license in licenses)
				{
					ListViewItem item = new ListViewItem("HyperQ " + FormatProductType(license.ProductType));
					item.SubItems.Add(license.Version);
					item.SubItems.Add(license.TestsLeftText);
					item.SubItems.Add((license.KeysApplied < 0) ? "?" : license.KeysApplied.ToString());
					if (!license.Found || !license.Readable || license.TestsLeft == 0)
					{
						item.ForeColor = Color.Firebrick;
					}
					localLicenseListView.Items.Add(item);
				}
				machineStatusLabel.ForeColor = SystemColors.ControlText;
				machineStatusLabel.Text = string.Format("已于 {0:HH:mm:ss} 从 {1}\\{2} 的 HKCU\\Software\\BSP 读取。请使用运行分析软件的同一用户运行本工具。", DateTime.Now, Environment.UserDomainName, Environment.UserName);
			}
			catch (Exception ex)
			{
				machineStatusLabel.ForeColor = Color.Firebrick;
				machineStatusLabel.Text = "无法读取许可证注册表: " + ex.Message;
			}
			finally
			{
				localLicenseListView.EndUpdate();
			}
		}

		private void machineIdTextBox_TextChanged(object sender, EventArgs e)
		{
			// A key belongs to one machine id; never leave one on screen for
			// an id it was not generated from.
			productKeyTextBox.Text = "";
			copyButton.Enabled = false;
			statusLabel.Text = "";
			UpdateDecodedInfo();
		}

		private void unlimitedCheckBox_CheckedChanged(object sender, EventArgs e)
		{
			testCountUpDown.Enabled = !unlimitedCheckBox.Checked;
		}

		private void generateButton_Click(object sender, EventArgs e)
		{
			string error;
			MachineInfo info = KeyGenerator.Parse(machineIdTextBox.Text, out error);
			if (info == null)
			{
				ShowStatus(error, true);
				machineIdTextBox.Focus();
				return;
			}
			int testCount = unlimitedCheckBox.Checked ? KeyGenerator.UnlimitedTests : (int)testCountUpDown.Value;
			try
			{
				string key = KeyGenerator.Generate(info, testCount);
				productKeyTextBox.Text = KeyGenerator.Format(key);
				copyButton.Enabled = true;
				string tests = (testCount == KeyGenerator.UnlimitedTests) ? "不限次数" : string.Format("{0} 次测试", testCount);
				ShowStatus(string.Format("为 {3} 上的 HyperQ {1} v{2} 增加 {0}。已通过 License.ProductKey.Validate 验证。密钥区分大小写。", tests, FormatProductType(info.ProductType), info.ProductVersion, info.FormattedMac), false);
				productKeyTextBox.Focus();
				productKeyTextBox.SelectAll();
			}
			catch (Exception ex)
			{
				productKeyTextBox.Text = "";
				copyButton.Enabled = false;
				ShowStatus(ex.Message, true);
			}
		}

		private void copyButton_Click(object sender, EventArgs e)
		{
			try
			{
				Clipboard.SetText(productKeyTextBox.Text);
				ShowStatus("产品密钥已复制到剪贴板。", false);
			}
			catch (Exception ex)
			{
				ShowStatus("无法复制到剪贴板: " + ex.Message, true);
			}
		}

		private void UpdateDecodedInfo()
		{
			string error;
			MachineInfo info = KeyGenerator.Parse(machineIdTextBox.Text, out error);
			if (info == null)
			{
				decodedLabel.ForeColor = Color.Firebrick;
				decodedLabel.Text = (machineIdTextBox.Text.Trim().Length == 0) ? "" : error;
				generateButton.Enabled = false;
				return;
			}
			decodedLabel.ForeColor = SystemColors.ControlText;
			decodedLabel.Text = string.Format("产品:          HyperQ {0}\r\n版本:          {1}\r\nMAC 地址:      {2}\r\n已应用密钥:    {3}", FormatProductType(info.ProductType), info.ProductVersion, info.FormattedMac, info.KeysApplied);
			generateButton.Enabled = true;
		}

		private static string FormatProductType(ProductType productType)
		{
			switch (productType)
			{
				case ProductType.Stress:
					return "运动负荷";
				case ProductType.Rest:
					return "静息";
				default:
					return productType.ToString();
			}
		}

		private void ShowStatus(string text, bool isError)
		{
			statusLabel.ForeColor = isError ? Color.Firebrick : SystemColors.ControlText;
			statusLabel.Text = text;
		}
	}
}
