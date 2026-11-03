using System;
using System.Collections;
using System.Collections.Specialized;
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
		protected const int DeviceDataIndex = 6;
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
		private DataGridViewTextBoxColumn Device;

		public TestsWin()
		{
			InitializeComponent();
			pictureBackground.Controls.Add(patientDataGrid);
			patientDataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			patientDataGrid.CellFormatting += patientDataGrid_CellFormatting;
			_pathDir = BSPAppSettings.GetCurrentFilesDirectory();
			labelPathDir.Text = TruncateAtWord(_pathDir, 45);
			LoadResources();
			if (GetType() == typeof(TestsWin))
			{
				LayoutDialog(null);
			}
		}

		// A derived list calls it once its own controls exist; above adds what goes over the
		// list (a search line).
		protected void LayoutDialog(Action<DialogLayout> above)
		{
			DialogLayout layout = new DialogLayout(this, resizable: true);
			above?.Invoke(layout);
			patientDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			layout.Row(patientDataGrid, fill: true);
			// 文件位置 <folder> 更改…, on the left of the button bar.
			layout.LeftButtons(labelLocation, labelPathDir, labelDataDir);
			labelLocation.Margin = new Padding(0, 6, 6, 0);
			labelPathDir.MaximumSize = new Size(320, layout.Font.Height + 2);
			labelPathDir.AutoEllipsis = true;
			labelPathDir.Margin = new Padding(0, 6, 8, 0);
			labelDataDir.ForeColor = SystemColors.HotTrack;
			labelDataDir.Font = new Font(layout.Font, FontStyle.Underline);
			labelDataDir.Cursor = Cursors.Hand;
			layout.Buttons(OKbutton, buttonCancel);
			layout.Finish(new Size(760, 520));
		}

		private void LoadResources()
		{
			patientDataGrid.Columns[0].HeaderText = Texts.TestDate;
			patientDataGrid.Columns[1].HeaderText = Texts.ID;
			patientDataGrid.Columns[2].HeaderText = Texts.LastName;
			patientDataGrid.Columns[3].HeaderText = Texts.FirstName;
			patientDataGrid.Columns[6].HeaderText = Texts.Device;
		}

		// The 设备 column always reads "BSP": the acquisition vendor the index carries
		// (Edan, Schiller, ...) is an implementation detail. Only the displayed text is
		// replaced - Cells[DeviceDataIndex].Value keeps the vendor name.
		private void patientDataGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (e.ColumnIndex == DeviceDataIndex && e.Value != null && e.Value.ToString().Length > 0)
			{
				e.Value = HyperQWin.DISPLAYED_DEVICE_NAME;
				e.FormattingApplied = true;
			}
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
				int sortedColumnId = patientDataGrid.SortedColumnID;
				if (sortedColumnId < 0)
				{
					sortedColumnId = 0;
				}
				DataGridViewColumn sortColumn = null;
				if (sortedColumnId > 0)
				{
					sortColumn = patientDataGrid.Columns[sortedColumnId];
				}
				SortOrder saveSortOrder = patientDataGrid.SaveSortOrder;
				ListSortDirection direction = ListSortDirection.Descending;
				if (saveSortOrder == SortOrder.Ascending)
				{
					direction = ListSortDirection.Ascending;
				}
				if (sortColumn == null)
				{
					sortColumn = patientDataGrid.Columns[0];
				}
				patientDataGrid.Sort(sortColumn, direction);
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
			OrderedDictionary savedTests = StoreTests.SavedTestsList(_pathDir);
			IEnumerator enumerator = savedTests.Values.GetEnumerator();
			while (enumerator.MoveNext())
			{
				StoreTests.SavedTestInfo savedTest = (StoreTests.SavedTestInfo)enumerator.Current;
				string[] rowValues = new string[7];
				rowValues[0] = savedTest.Date.ToString(BSPAppSettings.DATE_FORMAT, CultureInfo.InvariantCulture);
				rowValues[1] = savedTest.Id;
				rowValues[2] = savedTest.LastName;
				rowValues[3] = savedTest.FirstName;
				rowValues[4] = savedTest.MetaFilename;
				rowValues[5] = savedTest.EcgFilename;
				rowValues[DeviceDataIndex] = savedTest.DeviceName;
				object[] values = rowValues;
				rows.Add(values);
			}
			OKbutton.Enabled = patientDataGrid.RowCount > 0;
		}

		protected void labelDataDir_Click(object sender, EventArgs e)
		{
			string dataDir = _pathDir;
			FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			if (!Directory.Exists(dataDir))
			{
				try
				{
					Directory.CreateDirectory(dataDir);
				}
				catch (Exception message)
				{
					_log.Error(message);
					dataDir = BSPAppSettings.DEFAULT_DATA_DIR;
					Directory.CreateDirectory(dataDir);
				}
			}
			folderBrowserDialog.SelectedPath = dataDir;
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
			System.Windows.Forms.DataGridViewCellStyle headerCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle defaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle rowHeaderCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			this.patientDataGrid = new GUIUtils.BSPDataGridView();
			this.DataCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.IDCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.fNameCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.lNameCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TestFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ECGFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Device = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
			headerCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			headerCellStyle.BackColor = System.Drawing.Color.FromArgb(109, 134, 163);
			headerCellStyle.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold);
			headerCellStyle.ForeColor = System.Drawing.Color.White;
			headerCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			headerCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			headerCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.patientDataGrid.ColumnHeadersDefaultCellStyle = headerCellStyle;
			// Device is appended after the hidden file columns so the existing
			// Cells[4]/Cells[5] (TestFile/ECGFile) indexes stay valid; hidden
			// columns take no space, so it displays right after the name column.
			this.patientDataGrid.Columns.AddRange(this.DataCol, this.IDCol, this.fNameCol, this.lNameCol, this.TestFile, this.ECGFile, this.Device);
			defaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			defaultCellStyle.BackColor = System.Drawing.SystemColors.Window;
			defaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 177);
			defaultCellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
			defaultCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			defaultCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			defaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.patientDataGrid.DefaultCellStyle = defaultCellStyle;
			this.patientDataGrid.EnableHeadersVisualStyles = false;
			this.patientDataGrid.GridColor = System.Drawing.Color.FromArgb(200, 200, 200);
			resources.ApplyResources(this.patientDataGrid, "patientDataGrid");
			this.patientDataGrid.MultiSelect = false;
			this.patientDataGrid.Name = "patientDataGrid";
			rowHeaderCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			rowHeaderCellStyle.BackColor = System.Drawing.Color.Blue;
			rowHeaderCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 177);
			rowHeaderCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
			rowHeaderCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(189, 225, 255);
			rowHeaderCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(189, 225, 255);
			rowHeaderCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.patientDataGrid.RowHeadersDefaultCellStyle = rowHeaderCellStyle;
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
			this.Device.Name = "Device";
			this.Device.ReadOnly = true;
			this.Device.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			this.Device.Width = 80;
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
					DateTime date1 = DateTime.ParseExact(DateUtils.FixDateChars(e.CellValue1.ToString()), DateUtils.FixDateChars(BSPAppSettings.DATE_FORMAT), provider);
					DateTime date2 = DateTime.ParseExact(DateUtils.FixDateChars(e.CellValue2.ToString()), DateUtils.FixDateChars(BSPAppSettings.DATE_FORMAT), provider);
					e.SortResult = date1.CompareTo(date2);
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
