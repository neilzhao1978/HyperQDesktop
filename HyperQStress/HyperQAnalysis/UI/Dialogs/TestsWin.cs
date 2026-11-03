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
using HyperQAnalysis.Properties;
using HyperQAnalysis.Settings;
using HyperQAnalysis.Utils;
using log4net;

namespace HyperQAnalysis.UI.Dialogs
{
	public class TestsWin : BSPBaseForm
	{
		protected const int ECGFileDataIndex = 6;
		protected const int DeviceDataIndex = 5;
		protected const int TestFileDataIndex = 4;
		private static readonly ILog _log = LogManager.GetLogger(typeof(TestsWin));
		public DateTime _limitDate;
		public DateTime _startDate;
		private string currentDirectory;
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
		private DataGridViewTextBoxColumn Device;
		private DataGridViewTextBoxColumn ECGFile;
		private DataGridViewTextBoxColumn DataFile;
		protected Label labelECGFileMessage;
		private ContextMenuStrip contextMenuNew;
		private ToolStripMenuItem attachECGFile;
		private ContextMenuStrip contextMenuEdit;
		private ToolStripMenuItem changeFile;
		private OpenFileDialog selectECGFile;
		protected string SelectedFilename => selectECGFile.FileName;

		public TestsWin()
		{
			InitializeComponent();
			pictureBackground.Controls.Add(patientDataGrid);
			patientDataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			patientDataGrid.CellFormatting += patientDataGrid_CellFormatting;
			_limitDate = DateTime.Today.AddDays(1.0);
			currentDirectory = BSPAppSettings.GetCurrentFilesDirectory();
			labelPathDir.Text = currentDirectory;
			labelPathDir.TruncateText();
			LoadResources();
			if (GetType() == typeof(TestsWin))
			{
				LayoutDialog(null);
			}
		}

		// A derived list calls it once its own controls exist; above adds what goes over the
		// list (a search line), open its own open button.
		protected void LayoutDialog(Action<DialogLayout> above, Button open = null)
		{
			DialogLayout layout = new DialogLayout(this, resizable: true);
			above?.Invoke(layout);
			patientDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			layout.Row(patientDataGrid, fill: true);
			layout.Text(labelECGFileMessage, SystemColors.GrayText);
			DataFolderLink(layout, labelLocation, labelPathDir, labelDataDir);
			if (open != null)
			{
				layout.Buttons(open, OKbutton, buttonCancel);
			}
			else
			{
				layout.Buttons(OKbutton, buttonCancel);
			}
			layout.Finish(new Size(760, 520));
		}

		// 文件位置 <folder> 更改…, on the left of the button bar.
		internal static void DataFolderLink(DialogLayout layout, Label caption, Label path, Label change)
		{
			layout.LeftButtons(caption, path, change);
			caption.Margin = new Padding(0, 6, 6, 0);
			path.MaximumSize = new Size(320, layout.Font.Height + 2);
			path.AutoEllipsis = true;
			path.Margin = new Padding(0, 6, 8, 0);
			change.ForeColor = SystemColors.HotTrack;
			change.Font = new Font(layout.Font, FontStyle.Underline);
			change.Cursor = Cursors.Hand;
		}

		private void LoadResources()
		{
			labelTitle.Text = Texts.OpenTest;
			attachECGFile.Text = Texts.ChangeECGFile;
		}

		// The 设备 column always reads "BSP", like the patient panel's 设备 row. Only the
		// displayed text is replaced: Cells[DeviceDataIndex].Value keeps the vendor name the
		// index carries, which ShowContextMenu and TestsSelectWin.OKbutton_Click parse back
		// into a DeviceType to decide how the recording is opened.
		private void patientDataGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (e.ColumnIndex == DeviceDataIndex && e.Value != null && e.Value.ToString().Length > 0)
			{
				e.Value = HyperQWin.DISPLAYED_DEVICE_NAME;
				e.FormattingApplied = true;
			}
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
				DataGridViewColumn dataGridViewColumn = null;
				if (sortedColumnId > 0)
				{
					dataGridViewColumn = patientDataGrid.Columns[sortedColumnId];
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
			selectECGFile.InitialDirectory = currentDirectory;
			OrderedDictionary savedTests = StoreTests.SavedTestsList(currentDirectory);
			IEnumerator enumerator = savedTests.Values.GetEnumerator();
			while (enumerator.MoveNext())
			{
				TestFilesInfo testFiles = (TestFilesInfo)enumerator.Current;
				string[] cellValues = new string[8];
				cellValues[0] = testFiles.Date.ToString(BSPAppSettings.SHORT_DATE_FORMAT, CultureInfo.InvariantCulture);
				cellValues[1] = testFiles.Id;
				cellValues[2] = testFiles.LastName;
				cellValues[3] = testFiles.FirstName;
				cellValues[TestFileDataIndex] = testFiles.PatientFilename;
				cellValues[DeviceDataIndex] = testFiles.DeviceType.ToString();
				cellValues[ECGFileDataIndex] = testFiles.DataFilename;
				cellValues[7] = "";
				object[] values = cellValues;
				rows.Add(values);
			}
			OKbutton.Enabled = patientDataGrid.RowCount > 0;
		}

