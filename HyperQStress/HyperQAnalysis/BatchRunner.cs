using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace HyperQAnalysis
{
	public class BatchRunner : Form
	{
		private IContainer components;

		public BatchRunner()
		{
		}

		public BatchRunner(string folderName)
		{
			InitializeComponent();
			string[] files = Directory.GetFiles(folderName, "*.xml");
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			string[] array = files;
			foreach (string text in array)
			{
				string text2 = text.Replace(".xml", "");
				if (File.Exists(text2))
				{
					list.Add(text2);
					list2.Add(text);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				Program.MainWinHandle = new HyperQWin(null, null);
				Program.MainWinHandle.Show();
				Program.MainWinHandle.OpenFile(list2[j], list[j]);
			}
			MessageBox.Show("Completed Succesfully.", "Batch Runner", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			Close();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			base.SuspendLayout();
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(284, 261);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "BatchRunner";
			this.Text = "Stress Batch Runner";
			base.ResumeLayout(false);
		}
	}
}
