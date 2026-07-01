using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using BSPResources;
using CommonUtils;
using GUIUtils;
using HyperQAnalysisRest.Properties;
using HyperQAnalysisRest.Settings;
using log4net;

namespace HyperQAnalysisRest.UI.Dialogs
{
	public class TestsWin : BSPBaseForm
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(TestsWin));

		private string _pathDir;

		private IContainer components;

		protected BSPDataGridView patientDataGrid;

		protected Panel panelBackButtons;

		protected BSPImageButton OKbutton;

		protected BSPImageButton buttonCancel;

		protected Label labelLocation;

		protected Label labelPathDir;

		protected Label labelDataDir;

		private DataGridViewTextBoxColumn DataCol;

		private DataGridViewTextBoxColumn IDCol;

		private DataGridViewTextBoxColumn fNameCol;

		private DataGridViewTextBoxColumn lNameCol;

		private DataGridViewTextBoxColumn TestFile;

		private DataGridViewTextBoxColumn ECGFile;

		public TestsWin()
		{
			InitializeComponent();
			pictureBackground.Controls.Add(patientDataGrid);
			patientDataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			_pathDir = BSPAppSettings.GetCurrentFilesDirectory();
			labelPathDir.Text = TruncateAtWord(_pathDir, 45);
			LoadResources();
		}

		private void LoadResources()
		{
			patientDataGrid.Columns[0].HeaderText = Texts.TestDate;
			patientDataGrid.Columns[1].HeaderText = Texts.ID;
			patientDataGrid.Columns[2].HeaderText = Texts.LastName;
			patientDataGrid.Columns[3].HeaderText = Texts.FirstName;
		}

		public string TruncateAtWord(string input, int length)
		{
			if (input == null || input.Length < length)
			{
				return input;
			}
			return input.Substring(0, length) + "...";
		}

		private void TestsWin_Load(object sender, EventArgs e)
		{
			Init();
		}

		protected void Init()
		{
			if (!base.DesignMode)
			{
				Cursor = Cursors.WaitCursor;
				DataGridViewRowCollection rows = patientDataGrid.Rows;
				rows?.Clear();
				FillTestsList(rows);
				int num = patientDataGrid.SortedColumnID;
				if (num < 0)
				{
					num = 0;
				}
				DataGridViewColumn dataGridViewColumn = null;
				if (num > 0)
				{
					dataGridViewColumn = patientDataGrid.Columns[num];
				}
				SortOrder saveSortOrder = patientDataGrid.SaveSortOrder;
				ListSortDirection direction = ListSortDirection.Descending;
				if (saveSortOrder == SortOrder.Ascending)
				{
					direction = ListSortDirection.Ascending;
				}
				if (dataGridViewColumn == null)
				{
					dataGridViewColumn = patientDataGrid.Columns[0];
				}
				patientDataGrid.Sort(dataGridViewColumn, direction);
				if (patientDataGrid.Rows != null && patientDataGrid.Rows.Count > 1)
				{
					patientDataGrid.CurrentCell = patientDataGrid.Rows[0].Cells[0];
				}
				Cursor = Cursors.Default;
			}
		}

		protected virtual void buttonCancel_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
			Close();
		}

		protected IEnumerator SelectedFiles()
		{
			return patientDataGrid.SelectedRows.GetEnumerator();
		}

		private void patientDataGrid_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			OKbutton_Click(sender, null);
		}

		protected virtual void OKbutton_Click(object sender, EventArgs e)
		{
		}

		protected void FillTestsList(DataGridViewRowCollection rows)
		{
			Hashtable hashtable = StoreTests.SavedTestsList(_pathDir);
			string[] array = new string[6];
			IEnumerator enumerator = hashtable.Values.GetEnumerator();
			while (enumerator.MoveNext())
			{
				string[] array2 = ((string)enumerator.Current).Split(',');
				array[0] = toDateTime(array2[3], array2[6]).ToString(BSPAppSettings.DATE_FORMAT);
				array[1] = array2[0];
				array[2] = array2[2];
				array[3] = array2[1];
				array[4] = array2[4];
				array[5] = array2[5];
				object[] values = array;
				rows.Add(values);
			}
			OKbutton.Enabled = patientDataGrid.RowCount > 0;
		}

		protected void labelDataDir_Click(object sender, EventArgs e)
		{
			string text = _pathDir;
			FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			if (!Directory.Exists(text))
			{
				try
				{
					Directory.CreateDirectory(text);
				}
				catch (Exception message)
				{
					_log.Error(message);
					text = BSPAppSettings.DEFAULT_DATA_DIR;
					Directory.CreateDirectory(text);
				}
			}
			folderBrowserDialog.SelectedPath = text;
			if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
			{
				string selectedPath = folderBrowserDialog.SelectedPath;
				_pathDir = selectedPath;
				labelPathDir.Text = TruncateAtWord(_pathDir, 45);
				BSPAppSettings.UpdateSettingParam(_pathDir, 0);
			}
			Init();
		}

		private void labelTitle_Click(object sender, EventArgs e)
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysisRest.UI.Dialogs.TestsWin));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			this.patientDataGrid = new GUIUtils.BSPDataGridView();
			this.DataCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.IDCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.fNameCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.lNameCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TestFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ECGFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.panelBackButtons = new System.Windows.Forms.Panel();
			this.OKbutton = new GUIUtils.BSPImageButton();
			this.buttonCancel = new GUIUtils.BSPImageButton();
			this.labelLocation = new System.Windows.Forms.Label();
			this.labelPathDir = new System.Windows.Forms.Label();
			this.labelDataDir = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).BeginInit();
			base.pictureBackground.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.patientDataGrid).BeginInit();
			this.panelBackButtons.SuspendLayout();
			base.SuspendLayout();
			base.labelTitle.Click += new System.EventHandler(labelTitle_Click);
			resources.ApplyResources(base.pictureBackground, "pictureBackground");
			base.buttonClose.FlatAppearance.BorderSize = 0;
			resources.ApplyResources(base.buttonClose, "buttonClose");
			this.patientDataGrid.AllowUserToAddRows = false;
			this.patientDataGrid.AllowUserToDeleteRows = false;
			this.patientDataGrid.AllowUserToResizeColumns = false;
			this.patientDataGrid.AllowUserToResizeRows = false;
			this.patientDataGrid.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
			this.patientDataGrid.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.patientDataGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(109, 134, 163);
			dataGridViewCellStyle.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle.ForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.patientDataGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.patientDataGrid.Columns.AddRange(this.DataCol, this.IDCol, this.fNameCol, this.lNameCol, this.TestFile, this.ECGFile);
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 177);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.patientDataGrid.DefaultCellStyle = dataGridViewCellStyle2;
			this.patientDataGrid.EnableHeadersVisualStyles = false;
			this.patientDataGrid.GridColor = System.Drawing.Color.FromArgb(200, 200, 200);
			resources.ApplyResources(this.patientDataGrid, "patientDataGrid");
			this.patientDataGrid.MultiSelect = false;
			this.patientDataGrid.Name = "patientDataGrid";
			dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = System.Drawing.Color.Blue;
			dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 177);
			dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(189, 225, 255);
			dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(189, 225, 255);
			dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.patientDataGrid.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
			this.patientDataGrid.RowHeadersVisible = false;
			this.patientDataGrid.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
			this.patientDataGrid.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(189, 225, 255);
			this.patientDataGrid.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.SystemColors.ControlText;
			this.patientDataGrid.SortCompare += new System.Windows.Forms.DataGridViewSortCompareEventHandler(patientDataGrid_SortCompare);
			this.patientDataGrid.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(patientDataGrid_MouseDoubleClick);
			resources.ApplyResources(this.DataCol, "DataCol");
			this.DataCol.Name = "DataCol";
			this.DataCol.ReadOnly = true;
			this.DataCol.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			resources.ApplyResources(this.IDCol, "IDCol");
			this.IDCol.Name = "IDCol";
			this.IDCol.ReadOnly = true;
			this.IDCol.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			resources.ApplyResources(this.fNameCol, "fNameCol");
			this.fNameCol.Name = "fNameCol";
			this.fNameCol.ReadOnly = true;
			this.fNameCol.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.lNameCol.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			resources.ApplyResources(this.lNameCol, "lNameCol");
			this.lNameCol.Name = "lNameCol";
			this.lNameCol.ReadOnly = true;
			this.lNameCol.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			resources.ApplyResources(this.TestFile, "TestFile");
			this.TestFile.Name = "TestFile";
			resources.ApplyResources(this.ECGFile, "ECGFile");
			this.ECGFile.Name = "ECGFile";
			resources.ApplyResources(this.panelBackButtons, "panelBackButtons");
			this.panelBackButtons.Controls.Add(this.OKbutton);
			this.panelBackButtons.Controls.Add(this.buttonCancel);
			this.panelBackButtons.Name = "panelBackButtons";
			resources.ApplyResources(this.OKbutton, "OKbutton");
			this.OKbutton.BackColor = System.Drawing.Color.Transparent;
			this.OKbutton.BackgroundImage = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel;
			this.OKbutton.Down = false;
			this.OKbutton.FlatAppearance.BorderSize = 0;
			this.OKbutton.FontColorInactive = System.Drawing.Color.FromArgb(80, 80, 80);
			this.OKbutton.FontColorMouseOver = System.Drawing.Color.FromArgb(20, 80, 120);
			this.OKbutton.FontColorNormal = System.Drawing.Color.FromArgb(40, 100, 140);
			this.OKbutton.FontColorPressed = System.Drawing.Color.FromArgb(17, 186, 255);
			this.OKbutton.ForeColor = System.Drawing.Color.FromArgb(40, 100, 140);
			this.OKbutton.IconInactive = null;
			this.OKbutton.IconMouseOver = null;
			this.OKbutton.IconNormal = null;
			this.OKbutton.IconPressed = null;
			this.OKbutton.Image = null;
			this.OKbutton.ImageInactive = null;
			this.OKbutton.ImageMouseOver = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel_MO;
			this.OKbutton.ImageNormal = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel;
			this.OKbutton.ImagePressed = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel_P;
			this.OKbutton.Name = "OKbutton";
			this.OKbutton.OffsetPressedContent = true;
			this.OKbutton.PressedDisable = 0;
			this.OKbutton.Shape = GUIUtils.BtnShape.Rectangle;
			this.OKbutton.StretchImage = false;
			this.OKbutton.UseVisualStyleBackColor = false;
			this.OKbutton.Click += new System.EventHandler(OKbutton_Click);
			this.buttonCancel.BackColor = System.Drawing.Color.Transparent;
			this.buttonCancel.BackgroundImage = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel;
			resources.ApplyResources(this.buttonCancel, "buttonCancel");
			this.buttonCancel.Down = false;
			this.buttonCancel.FlatAppearance.BorderSize = 0;
			this.buttonCancel.FontColorInactive = System.Drawing.Color.FromArgb(80, 80, 80);
			this.buttonCancel.FontColorMouseOver = System.Drawing.Color.FromArgb(20, 80, 120);
			this.buttonCancel.FontColorNormal = System.Drawing.Color.FromArgb(40, 100, 140);
			this.buttonCancel.FontColorPressed = System.Drawing.Color.FromArgb(17, 186, 255);
			this.buttonCancel.ForeColor = System.Drawing.Color.FromArgb(40, 100, 140);
			this.buttonCancel.IconInactive = null;
			this.buttonCancel.IconMouseOver = null;
			this.buttonCancel.IconNormal = null;
			this.buttonCancel.IconPressed = null;
			this.buttonCancel.Image = null;
			this.buttonCancel.ImageInactive = null;
			this.buttonCancel.ImageMouseOver = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel_MO;
			this.buttonCancel.ImageNormal = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel;
			this.buttonCancel.ImagePressed = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel_P;
			this.buttonCancel.Name = "buttonCancel";
			this.buttonCancel.OffsetPressedContent = true;
			this.buttonCancel.PressedDisable = 0;
			this.buttonCancel.Shape = GUIUtils.BtnShape.Rectangle;
			this.buttonCancel.StretchImage = false;
			this.buttonCancel.UseVisualStyleBackColor = false;
			this.buttonCancel.Click += new System.EventHandler(buttonCancel_Click);
			resources.ApplyResources(this.labelLocation, "labelLocation");
			this.labelLocation.BackColor = System.Drawing.Color.Transparent;
			this.labelLocation.Name = "labelLocation";
			this.labelPathDir.BackColor = System.Drawing.Color.Transparent;
			resources.ApplyResources(this.labelPathDir, "labelPathDir");
			this.labelPathDir.ForeColor = System.Drawing.Color.Black;
			this.labelPathDir.Name = "labelPathDir";
			resources.ApplyResources(this.labelDataDir, "labelDataDir");
			this.labelDataDir.BackColor = System.Drawing.Color.Transparent;
			this.labelDataDir.ForeColor = System.Drawing.Color.Blue;
			this.labelDataDir.Name = "labelDataDir";
			this.labelDataDir.Click += new System.EventHandler(labelDataDir_Click);
			resources.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(255, 255, 254);
			base.Controls.Add(this.labelDataDir);
			base.Controls.Add(this.labelLocation);
			base.Controls.Add(this.labelPathDir);
			base.Controls.Add(this.panelBackButtons);
			base.Controls.Add(this.patientDataGrid);
			base.Name = "TestsWin";
			base.ShowInTaskbar = false;
			base.Transparent = true;
			base.Load += new System.EventHandler(TestsWin_Load);
			base.Controls.SetChildIndex(base.pictureBackground, 0);
			base.Controls.SetChildIndex(this.patientDataGrid, 0);
			base.Controls.SetChildIndex(this.panelBackButtons, 0);
			base.Controls.SetChildIndex(this.labelPathDir, 0);
			base.Controls.SetChildIndex(this.labelLocation, 0);
			base.Controls.SetChildIndex(this.labelDataDir, 0);
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).EndInit();
			base.pictureBackground.ResumeLayout(false);
			base.pictureBackground.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.patientDataGrid).EndInit();
			this.panelBackButtons.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private void patientDataGrid_SortCompare(object sender, DataGridViewSortCompareEventArgs e)
		{
			if (e.Column.DisplayIndex == 0)
			{
				try
				{
					CultureInfo provider = new CultureInfo("en-GB", useUserOverride: false);
					DateTime dateTime = DateTime.ParseExact(DateUtils.FixDateChars(e.CellValue1.ToString()), BSPAppSettings.DATE_FORMAT, provider);
					DateTime value = DateTime.ParseExact(DateUtils.FixDateChars(e.CellValue2.ToString()), BSPAppSettings.DATE_FORMAT, provider);
					e.SortResult = dateTime.CompareTo(value);
				}
				catch (Exception message)
				{
					_log.Error(message);
					e.SortResult = 0;
				}
				e.Handled = true;
			}
		}
	}
}
