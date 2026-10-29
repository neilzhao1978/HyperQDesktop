using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;
using CommonUtils;
using GUIUtils;
using HyperQAnalysis.Properties;
using log4net;

namespace HyperQAnalysis.UI.Dialogs
{
	public class TestsSelectWin : TestsWin
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(TestsSelectWin));
		private string _testFilename;
		private string _ecgFilename;
		private IContainer components;
		private BSPImageButton buttonSearchForw;
		protected BSPImageButton buttonOpen;
		private BSPImageButton buttonSearchBack;
		protected BSPImageButton buttonSearch;
		private TextBox textBoxTest;
		private Label placeholder;

		public string TestFilename
		{
			get
			{
				return _testFilename;
			}
			set
			{
				SelectItem(FindIndex(value, 0));
			}
		}

		public string ECGFilename
		{
			get
			{
				return _ecgFilename;
			}
			set
			{
				SelectItem(FindIndex(value, 0));
			}
		}

		public DeviceType DeviceType { get; set; }

		public TestsSelectWin()
		{
			InitializeComponent();
			textBoxTest.MaxLength = 35;
			pictureBackground.Controls.Add(textBoxTest);
			pictureBackground.Controls.Add(buttonSearchForw);
			pictureBackground.Controls.Add(buttonSearchBack);
			pictureBackground.Controls.Add(buttonSearch);
			labelLocation.Parent = pictureBackground;
			labelPathDir.Parent = pictureBackground;
			labelDataDir.Parent = pictureBackground;
			labelECGFileMessage.Parent = pictureBackground;
			LoadResources();
			LayoutDialog(delegate(DialogLayout layout)
			{
				textBoxTest.Width = 260;
				buttonSearch.AutoSize = true;
				buttonSearch.MinimumSize = new Size(72, 24);
				buttonSearchBack.Size = new Size(30, 24);
				buttonSearchForw.Size = new Size(30, 24);
				FlowLayoutPanel line = layout.Line(textBoxTest, buttonSearch, buttonSearchBack, buttonSearchForw, placeholder);
				buttonSearchBack.Margin = new Padding(0, 0, 2, 0);
				placeholder.ForeColor = SystemColors.GrayText;
				line.Margin = new Padding(0, 0, 0, 10);
			});
			// OK and the designer's second button, Open, did the same; one button, named Open.
			OKbutton.Text = Texts.Open;
		}

		private void LoadResources()
		{
			labelTitle.Text = Texts.OpenTest;
			buttonSearch.Text = Texts.Search;
			labelLocation.Text = Texts.FilesLocation;
			labelDataDir.Text = Texts.Change;
			OKbutton.Text = Texts.OK;
			buttonCancel.Text = Texts.Cancel;
			labelECGFileMessage.Visible = false;
			patientDataGrid.Columns[0].HeaderText = Texts.TestDate;
			patientDataGrid.Columns[1].HeaderText = Texts.ID;
			patientDataGrid.Columns[2].HeaderText = Texts.LastName;
			patientDataGrid.Columns[3].HeaderText = Texts.FirstName;
			patientDataGrid.Columns[5].HeaderText = Texts.Device;
			placeholder.Text = string.Format(Texts.EnterUpToXCharacters, 35);
		}

		protected override void OKbutton_Click(object sender, EventArgs e)
		{
			if (patientDataGrid.RowCount > 0)
			{
				IEnumerator enumerator = patientDataGrid.SelectedRows.GetEnumerator();
				if (enumerator.MoveNext())
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)enumerator.Current;
					_testFilename = (string)dataGridViewRow.Cells[4].Value;
					if (!string.IsNullOrEmpty(dataGridViewRow.Cells[5].Value.ToString()))
					{
						DeviceType = (DeviceType)Enum.Parse(typeof(DeviceType), dataGridViewRow.Cells[5].Value.ToString());
					}
					if (dataGridViewRow.Cells[6].Value.ToString() == "")
					{
						_ecgFilename = ((string)dataGridViewRow.Cells[4].Value).Replace(".xml", "").Replace(".XML", "");
					}
					else
					{
						_ecgFilename = (string)dataGridViewRow.Cells[6].Value;
					}
				}
			}
			base.DialogResult = DialogResult.OK;
		}

		private void buttonSearch_Click(object sender, EventArgs e)
		{
			SelectItem(FindIndex(textBoxTest.Text, -1));
		}

		private void buttonSearchForw_Click(object sender, EventArgs e)
		{
			if (patientDataGrid.RowCount != 0)
			{
				SelectItem(FindIndex(textBoxTest.Text, patientDataGrid.CurrentRow.Index));
			}
		}

		private void buttonSearchBack_Click(object sender, EventArgs e)
		{
			if (patientDataGrid.RowCount != 0)
			{
				SelectItem(FindLastIndex(textBoxTest.Text, patientDataGrid.CurrentRow.Index));
			}
		}

		private int FindIndex(string fieldText, int from)
		{
			foreach (DataGridViewRow row in (IEnumerable)patientDataGrid.Rows)
			{
				if (row.Index <= from)
				{
					continue;
				}
				foreach (DataGridViewCell cell in row.Cells)
				{
					if (cell.ColumnIndex != 0 && cell.Visible && ((string)cell.Value).ToUpper().IndexOf(fieldText.ToUpper()) >= 0)
					{
						return row.Index;
					}
				}
			}
			return from;
		}

		private int FindLastIndex(string fieldText, int to)
		{
			int matchIndex = to;
			foreach (DataGridViewRow row in (IEnumerable)patientDataGrid.Rows)
			{
				if (row.Index >= to)
				{
					break;
				}
				foreach (DataGridViewCell cell in row.Cells)
				{
					if (cell.ColumnIndex != 0 && cell.Visible && ((string)cell.Value).ToUpper().IndexOf(fieldText.ToUpper()) >= 0)
					{
						matchIndex = row.Index;
					}
				}
			}
			return matchIndex;
		}

		private void SelectItem(int index)
		{
			if (patientDataGrid.RowCount != 0)
			{
				if (index > patientDataGrid.RowCount - 1)
				{
					patientDataGrid.CurrentCell = patientDataGrid.Rows[patientDataGrid.RowCount - 1].Cells[0];
				}
				else if (index < 0)
				{
					patientDataGrid.CurrentCell = patientDataGrid.Rows[0].Cells[0];
				}
				else
				{
					patientDataGrid.CurrentCell = patientDataGrid.Rows[index].Cells[0];
				}
				patientDataGrid.CurrentCell.Selected = true;
			}
		}

		private void textBoxTest_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				buttonSearch_Click(sender, e);
			}
		}

		private void textBoxTest_TextChanged(object sender, EventArgs e)
		{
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysis.UI.Dialogs.TestsSelectWin));
			this.buttonSearchForw = new GUIUtils.BSPImageButton();
			this.buttonOpen = new GUIUtils.BSPImageButton();
			this.buttonSearchBack = new GUIUtils.BSPImageButton();
			this.buttonSearch = new GUIUtils.BSPImageButton();
			this.textBoxTest = new System.Windows.Forms.TextBox();
			this.placeholder = new System.Windows.Forms.Label();
			base.panelBackButtons.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).BeginInit();
			base.pictureBackground.SuspendLayout();
			base.SuspendLayout();
			base.panelBackButtons.Controls.Add(this.buttonOpen);
			componentResourceManager.ApplyResources(base.panelBackButtons, "panelBackButtons");
			base.panelBackButtons.Controls.SetChildIndex(this.buttonOpen, 0);
			base.panelBackButtons.Controls.SetChildIndex(base.buttonCancel, 0);
			base.panelBackButtons.Controls.SetChildIndex(base.OKbutton, 0);
			base.OKbutton.FlatAppearance.BorderSize = 0;
			componentResourceManager.ApplyResources(base.OKbutton, "OKbutton");
			base.OKbutton.Click += new System.EventHandler(OKbutton_Click);
			base.buttonCancel.FlatAppearance.BorderSize = 0;
			componentResourceManager.ApplyResources(base.buttonCancel, "buttonCancel");
			componentResourceManager.ApplyResources(base.pictureBackground, "pictureBackground");
			base.buttonClose.FlatAppearance.BorderSize = 0;
			componentResourceManager.ApplyResources(base.buttonClose, "buttonClose");
			this.buttonSearchForw.BackColor = System.Drawing.Color.Transparent;
			this.buttonSearchForw.BackgroundImage = HyperQAnalysis.Properties.Resources._821_btn_speed_up;
			componentResourceManager.ApplyResources(this.buttonSearchForw, "buttonSearchForw");
			this.buttonSearchForw.Down = false;
			this.buttonSearchForw.FlatAppearance.BorderSize = 0;
			this.buttonSearchForw.FontColorInactive = System.Drawing.Color.Black;
			this.buttonSearchForw.FontColorMouseOver = System.Drawing.Color.Black;
			this.buttonSearchForw.FontColorNormal = System.Drawing.Color.Black;
			this.buttonSearchForw.FontColorPressed = System.Drawing.Color.Black;
			this.buttonSearchForw.ForeColor = System.Drawing.Color.Black;
			this.buttonSearchForw.IconInactive = null;
			this.buttonSearchForw.IconMouseOver = HyperQAnalysis.Properties.Resources._904_arrow_R_MO1;
			this.buttonSearchForw.IconNormal = HyperQAnalysis.Properties.Resources._904_arrow_R;
			this.buttonSearchForw.IconPressed = null;
			this.buttonSearchForw.Image = HyperQAnalysis.Properties.Resources._904_arrow_R;
			this.buttonSearchForw.ImageInactive = null;
			this.buttonSearchForw.ImageMouseOver = HyperQAnalysis.Properties.Resources._821_btn_speed_up_MO;
			this.buttonSearchForw.ImageNormal = HyperQAnalysis.Properties.Resources._821_btn_speed_up;
			this.buttonSearchForw.ImagePressed = HyperQAnalysis.Properties.Resources._821_btn_speed_up_P;
			this.buttonSearchForw.Name = "buttonSearchForw";
			this.buttonSearchForw.OffsetPressedContent = true;
			this.buttonSearchForw.PressedDisable = 0;
			this.buttonSearchForw.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonSearchForw.StretchImage = false;
			this.buttonSearchForw.UseVisualStyleBackColor = true;
			this.buttonSearchForw.Click += new System.EventHandler(buttonSearchForw_Click);
			this.buttonOpen.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.buttonOpen, "buttonOpen");
			this.buttonOpen.Down = false;
			this.buttonOpen.FlatAppearance.BorderSize = 0;
			this.buttonOpen.FontColorInactive = System.Drawing.Color.Black;
			this.buttonOpen.FontColorMouseOver = System.Drawing.Color.FromArgb(160, 240, 255);
			this.buttonOpen.FontColorNormal = System.Drawing.Color.FromArgb(160, 240, 255);
			this.buttonOpen.FontColorPressed = System.Drawing.Color.FromArgb(17, 186, 255);
			this.buttonOpen.ForeColor = System.Drawing.Color.FromArgb(160, 240, 255);
			this.buttonOpen.IconInactive = null;
			this.buttonOpen.IconMouseOver = null;
			this.buttonOpen.IconNormal = null;
			this.buttonOpen.IconPressed = null;
			this.buttonOpen.ImageInactive = null;
			this.buttonOpen.ImageMouseOver = null;
			this.buttonOpen.ImageNormal = null;
			this.buttonOpen.ImagePressed = null;
			this.buttonOpen.Name = "buttonOpen";
			this.buttonOpen.OffsetPressedContent = true;
			this.buttonOpen.PressedDisable = 0;
			this.buttonOpen.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonOpen.StretchImage = false;
			this.buttonOpen.UseVisualStyleBackColor = true;
			this.buttonOpen.Click += new System.EventHandler(OKbutton_Click);
			this.buttonSearchBack.BackColor = System.Drawing.Color.Transparent;
			this.buttonSearchBack.BackgroundImage = HyperQAnalysis.Properties.Resources._820_btn_speed_down;
			componentResourceManager.ApplyResources(this.buttonSearchBack, "buttonSearchBack");
			this.buttonSearchBack.Down = false;
			this.buttonSearchBack.FlatAppearance.BorderSize = 0;
			this.buttonSearchBack.FontColorInactive = System.Drawing.Color.Black;
			this.buttonSearchBack.FontColorMouseOver = System.Drawing.Color.Black;
			this.buttonSearchBack.FontColorNormal = System.Drawing.Color.Black;
			this.buttonSearchBack.FontColorPressed = System.Drawing.Color.Black;
			this.buttonSearchBack.ForeColor = System.Drawing.Color.Black;
			this.buttonSearchBack.IconInactive = null;
			this.buttonSearchBack.IconMouseOver = HyperQAnalysis.Properties.Resources._904_arrow_L_MO;
			this.buttonSearchBack.IconNormal = HyperQAnalysis.Properties.Resources._904_arrow_L;
			this.buttonSearchBack.IconPressed = null;
			this.buttonSearchBack.Image = HyperQAnalysis.Properties.Resources._904_arrow_L;
			this.buttonSearchBack.ImageInactive = null;
			this.buttonSearchBack.ImageMouseOver = HyperQAnalysis.Properties.Resources._820_btn_speed_down_MO;
			this.buttonSearchBack.ImageNormal = HyperQAnalysis.Properties.Resources._820_btn_speed_down;
			this.buttonSearchBack.ImagePressed = HyperQAnalysis.Properties.Resources._820_btn_speed_down_P;
			this.buttonSearchBack.Name = "buttonSearchBack";
			this.buttonSearchBack.OffsetPressedContent = true;
			this.buttonSearchBack.PressedDisable = 0;
			this.buttonSearchBack.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonSearchBack.StretchImage = false;
			this.buttonSearchBack.UseVisualStyleBackColor = true;
			this.buttonSearchBack.Click += new System.EventHandler(buttonSearchBack_Click);
			this.buttonSearch.BackColor = System.Drawing.Color.Transparent;
			this.buttonSearch.BackgroundImage = HyperQAnalysis.Properties.Resources._903_btn_search;
			componentResourceManager.ApplyResources(this.buttonSearch, "buttonSearch");
			this.buttonSearch.Down = false;
			this.buttonSearch.FlatAppearance.BorderSize = 0;
			this.buttonSearch.FontColorInactive = System.Drawing.Color.Black;
			this.buttonSearch.FontColorMouseOver = System.Drawing.Color.FromArgb(20, 80, 120);
			this.buttonSearch.FontColorNormal = System.Drawing.Color.FromArgb(40, 100, 140);
			this.buttonSearch.FontColorPressed = System.Drawing.Color.FromArgb(17, 186, 255);
			this.buttonSearch.ForeColor = System.Drawing.Color.FromArgb(40, 100, 140);
			this.buttonSearch.IconInactive = null;
			this.buttonSearch.IconMouseOver = null;
			this.buttonSearch.IconNormal = null;
			this.buttonSearch.IconPressed = null;
			this.buttonSearch.ImageInactive = null;
			this.buttonSearch.ImageMouseOver = HyperQAnalysis.Properties.Resources._903_btn_search_MO;
			this.buttonSearch.ImageNormal = HyperQAnalysis.Properties.Resources._903_btn_search;
			this.buttonSearch.ImagePressed = HyperQAnalysis.Properties.Resources._902_btn_opencancel_P;
			this.buttonSearch.Name = "buttonSearch";
			this.buttonSearch.OffsetPressedContent = true;
			this.buttonSearch.PressedDisable = 0;
			this.buttonSearch.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonSearch.StretchImage = false;
			this.buttonSearch.UseVisualStyleBackColor = true;
			this.buttonSearch.Click += new System.EventHandler(buttonSearch_Click);
			componentResourceManager.ApplyResources(this.textBoxTest, "textBoxTest");
			this.textBoxTest.Name = "textBoxTest";
			this.textBoxTest.TextChanged += new System.EventHandler(textBoxTest_TextChanged);
			this.textBoxTest.KeyDown += new System.Windows.Forms.KeyEventHandler(textBoxTest_KeyDown);
			componentResourceManager.ApplyResources(this.placeholder, "placeholder");
			this.placeholder.BackColor = System.Drawing.Color.FromArgb(240, 240, 241);
			this.placeholder.ForeColor = System.Drawing.Color.Gray;
			this.placeholder.Name = "placeholder";
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(255, 255, 254);
			base.Controls.Add(this.placeholder);
			base.Controls.Add(this.textBoxTest);
			base.Controls.Add(this.buttonSearchBack);
			base.Controls.Add(this.buttonSearch);
			base.Controls.Add(this.buttonSearchForw);
			base.Name = "TestsSelectWin";
			base.Controls.SetChildIndex(base.labelECGFileMessage, 0);
			base.Controls.SetChildIndex(base.pictureBackground, 0);
			base.Controls.SetChildIndex(this.buttonSearchForw, 0);
			base.Controls.SetChildIndex(this.buttonSearch, 0);
			base.Controls.SetChildIndex(this.buttonSearchBack, 0);
			base.Controls.SetChildIndex(this.textBoxTest, 0);
			base.Controls.SetChildIndex(base.panelBackButtons, 0);
			base.Controls.SetChildIndex(base.labelPathDir, 0);
			base.Controls.SetChildIndex(base.labelDataDir, 0);
			base.Controls.SetChildIndex(base.labelLocation, 0);
			base.Controls.SetChildIndex(this.placeholder, 0);
			base.panelBackButtons.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).EndInit();
			base.pictureBackground.ResumeLayout(false);
			base.pictureBackground.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
