namespace ECGViewer
{
	partial class ECGViewer
	{
		private System.ComponentModel.IContainer components = null;

		private System.Windows.Forms.MenuStrip mainMenu;
		private System.Windows.Forms.ToolStripMenuItem menuFile;
		private System.Windows.Forms.ToolStripMenuItem menuOpenFile;
		private System.Windows.Forms.ToolStripMenuItem menuOpenSystems;
		private System.Windows.Forms.ToolStripSeparator menuFileSeparator1;
		private System.Windows.Forms.ToolStripMenuItem menuSaveFile;
		private System.Windows.Forms.ToolStripMenuItem menuSaveSystems;
		private System.Windows.Forms.ToolStripSeparator menuFileSeparator2;
		private System.Windows.Forms.ToolStripMenuItem menuClose;
		private System.Windows.Forms.ToolStripMenuItem menuPlugin;
		private System.Windows.Forms.ToolStripMenuItem menuAddPluginFile;
		private System.Windows.Forms.ToolStripMenuItem menuAddPluginDir;
		private System.Windows.Forms.ToolStripSeparator menuFileSeparator3;
		private System.Windows.Forms.ToolStripMenuItem menuExit;
		private System.Windows.Forms.ToolStripMenuItem menuView;
		private System.Windows.Forms.ToolStripMenuItem menuLeadFormat;
		private System.Windows.Forms.ToolStripMenuItem menuLeadFormatRegular;
		private System.Windows.Forms.ToolStripMenuItem menuLeadFormatThreeXFour;
		private System.Windows.Forms.ToolStripMenuItem menuLeadFormatThreeXFourPlusOne;
		private System.Windows.Forms.ToolStripMenuItem menuLeadFormatThreeXFourPlusThree;
		private System.Windows.Forms.ToolStripMenuItem menuLeadFormatSixXTwo;
		private System.Windows.Forms.ToolStripMenuItem menuLeadFormatMedian;
		private System.Windows.Forms.ToolStripMenuItem menuFilter;
		private System.Windows.Forms.ToolStripMenuItem menuFilterNone;
		private System.Windows.Forms.ToolStripMenuItem menuFilter40Hz;
		private System.Windows.Forms.ToolStripMenuItem menuFilterMuscle;
		private System.Windows.Forms.ToolStripMenuItem menuItemHf;
		private System.Windows.Forms.ToolStripMenuItem menuGain;
		private System.Windows.Forms.ToolStripMenuItem menuGain1;
		private System.Windows.Forms.ToolStripMenuItem menuGain2;
		private System.Windows.Forms.ToolStripMenuItem menuGain3;
		private System.Windows.Forms.ToolStripMenuItem menuGain4;
		private System.Windows.Forms.ToolStripMenuItem menuGain8;
		private System.Windows.Forms.ToolStripMenuItem menuGain16;
		private System.Windows.Forms.ToolStripMenuItem menuPaperSpeed;
		private System.Windows.Forms.ToolStripMenuItem menupaperSpeed25;
		private System.Windows.Forms.ToolStripMenuItem menupaperSpeed50;
		private System.Windows.Forms.ToolStripMenuItem menupaperSpeed100;
		private System.Windows.Forms.ToolStripSeparator menuViewSeparator1;
		private System.Windows.Forms.ToolStripMenuItem menuGridType;
		private System.Windows.Forms.ToolStripMenuItem menuGridNone;
		private System.Windows.Forms.ToolStripMenuItem menuGridOne;
		private System.Windows.Forms.ToolStripMenuItem menuGridFive;
		private System.Windows.Forms.ToolStripMenuItem menuColor;
		private System.Windows.Forms.ToolStripMenuItem menuColor1;
		private System.Windows.Forms.ToolStripMenuItem menuColor2;
		private System.Windows.Forms.ToolStripMenuItem menuColor3;
		private System.Windows.Forms.ToolStripMenuItem menuColor4;
		private System.Windows.Forms.ToolStripMenuItem menuCaliper;
		private System.Windows.Forms.ToolStripMenuItem menuCaliperOff;
		private System.Windows.Forms.ToolStripMenuItem menuCaliperDuration;
		private System.Windows.Forms.ToolStripMenuItem menuCaliperBoth;
		private System.Windows.Forms.ToolStripMenuItem menuZoom;
		private System.Windows.Forms.ToolStripMenuItem menuZoomIn;
		private System.Windows.Forms.ToolStripMenuItem menuZoomOut;
		private System.Windows.Forms.ToolStripSeparator menuViewSeparator2;
		private System.Windows.Forms.ToolStripMenuItem menuDisplayInfo;
		private System.Windows.Forms.ToolStripMenuItem menuAnnonymize;
		private System.Windows.Forms.ToolStripMenuItem menuHelp;
		private System.Windows.Forms.ToolStripMenuItem menuAbout;

		private System.Windows.Forms.ToolStrip toolBar;
		private System.Windows.Forms.ToolStripButton toolOpen;
		private System.Windows.Forms.ToolStripButton toolSave;
		private System.Windows.Forms.ToolStripButton toolClose;
		private System.Windows.Forms.ToolStripSeparator toolSeparator1;
		private System.Windows.Forms.ToolStripLabel toolLeadFormatLabel;
		private System.Windows.Forms.ToolStripComboBox toolLeadFormat;
		private System.Windows.Forms.ToolStripLabel toolGainLabel;
		private System.Windows.Forms.ToolStripComboBox toolGain;
		private System.Windows.Forms.ToolStripLabel toolPaperSpeedLabel;
		private System.Windows.Forms.ToolStripComboBox toolPaperSpeed;
		private System.Windows.Forms.ToolStripLabel toolFilterLabel;
		private System.Windows.Forms.ToolStripComboBox toolFilter;
		private System.Windows.Forms.ToolStripSeparator toolSeparator2;
		private System.Windows.Forms.ToolStripButton toolZoomIn;
		private System.Windows.Forms.ToolStripButton toolZoomOut;

