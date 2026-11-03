using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using BSPResources;
using GUIUtils;
using HyperQAnalysisRest.Properties;
using HyperQAnalysisRest.Settings;
using log4net;
using Persistence.DataObj;

namespace HyperQAnalysisRest.UI.Dialogs
{
	public class TestHistSelectWin : BSPBaseForm
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(TestHistSelectWin));
		private List<RestTestHistory> _restTestHistorys;
		private int _selTestIndex;
		public DateTime _limitDate;
		public DateTime _startDate;
		private IContainer components;
		protected BSPDataGridView patientDataGrid;
		protected Panel panelBackButtons;
		protected BSPImageButton OKbutton;
		protected BSPImageButton buttonCancel;
		private DataGridViewTextBoxColumn TestDate;
		private DataGridViewTextBoxColumn RazThreshold;
		private DataGridViewTextBoxColumn minPosLeads;
		private DataGridViewTextBoxColumn QRSDuration;

		public List<RestTestHistory> RestTestHistorys
		{
			get
			{
				return _restTestHistorys;
			}
			set
			{
				_restTestHistorys = value;
			}
		}

		public int SelTestIndex
		{
			get
			{
				return _selTestIndex;
			}
			set
			{
				_selTestIndex = value;
			}
		}

		public TestHistSelectWin()
		{
			InitializeComponent();
			pictureBackground.Controls.Add(patientDataGrid);
			patientDataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			_limitDate = DateTime.Today.AddDays(1.0);
			LoadResources();
			LayoutDialog();
		}

		private void LayoutDialog()
		{
			DialogLayout layout = new DialogLayout(this, resizable: true);
			patientDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			layout.Row(patientDataGrid, fill: true);
			layout.Buttons(OKbutton, buttonCancel);
			layout.Finish(new Size(720, 460));
		}

		private void LoadResources()
		{
			labelTitle.Text = Texts.TestHistory;
			patientDataGrid.Columns[0].HeaderText = Texts.AnalysisDate;
			patientDataGrid.Columns[1].HeaderText = Texts.RAZThreshold.Replace(":", "");
			patientDataGrid.Columns[2].HeaderText = Texts.MinPosLeads;
			patientDataGrid.Columns[3].HeaderText = Texts.MaxQRS;
			buttonCancel.Text = Texts.Cancel;
			OKbutton.Text = Texts.OK;
		}

		private void TestHistSelectWin_Load(object sender, EventArgs e)
		{
			Init();
		}

		protected void Init()
		{
			if (base.DesignMode)
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			DataGridViewRowCollection rows = patientDataGrid.Rows;
			rows?.Clear();
			FillTestsList(rows);
			int rowCount = 0;
			foreach (DataGridViewRow row in (IEnumerable)rows)
			{
				if (row.Selected)
				{
					row.Selected = false;
				}
				rowCount++;
			}
			if (rows.Count > 0)
			{
				rows[0].DefaultCellStyle.ForeColor = Color.Red;
			}
			Cursor = Cursors.Default;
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
			base.DialogResult = DialogResult.OK;
			try
			{
				DateTime selectedDate = DateTime.ParseExact(patientDataGrid.SelectedRows[0].Cells[0].Value.ToString(), BSPAppSettings.DATE_FORMAT + " HH:mm:ss", CultureInfo.InvariantCulture);
				for (int i = 0; i < _restTestHistorys.Count; i++)
				{
					if (_restTestHistorys[i].Created == selectedDate)
					{
						if (_restTestHistorys[i].MaxQRS == -1)
						{
							_restTestHistorys[i] = BSPAppSettings.GetCurrHistorySetting(_restTestHistorys[i].Index);
						}
						_selTestIndex = i;
						break;
					}
				}
			}
			catch
			{
				_selTestIndex = -1;
			}
			Close();
		}

		protected int FillTestsList(DataGridViewRowCollection rows)
		{
			int currentTestIndex = -1;
			string[] cellValues = new string[5];
			for (int i = 0; i < _restTestHistorys.Count; i++)
			{
				cellValues[0] = _restTestHistorys[i].Created.ToString(BSPAppSettings.DATE_FORMAT + " HH:mm:ss", CultureInfo.InvariantCulture);
				cellValues[1] = ((_restTestHistorys[i].RazThreshold != -1f) ? _restTestHistorys[i].RazThreshold.ToString() : "NA");
				cellValues[2] = ((_restTestHistorys[i].MinPositiveLeads != -1) ? _restTestHistorys[i].MinPositiveLeads.ToString() : "NA");
				cellValues[3] = ((_restTestHistorys[i].MaxQRS != -1) ? _restTestHistorys[i].MaxQRS.ToString() : "NA");
				cellValues[4] = ((_restTestHistorys[i].PowerLine != -1) ? _restTestHistorys[i].PowerLine.ToString() : "NA");
				object[] rowValues = cellValues;
				rows.Add(rowValues);
				if (_restTestHistorys[i].Index == 0)
				{
					currentTestIndex = i;
				}
			}
			return currentTestIndex;
		}

		private void labelTitle_Click(object sender, EventArgs e)
		{
		}

		private void patientDataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			_ = 0;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysisRest.UI.Dialogs.TestHistSelectWin));
			System.Windows.Forms.DataGridViewCellStyle headerCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle defaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle rowHeaderCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			this.patientDataGrid = new GUIUtils.BSPDataGridView();
			this.panelBackButtons = new System.Windows.Forms.Panel();
			this.OKbutton = new GUIUtils.BSPImageButton();
			this.buttonCancel = new GUIUtils.BSPImageButton();
			this.TestDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.RazThreshold = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.minPosLeads = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.QRSDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).BeginInit();
			base.pictureBackground.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.patientDataGrid).BeginInit();
			this.panelBackButtons.SuspendLayout();
			base.SuspendLayout();
			resources.ApplyResources(base.labelTitle, "labelTitle");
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
			this.patientDataGrid.Columns.AddRange(this.TestDate, this.RazThreshold, this.minPosLeads, this.QRSDuration);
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
			resources.ApplyResources(this.TestDate, "TestDate");
			this.TestDate.Name = "TestDate";
			this.TestDate.ReadOnly = true;
			resources.ApplyResources(this.RazThreshold, "RazThreshold");
			this.RazThreshold.Name = "RazThreshold";
			this.RazThreshold.ReadOnly = true;
			resources.ApplyResources(this.minPosLeads, "minPosLeads");
			this.minPosLeads.Name = "minPosLeads";
			this.minPosLeads.ReadOnly = true;
			resources.ApplyResources(this.QRSDuration, "QRSDuration");
			this.QRSDuration.Name = "QRSDuration";
			this.QRSDuration.ReadOnly = true;
			resources.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(255, 255, 254);
			base.Controls.Add(this.panelBackButtons);
			base.Controls.Add(this.patientDataGrid);
			base.Name = "TestHistSelectWin";
			base.ShowInTaskbar = false;
			base.Transparent = true;
			base.Load += new System.EventHandler(TestHistSelectWin_Load);
			base.Controls.SetChildIndex(base.pictureBackground, 0);
			base.Controls.SetChildIndex(this.patientDataGrid, 0);
			base.Controls.SetChildIndex(this.panelBackButtons, 0);
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).EndInit();
			base.pictureBackground.ResumeLayout(false);
			base.pictureBackground.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.patientDataGrid).EndInit();
			this.panelBackButtons.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		private void patientDataGrid_SortCompare(object sender, DataGridViewSortCompareEventArgs e)
		{
			if (e.Column.DisplayIndex == 0)
			{
				try
				{
					CultureInfo provider = new CultureInfo("en-GB", useUserOverride: false);
					DateTime date1 = DateTime.ParseExact(e.CellValue1.ToString(), BSPAppSettings.DATE_FORMAT, provider);
					DateTime date2 = DateTime.ParseExact(e.CellValue2.ToString(), BSPAppSettings.DATE_FORMAT, provider);
					e.SortResult = date1.CompareTo(date2);
				}
				catch (Exception ex)
				{
					_log.Error(ex);
					e.SortResult = 0;
				}
				e.Handled = true;
			}
		}
	}
}
