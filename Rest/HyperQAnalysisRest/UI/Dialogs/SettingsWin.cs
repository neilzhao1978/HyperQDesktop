using System;
using System.Collections.Generic;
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

		public bool Recalculate { get; private set; }

		public SettingsWin()
		{
			InitializeComponent();
			_limitDate = DateTime.Today.AddDays(1.0);
			Recalculate = false;
			LoadResources();
			LayoutDialog();
		}

		// The keys the dialog's own fields edit (through UpdateSettingParam), and those it must
		// never show; every other key of bsp.properties is on a page (PropertySettings).
		// HQ_RAZ_THRESHOLD (一级关注导联阈值) is a described field since 2026-11-25; the
		// designer's razThreshold box stays hidden and unused.
		private static readonly string[] FormKeys = new string[4] { "HQ_MIN_POS_LEADS", "DATE_FORMAT", "FILTER_POWERLINE", "HQ_MAX_QRS" };

		private static readonly string[] HiddenKeys = new string[6] { "LANGUAGE", "LICENSE", "PASSWORD", "USERNAME", "LONG_DATE_FORMAT", "PDF_DIRECTORY" };

		private const string PageAnalysis = "分析参数";
		private const string PageDisplay = "显示与打印";
		private const string PageData = "数据与连接";
		private const string PageSystem = "系统";

		// Defaults for 恢复默认设置: the runtime template's values. The site's own values (data
		// folder, hospital, database, password, user.db) are left as they are.
		private static readonly Dictionary<string, string> PropertyDefaults = new Dictionary<string, string>
		{
			{ "HQ_RAZ_THRESHOLD", "8" },
			{ "HQ_AGE_THRESHOLD", "1" },
			{ "HQ_BORDERLINE", "5" },
			{ "USE_CUSTOM_ICMI", "0" },
			{ "HQ_MAX_PEAK_RATIO", "3.0" },
			{ "HQ_COLOR_CURVES", "1" },
			{ "PRINT_PAGES", "2" },
			{ "PRINT_PAGE_ORDER", "WAVEFORM_FIRST" },
			{ "REPORT_FORMAT", "Rprint" },
			{ "REPORT_TEMPLATE", "Rprint_template.xlsx" },
			{ "MIN_DISK_SPACE_MB", "200" },
			{ "MIN_RAM_SPACE_MB", "20" }
		};

		private PropertySettings _props;

		private Label lblMissingKeys;

		// The keys of bsp.properties besides the dialog's own fields, page by page. Default: what
		// the program uses while the key is missing; Comment: the runtime template's
		// explanation, written above the key when the dialog adds it to the file.
		// The print plugin's report formats and the template each one prints on (REPORT_FORMAT →
		// REPORT_TEMPLATE; PrintPlugin\RestReportFactory.cs, RestReportFactories). The template
		// belongs to the format, so 报告模板 only shows it. A new format is added in both places.
		private static readonly string[][] ReportFormats = new string[2][]
		{
			new string[2] { "Rprint", "Rprint_template.xlsx" },
			new string[2] { "Rprint_WH", "Rprint_WH_template.xlsx" }
		};

		private static string ReportTemplateOf(string format)
		{
			string[] entry = Array.Find(ReportFormats, f => f[0].Equals(format, StringComparison.OrdinalIgnoreCase));
			return entry?[1];
		}

		private static IEnumerable<PropertyField> DescribedFields()
		{
			yield return new PropertyField { Key = "HQ_RAZ_THRESHOLD", Caption = "一级关注导联阈值", Page = PageAnalysis, Kind = PropertyKind.Decimal, Min = 0, Max = 100, Default = "8", Hint = "HFMI 大于等于此值的导联为一级关注（阳性导联）。", Comment = "一级关注阈值：导联的高频QRS指数（HFMI）大于等于此值为一级关注（阳性导联）。" };
			// The original analyzer's age-dependent threshold (LeadThreshold) or the fixed one; on by default.
			yield return new PropertyField { Key = "HQ_AGE_THRESHOLD", Caption = "一级关注阈值随年龄调整", Page = PageAnalysis, Kind = PropertyKind.Switch, Default = "1", Hint = "勾选（默认，原算法）：50 岁以下患者的一级关注阈值为 15，50 岁取 15 与一级关注导联阈值的中间值，51 岁起为一级关注导联阈值。不勾选：所有患者都用一级关注导联阈值。", Comment = "一级关注阈值随年龄调整：1 = 调整（默认，原算法：50 岁以下为 15，50 岁取 15 与 HQ_RAZ_THRESHOLD 的中间值，51 岁起为 HQ_RAZ_THRESHOLD），0 = 不调整，所有患者都用 HQ_RAZ_THRESHOLD。" };
			yield return new PropertyField { Key = "HQ_BORDERLINE", Caption = "二级关注下限", Page = PageAnalysis, Kind = PropertyKind.Decimal, Min = 0, Max = 100, Default = "5", AddWhenMissing = false, Hint = "HFMI 在此值和一级关注阈值之间为二级关注。", Comment = "二级关注下限：HFMI 在此值和一级关注阈值之间为二级关注。默认 5。" };
			yield return new PropertyField { Key = "USE_CUSTOM_ICMI", Caption = "使用自研指数", Page = PageAnalysis, Kind = PropertyKind.Switch, Default = "0", AddWhenMissing = false, Hint = "用自研指数（凹陷面积）代替分析引擎的相对 ICMI。", Comment = "使用自研指数代替引擎的相对 ICMI：1 = 使用，0 = 不使用（默认）。" };
			yield return new PropertyField { Key = "HQ_MAX_PEAK_RATIO", Caption = "自研指数最大峰值比", Page = PageAnalysis, Kind = PropertyKind.Decimal, Min = 1, Max = 100, Default = "3.0", Comment = "自研指数（凹陷面积）计算参数：最大峰值比。" };
			yield return new PropertyField { Key = "HQ_COLOR_CURVES", Caption = "阳性导联曲线着色", Page = PageDisplay, Kind = PropertyKind.Switch, Default = "1", Comment = "导联曲线着色：1 = 阳性导联的曲线用颜色标出，0 = 不着色。" };
			yield return new PropertyField { Key = "PRINT_PAGES", Caption = "打印内容", Page = PageDisplay, Kind = PropertyKind.Choice, Default = "2", Choices = new string[2][] { new string[2] { "1", "只打印波形页" }, new string[2] { "2", "波形页加报告表格页" } }, Comment = "打印内容：1 = 只打印波形页，2 = 波形页加报告表格页。" };
			yield return new PropertyField { Key = "PRINT_PAGE_ORDER", Caption = "打印页顺序", Page = PageDisplay, Kind = PropertyKind.Choice, Default = "WAVEFORM_FIRST", Choices = new string[2][] { new string[2] { "WAVEFORM_FIRST", "波形页在前" }, new string[2] { "TABLE_FIRST", "报告表格页在前" } }, Comment = "打印页顺序：WAVEFORM_FIRST = 波形页在前（默认），TABLE_FIRST = 报告表格页在前。" };
			yield return new PropertyField { Key = "REPORT_FORMAT", Caption = "报告格式", Page = PageDisplay, Kind = PropertyKind.Choice, Default = "Rprint", Choices = Array.ConvertAll(ReportFormats, f => new string[2] { f[0], f[0] }), Comment = "报告格式：Rprint = 标准报告，Rprint_WH = 定制报告（各有自己的打印界面和报告模板）。" };
			yield return new PropertyField { Key = "REPORT_TEMPLATE", Caption = "报告模板", Page = PageDisplay, Kind = PropertyKind.Bound, BoundTo = "REPORT_FORMAT", BoundValue = ReportTemplateOf, Default = "Rprint_template.xlsx", Hint = "由报告格式决定，程序目录下 Templates 文件夹中的文件。", Comment = "报告模板：由报告格式决定，程序目录下 Templates\\ 中的文件（Rprint → Rprint_template.xlsx，Rprint_WH → Rprint_WH_template.xlsx）。此项只作记录，改动无效。" };
			yield return new PropertyField { Key = "REPORT_DIRECTORY", Caption = "报告保存位置", Page = PageDisplay, Kind = PropertyKind.Folder, Optional = true, AddWhenMissing = false, Hint = "Excel 报告的保存文件夹，可点“浏览…”选择，也可留空：保存在程序目录旁的 reports 文件夹。", Comment = "Excel 报告（打印、保存PDF 时生成的 .xlsx）的保存文件夹：完整路径，或以本程序 exe 所在文件夹为起点的相对路径。不设置时保存在 ..\\reports。" };
			yield return new PropertyField { Key = "FILES_DIRECTORY", Caption = "数据文件夹", Page = PageData, Kind = PropertyKind.ReadOnly, Hint = "由主程序统一设置（主程序：设置 → 数据与报告 → 静息数据路径）。" };
			yield return new PropertyField { Key = "HOSPITAL_NAME", Caption = "医院名称（备用）", Page = PageData, Kind = PropertyKind.Text, Optional = true, NeedsRestart = true, Hint = "仅在心电记录和检查数据库都没有医院名称时使用，可留空。", Comment = "医院名称（备用）。医院名称依次取自：心电记录（XML）中的医院名称，ENS 数据库（自定义1），最后才用此项。留空则不使用。" };
			yield return new PropertyField { Key = "ENS_CONNECTION_STRING", Caption = "检查数据库服务器", Page = PageData, Kind = PropertyKind.EnsConnection, Optional = true, NeedsRestart = true, Hint = "Edan 心电工作站的数据库，用于读取科室、门诊号、住院号、病床号等。服务器地址留空则不读取。", Comment = "ENS 数据库（Edan 心电工作站）连接，用于读取检查信息（医院、科室、门诊号、住院号、病床号等）。Host 为数据库服务器地址。删除此行则不读取 ENS。" };
			yield return new PropertyField { Key = "USER_DB_PATH", Caption = "用户数据库", Page = PageData, Kind = PropertyKind.Text, Optional = true, NeedsRestart = true, AddWhenMissing = false, Hint = "user.db 的位置（药品和建议列表），可留空：自动查找主程序的 System\\user.db。", Comment = "用户数据库 user.db 的位置（药品列表、建议列表），相对路径以本程序 exe 所在文件夹为起点。不设置时按安装目录结构自动查找 System\\user.db。" };
			yield return new PropertyField { Key = "SETTING_PASSWORD", Caption = "设置密码", Page = PageSystem, Kind = PropertyKind.Password, Default = BSPAppSettings.GetPwd() ?? string.Empty, Hint = "进入“设置”时需要输入的密码。", Comment = "进入\"设置\"时需要输入的密码。" };
			yield return new PropertyField { Key = "MIN_DISK_SPACE_MB", Caption = "最少可用磁盘空间", Page = PageSystem, Kind = PropertyKind.Integer, Unit = "MB", Min = 0, Max = 1000000, Default = "200", AddWhenMissing = false, NeedsRestart = true, Comment = "启动时要求的最少可用磁盘空间（MB），不足时提示并退出。默认 200。" };
			yield return new PropertyField { Key = "MIN_RAM_SPACE_MB", Caption = "最少可用内存", Page = PageSystem, Kind = PropertyKind.Integer, Unit = "MB", Min = 0, Max = 1000000, Default = "20", AddWhenMissing = false, NeedsRestart = true, Hint = "启动时可用磁盘空间或内存少于此值则提示并退出。", Comment = "启动时要求的最少可用内存（MB），不足时提示并退出。默认 20。" };
		}

		private void LayoutDialog()
		{
			_props = new PropertySettings(BSPAppSettings.GetPropFile(), BSPAppSettings.ReadProperty, BSPAppSettings.SaveProperty, DescribedFields());
			_props.AddRow(PageAnalysis, bspLabel1, cbMinPosLeads, null);
			_props.AddRow(PageAnalysis, bspLabel4, cbDateFormat, null);
			_props.AddRow(PageAnalysis, bspLabel5, cbPowerLine, null);
			_props.AddRow(PageAnalysis, bspLabel6, textBox2, null);
			_props.AddUnknownKeys(FormKeys, HiddenKeys);
			DialogLayout layout = new DialogLayout(this);
			// Shown by LoadSettingsFromFile when the file lacks keys the dialog shows.
			lblMissingKeys = new Label { Visible = false };
			layout.Text(lblMissingKeys, Color.FromArgb(166, 77, 0));
			foreach (Control control in new Control[4] { cbMinPosLeads, cbDateFormat, cbPowerLine, textBox2 })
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

		// 二级关注 is HQ_BORDERLINE <= HFMI < HQ_RAZ_THRESHOLD (LeadConcerns, HQHandler), so the
		// lower bound must stay below the threshold or there would be no 二级关注 at all. A
		// missing HQ_BORDERLINE shows the program's default (5) and is checked the same way.
		private bool validateConcernBounds(out string message, out Control focus)
		{
			message = null;
			focus = null;
			if (_props.TryNumber("HQ_RAZ_THRESHOLD", out double threshold, out Control thresholdBox) && _props.TryNumber("HQ_BORDERLINE", out double borderline, out Control borderlineBox) && borderline >= threshold)
			{
				message = "二级关注下限（" + borderline.ToString(System.Globalization.CultureInfo.InvariantCulture) + "）必须小于一级关注导联阈值（" + threshold.ToString(System.Globalization.CultureInfo.InvariantCulture) + "）：HFMI 在两者之间的导联为二级关注。请调小二级关注下限或调大一级关注导联阈值。";
				focus = borderlineBox ?? thresholdBox;
				return false;
			}
			return true;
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
			if (!validateConcernBounds(out string message, out Control focus))
			{
				BSPMessageBox.Show(message, Texts.SettingsErrorTitle, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Error);
				focus?.Focus();
				return false;
			}
			return true;
		}

		protected virtual void OKbutton_Click(object sender, EventArgs e)
		{
			if (!_props.Validate(out string propertyMessage, out Control propertyField))
			{
				BSPMessageBox.Show(propertyMessage, Texts.SettingsErrorTitle, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Error);
				propertyField?.Focus();
				return;
			}
			if (validateParams())
			{
				base.DialogResult = DialogResult.OK;
				bool settingsChanged = false;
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
				PropertySettings.SaveResult saved = _props.Save();
				settingsChanged |= saved.Changed;
				Recalculate |= saved.Recalculate;
				if (settingsChanged)
				{
					BSPAppSettings.UpdateSettings();
				}
				if (saved.Failed.Count > 0)
				{
					BSPMessageBox.Show("以下设置未能保存：" + string.Join("、", saved.Failed), Texts.Settings, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Warning);
				}
				else if (saved.NeedsRestart)
				{
					BSPMessageBox.Show("设置已保存。部分设置在重新启动程序后生效。", Texts.Settings, BSPMessageBox.MessageBoxButtons.OK, BSPMessageBox.MessageBoxIcon.Info);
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
			MinPosLeads = BSPAppSettings.HQ_MinPosLeads;
			DateFormat = BSPAppSettings.DATE_FORMAT;
			PowerLineFilter = BSPAppSettings.FILTER_Powerline;
			MaxQRS = BSPAppSettings.HQ_MaxQRSROI.ToString();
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
			cbMinPosLeads.SelectedIndex = 3;
			cbDateFormat.SelectedItem = "yyyy-MM-dd";
			cbPowerLine.SelectedIndex = PowerLineIndex(50);
			textBox2.Text = 200.ToString();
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
