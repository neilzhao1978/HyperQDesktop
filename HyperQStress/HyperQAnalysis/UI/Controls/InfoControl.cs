using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;

namespace HyperQAnalysis.UI.Controls
{
	// The patient panel above the lead graphs, in the style of Rest's (2026-10-28): one table
	// holds every caption/value pair, so all rows share column boundaries.
	//   row 0  ID, 姓名, 年龄, 性别, 检查时间, 当前用户 (the launcher login, 2026-11-15)
	//   row 1  医院名称, 申请科室, 门诊号, 住院号, 病床号
	//   row 2  身高, 体重, 运动方案, 运动持续时间, 最大心率, 高频QRS时限
	//   row 3  检查结果 (the positive and 临界 leads only, since 2026-11-15)
	// TestPatientInfoControl and HQResultControl stay hidden: they keep their properties for
	// HyperQWin and their named labels for the print summary, which copies text by name.
	public class InfoControl : UserControl
	{
		private const int FieldColumns = 6;
		private const int Rows = 4;

		private readonly IContainer components = new Container();
		private readonly TableLayoutPanel tableLayoutPanel = new TableLayoutPanel();
		private readonly Label patientName = new Label { Name = "patientName", Visible = false };
		private readonly TestPatientInfoControl testPatientInfoControl = new TestPatientInfoControl();
		private readonly HQResultControl hqResultControl = new HQResultControl();
		private readonly Label patientId = new Label { Name = "patientId" };
		private readonly Label displayName = new Label { Name = "patientDisplayName" };
		private readonly Label examinationTime = new Label { Name = "examinationTime" };
		private readonly Label resultSummary = new Label { Name = "resultSummary" };
		// The user logged in to the launcher; set once at startup and not cleared with a test.
		private readonly Label currentUser = new Label { Name = "currentUser" };
		private readonly ToolTip valueToolTip;

		// ID, name and exam time on one line; the print summary reads it by this name.
		public string PatientName { get => patientName.Text; set => patientName.Text = value; }
		public string PatientId { get => patientId.Text; set => patientId.Text = value; }
		public string DisplayName { get => displayName.Text; set => displayName.Text = value; }
		public string ExaminationTime { get => examinationTime.Text; set => examinationTime.Text = value; }
		public TestPatientInfoControl Info => testPatientInfoControl;
		public HQResultControl Result => hqResultControl;
		public bool IsShown { get => tableLayoutPanel.Visible; set => tableLayoutPanel.Visible = value; }

		public InfoControl()
		{
			valueToolTip = new ToolTip(components);
			SuspendLayout();
			AutoScaleMode = AutoScaleMode.None;
			Name = "InfoControl";
			Size = new Size(1184, 104);
			BackColor = Color.FromArgb(253, 253, 255);
			Font = new Font("Microsoft YaHei UI", 9f);
			tableLayoutPanel.Name = "patientInformationGrid";
			tableLayoutPanel.Dock = DockStyle.Fill;
			tableLayoutPanel.Padding = new Padding(14, 0, 14, 0);
			tableLayoutPanel.Margin = Padding.Empty;
			tableLayoutPanel.ColumnCount = FieldColumns * 2;
			tableLayoutPanel.RowCount = Rows;
			// Value widths: the first column holds the longest values (医院名称).
			float[] valueWidths = { 21f, 16f, 15f, 16f, 17f, 15f };
			foreach (float width in valueWidths)
			{
				tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
				tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
			}
			for (int row = 0; row < Rows; row++)
			{
				tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / Rows));
			}
			tableLayoutPanel.CellPaint += PaintRowSeparator;
			Controls.Add(tableLayoutPanel);
			Controls.Add(patientName);
			testPatientInfoControl.Name = "testPatientInfoControl";
			testPatientInfoControl.Visible = false;
			Controls.Add(testPatientInfoControl);
			hqResultControl.Name = "hqResultControl";
			hqResultControl.Visible = false;
			Controls.Add(hqResultControl);