		protected void labelDataDir_Click(object sender, EventArgs e)
		{
			string dEFAULT_DATA_DIR = currentDirectory;
			FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			if (!Directory.Exists(dEFAULT_DATA_DIR))
			{
				try
				{
					Directory.CreateDirectory(dEFAULT_DATA_DIR);
				}
				catch (Exception message)
				{
					_log.Error(message);
					dEFAULT_DATA_DIR = BSPAppSettings.DEFAULT_DATA_DIR;
					Directory.CreateDirectory(dEFAULT_DATA_DIR);
				}
			}
			folderBrowserDialog.SelectedPath = dEFAULT_DATA_DIR;
			if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
			{
				string selectedPath = folderBrowserDialog.SelectedPath;
				currentDirectory = selectedPath;
				labelPathDir.Text = currentDirectory;
				labelPathDir.TruncateText();
				BSPAppSettings.UpdateSettingParam(currentDirectory, 0);
			}
			Init();
		}

		private void patientDataGrid_MouseClick(object sender, MouseEventArgs e)
		{
		}

		protected void ShowContextMenu(int rowIndex, Point position)
		{
			DataGridViewCellCollection cells = patientDataGrid.Rows[rowIndex].Cells;
			DeviceType deviceTypeFromString = Devices.GetDeviceTypeFromString(cells[5].Value.ToString());
			if (deviceTypeFromString == DeviceType.GE || deviceTypeFromString == DeviceType.Norav)
			{
				if (string.IsNullOrEmpty(cells[6].Value.ToString()))
				{
					contextMenuNew.Show(patientDataGrid, position);
				}
				else
				{
					contextMenuEdit.Show(patientDataGrid, position);
				}
			}
		}

		private void attachECGFile_Click(object sender, EventArgs e)
		{
			SelectECGFile();
		}

