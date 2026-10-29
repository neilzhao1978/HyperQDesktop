using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;
using GUIUtils;
using HyperQAnalysisRest.Properties;
using HyperQAnalysisRest.Settings;
using log4net;

namespace HyperQAnalysisRest.UI.Dialogs
{
	public class SettingsWin : BSPBaseForm
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(SettingsWin));
		private string _razThreshold;
		private string _dateFormat;
		private string _maxQRS;
		private int _numLeads;
		private int _minPosLeads;
		private int _powerLineFilter;
		public DateTime _limitDate;
		public DateTime _startDate;
		private IContainer components;
		protected Panel panelBackButtons;
		protected BSPImageButton OKbutton;
		protected BSPImageButton buttonCancel;
		private Label label12;
		private ToolTip toolTip1;
		private BSPLabel bspLabel3;
		private BSPLabel bspLabel2;
		private TextBox razThreshold;
		private BSPLabel bspLabel1;
		private ComboBox cbMinPosLeads;
		private ComboBox cbDateFormat;
		private BSPLabel bspLabel4;
		private BSPLabel bspLabel5;
		private ComboBox cbPowerLine;
		private TextBox textBox2;
		private BSPLabel bspLabel6;
		protected BSPImageButton DefaultsButton;
		private Panel panel1;

		public string RazThreshold
		{
			get
			{
				return _razThreshold;
			}
			set
			{
				_razThreshold = value;
				razThreshold.Text = _razThreshold;
			}
		}

		public int NumLeads
		{
			get
			{
				return _numLeads;
			}
			set
			{
				_numLeads = value;
				for (int i = 1; i < _numLeads + 1; i++)
				{
					cbMinPosLeads.Items.Add(i.ToString());
				}
			}
		}

		public string MaxQRS
		{
			get
			{
				return _maxQRS;
			}
			set
			{
				_maxQRS = value;
				textBox2.Text = _maxQRS;
			}
		}

		public int PowerLineFilter
		{
			get
			{
				if (_powerLineFilter != 0)
				{
					return 60;
				}
				return 50;
			}
			set
			{
				_powerLineFilter = value;
				cbPowerLine.Items.Add("50 Hz");
				cbPowerLine.Items.Add("60 Hz");
				cbPowerLine.SelectedIndex = PowerLineIndex(_powerLineFilter);
			}
		}

		private int powerLineValue
		{
			get
			{
				if (cbPowerLine.SelectedIndex != 0)
				{
					return 60;
				}
				return 50;
			}
		}

		public string DateFormat
		{
			get
			{
				return _dateFormat;
			}
			set
			{
				_dateFormat = value;
				cbDateFormat.Items.Add("dd/MM/yyyy");
				cbDateFormat.Items.Add("MM/dd/yyyy");
				cbDateFormat.SelectedIndex = ((!(_dateFormat == "dd/MM/yyyy")) ? 1 : 0);
			}
		}

		public int MinPosLeads
		{
			get
			{
				return _minPosLeads;
			}
			set
			{
				_minPosLeads = value;
				cbMinPosLeads.SelectedIndex = _minPosLeads - 1;
			}
		}

		public bool Recalculate { get; private set; }

		public SettingsWin()
		{
			InitializeComponent();
			_limitDate = DateTime.Today.AddDays(1.0);
			Recalculate = false;
			razThreshold.LostFocus += razThreshold_LostFocus;
			LoadResources();
			LayoutDialog();
		}

		private void LayoutDialog()
		{
			DialogLayout layout = new DialogLayout(this);
			// RAZ threshold and the minimum of positive leads are hidden by the designer.
			layout.Field(bspLabel3, razThreshold, bspLabel2, 140);
			layout.Field(bspLabel1, cbMinPosLeads, null, 140);
			layout.Field(bspLabel4, cbDateFormat, null, 140);
			layout.Field(bspLabel5, cbPowerLine, null, 140);
			layout.Field(bspLabel6, textBox2, null, 140);
			layout.LeftButtons(DefaultsButton);
			layout.Buttons(OKbutton, buttonCancel);
			layout.Finish();
		}

		private void LoadResources()
		{
			labelTitle.Text = Texts.Settings;
			bspLabel3.Text = Texts.RAZThreshold;
			bspLabel1.Text = Texts.HyperQMinimumPositiveLeads;
			bspLabel4.Text = Texts.DateFormat;
			bspLabel5.Text = Texts.FilterPowerLine;
			bspLabel6.Text = Texts.MaximumQRS;
			DefaultsButton.Text = Texts.SetDefault;
			OKbutton.Text = Texts.OK;
			buttonCancel.Text = Texts.Cancel;
		}

		private bool validateRazThreashold(out float value)
		{
			return validateFloatBetween(razThreshold.Text, -1f, 50f, out value);
		}

		private bool validateFloatBetween(string value, float from, float to, out float output)
		{
			if (float.TryParse(value, out output))
			{
				if (output > from)
				{
					return output < to;
				}
				return false;
			}
			return false;
		}

		private void razThreshold_LostFocus(object sender, EventArgs e)
		{
			if (!validateRazThreashold(out var _))
			{
				BSPMessageBox.Show(Texts.SettingsRazError, Texts.SettingsErrorTitle, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Error);
				razThreshold.Text = _razThreshold;
				razThreshold.Focus();
			}
		}

		private void SettingsWin_Load(object sender, EventArgs e)
		{
			Init();
		}

		protected void Init()
		{
			if (!base.DesignMode)
			{
				Cursor = Cursors.WaitCursor;
				Cursor = Cursors.Default;
			}
		}

		protected virtual void buttonCancel_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
			Close();
		}

		private void patientDataGrid_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			OKbutton_Click(sender, null);
		}

		private bool validateParams()
		{
			if (!validateRazThreashold(out var _))
			{
				razThreshold.Text = _razThreshold;
				BSPMessageBox.Show(Texts.SettingsRazError, Texts.SettingsErrorTitle, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Error);
				return false;
			}
			return true;
		}

		protected virtual void OKbutton_Click(object sender, EventArgs e)
		{
			if (validateParams())
			{
				base.DialogResult = DialogResult.OK;
				bool settingsChanged = false;
				if (_razThreshold != razThreshold.Text)
				{
					settingsChanged = true;
					_razThreshold = razThreshold.Text;
					BSPAppSettings.UpdateSettingParam(_razThreshold, 1);
				}
				if (_minPosLeads != cbMinPosLeads.SelectedIndex + 1)
				{
					settingsChanged = true;
					_minPosLeads = cbMinPosLeads.SelectedIndex + 1;
					BSPAppSettings.UpdateSettingParam(_minPosLeads.ToString(), 2);
				}
				if (_dateFormat != (string)cbDateFormat.SelectedItem)
				{
					settingsChanged = true;
					_dateFormat = (string)cbDateFormat.SelectedItem;
					BSPAppSettings.UpdateSettingParam(_dateFormat, 3);
				}
				if (_powerLineFilter != powerLineValue)
				{
					settingsChanged = true;
					_powerLineFilter = cbPowerLine.SelectedIndex;
					BSPAppSettings.UpdateSettingParam(PowerLineFilter.ToString(), 4);
					Recalculate = true;
				}
				if (_maxQRS != textBox2.Text)
				{
					settingsChanged = true;
					_maxQRS = textBox2.Text;
					BSPAppSettings.UpdateSettingParam(_maxQRS, 5);
				}
				if (settingsChanged)
				{
					BSPAppSettings.UpdateSettings();
				}
				Close();
			}
		}

		private int PowerLineIndex(int filterValue)
		{
			if (filterValue != 50)
			{
				return 1;
			}
			return 0;
		}

		private void DefaultsButton_Click(object sender, EventArgs e)
		{
			LoadDefaults();
		}

		public void LoadSettingsFromFile()
		{
			NumLeads = BSPAppSettings.NUM_LEADS;
			RazThreshold = BSPAppSettings.HQ_RAZThreshold.ToString();
			MinPosLeads = BSPAppSettings.HQ_MinPosLeads;
			DateFormat = BSPAppSettings.DATE_FORMAT;
			PowerLineFilter = BSPAppSettings.FILTER_Powerline;
			MaxQRS = BSPAppSettings.HQ_MaxQRSROI.ToString();
		}

		public void LoadDefaults()
		{
			razThreshold.Text = 49f.ToString();
			cbMinPosLeads.SelectedIndex = 3;
			cbDateFormat.SelectedItem = "dd/MM/yyyy";
			cbPowerLine.SelectedIndex = PowerLineIndex(50);
			textBox2.Text = 200.ToString();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysisRest.UI.Dialogs.SettingsWin));
			this.panelBackButtons = new System.Windows.Forms.Panel();
			this.OKbutton = new GUIUtils.BSPImageButton();
			this.buttonCancel = new GUIUtils.BSPImageButton();
			this.label12 = new System.Windows.Forms.Label();
			this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.bspLabel3 = new GUIUtils.BSPLabel();
			this.bspLabel2 = new GUIUtils.BSPLabel();
			this.bspLabel1 = new GUIUtils.BSPLabel();
			this.bspLabel4 = new GUIUtils.BSPLabel();
			this.bspLabel5 = new GUIUtils.BSPLabel();
			this.bspLabel6 = new GUIUtils.BSPLabel();
			this.razThreshold = new System.Windows.Forms.TextBox();
			this.cbMinPosLeads = new System.Windows.Forms.ComboBox();
			this.cbDateFormat = new System.Windows.Forms.ComboBox();
			this.cbPowerLine = new System.Windows.Forms.ComboBox();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.DefaultsButton = new GUIUtils.BSPImageButton();
			this.panel1 = new System.Windows.Forms.Panel();
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).BeginInit();
			base.pictureBackground.SuspendLayout();
			this.panelBackButtons.SuspendLayout();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			resources.ApplyResources(base.labelTitle, "labelTitle");
			resources.ApplyResources(base.pictureBackground, "pictureBackground");
			base.buttonClose.FlatAppearance.BorderSize = 0;
			resources.ApplyResources(base.buttonClose, "buttonClose");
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
			this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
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
			this.label12.BackColor = System.Drawing.Color.Transparent;
			resources.ApplyResources(this.label12, "label12");
			this.label12.ForeColor = System.Drawing.Color.FromArgb(62, 101, 129);
			this.label12.Name = "label12";
			this.bspLabel3.AntiAlias = true;
			resources.ApplyResources(this.bspLabel3, "bspLabel3");
			this.bspLabel3.BackColor = System.Drawing.Color.FromArgb(233, 235, 237);
			this.bspLabel3.Cursor = System.Windows.Forms.Cursors.Default;
			this.bspLabel3.ForeColor = System.Drawing.Color.FromArgb(25, 93, 167);
			this.bspLabel3.ImagePosition = (System.Drawing.PointF)resources.GetObject("bspLabel3.ImagePosition");
			this.bspLabel3.Name = "bspLabel3";
			this.toolTip1.SetToolTip(this.bspLabel3, resources.GetString("bspLabel3.ToolTip"));
			this.bspLabel2.AntiAlias = true;
			this.bspLabel2.BackColor = System.Drawing.Color.FromArgb(237, 239, 240);
			this.bspLabel2.Cursor = System.Windows.Forms.Cursors.Default;
			resources.ApplyResources(this.bspLabel2, "bspLabel2");
			this.bspLabel2.ForeColor = System.Drawing.Color.FromArgb(25, 93, 167);
			this.bspLabel2.ImagePosition = (System.Drawing.PointF)resources.GetObject("bspLabel2.ImagePosition");
			this.bspLabel2.Name = "bspLabel2";
			this.toolTip1.SetToolTip(this.bspLabel2, resources.GetString("bspLabel2.ToolTip"));
			this.bspLabel1.AntiAlias = true;
			resources.ApplyResources(this.bspLabel1, "bspLabel1");
			this.bspLabel1.BackColor = System.Drawing.Color.FromArgb(231, 233, 235);
			this.bspLabel1.Cursor = System.Windows.Forms.Cursors.Default;
			this.bspLabel1.ForeColor = System.Drawing.Color.FromArgb(25, 93, 167);
			this.bspLabel1.ImagePosition = (System.Drawing.PointF)resources.GetObject("bspLabel1.ImagePosition");
			this.bspLabel1.Name = "bspLabel1";
			this.toolTip1.SetToolTip(this.bspLabel1, resources.GetString("bspLabel1.ToolTip"));
			this.bspLabel4.AntiAlias = true;
			resources.ApplyResources(this.bspLabel4, "bspLabel4");
			this.bspLabel4.BackColor = System.Drawing.Color.FromArgb(227, 230, 232);
			this.bspLabel4.Cursor = System.Windows.Forms.Cursors.Default;
			this.bspLabel4.ForeColor = System.Drawing.Color.FromArgb(25, 93, 167);
			this.bspLabel4.ImagePosition = (System.Drawing.PointF)resources.GetObject("bspLabel4.ImagePosition");
			this.bspLabel4.Name = "bspLabel4";
			this.toolTip1.SetToolTip(this.bspLabel4, resources.GetString("bspLabel4.ToolTip"));
			this.bspLabel5.AntiAlias = true;
			resources.ApplyResources(this.bspLabel5, "bspLabel5");
			this.bspLabel5.BackColor = System.Drawing.Color.FromArgb(224, 227, 229);
			this.bspLabel5.Cursor = System.Windows.Forms.Cursors.Default;
			this.bspLabel5.ForeColor = System.Drawing.Color.FromArgb(25, 93, 167);
			this.bspLabel5.ImagePosition = (System.Drawing.PointF)resources.GetObject("bspLabel5.ImagePosition");
			this.bspLabel5.Name = "bspLabel5";
			this.toolTip1.SetToolTip(this.bspLabel5, resources.GetString("bspLabel5.ToolTip"));
			this.bspLabel6.AntiAlias = true;
			resources.ApplyResources(this.bspLabel6, "bspLabel6");
			this.bspLabel6.BackColor = System.Drawing.Color.FromArgb(222, 225, 228);
			this.bspLabel6.Cursor = System.Windows.Forms.Cursors.Default;
			this.bspLabel6.ForeColor = System.Drawing.Color.FromArgb(25, 93, 167);
			this.bspLabel6.ImagePosition = (System.Drawing.PointF)resources.GetObject("bspLabel6.ImagePosition");
			this.bspLabel6.Name = "bspLabel6";
			this.toolTip1.SetToolTip(this.bspLabel6, resources.GetString("bspLabel6.ToolTip"));
			resources.ApplyResources(this.razThreshold, "razThreshold");
			this.razThreshold.Name = "razThreshold";
			this.cbMinPosLeads.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbMinPosLeads.FormattingEnabled = true;
			resources.ApplyResources(this.cbMinPosLeads, "cbMinPosLeads");
			this.cbMinPosLeads.Name = "cbMinPosLeads";
			this.cbDateFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbDateFormat.FormattingEnabled = true;
			resources.ApplyResources(this.cbDateFormat, "cbDateFormat");
			this.cbDateFormat.Name = "cbDateFormat";
			this.cbPowerLine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbPowerLine.FormattingEnabled = true;
			resources.ApplyResources(this.cbPowerLine, "cbPowerLine");
			this.cbPowerLine.Name = "cbPowerLine";
			resources.ApplyResources(this.textBox2, "textBox2");
			this.textBox2.Name = "textBox2";
			resources.ApplyResources(this.DefaultsButton, "DefaultsButton");
			this.DefaultsButton.BackColor = System.Drawing.Color.Transparent;
			this.DefaultsButton.BackgroundImage = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel;
			this.DefaultsButton.Down = false;
			this.DefaultsButton.FlatAppearance.BorderSize = 0;
			this.DefaultsButton.FontColorInactive = System.Drawing.Color.FromArgb(80, 80, 80);
			this.DefaultsButton.FontColorMouseOver = System.Drawing.Color.FromArgb(20, 80, 120);
			this.DefaultsButton.FontColorNormal = System.Drawing.Color.FromArgb(40, 100, 140);
			this.DefaultsButton.FontColorPressed = System.Drawing.Color.FromArgb(17, 186, 255);
			this.DefaultsButton.ForeColor = System.Drawing.Color.FromArgb(40, 100, 140);
			this.DefaultsButton.IconInactive = null;
			this.DefaultsButton.IconMouseOver = null;
			this.DefaultsButton.IconNormal = null;
			this.DefaultsButton.IconPressed = null;
			this.DefaultsButton.ImageInactive = null;
			this.DefaultsButton.ImageMouseOver = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel_MO;
			this.DefaultsButton.ImageNormal = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel;
			this.DefaultsButton.ImagePressed = HyperQAnalysisRest.Properties.Resources._902_btn_opencancel_P;
			this.DefaultsButton.Name = "DefaultsButton";
			this.DefaultsButton.OffsetPressedContent = true;
			this.DefaultsButton.PressedDisable = 0;
			this.DefaultsButton.Shape = GUIUtils.BtnShape.Rectangle;
			this.DefaultsButton.StretchImage = false;
			this.DefaultsButton.TabStop = false;
			this.DefaultsButton.UseVisualStyleBackColor = false;
			this.DefaultsButton.Click += new System.EventHandler(DefaultsButton_Click);
			this.panel1.BackColor = System.Drawing.Color.FromArgb(223, 225, 228);
			this.panel1.Controls.Add(this.DefaultsButton);
			resources.ApplyResources(this.panel1, "panel1");
			this.panel1.Name = "panel1";
			base.AcceptButton = this.OKbutton;
			resources.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(255, 255, 254);
			base.CancelButton = this.buttonCancel;
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.textBox2);
			base.Controls.Add(this.bspLabel6);
			base.Controls.Add(this.bspLabel5);
			base.Controls.Add(this.cbPowerLine);
			base.Controls.Add(this.bspLabel4);
			base.Controls.Add(this.cbDateFormat);
			base.Controls.Add(this.cbMinPosLeads);
			base.Controls.Add(this.bspLabel1);
			base.Controls.Add(this.razThreshold);
			base.Controls.Add(this.bspLabel2);
			base.Controls.Add(this.bspLabel3);
			base.Controls.Add(this.panelBackButtons);
			base.Controls.Add(this.label12);
			base.Name = "SettingsWin";
			base.ShowInTaskbar = false;
			base.Transparent = true;
			base.Load += new System.EventHandler(SettingsWin_Load);
			base.Controls.SetChildIndex(this.label12, 0);
			base.Controls.SetChildIndex(base.pictureBackground, 0);
			base.Controls.SetChildIndex(this.panelBackButtons, 0);
			base.Controls.SetChildIndex(this.bspLabel3, 0);
			base.Controls.SetChildIndex(this.bspLabel2, 0);
			base.Controls.SetChildIndex(this.razThreshold, 0);
			base.Controls.SetChildIndex(this.bspLabel1, 0);
			base.Controls.SetChildIndex(this.cbMinPosLeads, 0);
			base.Controls.SetChildIndex(this.cbDateFormat, 0);
			base.Controls.SetChildIndex(this.bspLabel4, 0);
			base.Controls.SetChildIndex(this.cbPowerLine, 0);
			base.Controls.SetChildIndex(this.bspLabel5, 0);
			base.Controls.SetChildIndex(this.bspLabel6, 0);
			base.Controls.SetChildIndex(this.textBox2, 0);
			base.Controls.SetChildIndex(this.panel1, 0);
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).EndInit();
			base.pictureBackground.ResumeLayout(false);
			base.pictureBackground.PerformLayout();
			this.panelBackButtons.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
