using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using BSPResources;
using GUIUtils;
using HyperQAnalysis.Properties;
using HyperQAnalysis.Settings;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis.UI.Dialogs
{
	public class TestHistSelectWin : BSPBaseForm
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(TestHistSelectWin));
		private List<StressTestHistory> _stressTestHistorys;
		private int _selTestIndex;
		public DateTime _limitDate;
		public DateTime _startDate;
		private IContainer components;
		protected BSPDataGridView patientDataGrid;
		protected Panel panelBackButtons;
		protected BSPImageButton OKbutton;
		protected BSPImageButton buttonCancel;
		private DataGridViewTextBoxColumn AnalysisDate;
		private DataGridViewTextBoxColumn AbsReduction;
		private DataGridViewTextBoxColumn RelReduction;
		private DataGridViewTextBoxColumn MaxQRS;
		private DataGridViewTextBoxColumn MinPosLeads;
		private DataGridViewTextBoxColumn MinValidLeads;
		private DataGridViewTextBoxColumn OnSet;
		private DataGridViewTextBoxColumn OffSet;
		private DataGridViewTextBoxColumn Filter;

		public List<StressTestHistory> StressTestHistorys
		{
			get
			{
				return _stressTestHistorys;
			}
			set
			{
				if (value != null && value.Count > 1)
				{
					value = value.OrderByDescending((StressTestHistory v) => v.Created).ToList();
				}
				_stressTestHistorys = value;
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
			layout.Finish(new Size(860, 460));
		}

		private void LoadResources()
		{
			labelTitle.Text = Texts.TestHistory;
			patientDataGrid.Columns[0].HeaderText = Texts.AnalysisDate;
			patientDataGrid.Columns[1].HeaderText = Texts.AbsReduction;
			patientDataGrid.Columns[2].HeaderText = Texts.RelReduction;
			patientDataGrid.Columns[3].HeaderText = Texts.MaxQRS;
			patientDataGrid.Columns[4].HeaderText = Texts.MinPosLeads;
			patientDataGrid.Columns[5].HeaderText = Texts.MinValidLeads;
			patientDataGrid.Columns[6].HeaderText = Texts.Onset;
			patientDataGrid.Columns[7].HeaderText = Texts.Offset;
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
			int rowIndex = 0;
			foreach (DataGridViewRow row in (IEnumerable)rows)
			{
				if (row.Selected)
				{
					row.Selected = false;
				}
				rowIndex++;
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
				DateTime selectedDate = DateTime.ParseExact(patientDataGrid.SelectedRows[0].Cells[0].Value.ToString(), BSPAppSettings.SHORT_DATE_FORMAT + " HH:mm:ss", CultureInfo.InvariantCulture);
				int index = 0;
				for (int i = 0; i < _stressTestHistorys.Count; i++)
				{
					if (_stressTestHistorys[i].Created == selectedDate)
					{
						if (_stressTestHistorys[i].RelReduction == -1)
						{
							_stressTestHistorys[i] = BSPAppSettings.GetCurrHistorySetting(_stressTestHistorys[i].Index);
						}
						_selTestIndex = i;
						break;
					}
					index++;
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
			int currentIndex = -1;
			string[] cellValues = new string[9];
			for (int i = 0; i < _stressTestHistorys.Count; i++)
			{
				cellValues[0] = _stressTestHistorys[i].Created.ToString(BSPAppSettings.SHORT_DATE_FORMAT + " HH:mm:ss", CultureInfo.InvariantCulture);
				cellValues[1] = ((_stressTestHistorys[i].AbsReduction != -1f) ? _stressTestHistorys[i].AbsReduction.ToString() : "NA");
				cellValues[2] = ((_stressTestHistorys[i].RelReduction != -1) ? _stressTestHistorys[i].RelReduction.ToString() : "NA");
				cellValues[3] = ((_stressTestHistorys[i].MaxQRS != -1) ? _stressTestHistorys[i].MaxQRS.ToString() : "NA");
				cellValues[4] = ((_stressTestHistorys[i].MinPosLeads != -1) ? _stressTestHistorys[i].MinPosLeads.ToString() : "NA");
				cellValues[5] = ((_stressTestHistorys[i].MinValidLeads != -1) ? _stressTestHistorys[i].MinValidLeads.ToString() : "NA");
				cellValues[6] = ((_stressTestHistorys[i].OnSet != -1) ? _stressTestHistorys[i].OnSet.ToString() : "NA");
				cellValues[7] = ((_stressTestHistorys[i].OffSet != -1) ? _stressTestHistorys[i].OffSet.ToString() : "NA");
				cellValues[8] = ((_stressTestHistorys[i].PowerLineFilter != -1) ? (_stressTestHistorys[i].PowerLineFilter + " Hz") : "NA");
				object[] values = cellValues;
				rows.Add(values);
				if (_stressTestHistorys[i].Index == 0)
				{
					currentIndex = i;
				}
			}
			return currentIndex;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysis.UI.Dialogs.TestHistSelectWin));
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
			this.patientDataGrid = new GUIUtils.BSPDataGridView();
			this.panelBackButtons = new System.Windows.Forms.Panel();
			this.OKbutton = new GUIUtils.BSPImageButton();
			this.buttonCancel = new GUIUtils.BSPImageButton();
			this.AnalysisDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.AbsReduction = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.RelReduction = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.MaxQRS = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.MinPosLeads = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.MinValidLeads = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.OnSet = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.OffSet = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Filter = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
			dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(109, 134, 163);
			dataGridViewCellStyle.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle.ForeColor = System.Drawing.Color.White;
			dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.patientDataGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.patientDataGrid.Columns.AddRange(this.AnalysisDate, this.AbsReduction, this.RelReduction, this.MaxQRS, this.MinPosLeads, this.MinValidLeads, this.OnSet, this.OffSet, this.Filter);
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
			resources.ApplyResources(this.AnalysisDate, "AnalysisDate");
			this.AnalysisDate.Name = "AnalysisDate";
			this.AnalysisDate.ReadOnly = true;
			resources.ApplyResources(this.AbsReduction, "AbsReduction");
			this.AbsReduction.Name = "AbsReduction";
			this.AbsReduction.ReadOnly = true;
			resources.ApplyResources(this.RelReduction, "RelReduction");
			this.RelReduction.Name = "RelReduction";
			this.RelReduction.ReadOnly = true;
			resources.ApplyResources(this.MaxQRS, "MaxQRS");
			this.MaxQRS.Name = "MaxQRS";
			this.MaxQRS.ReadOnly = true;
			resources.ApplyResources(this.MinPosLeads, "MinPosLeads");
			this.MinPosLeads.Name = "MinPosLeads";
			resources.ApplyResources(this.MinValidLeads, "MinValidLeads");
			this.MinValidLeads.Name = "MinValidLeads";
			resources.ApplyResources(this.OnSet, "OnSet");
			this.OnSet.Name = "OnSet";
			resources.ApplyResources(this.OffSet, "OffSet");
			this.OffSet.Name = "OffSet";
			resources.ApplyResources(this.Filter, "Filter");
			this.Filter.Name = "Filter";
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
					DateTime date1 = DateTime.ParseExact(e.CellValue1.ToString(), BSPAppSettings.SHORT_DATE_FORMAT, provider);
					DateTime date2 = DateTime.ParseExact(e.CellValue2.ToString(), BSPAppSettings.SHORT_DATE_FORMAT, provider);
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