		protected bool SelectECGFile()
		{
			bool confirmed = selectECGFile.ShowDialog() == DialogResult.OK;
			if (confirmed)
			{
				IEnumerator enumerator = patientDataGrid.SelectedRows.GetEnumerator();
				if (enumerator.MoveNext())
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)enumerator.Current;
					if ((string)dataGridViewRow.Cells[6].Value != SelectedFilename)
					{
						string testFile = (string)dataGridViewRow.Cells[4].Value;
						string path = Path.Combine(Path.GetDirectoryName(testFile), StoreTests.GetFileName(testFile));
						if (File.Exists(path))
						{
							try
							{
								File.Delete(path);
							}
							catch
							{
							}
						}
					}
					// The attachment holds for as long as this list is open. There is no
					// longer a Patients.csv to record it in, and the vendor meta file is not
					// ours to rewrite, so reopening the list asks for the file again.
					dataGridViewRow.Cells[ECGFileDataIndex].Value = SelectedFilename;
				}
			}
			return confirmed;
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
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysis.UI.Dialogs.TestsWin));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
			this.patientDataGrid = new GUIUtils.BSPDataGridView();
			this.DataCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.IDCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.fNameCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.lNameCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TestFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Device = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ECGFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DataFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.panelBackButtons = new System.Windows.Forms.Panel();
			this.OKbutton = new GUIUtils.BSPImageButton();
			this.buttonCancel = new GUIUtils.BSPImageButton();
			this.labelLocation = new System.Windows.Forms.Label();
			this.labelPathDir = new System.Windows.Forms.Label();
			this.labelDataDir = new System.Windows.Forms.Label();
			this.labelECGFileMessage = new System.Windows.Forms.Label();
			this.contextMenuNew = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.attachECGFile = new System.Windows.Forms.ToolStripMenuItem();
			this.contextMenuEdit = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.changeFile = new System.Windows.Forms.ToolStripMenuItem();
			this.selectECGFile = new System.Windows.Forms.OpenFileDialog();
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).BeginInit();
			base.pictureBackground.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.patientDataGrid).BeginInit();
			this.panelBackButtons.SuspendLayout();
			this.contextMenuNew.SuspendLayout();
			this.contextMenuEdit.SuspendLayout();
			base.SuspendLayout();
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
			this.patientDataGrid.Columns.AddRange(this.DataCol, this.IDCol, this.fNameCol, this.lNameCol, this.TestFile, this.Device, this.ECGFile, this.DataFile);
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
			this.patientDataGrid.MouseClick += new System.Windows.Forms.MouseEventHandler(patientDataGrid_MouseClick);
			this.patientDataGrid.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(patientDataGrid_MouseDoubleClick);
			dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			this.DataCol.DefaultCellStyle = dataGridViewCellStyle4;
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
			resources.ApplyResources(this.lNameCol, "lNameCol");
			this.lNameCol.Name = "lNameCol";
			this.lNameCol.ReadOnly = true;
			this.lNameCol.Resizable = System.Windows.Forms.DataGridViewTriState.False;
			resources.ApplyResources(this.TestFile, "TestFile");
			this.TestFile.Name = "TestFile";
			resources.ApplyResources(this.Device, "Device");
			this.Device.Name = "Device";
			resources.ApplyResources(this.ECGFile, "ECGFile");
			this.ECGFile.Name = "ECGFile";
			dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			this.DataFile.DefaultCellStyle = dataGridViewCellStyle5;
			resources.ApplyResources(this.DataFile, "DataFile");
			this.DataFile.Name = "DataFile";
			resources.ApplyResources(this.panelBackButtons, "panelBackButtons");
			this.panelBackButtons.Controls.Add(this.OKbutton);
			this.panelBackButtons.Controls.Add(this.buttonCancel);
			this.panelBackButtons.Name = "panelBackButtons";
			resources.ApplyResources(this.OKbutton, "OKbutton");
			this.OKbutton.BackColor = System.Drawing.Color.Transparent;
			this.OKbutton.BackgroundImage = HyperQAnalysis.Properties.Resources._902_btn_opencancel;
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
			this.OKbutton.ImageInactive = null;
			this.OKbutton.ImageMouseOver = HyperQAnalysis.Properties.Resources._902_btn_opencancel_MO;
			this.OKbutton.ImageNormal = HyperQAnalysis.Properties.Resources._902_btn_opencancel;
			this.OKbutton.ImagePressed = HyperQAnalysis.Properties.Resources._902_btn_opencancel_P;
			this.OKbutton.Name = "OKbutton";
			this.OKbutton.OffsetPressedContent = true;
			this.OKbutton.PressedDisable = 0;
			this.OKbutton.Shape = GUIUtils.BtnShape.Rectangle;
			this.OKbutton.StretchImage = false;
			this.OKbutton.UseVisualStyleBackColor = false;
			this.OKbutton.Click += new System.EventHandler(OKbutton_Click);
			this.buttonCancel.BackColor = System.Drawing.Color.Transparent;
			this.buttonCancel.BackgroundImage = HyperQAnalysis.Properties.Resources._902_btn_opencancel;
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
			this.buttonCancel.ImageInactive = null;
			this.buttonCancel.ImageMouseOver = HyperQAnalysis.Properties.Resources._902_btn_opencancel_MO;
			this.buttonCancel.ImageNormal = HyperQAnalysis.Properties.Resources._902_btn_opencancel;
			this.buttonCancel.ImagePressed = HyperQAnalysis.Properties.Resources._902_btn_opencancel_P;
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
			resources.ApplyResources(this.labelECGFileMessage, "labelECGFileMessage");
			this.labelECGFileMessage.BackColor = System.Drawing.Color.Transparent;
			this.labelECGFileMessage.Name = "labelECGFileMessage";
			this.contextMenuNew.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.attachECGFile });
			this.contextMenuNew.Name = "contextMenuNew";
			resources.ApplyResources(this.contextMenuNew, "contextMenuNew");
			this.attachECGFile.Name = "attachECGFile";
			resources.ApplyResources(this.attachECGFile, "attachECGFile");
			this.attachECGFile.Click += new System.EventHandler(attachECGFile_Click);
			this.contextMenuEdit.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.changeFile });
			this.contextMenuEdit.Name = "contextMenuNew";
			resources.ApplyResources(this.contextMenuEdit, "contextMenuEdit");
			this.changeFile.Name = "changeFile";
			resources.ApplyResources(this.changeFile, "changeFile");
			this.changeFile.Click += new System.EventHandler(attachECGFile_Click);
			resources.ApplyResources(this.selectECGFile, "selectECGFile");
			resources.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(255, 255, 254);
			base.Controls.Add(this.labelECGFileMessage);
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
			base.Controls.SetChildIndex(this.labelECGFileMessage, 0);
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).EndInit();
			base.pictureBackground.ResumeLayout(false);
			base.pictureBackground.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.patientDataGrid).EndInit();
			this.panelBackButtons.ResumeLayout(false);
			this.contextMenuNew.ResumeLayout(false);
			this.contextMenuEdit.ResumeLayout(false);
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
					DateTime date1 = DateTime.ParseExact(DateUtils.FixDateChars(e.CellValue1.ToString()), DateUtils.FixDateChars(BSPAppSettings.SHORT_DATE_FORMAT), provider);
					DateTime date2 = DateTime.ParseExact(DateUtils.FixDateChars(e.CellValue2.ToString()), DateUtils.FixDateChars(BSPAppSettings.SHORT_DATE_FORMAT), provider);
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
