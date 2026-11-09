using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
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
				cbDateFormat.Items.Clear();
				cbDateFormat.Items.Add("yyyy-MM-dd");
				cbDateFormat.Items.Add("dd/MM/yyyy");
				cbDateFormat.Items.Add("MM/dd/yyyy");
				cbDateFormat.Items.Add("yyyy/MM/dd");
				// A format typed into bsp.properties by hand is offered as it is, so 确定 keeps it.
				if (!string.IsNullOrEmpty(_dateFormat) && !cbDateFormat.Items.Contains(_dateFormat))
				{
					cbDateFormat.Items.Add(_dateFormat);
				}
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

		// The keys the dialog's own fields edit (through UpdateSettingParam), and those it must
		// never show; every other key of bsp.properties is on a page (PropertySettings).
		private static readonly string[] FormKeys = new string[10] { "HQ_ABS_REDUCTION", "HQ_REL_REDUCTION", "HQ_MAX_QRS", "HQ_MIN_POS_LEADS", "HQ_MIN_VALID_LEADS", "HQ_ONSET", "HQ_OFFSET", "SHORT_DATE_FORMAT", "FILTER_POWERLINE", "PROTOCOL" };

		private static readonly string[] HiddenKeys = new string[6] { "LANGUAGE", "LICENSE", "PASSWORD", "USERNAME", "LONG_DATE_FORMAT", "PDF_DIRECTORY" };

		private const string PageAnalysis = "分析参数";
		private const string PageDisplay = "显示与打印";
		private const string PageData = "数据与连接";
		private const string PageSystem = "系统";

		// Defaults for 恢复默认设置: the runtime template's values. The site's own values (data
		// folder, hospital, database, password, user.db) are left as they are.
		private static readonly Dictionary<string, string> PropertyDefaults = new Dictionary<string, string>
		{
			{ "HQ_COLOR_CURVES", "1" },
			{ "HQ_SIGNIFICANT_REDUCTION", "0.9" },
			{ "HQ_PLOT_INDICATORS", "1" },
			{ "PRINT_PAGES", "2" },
			{ "PRINT_PAGE_ORDER", "WAVEFORM_FIRST" },
			{ "REPORT_FORMAT", "Sprint" },
			{ "REPORT_TEMPLATE", "Sprint_template.xlsx" },
			{ "MIN_DISK_SPACE_MB", "200" },
			{ "MIN_RAM_SPACE_MB", "20" }
		};

		private PropertySettings _props;

		private Label lblMissingKeys;

		// The keys of bsp.properties besides the dialog's own fields, page by page.
		// The print plugin's report formats and the template each one prints on (REPORT_FORMAT →
		// REPORT_TEMPLATE; PrintPlugin\StressReportFactory.cs, StressReportFactories). The template
		// belongs to the format, so 报告模板 only shows it. A new format is added in both places.
		private static readonly string[][] ReportFormats = new string[2][]
		{
			new string[2] { "Sprint", "Sprint_template.xlsx" },
			new string[2] { "Sprint_WH", "Sprint_WH_template.xlsx" }
		};

		private static string ReportTemplateOf(string format)
		{
			string[] entry = Array.Find(ReportFormats, f => f[0].Equals(format, StringComparison.OrdinalIgnoreCase));
			return entry?[1];
		}

		private static IEnumerable<PropertyField> DescribedFields()
		{
			// Default: what the program uses while the key is missing; Comment: the runtime
			// template's explanation, written above the key when the dialog adds it to the file.
			yield return new PropertyField { Key = "HQ_COLOR_CURVES", Caption = "阳性导联曲线着色", Page = PageDisplay, Kind = PropertyKind.Switch, Default = "1", Comment = "导联曲线着色：1 = 阳性导联的曲线用颜色标出，0 = 不着色。" };
			yield return new PropertyField { Key = "HQ_SIGNIFICANT_REDUCTION", Caption = "显著下降标注比例", Page = PageDisplay, Kind = PropertyKind.Decimal, Min = 0.1, Max = 1, NeedsRestart = true, Default = BSPConfig.SignificantReductionThr.ToString(CultureInfo.InvariantCulture), Hint = "下降达到两个阳性阈值的此比例时，在导联图上标注（0.9 = 90%）。只影响显示，不影响判定。", Comment = "导联图上标注\"显著下降\"的比例：下降达到两个阳性阈值的此比例即标注（0.9 = 90%）。只影响显示和报告图上的标注，不影响判定结果。" };
			yield return new PropertyField { Key = "HQ_PLOT_INDICATORS", Caption = "导联图最小值/最大值标记", Page = PageDisplay, Kind = PropertyKind.Switch, NeedsRestart = true, Default = BSPConfig.ShowPlotIndicators ? "1" : "0", Comment = "导联图上显示最小值/最大值标记：1 = 显示，0 = 不显示。" };
			yield return new PropertyField { Key = "PRINT_PAGES", Caption = "打印内容", Page = PageDisplay, Kind = PropertyKind.Choice, Default = "2", Choices = new string[2][] { new string[2] { "1", "只打印波形页" }, new string[2] { "2", "波形页加报告表格页" } }, Comment = "打印内容：1 = 只打印波形页，2 = 波形页加报告表格页。" };
			yield return new PropertyField { Key = "PRINT_PAGE_ORDER", Caption = "打印页顺序", Page = PageDisplay, Kind = PropertyKind.Choice, Default = "WAVEFORM_FIRST", Choices = new string[2][] { new string[2] { "WAVEFORM_FIRST", "波形页在前" }, new string[2] { "TABLE_FIRST", "报告表格页在前" } }, Comment = "打印页顺序：WAVEFORM_FIRST = 波形页在前（默认），TABLE_FIRST = 报告表格页在前。" };
			yield return new PropertyField { Key = "REPORT_FORMAT", Caption = "报告格式", Page = PageDisplay, Kind = PropertyKind.Choice, Default = "Sprint", Choices = Array.ConvertAll(ReportFormats, f => new string[2] { f[0], f[0] }), Comment = "报告格式：Sprint = 标准报告，Sprint_WH = 定制报告（各有自己的打印界面和报告模板）。" };
			yield return new PropertyField { Key = "REPORT_TEMPLATE", Caption = "报告模板", Page = PageDisplay, Kind = PropertyKind.Bound, BoundTo = "REPORT_FORMAT", BoundValue = ReportTemplateOf, Default = "Sprint_template.xlsx", Hint = "由报告格式决定，程序目录下 Templates 文件夹中的文件。", Comment = "报告模板：由报告格式决定，程序目录下 Templates\\ 中的文件（Sprint → Sprint_template.xlsx，Sprint_WH → Sprint_WH_template.xlsx）。此项只作记录，改动无效。" };
			yield return new PropertyField { Key = "REPORT_DIRECTORY", Caption = "报告保存位置", Page = PageDisplay, Kind = PropertyKind.Folder, Optional = true, AddWhenMissing = false, Hint = "Excel 报告的保存文件夹，可点“浏览…”选择，也可留空：保存在程序目录旁的 reports 文件夹。", Comment = "Excel 报告（打印、保存PDF 时生成的 .xlsx）的保存文件夹：完整路径，或以本程序 exe 所在文件夹为起点的相对路径。不设置时保存在 ..\\reports。" };
			yield return new PropertyField { Key = "FILES_DIRECTORY", Caption = "数据文件夹", Page = PageData, Kind = PropertyKind.ReadOnly, Hint = "由主程序统一设置（主程序：设置 → 数据与报告 → 运动数据路径）。" };
			yield return new PropertyField { Key = "HOSPITAL_NAME", Caption = "医院名称（备用）", Page = PageData, Kind = PropertyKind.Text, Optional = true, NeedsRestart = true, Hint = "仅在心电记录和检查数据库都没有医院名称时使用，可留空。", Comment = "医院名称（备用）。医院名称依次取自：心电记录（XML）中的医院名称，ENS 数据库（自定义1），最后才用此项。留空则不使用。" };
			yield return new PropertyField { Key = "ENS_CONNECTION_STRING", Caption = "检查数据库服务器", Page = PageData, Kind = PropertyKind.EnsConnection, Optional = true, NeedsRestart = true, Hint = "Edan 心电工作站的数据库，用于读取科室、门诊号、住院号、病床号等。服务器地址留空则不读取。", Comment = "ENS 数据库（Edan 心电工作站）连接，用于读取检查信息（医院、科室、门诊号、住院号、病床号等）。Host 为数据库服务器地址。删除此行则不读取 ENS。" };
			yield return new PropertyField { Key = "USER_DB_PATH", Caption = "用户数据库", Page = PageData, Kind = PropertyKind.Text, Optional = true, NeedsRestart = true, Hint = "user.db 的位置（药品和建议列表），可留空：自动查找主程序的 System\\user.db。", Comment = "用户数据库 user.db 的位置（药品列表、建议列表），相对路径以本程序 exe 所在文件夹为起点。不设置时按安装目录结构自动查找 System\\user.db。" };
			yield return new PropertyField { Key = "SETTING_PASSWORD", Caption = "设置密码", Page = PageSystem, Kind = PropertyKind.Password, Default = BSPAppSettings.GetPwd() ?? string.Empty, Hint = "进入“设置”时需要输入的密码。", Comment = "进入\"设置\"时需要输入的密码。" };
			yield return new PropertyField { Key = "MIN_DISK_SPACE_MB", Caption = "最少可用磁盘空间", Page = PageSystem, Kind = PropertyKind.Integer, Unit = "MB", Min = 0, Max = 1000000, Default = "200", AddWhenMissing = false, NeedsRestart = true, Comment = "启动时要求的最少可用磁盘空间（MB），不足时提示并退出。默认 200。" };
			yield return new PropertyField { Key = "MIN_RAM_SPACE_MB", Caption = "最少可用内存", Page = PageSystem, Kind = PropertyKind.Integer, Unit = "MB", Min = 0, Max = 1000000, Default = "20", AddWhenMissing = false, NeedsRestart = true, Hint = "启动时可用磁盘空间或内存少于此值则提示并退出。", Comment = "启动时要求的最少可用内存（MB），不足时提示并退出。默认 20。" };
		}

		private void LayoutDialog()
		{
			_props = new PropertySettings(BSPAppSettings.GetPropFile(), BSPAppSettings.ReadProperty, BSPAppSettings.SaveProperty, DescribedFields());
			_props.AddRow(PageAnalysis, lblAbsReduction, absReduction, lblUnitAbs);
			_props.AddRow(PageAnalysis, lblRelReduction, relReduction, lblUnitRel);
			_props.AddRow(PageAnalysis, lblMaxQRS, txtMaxQRS, lblUnitQRS);
			_props.AddRow(PageAnalysis, lblMinPosLeads, cbMinPosLeads, null);
			_props.AddRow(PageAnalysis, lblMinValidLeads, cbMinValidLeads, null);
			_props.AddRow(PageAnalysis, lblOnset, txtOnset, lblUnitOnset);
			_props.AddRow(PageAnalysis, lblOffset, txtOffset, lblUnitOffset);
			_props.AddRow(PageAnalysis, lblDateFormat, cbDateFormat, null);
			_props.AddRow(PageAnalysis, lblPowerLine, cbPowerLine, null);
			_props.AddRow(PageAnalysis, newCustomLabel, newCustomTextBox, null);
			_props.AddUnknownKeys(FormKeys, HiddenKeys);
			DialogLayout layout = new DialogLayout(this);
			// Shown by LoadSettingsFromFile when the file lacks keys the dialog shows.
			lblMissingKeys = new Label { ForeColor = Color.FromArgb(166, 77, 0), Visible = false };
			layout.Text(lblMissingKeys, Color.FromArgb(166, 77, 0));
			foreach (Control control in new Control[10] { absReduction, relReduction, txtMaxQRS, cbMinPosLeads, cbMinValidLeads, txtOnset, txtOffset, cbDateFormat, cbPowerLine, newCustomTextBox })
			{
				control.Width = 140;
			}
			layout.Row(_props.BuildTabs(layout.Font));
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
			if (!_props.Validate(out string propertyMessage, out Control propertyField))
			{
				MessageBox.Show(propertyMessage, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				propertyField?.Focus();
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
			PropertySettings.SaveResult saved = _props.Save();
			changed |= saved.Changed;
			Recalculate |= saved.Recalculate;
			if (saved.Failed.Count > 0)
			{
				MessageBox.Show("以下设置未能保存：" + string.Join("、", saved.Failed), "设置", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			if (changed)
			{
				BSPAppSettings.UpdateSettings();
				MessageBox.Show(saved.NeedsRestart ? "设置修改成功。部分设置在重新启动程序后生效。" : "设置修改成功", "设置", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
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
			_props.Load();
			List<string> missing = new List<string>(_props.MissingKeys());
			if (missing.Count > 0)
			{
				lblMissingKeys.Text = "配置文件 bsp.properties 缺少 " + missing.Count + " 项设置，下面显示的是程序当前使用的值。点击“确定”后将补入配置文件。";
				lblMissingKeys.Visible = true;
			}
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
			cbDateFormat.SelectedItem = "yyyy-MM-dd";
			cbPowerLine.SelectedIndex = PowerLineIndex(50);
			txtMaxQRS.Text = 119.ToString();
			txtOnset.Text = (-100).ToString();
			txtOffset.Text = 20.ToString();
			newCustomTextBox.Text = "";
			_props.ShowDefaults(PropertyDefaults);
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