		private System.Windows.Forms.StatusStrip statusStrip;
		private System.Windows.Forms.ToolStripStatusLabel statusBar;
		private System.Windows.Forms.ToolStripStatusLabel statusFile;

		private System.Windows.Forms.Panel ECGPanel;
		private System.Windows.Forms.Panel headerPanel;
		private System.Windows.Forms.Panel InnerECGPanel;
		private System.Windows.Forms.Label labelPatient;
		private System.Windows.Forms.Label labelPatientSecond;
		private System.Windows.Forms.Label labelTime;
		private System.Windows.Forms.TextBox labelDiagnostic;
		private System.Windows.Forms.HScrollBar ECGTimeScrollbar;
		private System.Windows.Forms.OpenFileDialog openECGFileDialog;
		private System.Windows.Forms.SaveFileDialog saveECGFileDialog;
		private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (_CurrentECG != null)
				{
					_CurrentECG.Dispose();
				}

				if (components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}

#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.mainMenu = new System.Windows.Forms.MenuStrip();
			this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
			this.menuOpenFile = new System.Windows.Forms.ToolStripMenuItem();
			this.menuOpenSystems = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFileSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			this.menuSaveFile = new System.Windows.Forms.ToolStripMenuItem();
			this.menuSaveSystems = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFileSeparator2 = new System.Windows.Forms.ToolStripSeparator();
			this.menuClose = new System.Windows.Forms.ToolStripMenuItem();
			this.menuPlugin = new System.Windows.Forms.ToolStripMenuItem();
			this.menuAddPluginFile = new System.Windows.Forms.ToolStripMenuItem();
			this.menuAddPluginDir = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFileSeparator3 = new System.Windows.Forms.ToolStripSeparator();
			this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
			this.menuView = new System.Windows.Forms.ToolStripMenuItem();
			this.menuLeadFormat = new System.Windows.Forms.ToolStripMenuItem();
			this.menuLeadFormatRegular = new System.Windows.Forms.ToolStripMenuItem();
			this.menuLeadFormatThreeXFour = new System.Windows.Forms.ToolStripMenuItem();
			this.menuLeadFormatThreeXFourPlusOne = new System.Windows.Forms.ToolStripMenuItem();
			this.menuLeadFormatThreeXFourPlusThree = new System.Windows.Forms.ToolStripMenuItem();
			this.menuLeadFormatSixXTwo = new System.Windows.Forms.ToolStripMenuItem();
			this.menuLeadFormatMedian = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFilter = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFilterNone = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFilter40Hz = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFilterMuscle = new System.Windows.Forms.ToolStripMenuItem();
			this.menuItemHf = new System.Windows.Forms.ToolStripMenuItem();
			this.menuGain = new System.Windows.Forms.ToolStripMenuItem();
			this.menuGain1 = new System.Windows.Forms.ToolStripMenuItem();
			this.menuGain2 = new System.Windows.Forms.ToolStripMenuItem();
			this.menuGain3 = new System.Windows.Forms.ToolStripMenuItem();
			this.menuGain4 = new System.Windows.Forms.ToolStripMenuItem();
			this.menuGain8 = new System.Windows.Forms.ToolStripMenuItem();
			this.menuGain16 = new System.Windows.Forms.ToolStripMenuItem();
			this.menuPaperSpeed = new System.Windows.Forms.ToolStripMenuItem();
			this.menupaperSpeed25 = new System.Windows.Forms.ToolStripMenuItem();
			this.menupaperSpeed50 = new System.Windows.Forms.ToolStripMenuItem();
			this.menupaperSpeed100 = new System.Windows.Forms.ToolStripMenuItem();
			this.menuViewSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			this.menuGridType = new System.Windows.Forms.ToolStripMenuItem();
			this.menuGridNone = new System.Windows.Forms.ToolStripMenuItem();
			this.menuGridOne = new System.Windows.Forms.ToolStripMenuItem();
			this.menuGridFive = new System.Windows.Forms.ToolStripMenuItem();
			this.menuColor = new System.Windows.Forms.ToolStripMenuItem();
			this.menuColor1 = new System.Windows.Forms.ToolStripMenuItem();
			this.menuColor2 = new System.Windows.Forms.ToolStripMenuItem();
			this.menuColor3 = new System.Windows.Forms.ToolStripMenuItem();
			this.menuColor4 = new System.Windows.Forms.ToolStripMenuItem();
			this.menuCaliper = new System.Windows.Forms.ToolStripMenuItem();
			this.menuCaliperOff = new System.Windows.Forms.ToolStripMenuItem();
			this.menuCaliperDuration = new System.Windows.Forms.ToolStripMenuItem();
			this.menuCaliperBoth = new System.Windows.Forms.ToolStripMenuItem();
			this.menuZoom = new System.Windows.Forms.ToolStripMenuItem();
			this.menuZoomIn = new System.Windows.Forms.ToolStripMenuItem();
			this.menuZoomOut = new System.Windows.Forms.ToolStripMenuItem();
			this.menuViewSeparator2 = new System.Windows.Forms.ToolStripSeparator();
			this.menuDisplayInfo = new System.Windows.Forms.ToolStripMenuItem();
			this.menuAnnonymize = new System.Windows.Forms.ToolStripMenuItem();
			this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
			this.menuAbout = new System.Windows.Forms.ToolStripMenuItem();
			this.toolBar = new System.Windows.Forms.ToolStrip();
			this.toolOpen = new System.Windows.Forms.ToolStripButton();
			this.toolSave = new System.Windows.Forms.ToolStripButton();
			this.toolClose = new System.Windows.Forms.ToolStripButton();
			this.toolSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			this.toolLeadFormatLabel = new System.Windows.Forms.ToolStripLabel();
			this.toolLeadFormat = new System.Windows.Forms.ToolStripComboBox();
			this.toolGainLabel = new System.Windows.Forms.ToolStripLabel();
			this.toolGain = new System.Windows.Forms.ToolStripComboBox();
			this.toolPaperSpeedLabel = new System.Windows.Forms.ToolStripLabel();
			this.toolPaperSpeed = new System.Windows.Forms.ToolStripComboBox();
			this.toolFilterLabel = new System.Windows.Forms.ToolStripLabel();
			this.toolFilter = new System.Windows.Forms.ToolStripComboBox();
			this.toolSeparator2 = new System.Windows.Forms.ToolStripSeparator();
			this.toolZoomIn = new System.Windows.Forms.ToolStripButton();
			this.toolZoomOut = new System.Windows.Forms.ToolStripButton();
			this.statusStrip = new System.Windows.Forms.StatusStrip();
			this.statusBar = new System.Windows.Forms.ToolStripStatusLabel();
			this.statusFile = new System.Windows.Forms.ToolStripStatusLabel();
			this.ECGPanel = new System.Windows.Forms.Panel();
			this.InnerECGPanel = new System.Windows.Forms.Panel();
			this.headerPanel = new System.Windows.Forms.Panel();
			this.labelDiagnostic = new System.Windows.Forms.TextBox();
			this.labelPatientSecond = new System.Windows.Forms.Label();
			this.labelTime = new System.Windows.Forms.Label();
			this.labelPatient = new System.Windows.Forms.Label();
			this.ECGTimeScrollbar = new System.Windows.Forms.HScrollBar();
			this.openECGFileDialog = new System.Windows.Forms.OpenFileDialog();
			this.saveECGFileDialog = new System.Windows.Forms.SaveFileDialog();
			this.folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
			this.mainMenu.SuspendLayout();
			this.toolBar.SuspendLayout();
			this.statusStrip.SuspendLayout();
			this.ECGPanel.SuspendLayout();
			this.headerPanel.SuspendLayout();
			this.SuspendLayout();
			//
			// mainMenu
			//
			this.mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.menuFile,
			this.menuView,
			this.menuHelp});
			this.mainMenu.Location = new System.Drawing.Point(0, 0);
			this.mainMenu.Name = "mainMenu";
			this.mainMenu.Size = new System.Drawing.Size(1264, 24);
			this.mainMenu.TabIndex = 0;
			//
			// menuFile
			//
			this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.menuOpenFile,
			this.menuOpenSystems,
			this.menuFileSeparator1,
			this.menuSaveFile,
			this.menuSaveSystems,
			this.menuFileSeparator2,
			this.menuClose,
			this.menuPlugin,
			this.menuFileSeparator3,
			this.menuExit});
			this.menuFile.Name = "menuFile";
			this.menuFile.Text = "文件(&F)";
			//
			// menuOpenFile
			//
			this.menuOpenFile.Name = "menuOpenFile";
			this.menuOpenFile.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
			this.menuOpenFile.Text = "打开(&O)...";
			this.menuOpenFile.Click += new System.EventHandler(this.menuOpenFile_Click);
			//
			// menuOpenSystems
			//
			this.menuOpenSystems.Enabled = false;
			this.menuOpenSystems.Name = "menuOpenSystems";
			this.menuOpenSystems.Text = "从心电管理系统打开(&E)";
			//
			// menuFileSeparator1
			//
			this.menuFileSeparator1.Name = "menuFileSeparator1";
			//
			// menuSaveFile
			//
			this.menuSaveFile.Enabled = false;
			this.menuSaveFile.Name = "menuSaveFile";
			this.menuSaveFile.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
			this.menuSaveFile.Text = "另存为(&A)...";
			this.menuSaveFile.Click += new System.EventHandler(this.menuSaveFile_Click);
			//
			// menuSaveSystems
			//
			this.menuSaveSystems.Enabled = false;
			this.menuSaveSystems.Name = "menuSaveSystems";
			this.menuSaveSystems.Text = "保存到心电管理系统(&M)";
			//
			// menuFileSeparator2
			//
			this.menuFileSeparator2.Name = "menuFileSeparator2";
			//
			// menuClose
			//
			this.menuClose.Enabled = false;
			this.menuClose.Name = "menuClose";
			this.menuClose.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.L)));
			this.menuClose.Text = "关闭文件(&C)";
			this.menuClose.Click += new System.EventHandler(this.menuClose_Click);
			//
			// menuPlugin
			//
			this.menuPlugin.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.menuAddPluginFile,
			this.menuAddPluginDir});
			this.menuPlugin.Name = "menuPlugin";
			this.menuPlugin.Text = "插件(&P)";
			this.menuPlugin.Visible = false;
			//
			// menuAddPluginFile
			//
			this.menuAddPluginFile.Name = "menuAddPluginFile";
			this.menuAddPluginFile.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P)));
			this.menuAddPluginFile.Text = "加载插件文件...";
			this.menuAddPluginFile.Click += new System.EventHandler(this.menuAddPluginFile_Click);
			//
			// menuAddPluginDir
			//
			this.menuAddPluginDir.Name = "menuAddPluginDir";
			this.menuAddPluginDir.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) | System.Windows.Forms.Keys.P)));
			this.menuAddPluginDir.Text = "加载插件目录...";
			this.menuAddPluginDir.Click += new System.EventHandler(this.menuAddPluginDir_Click);
			//
			// menuFileSeparator3
			//
			this.menuFileSeparator3.Name = "menuFileSeparator3";
			//
			// menuExit
			//
			this.menuExit.Name = "menuExit";
			this.menuExit.Text = "退出(&X)";
			this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
			//
			// menuView
			//
			this.menuView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.menuLeadFormat,
			this.menuFilter,
			this.menuGain,
			this.menuPaperSpeed,
			this.menuViewSeparator1,
			this.menuGridType,
			this.menuColor,
			this.menuCaliper,
			this.menuZoom,
			this.menuViewSeparator2,
			this.menuDisplayInfo,
			this.menuAnnonymize});
			this.menuView.Enabled = false;
			this.menuView.Name = "menuView";
			this.menuView.Text = "查看(&V)";
			//
			// menuLeadFormat
			//
			this.menuLeadFormat.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.menuLeadFormatRegular,
			this.menuLeadFormatThreeXFour,
			this.menuLeadFormatThreeXFourPlusOne,
			this.menuLeadFormatThreeXFourPlusThree,
			this.menuLeadFormatSixXTwo,
			this.menuLeadFormatMedian});
			this.menuLeadFormat.Name = "menuLeadFormat";
			this.menuLeadFormat.Text = "导联布局(&L)";
			//
			// menuLeadFormatRegular
			//
			this.menuLeadFormatRegular.Checked = true;
			this.menuLeadFormatRegular.CheckState = System.Windows.Forms.CheckState.Checked;
			this.menuLeadFormatRegular.Name = "menuLeadFormatRegular";
			this.menuLeadFormatRegular.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D1)));
			this.menuLeadFormatRegular.Text = "常规（逐导联）";
			this.menuLeadFormatRegular.Click += new System.EventHandler(this.menuLeadFormatRegular_Click);
			//
			// menuLeadFormatThreeXFour
			//
			this.menuLeadFormatThreeXFour.Name = "menuLeadFormatThreeXFour";
			this.menuLeadFormatThreeXFour.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D2)));
			this.menuLeadFormatThreeXFour.Text = "3×4";
			this.menuLeadFormatThreeXFour.Click += new System.EventHandler(this.menuLeadFormatFourXThree_Click);
			//
			// menuLeadFormatThreeXFourPlusOne
			//
			this.menuLeadFormatThreeXFourPlusOne.Name = "menuLeadFormatThreeXFourPlusOne";
			this.menuLeadFormatThreeXFourPlusOne.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D3)));
			this.menuLeadFormatThreeXFourPlusOne.Text = "3×4 + 1 节律导联";
			this.menuLeadFormatThreeXFourPlusOne.Click += new System.EventHandler(this.menuLeadFormatFourXThreePlusOne_Click);
			//
			// menuLeadFormatThreeXFourPlusThree
			//
			this.menuLeadFormatThreeXFourPlusThree.Name = "menuLeadFormatThreeXFourPlusThree";
			this.menuLeadFormatThreeXFourPlusThree.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D4)));
			this.menuLeadFormatThreeXFourPlusThree.Text = "3×4 + 3 节律导联";
			this.menuLeadFormatThreeXFourPlusThree.Click += new System.EventHandler(this.menuLeadFormatFourXThreePlusThree_Click);
			//
			// menuLeadFormatSixXTwo
			//
			this.menuLeadFormatSixXTwo.Name = "menuLeadFormatSixXTwo";
			this.menuLeadFormatSixXTwo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D5)));
			this.menuLeadFormatSixXTwo.Text = "6×2";
			this.menuLeadFormatSixXTwo.Click += new System.EventHandler(this.menuLeadFormatSixXTwo_Click);
			//
			// menuLeadFormatMedian
			//
			this.menuLeadFormatMedian.Name = "menuLeadFormatMedian";
			this.menuLeadFormatMedian.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.M)));
			this.menuLeadFormatMedian.Text = "平均波群";
			this.menuLeadFormatMedian.Click += new System.EventHandler(this.menuLeadFormatMedian_Click);
			//
			// menuFilter
			//
			this.menuFilter.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.menuFilterNone,
			this.menuFilter40Hz,
			this.menuFilterMuscle,
			this.menuItemHf});
			this.menuFilter.Name = "menuFilter";
			this.menuFilter.Text = "滤波(&F)";
			//
			// menuFilterNone
			//
			this.menuFilterNone.Checked = true;
			this.menuFilterNone.CheckState = System.Windows.Forms.CheckState.Checked;
			this.menuFilterNone.Name = "menuFilterNone";
			this.menuFilterNone.Text = "不滤波";
			this.menuFilterNone.Click += new System.EventHandler(this.menuFilterNone_Click);
			//
			// menuFilter40Hz
			//
			this.menuFilter40Hz.Name = "menuFilter40Hz";
			this.menuFilter40Hz.Text = "40 Hz 低通（0.05–40 Hz）";
			this.menuFilter40Hz.Click += new System.EventHandler(this.menuFilter40Hz_Click);
			//
			// menuFilterMuscle
			//
			this.menuFilterMuscle.Name = "menuFilterMuscle";
			this.menuFilterMuscle.Text = "肌电滤波（0.05–35 Hz）";
			this.menuFilterMuscle.Click += new System.EventHandler(this.menuFilterMuscle_Click);
			//
			// menuItemHf
			//
			this.menuItemHf.Name = "menuItemHf";
			this.menuItemHf.Text = "高频 QRS（150–250 Hz）";
			this.menuItemHf.Click += new System.EventHandler(this.menuItemHf_Click);
			//
			// menuGain
			//
			this.menuGain.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.menuGain1,
			this.menuGain2,
			this.menuGain3,
			this.menuGain4,
			this.menuGain8,
			this.menuGain16});
			this.menuGain.Name = "menuGain";
			this.menuGain.Text = "增益(&G)";
			//
			// menuGain1
			//
			this.menuGain1.Name = "menuGain1";
			this.menuGain1.Text = "5 mm/mV";
			this.menuGain1.Click += new System.EventHandler(this.menuGain1_Click);
			//
			// menuGain2
			//
			this.menuGain2.Checked = true;
			this.menuGain2.CheckState = System.Windows.Forms.CheckState.Checked;
			this.menuGain2.Name = "menuGain2";
			this.menuGain2.Text = "10 mm/mV";
			this.menuGain2.Click += new System.EventHandler(this.menuGain2_Click);
			//
			// menuGain3
			//
			this.menuGain3.Name = "menuGain3";
			this.menuGain3.Text = "20 mm/mV";
			this.menuGain3.Click += new System.EventHandler(this.menuGain3_Click);
			//
			// menuGain4
			//
			this.menuGain4.Name = "menuGain4";
			this.menuGain4.Text = "40 mm/mV";
			this.menuGain4.Click += new System.EventHandler(this.menuGain4_Click);
			//
			// menuGain8
			//
			this.menuGain8.Name = "menuGain8";
			this.menuGain8.Text = "80 mm/mV";
			this.menuGain8.Click += new System.EventHandler(this.menuGain8_Click);
			//
			// menuGain16
			//
			this.menuGain16.Name = "menuGain16";
			this.menuGain16.Text = "160 mm/mV";
			this.menuGain16.Click += new System.EventHandler(this.menuGain16_Click);
			//
			// menuPaperSpeed
			//
			this.menuPaperSpeed.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.menupaperSpeed25,
			this.menupaperSpeed50,
			this.menupaperSpeed100});
			this.menuPaperSpeed.Name = "menuPaperSpeed";
			this.menuPaperSpeed.Text = "走纸速度(&S)";
			//
			// menupaperSpeed25
			//
			this.menupaperSpeed25.Checked = true;
			this.menupaperSpeed25.CheckState = System.Windows.Forms.CheckState.Checked;
			this.menupaperSpeed25.Name = "menupaperSpeed25";
			this.menupaperSpeed25.Text = "25 mm/s";
			this.menupaperSpeed25.Click += new System.EventHandler(this.menupaperSpeed25_Click);
			//
			// menupaperSpeed50
			//
			this.menupaperSpeed50.Name = "menupaperSpeed50";
			this.menupaperSpeed50.Text = "50 mm/s";
			this.menupaperSpeed50.Click += new System.EventHandler(this.menupaperSpeed50_Click);
			//
			// menupaperSpeed100
			//
			this.menupaperSpeed100.Name = "menupaperSpeed100";
			this.menupaperSpeed100.Text = "100 mm/s";
			this.menupaperSpeed100.Click += new System.EventHandler(this.menupaperSpeed100_Click);
			//
			// menuViewSeparator1
			//
			this.menuViewSeparator1.Name = "menuViewSeparator1";
			//
			// menuGridType
			//
			this.menuGridType.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.menuGridNone,
			this.menuGridOne,
			this.menuGridFive});
			this.menuGridType.Name = "menuGridType";
			this.menuGridType.Text = "网格(&R)";
			//
			// menuGridNone
			//
			this.menuGridNone.Name = "menuGridNone";
			this.menuGridNone.Text = "无网格";
			this.menuGridNone.Click += new System.EventHandler(this.menuGridNone_Click);
			//
			// menuGridOne
			//
			this.menuGridOne.Name = "menuGridOne";
			this.menuGridOne.Text = "1 mm 小格";
			this.menuGridOne.Click += new System.EventHandler(this.menuGridOne_Click);
			//
			// menuGridFive
			//
			this.menuGridFive.Name = "menuGridFive";
			this.menuGridFive.Text = "5 mm 大格";
			this.menuGridFive.Click += new System.EventHandler(this.menuGridFive_Click);
			//
			// menuColor
			//
			this.menuColor.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.menuColor1,
			this.menuColor2,
			this.menuColor3,
			this.menuColor4});
			this.menuColor.Name = "menuColor";
			this.menuColor.Text = "配色(&C)";
			//
			// menuColor1
			//
			this.menuColor1.Name = "menuColor1";
			this.menuColor1.Text = "红色网格 / 黑色波形";
			this.menuColor1.Click += new System.EventHandler(this.menuColor1_Click);
			//
			// menuColor2
			//
			this.menuColor2.Name = "menuColor2";
			this.menuColor2.Text = "蓝色网格 / 黑色波形";
			this.menuColor2.Click += new System.EventHandler(this.menuColor2_Click);
			//
			// menuColor3
			//
			this.menuColor3.Name = "menuColor3";
			this.menuColor3.Text = "绿色网格 / 黑色波形";
			this.menuColor3.Click += new System.EventHandler(this.menuColor3_Click);
			//
			// menuColor4
			//
			this.menuColor4.Name = "menuColor4";
			this.menuColor4.Text = "灰色网格 / 绿色波形（深色背景）";
			this.menuColor4.Click += new System.EventHandler(this.menuColor4_Click);
			//
			// menuCaliper
			//
			this.menuCaliper.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.menuCaliperOff,
			this.menuCaliperDuration,
			this.menuCaliperBoth});
			this.menuCaliper.Name = "menuCaliper";
			this.menuCaliper.Text = "测量卡尺(&M)";
			//
			// menuCaliperOff
			//
			this.menuCaliperOff.Checked = true;
			this.menuCaliperOff.CheckState = System.Windows.Forms.CheckState.Checked;
			this.menuCaliperOff.Name = "menuCaliperOff";
			this.menuCaliperOff.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Q)));
			this.menuCaliperOff.Text = "关闭卡尺";
			this.menuCaliperOff.Click += new System.EventHandler(this.menuCaliperOff_Click);
			//
			// menuCaliperDuration
			//
			this.menuCaliperDuration.Name = "menuCaliperDuration";
			this.menuCaliperDuration.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.W)));
			this.menuCaliperDuration.Text = "测量时间（ms）";
			this.menuCaliperDuration.Click += new System.EventHandler(this.menuCaliperDuration_Click);
			//
			// menuCaliperBoth
			//
			this.menuCaliperBoth.Name = "menuCaliperBoth";
			this.menuCaliperBoth.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E)));
			this.menuCaliperBoth.Text = "测量时间和电压（ms、µV）";
			this.menuCaliperBoth.Click += new System.EventHandler(this.menuCaliperBoth_Click);
			//
			// menuZoom
			//
			this.menuZoom.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.menuZoomIn,
			this.menuZoomOut});
			this.menuZoom.Name = "menuZoom";
			this.menuZoom.Text = "缩放(&Z)";
			//
			// menuZoomIn
			//
			this.menuZoomIn.Name = "menuZoomIn";
			this.menuZoomIn.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D0)));
			this.menuZoomIn.Text = "放大";
			this.menuZoomIn.Click += new System.EventHandler(this.menuZoomIn_Click);
			//
			// menuZoomOut
			//
			this.menuZoomOut.Name = "menuZoomOut";
			this.menuZoomOut.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D9)));
			this.menuZoomOut.Text = "缩小";
			this.menuZoomOut.Click += new System.EventHandler(this.menuZoomOut_Click);
			//
			// menuViewSeparator2
			//
			this.menuViewSeparator2.Name = "menuViewSeparator2";
			//
			// menuDisplayInfo
			//
			this.menuDisplayInfo.Checked = true;
			this.menuDisplayInfo.CheckState = System.Windows.Forms.CheckState.Checked;
			this.menuDisplayInfo.Name = "menuDisplayInfo";
			this.menuDisplayInfo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.I)));
			this.menuDisplayInfo.Text = "显示导联名称和标尺(&I)";
			this.menuDisplayInfo.Click += new System.EventHandler(this.menuDisplayInfo_Click);
			//
			// menuAnnonymize
			//
			this.menuAnnonymize.Name = "menuAnnonymize";
			this.menuAnnonymize.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.A)));
			this.menuAnnonymize.Text = "隐藏患者信息(&N)";
			this.menuAnnonymize.Click += new System.EventHandler(this.menuAnnonymize_Click);
			//
			// menuHelp
			//
			this.menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.menuAbout});
			this.menuHelp.Name = "menuHelp";
			this.menuHelp.Text = "帮助(&H)";
			//
			// menuAbout
			//
			this.menuAbout.Name = "menuAbout";
			this.menuAbout.Text = "关于心电图查看器(&A)";
			this.menuAbout.Click += new System.EventHandler(this.menuAbout_Click);
			//
			// toolBar
			//
			this.toolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.toolBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.toolOpen,
			this.toolSave,
			this.toolClose,
			this.toolSeparator1,
			this.toolLeadFormatLabel,
			this.toolLeadFormat,
			this.toolGainLabel,
			this.toolGain,
			this.toolPaperSpeedLabel,
			this.toolPaperSpeed,
			this.toolFilterLabel,
			this.toolFilter,
			this.toolSeparator2,
			this.toolZoomIn,
			this.toolZoomOut});
			this.toolBar.Location = new System.Drawing.Point(0, 24);
			this.toolBar.Name = "toolBar";
			this.toolBar.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
			this.toolBar.Size = new System.Drawing.Size(1264, 29);
			this.toolBar.TabIndex = 1;
			//
			// toolOpen
			//
			this.toolOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			this.toolOpen.Name = "toolOpen";
			this.toolOpen.Text = "打开";
			this.toolOpen.ToolTipText = "打开心电文件 (Ctrl+O)";
			this.toolOpen.Click += new System.EventHandler(this.menuOpenFile_Click);
			//
			// toolSave
			//
			this.toolSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			this.toolSave.Enabled = false;
			this.toolSave.Name = "toolSave";
			this.toolSave.Text = "另存为";
			this.toolSave.ToolTipText = "另存为其他格式 (Ctrl+S)";
			this.toolSave.Click += new System.EventHandler(this.menuSaveFile_Click);
			//
			// toolClose
			//
			this.toolClose.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			this.toolClose.Enabled = false;
			this.toolClose.Name = "toolClose";
			this.toolClose.Text = "关闭";
			this.toolClose.ToolTipText = "关闭当前文件 (Ctrl+L)";
			this.toolClose.Click += new System.EventHandler(this.menuClose_Click);
			//
			// toolSeparator1
			//
			this.toolSeparator1.Name = "toolSeparator1";
			//
			// toolLeadFormatLabel
			//
			this.toolLeadFormatLabel.Margin = new System.Windows.Forms.Padding(6, 1, 2, 2);
			this.toolLeadFormatLabel.Name = "toolLeadFormatLabel";
			this.toolLeadFormatLabel.Text = "导联布局";
			//
			// toolLeadFormat
			//
			this.toolLeadFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.toolLeadFormat.Enabled = false;
			this.toolLeadFormat.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.toolLeadFormat.Items.AddRange(new object[] {
			"常规（逐导联）",
			"3×4",
			"3×4 + 1",
			"3×4 + 3",
			"6×2",
			"平均波群"});
			this.toolLeadFormat.Name = "toolLeadFormat";
			this.toolLeadFormat.Size = new System.Drawing.Size(120, 25);
			this.toolLeadFormat.SelectedIndexChanged += new System.EventHandler(this.toolLeadFormat_SelectedIndexChanged);
			//
			// toolGainLabel
			//
			this.toolGainLabel.Margin = new System.Windows.Forms.Padding(10, 1, 2, 2);
			this.toolGainLabel.Name = "toolGainLabel";
			this.toolGainLabel.Text = "增益";
			//
			// toolGain
			//
			this.toolGain.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.toolGain.Enabled = false;
			this.toolGain.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.toolGain.Items.AddRange(new object[] {
			"5 mm/mV",
			"10 mm/mV",
			"20 mm/mV",
			"40 mm/mV",
			"80 mm/mV",
			"160 mm/mV"});
			this.toolGain.Name = "toolGain";
			this.toolGain.Size = new System.Drawing.Size(95, 25);
			this.toolGain.SelectedIndexChanged += new System.EventHandler(this.toolGain_SelectedIndexChanged);
			//
			// toolPaperSpeedLabel
			//
			this.toolPaperSpeedLabel.Margin = new System.Windows.Forms.Padding(10, 1, 2, 2);
			this.toolPaperSpeedLabel.Name = "toolPaperSpeedLabel";
			this.toolPaperSpeedLabel.Text = "走纸速度";
			//
			// toolPaperSpeed
			//
			this.toolPaperSpeed.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.toolPaperSpeed.Enabled = false;
			this.toolPaperSpeed.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.toolPaperSpeed.Items.AddRange(new object[] {
			"25 mm/s",
			"50 mm/s",
			"100 mm/s"});
			this.toolPaperSpeed.Name = "toolPaperSpeed";
			this.toolPaperSpeed.Size = new System.Drawing.Size(85, 25);
			this.toolPaperSpeed.SelectedIndexChanged += new System.EventHandler(this.toolPaperSpeed_SelectedIndexChanged);
			//
			// toolFilterLabel
			//
			this.toolFilterLabel.Margin = new System.Windows.Forms.Padding(10, 1, 2, 2);
			this.toolFilterLabel.Name = "toolFilterLabel";
			this.toolFilterLabel.Text = "滤波";
			//
			// toolFilter
			//
			this.toolFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.toolFilter.Enabled = false;
			this.toolFilter.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.toolFilter.Items.AddRange(new object[] {
			"不滤波",
			"40 Hz 低通",
			"肌电滤波",
			"高频 QRS"});
			this.toolFilter.Name = "toolFilter";
			this.toolFilter.Size = new System.Drawing.Size(100, 25);
			this.toolFilter.SelectedIndexChanged += new System.EventHandler(this.toolFilter_SelectedIndexChanged);
			//
			// toolSeparator2
			//
			this.toolSeparator2.Name = "toolSeparator2";
			//
			// toolZoomIn
			//
			this.toolZoomIn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			this.toolZoomIn.Enabled = false;
			this.toolZoomIn.Name = "toolZoomIn";
			this.toolZoomIn.Text = "放大";
			this.toolZoomIn.ToolTipText = "放大 (Ctrl+0)；也可按住右键双击波形";
			this.toolZoomIn.Click += new System.EventHandler(this.menuZoomIn_Click);
			//
			// toolZoomOut
			//
			this.toolZoomOut.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			this.toolZoomOut.Enabled = false;
			this.toolZoomOut.Name = "toolZoomOut";
			this.toolZoomOut.Text = "缩小";
			this.toolZoomOut.ToolTipText = "缩小 (Ctrl+9)";
			this.toolZoomOut.Click += new System.EventHandler(this.menuZoomOut_Click);
			//
			// statusStrip
			//
			this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
			this.statusBar,
			this.statusFile});
			this.statusStrip.Location = new System.Drawing.Point(0, 819);
			this.statusStrip.Name = "statusStrip";
			this.statusStrip.Size = new System.Drawing.Size(1264, 22);
			this.statusStrip.TabIndex = 4;
			//
			// statusBar
			//
			this.statusBar.Name = "statusBar";
			this.statusBar.Spring = true;
			this.statusBar.Text = "就绪";
			this.statusBar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			//
			// statusFile
			//
			this.statusFile.Name = "statusFile";
			this.statusFile.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			//
			// ECGPanel
			//
			this.ECGPanel.BackColor = System.Drawing.Color.White;
			this.ECGPanel.Controls.Add(this.InnerECGPanel);
			this.ECGPanel.Controls.Add(this.headerPanel);
			this.ECGPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this.ECGPanel.Location = new System.Drawing.Point(0, 53);
			this.ECGPanel.Name = "ECGPanel";
			this.ECGPanel.Size = new System.Drawing.Size(1264, 749);
			this.ECGPanel.TabIndex = 2;
			//
			// InnerECGPanel
			//
			this.InnerECGPanel.AllowDrop = true;
			this.InnerECGPanel.BackColor = System.Drawing.Color.Transparent;
			this.InnerECGPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this.InnerECGPanel.Location = new System.Drawing.Point(0, 112);
			this.InnerECGPanel.Name = "InnerECGPanel";
			this.InnerECGPanel.Size = new System.Drawing.Size(1264, 637);
			this.InnerECGPanel.TabIndex = 1;
			this.InnerECGPanel.DragDrop += new System.Windows.Forms.DragEventHandler(this.ECGViewer_DragDrop);
			this.InnerECGPanel.DragEnter += new System.Windows.Forms.DragEventHandler(this.ECGViewer_DragEnter);
			this.InnerECGPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.InnerECGPanel_Paint);
			this.InnerECGPanel.DoubleClick += new System.EventHandler(this.InnerECGPanel_DoubleClick);
			this.InnerECGPanel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.InnerECGPanel_MouseDown);
			this.InnerECGPanel.MouseLeave += new System.EventHandler(this.InnerECGPanel_MouseLeave);
			this.InnerECGPanel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.InnerECGPanel_MouseMove);
			//
			// headerPanel
			//
			this.headerPanel.BackColor = System.Drawing.Color.Transparent;
			this.headerPanel.Controls.Add(this.labelDiagnostic);
			this.headerPanel.Controls.Add(this.labelPatientSecond);
			this.headerPanel.Controls.Add(this.labelTime);
			this.headerPanel.Controls.Add(this.labelPatient);
			this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
			this.headerPanel.Location = new System.Drawing.Point(0, 0);
			this.headerPanel.Name = "headerPanel";
			this.headerPanel.Size = new System.Drawing.Size(1264, 112);
			this.headerPanel.TabIndex = 0;
			this.headerPanel.Visible = false;
			//
			// labelDiagnostic
			//
			this.labelDiagnostic.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
			| System.Windows.Forms.AnchorStyles.Right)));
			this.labelDiagnostic.BackColor = System.Drawing.Color.White;
			this.labelDiagnostic.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.labelDiagnostic.Location = new System.Drawing.Point(560, 10);
			this.labelDiagnostic.Multiline = true;
			this.labelDiagnostic.Name = "labelDiagnostic";
			this.labelDiagnostic.ReadOnly = true;
			this.labelDiagnostic.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.labelDiagnostic.Size = new System.Drawing.Size(692, 94);
			this.labelDiagnostic.TabIndex = 3;
			this.labelDiagnostic.TabStop = false;
			this.labelDiagnostic.Visible = false;
			//
			// labelPatientSecond
			//
			this.labelPatientSecond.BackColor = System.Drawing.Color.Transparent;
			this.labelPatientSecond.Location = new System.Drawing.Point(300, 32);
			this.labelPatientSecond.Name = "labelPatientSecond";
			this.labelPatientSecond.Size = new System.Drawing.Size(240, 74);
			this.labelPatientSecond.TabIndex = 2;
			//
			// labelTime
			//
			this.labelTime.BackColor = System.Drawing.Color.Transparent;
			this.labelTime.Location = new System.Drawing.Point(300, 10);
			this.labelTime.Name = "labelTime";
			this.labelTime.Size = new System.Drawing.Size(240, 20);
			this.labelTime.TabIndex = 1;
			//
			// labelPatient
			//
			this.labelPatient.BackColor = System.Drawing.Color.Transparent;
			this.labelPatient.Location = new System.Drawing.Point(12, 10);
			this.labelPatient.Name = "labelPatient";
			this.labelPatient.Size = new System.Drawing.Size(280, 96);
			this.labelPatient.TabIndex = 0;
			//
			// ECGTimeScrollbar
			//
			this.ECGTimeScrollbar.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.ECGTimeScrollbar.Enabled = false;
			this.ECGTimeScrollbar.Location = new System.Drawing.Point(0, 802);
			this.ECGTimeScrollbar.Name = "ECGTimeScrollbar";
			this.ECGTimeScrollbar.Size = new System.Drawing.Size(1264, 17);
			this.ECGTimeScrollbar.TabIndex = 3;
			this.ECGTimeScrollbar.Visible = false;
			this.ECGTimeScrollbar.Scroll += new System.Windows.Forms.ScrollEventHandler(this.ECGTimeScrollbar_Scroll);
			//
			// ECGViewer
			//
			this.AllowDrop = true;
			this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
			this.ClientSize = new System.Drawing.Size(1264, 841);
			this.Controls.Add(this.ECGPanel);
			this.Controls.Add(this.ECGTimeScrollbar);
			this.Controls.Add(this.statusStrip);
			this.Controls.Add(this.toolBar);
			this.Controls.Add(this.mainMenu);
			this.Font = System.Drawing.SystemFonts.MessageBoxFont;
			this.MainMenuStrip = this.mainMenu;
			this.MinimumSize = new System.Drawing.Size(800, 560);
			this.Name = "ECGViewer";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "心电图查看器";
			this.Load += new System.EventHandler(this.ECGViewer_Load);
			this.DragDrop += new System.Windows.Forms.DragEventHandler(this.ECGViewer_DragDrop);
			this.DragEnter += new System.Windows.Forms.DragEventHandler(this.ECGViewer_DragEnter);
			this.Resize += new System.EventHandler(this.ECGViewer_Resize);
			this.mainMenu.ResumeLayout(false);
			this.mainMenu.PerformLayout();
			this.toolBar.ResumeLayout(false);
			this.toolBar.PerformLayout();
			this.statusStrip.ResumeLayout(false);
			this.statusStrip.PerformLayout();
			this.ECGPanel.ResumeLayout(false);
			this.headerPanel.ResumeLayout(false);
			this.headerPanel.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}
#endregion
	}
}
