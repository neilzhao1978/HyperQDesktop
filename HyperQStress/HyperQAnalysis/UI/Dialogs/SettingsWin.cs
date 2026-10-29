using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GUIUtils;
using HyperQAnalysis.Settings;
using log4net;

namespace HyperQAnalysis.UI.Dialogs
{
	public class SettingsWin : Form
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(SettingsWin));
		private string _absReduction;
		private string _relReduction;
		private string _maxQRS;
		private int _minPosLeads;
		private int _minValidLeads;
		private string _onSet;
		private string _offSet;
		private int _powerLineFilter;
		private string _dateFormat;
		private int _numLeads;
		private IContainer components;
		private Panel panelBackButtons;
		private TextBox relReduction;
		private ComboBox cbMinPosLeads;
		private ComboBox cbDateFormat;
		private ComboBox cbPowerLine;
		private TextBox absReduction;
		private TextBox newCustomTextBox;
		private Label newCustomLabel;
		private Button OKbutton;
		private Button buttonCancel;
		private Button DefaultsButton;
		private Label lblAbsReduction;
		private Label lblRelReduction;
		private Label lblMaxQRS;
		private Label lblMinPosLeads;
		private Label lblMinValidLeads;
		private Label lblOnset;
		private Label lblOffset;
		private Label lblDateFormat;
		private Label lblPowerLine;
		private Label lblUnitAbs;
		private Label lblUnitRel;
		private Label lblUnitQRS;
		private Label lblUnitOnset;
		private Label lblUnitOffset;
		private Label lblUnitHz;
		private TextBox txtMaxQRS;
		private ComboBox cbMinValidLeads;
		private TextBox txtOnset;
		private TextBox txtOffset;
		private string _protocol;

		public string RelReduction
		{
			get
			{
				return _relReduction;
			}
			set
			{
				_relReduction = value;
				relReduction.Text = _relReduction;
			}
		}

		public string AbsReduction
		{
			get
			{
				return _absReduction;
			}
			set
			{
				_absReduction = value;
				absReduction.Text = _absReduction;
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
					cbMinValidLeads.Items.Add(i.ToString());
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
				txtMaxQRS.Text = _maxQRS;
			}
		}

		public string OnSet
		{
			get
			{
				return _onSet;
			}
			set
			{
				_onSet = value;
				txtOnset.Text = _onSet;
			}
		}

		public string OffSet
		{
			get
			{
				return _offSet;
			}
			set
			{
				_offSet = value;
				txtOffset.Text = _offSet;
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
				cbPowerLine.SelectedIndex = ((_powerLineFilter != 50) ? 1 : 0);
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
				cbDateFormat.Items.Add("yyyy/MM/dd");
				cbDateFormat.SelectedItem = _dateFormat;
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

		public int ValidPosLeads
		{
			get
			{
				return _minValidLeads;
			}
			set
			{
				_minValidLeads = value;
				cbMinValidLeads.SelectedIndex = _minValidLeads - 1;
			}
		}

		public bool Recalculate { get; private set; }

		public string Protocol
		{
			get
			{
				return _protocol;
			}
			set
			{
				_protocol = value;
				newCustomTextBox.Text = value;
			}
		}

		public SettingsWin()
		{
			InitializeComponent();
			Recalculate = false;
			absReduction.LostFocus += absReduction_LostFocus;
			relReduction.LostFocus += relReduction_LostFocus;
			LoadResources();
			cbPowerLine.Enabled = true;
			LayoutDialog();
		}

		private void LayoutDialog()
		{
			DialogLayout layout = new DialogLayout(this);
			layout.Field(lblAbsReduction, absReduction, lblUnitAbs, 140);
			layout.Field(lblRelReduction, relReduction, lblUnitRel, 140);
			layout.Field(lblMaxQRS, txtMaxQRS, lblUnitQRS, 140);
			layout.Field(lblMinPosLeads, cbMinPosLeads, null, 140);
			layout.Field(lblMinValidLeads, cbMinValidLeads, null, 140);
			layout.Field(lblOnset, txtOnset, lblUnitOnset, 140);
			layout.Field(lblOffset, txtOffset, lblUnitOffset, 140);
			layout.Field(lblDateFormat, cbDateFormat, null, 140);
			layout.Field(lblPowerLine, cbPowerLine, null, 140);
			layout.Field(newCustomLabel, newCustomTextBox, null, 140);
			layout.LeftButtons(DefaultsButton);
			layout.Buttons(OKbutton, buttonCancel);
			layout.Finish();
		}

		private void LoadResources()
		{
			Text = "设置";
			lblAbsReduction.Text = "HyperQ绝对降低:";
			lblRelReduction.Text = "HyperQ相对降低:";
			lblMaxQRS.Text = "QRS宽度(最大值):";
			lblMinPosLeads.Text = "HyperQ最小阳性导联数:";
			lblMinValidLeads.Text = "HyperQ最小有效导联数:";
			lblOnset.Text = "HyperQ起始:";
			lblOffset.Text = "HyperQ结束(偏移量):";
			lblDateFormat.Text = "日期格式:";
			lblPowerLine.Text = "电源滤波器:";
			newCustomLabel.Text = "运动方案:";
			OKbutton.Text = "确定";
			buttonCancel.Text = "取消";
			DefaultsButton.Text = "恢复默认设置";
		}

		private bool validateRelReduction(out float value)
		{
			return validateFloatBetween(relReduction.Text, 1f, 100f, out value);
		}

		private bool validateAbsReduction(out float value)
		{
			if (float.TryParse(absReduction.Text, out value) && value > 0f)
			{
				return value <= 9.999999f;
			}
			return false;
		}

		private bool validateFloatBetween(string value, float from, float to, out float output)
		{
			if (float.TryParse(value, out output) && output >= from)
			{
				return output <= to;
			}
			return false;
		}

		private void relReduction_LostFocus(object sender, EventArgs e)
		{
			if (!validateRelReduction(out var relValue))
			{
				MessageBox.Show($"数值必须在 {1f} 和 {100f} 之间", "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				relReduction.Text = _relReduction;
				relReduction.Focus();
			}
			relReduction.Text = Math.Round(relValue).ToString();
		}

		private void absReduction_LostFocus(object sender, EventArgs e)
		{
			if (!validateAbsReduction(out var _))
			{
				MessageBox.Show($"数值必须在 {0f} 和 {9.999f} 之间", "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				absReduction.Text = _absReduction;
				absReduction.Focus();
			}
		}

		private void SettingsWin_Load(object sender, EventArgs e)
		{
			Cursor = Cursors.Default;
		}

		protected virtual void buttonCancel_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
			Close();
		}

		private bool validateParams()
		{
			if (!validateRelReduction(out var parsedValue))
			{
				relReduction.Text = _relReduction;
				return false;
			}
			if (!validateAbsReduction(out parsedValue))
			{
				absReduction.Text = _absReduction;
				return false;
			}
			return true;
		}

		protected virtual void OKbutton_Click(object sender, EventArgs e)
		{
			if (!validateParams())
			{
				return;
			}
			bool changed = false;
			if (_absReduction != absReduction.Text)
			{
				if (!float.TryParse(absReduction.Text, out var absValue) || absValue <= 0f || absValue > 9.999999f)
				{
					MessageBox.Show("绝对降低值无效", "错误");
					return;
				}
				changed = true;
				_absReduction = absReduction.Text;
				BSPAppSettings.UpdateSettingParam(_absReduction, 1);
			}
			if (_relReduction != relReduction.Text)
			{
				if (!float.TryParse(relReduction.Text, out var relValue) || relValue < 1f || relValue > 100f)
				{
					MessageBox.Show("相对降低值无效", "错误");
					return;
				}
				changed = true;
				_relReduction = relReduction.Text;
				BSPAppSettings.UpdateSettingParam(_relReduction, 2);
			}
			if (_minPosLeads != cbMinPosLeads.SelectedIndex + 1)
			{
				changed = true;
				_minPosLeads = cbMinPosLeads.SelectedIndex + 1;
				BSPAppSettings.UpdateSettingParam(_minPosLeads.ToString(), 3);
			}
			if (_minValidLeads != cbMinValidLeads.SelectedIndex + 1)
			{
				changed = true;
				_minValidLeads = cbMinValidLeads.SelectedIndex + 1;
				BSPAppSettings.UpdateSettingParam(_minValidLeads.ToString(), 4);
			}
			if (_dateFormat != (string)cbDateFormat.SelectedItem)
			{
				changed = true;
				_dateFormat = (string)cbDateFormat.SelectedItem;
				BSPAppSettings.UpdateSettingParam((string)cbDateFormat.SelectedItem, 9);
			}
			if (_powerLineFilter != powerLineValue)
			{
				changed = true;
				_powerLineFilter = cbPowerLine.SelectedIndex;
				BSPAppSettings.UpdateSettingParam(PowerLineFilter.ToString(), 7);
				Recalculate = true;
			}
			if (_maxQRS != txtMaxQRS.Text)
			{
				if (!float.TryParse(txtMaxQRS.Text, out var qrsValue) || txtMaxQRS.Text.Contains(".") || qrsValue < 1f || qrsValue > 500f)
				{
					MessageBox.Show("QRS 值必须在 1 到 500 之间", "错误");
					return;
				}
				changed = true;
				_maxQRS = txtMaxQRS.Text;
				BSPAppSettings.UpdateSettingParam(_maxQRS, 8);
			}
			if (_onSet != txtOnset.Text)
			{
				if (!float.TryParse(txtOnset.Text, out var onsetValue) || txtOnset.Text.Contains(".") || onsetValue < -150f || onsetValue > 0f || (onsetValue == 0f && (onsetValue != 0f || !(txtOnset.Text == "0"))))
				{
					MessageBox.Show("HyperQ起始值必须在 -150 到 0 之间", "错误");
					return;
				}
				changed = true;
				_onSet = txtOnset.Text;
				BSPAppSettings.UpdateSettingParam(_onSet, 5);
			}
			if (_offSet != txtOffset.Text)
			{
				if (!float.TryParse(txtOffset.Text, out var offsetValue) || txtOffset.Text.Contains(".") || offsetValue < 0f || offsetValue > 150f || (offsetValue == 0f && (offsetValue != 0f || !(txtOffset.Text == "0"))))
				{
					MessageBox.Show("HyperQ结束值必须在 0 到 150 之间", "错误");
					return;
				}
				changed = true;
				_offSet = txtOffset.Text;
				BSPAppSettings.UpdateSettingParam(_offSet.ToString(), 6);
			}
			if (_protocol != newCustomTextBox.Text)
			{
				changed = true;
				_protocol = newCustomTextBox.Text;
				BSPAppSettings.UpdateSettingParam(_protocol, 13);
			}
			if (changed)
			{
				BSPAppSettings.UpdateSettings();
				MessageBox.Show("设置修改成功", "设置", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			base.DialogResult = DialogResult.OK;
			Close();
		}

		public int PowerLineIndex(int filterValue)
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
			MaxQRS = BSPAppSettings.HQ_MaxQRSROI.ToString();
			AbsReduction = BSPAppSettings.HQ_MinAbsReduction.ToString();
			RelReduction = BSPAppSettings.HQ_MinRelReduction.ToString();
			MinPosLeads = BSPAppSettings.HQ_MinOfSHRLeadsForSHRPatient;
			ValidPosLeads = BSPAppSettings.HQ_MinValidLeadForNonSignificant;
			OnSet = BSPAppSettings.HQ_TimeFrameStartShift.ToString();
			OffSet = BSPAppSettings.HQ_TimeFrameEndShift.ToString();
			DateFormat = BSPAppSettings.SHORT_DATE_FORMAT;
			PowerLineFilter = BSPAppSettings.FILTER_Powerline;
			Protocol = BSPAppSettings.PROTOCOL_NAME;
		}

		public void LoadDefaults()
		{
			absReduction.Text = 1f.ToString();
			relReduction.Text = 50.ToString();
			if (cbMinPosLeads.Items.Count > 2)
			{
				cbMinPosLeads.SelectedIndex = 2;
			}
			if (cbMinValidLeads.Items.Count > 8)
			{
				cbMinValidLeads.SelectedIndex = 8;
			}
			cbDateFormat.SelectedItem = "dd/MM/yyyy";
			cbPowerLine.SelectedIndex = PowerLineIndex(50);
			txtMaxQRS.Text = 119.ToString();
			txtOnset.Text = (-100).ToString();
			txtOffset.Text = 20.ToString();
			newCustomTextBox.Text = "Bruce";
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
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(450, 550);
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
			int labelX = 30;
			int inputX = 220;
			int unitX = 340;
			int topY = 20;
			int rowHeight = 40;
			this.lblAbsReduction = this.CreateLabel(labelX, topY, "HyperQ绝对降低:");
			this.absReduction = this.CreateTextBox(inputX, topY);
			this.lblUnitAbs = this.CreateLabel(unitX, topY, "uV");
			this.lblRelReduction = this.CreateLabel(labelX, topY + rowHeight, "HyperQ相对降低:");
			this.relReduction = this.CreateTextBox(inputX, topY + rowHeight);
			this.lblUnitRel = this.CreateLabel(unitX, topY + rowHeight, "%");
			this.lblMaxQRS = this.CreateLabel(labelX, topY + rowHeight * 2, "QRS宽度(最大值):");
			this.txtMaxQRS = this.CreateTextBox(inputX, topY + rowHeight * 2);
			this.lblUnitQRS = this.CreateLabel(unitX, topY + rowHeight * 2, "ms");
			this.lblMinPosLeads = this.CreateLabel(labelX, topY + rowHeight * 3, "HyperQ最小阳性导联数:");
			this.cbMinPosLeads = this.CreateComboBox(inputX, topY + rowHeight * 3);
			this.lblMinValidLeads = this.CreateLabel(labelX, topY + rowHeight * 4, "HyperQ最小有效导联数:");
			this.cbMinValidLeads = this.CreateComboBox(inputX, topY + rowHeight * 4);
			this.lblOnset = this.CreateLabel(labelX, topY + rowHeight * 5, "HyperQ起始:");
			this.txtOnset = this.CreateTextBox(inputX, topY + rowHeight * 5);
			this.lblUnitOnset = this.CreateLabel(unitX, topY + rowHeight * 5, "s");
			this.lblOffset = this.CreateLabel(labelX, topY + rowHeight * 6, "HyperQ结束:");
			this.txtOffset = this.CreateTextBox(inputX, topY + rowHeight * 6);
			this.lblUnitOffset = this.CreateLabel(unitX, topY + rowHeight * 6, "s");
			this.lblDateFormat = this.CreateLabel(labelX, topY + rowHeight * 7, "日期格式:");
			this.cbDateFormat = this.CreateComboBox(inputX, topY + rowHeight * 7);
			this.cbDateFormat.Width = 140;
			this.lblPowerLine = this.CreateLabel(labelX, topY + rowHeight * 8, "电源滤波器:");
			this.cbPowerLine = this.CreateComboBox(inputX, topY + rowHeight * 8);
			this.lblUnitHz = this.CreateLabel(unitX, topY + rowHeight * 8, "Hz");
			this.newCustomLabel = this.CreateLabel(labelX, topY + rowHeight * 9, "运动方案:");
			this.newCustomTextBox = this.CreateTextBox(inputX, topY + rowHeight * 9);
			this.panelBackButtons = new System.Windows.Forms.Panel();
			this.panelBackButtons.Location = new System.Drawing.Point(0, 480);
			this.panelBackButtons.Size = new System.Drawing.Size(450, 60);
			this.panelBackButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.panelBackButtons.BackColor = System.Drawing.Color.FromArgb(220, 220, 220);
			this.DefaultsButton = new System.Windows.Forms.Button();
			this.DefaultsButton.Text = "恢复默认设置";
			this.DefaultsButton.Location = new System.Drawing.Point(20, 15);
			this.DefaultsButton.Size = new System.Drawing.Size(100, 30);
			this.DefaultsButton.Click += new System.EventHandler(DefaultsButton_Click);
			this.OKbutton = new System.Windows.Forms.Button();
			this.OKbutton.Text = "确定";
			this.OKbutton.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.OKbutton.Location = new System.Drawing.Point(240, 15);
			this.OKbutton.Size = new System.Drawing.Size(80, 30);
			this.OKbutton.Click += new System.EventHandler(OKbutton_Click);
			this.buttonCancel = new System.Windows.Forms.Button();
			this.buttonCancel.Text = "取消";
			this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.buttonCancel.Location = new System.Drawing.Point(340, 15);
			this.buttonCancel.Size = new System.Drawing.Size(80, 30);
			this.buttonCancel.Click += new System.EventHandler(buttonCancel_Click);
			this.panelBackButtons.Controls.Add(this.DefaultsButton);
			this.panelBackButtons.Controls.Add(this.OKbutton);
			this.panelBackButtons.Controls.Add(this.buttonCancel);
			base.Controls.Add(this.lblAbsReduction);
			base.Controls.Add(this.absReduction);
			base.Controls.Add(this.lblUnitAbs);
			base.Controls.Add(this.lblRelReduction);
			base.Controls.Add(this.relReduction);
			base.Controls.Add(this.lblUnitRel);
			base.Controls.Add(this.lblMaxQRS);
			base.Controls.Add(this.txtMaxQRS);
			base.Controls.Add(this.lblUnitQRS);
			base.Controls.Add(this.lblMinPosLeads);
			base.Controls.Add(this.cbMinPosLeads);
			base.Controls.Add(this.lblMinValidLeads);
			base.Controls.Add(this.cbMinValidLeads);
			base.Controls.Add(this.lblOnset);
			base.Controls.Add(this.txtOnset);
			base.Controls.Add(this.lblUnitOnset);
			base.Controls.Add(this.lblOffset);
			base.Controls.Add(this.txtOffset);
			base.Controls.Add(this.lblUnitOffset);
			base.Controls.Add(this.lblDateFormat);
			base.Controls.Add(this.cbDateFormat);
			base.Controls.Add(this.lblPowerLine);
			base.Controls.Add(this.cbPowerLine);
			base.Controls.Add(this.lblUnitHz);
			base.Controls.Add(this.newCustomLabel);
			base.Controls.Add(this.newCustomTextBox);
			base.Controls.Add(this.panelBackButtons);
			base.AcceptButton = this.OKbutton;
			base.CancelButton = this.buttonCancel;
		}

		private Label CreateLabel(int x, int y, string text)
		{
			return new Label
			{
				Location = new Point(x, y + 3),
				AutoSize = true,
				Text = text,
				ForeColor = Color.FromArgb(25, 93, 167),
				Font = new Font("Microsoft YaHei", 9f, FontStyle.Regular, GraphicsUnit.Point, 134)
			};
		}

		private TextBox CreateTextBox(int x, int y)
		{
			return new TextBox
			{
				Location = new Point(x, y),
				Size = new Size(100, 21)
			};
		}

		private ComboBox CreateComboBox(int x, int y)
		{
			return new ComboBox
			{
				Location = new Point(x, y),
				Size = new Size(100, 21),
				DropDownStyle = ComboBoxStyle.DropDownList
			};
		}
	}
}