			tableLayoutPanel.SuspendLayout();
			AddField(new Label { Text = "ID" }, patientId, 0, 0);
			AddField(new Label { Text = Texts.PatientName }, displayName, 1, 0);
			AddField(new Label { Text = Texts.ExaminationTime }, examinationTime, 4, 0);
			AddField(new Label { Text = "当前用户" }, currentUser, 5, 0);
			currentUser.Text = LauncherGate.CurrentUser ?? string.Empty;
			testPatientInfoControl.AttachInformationFields(this);
			AddField(new Label { Text = Texts.ExaminationResult }, resultSummary, 0, 3);
			tableLayoutPanel.SetColumnSpan(resultSummary, FieldColumns * 2 - 1);
			tableLayoutPanel.ResumeLayout(false);
			resultSummary.Font = new Font(Font, FontStyle.Bold);
			hqResultControl.DisplayChanged += delegate { UpdateResultSummary(); };
			InitLabels();
			ResumeLayout(true);
		}

		internal void AddField(Label caption, Label value, int column, int row)
		{
			ConfigureLabel(caption, true);
			ConfigureLabel(value, false);
			// The .lang captions come as "年龄: ", the new ones without a colon: one form for all.
			caption.Text = caption.Text.Trim().TrimEnd(':', '：') + ":";
			if (string.IsNullOrEmpty(caption.Name))
			{
				caption.Name = value.Name + "Caption";
			}
			tableLayoutPanel.Controls.Add(caption, column * 2, row);
			tableLayoutPanel.Controls.Add(value, column * 2 + 1, row);
			value.TextChanged += delegate { valueToolTip.SetToolTip(value, value.Text); };
			valueToolTip.SetToolTip(value, value.Text);
		}

		private void ConfigureLabel(Label label, bool caption)
		{
			label.AutoSize = caption;
			label.AutoEllipsis = !caption;
			label.Dock = DockStyle.Fill;
			label.TextAlign = ContentAlignment.MiddleLeft;
			label.Font = Font;
			label.BackColor = Color.Transparent;
			// HyperQWin turns 最大心率 red below 85 % afterwards (SetMaxHRColor).
			label.ForeColor = caption ? Color.FromArgb(89, 106, 118) : Color.FromArgb(48, 48, 48);
			label.Margin = caption ? new Padding(0, 1, 8, 0) : new Padding(0, 1, 16, 0);
			label.UseMnemonic = false;
		}

		// 检查结果 shows only the positive and 临界 leads (2026-11-15), no HyperQ conclusion such
		// as HyperQ重大变化 (HQGUIHandler.GetLeadFindingsText). The hidden HQResultControl still
		// holds the conclusion for the code that reads it. The printed summary page and the
		// report CLI copy this label by name.
		private string leadFindings = string.Empty;

		public string LeadFindings
		{
			get => leadFindings;
			set
			{
				leadFindings = value ?? string.Empty;
				UpdateResultSummary();
			}
		}

		// Set before LeadFindings: the line is red when it lists a 阳性导联 (2026-12-02), else
		// black. Before, it took the HyperQ conclusion's colour, red only for a positive test.
		public bool HasPositiveLeads { get; set; }

		private void UpdateResultSummary()
		{
			string text = leadFindings.Replace("\r", " ").Replace("\n", " ").Trim();
			resultSummary.Text = text;
			resultSummary.ForeColor = HasPositiveLeads ? Color.Red : Color.Black;
			valueToolTip.SetToolTip(resultSummary, text);
		}

		private void PaintRowSeparator(object sender, TableLayoutCellPaintEventArgs e)
		{
			if (e.Row == 0)
			{
				return;
			}
			using (var pen = new Pen(Color.FromArgb(225, 231, 236)))
			{
				e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Top, e.CellBounds.Right, e.CellBounds.Top);
			}
		}

		public void InitLabels()
		{
			PatientName = PatientId = DisplayName = ExaminationTime = string.Empty;
			leadFindings = string.Empty;
			HasPositiveLeads = false;
			Info.InitLabels();
			Result.InitLabels();
			UpdateResultSummary();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}
	}
}
