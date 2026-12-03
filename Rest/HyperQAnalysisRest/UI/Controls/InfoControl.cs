using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using HyperQAnalysisRest;

namespace HyperQAnalysis.UI.Controls
{
	public class InfoControl : UserControl
	{
		private readonly IContainer components = new Container();
		private readonly TableLayoutPanel tableLayoutPanel = new TableLayoutPanel();
		// Retain the original controls and names for report component lookup.
		private readonly Label patientName = new Label { Name = "patientName", Visible = false };
		private readonly TestPatientInfoControl testPatientInfoControl = new TestPatientInfoControl();
		private readonly HQResultControl hqResultControl = new HQResultControl();
		private readonly Label patientId = new Label { Name = "patientId" };
		private readonly Label displayName = new Label { Name = "patientDisplayName" };
		private readonly Label examinationTime = new Label { Name = "examinationTime" };
		private readonly Label resultSummary = new Label { Name = "resultSummary" };
		// The user logged in to the launcher (2026-11-15), in a sixth column at the top right;
		// set once at startup and not cleared with a test.
		private readonly Label currentUser = new Label { Name = "currentUser" };
		private readonly ToolTip valueToolTip;
		private string concerns = string.Empty;

		public string PatientName { get => patientName.Text; set => patientName.Text = value; }
		public string PatientId { get => patientId.Text; set => patientId.Text = value; }
		public string DisplayName { get => displayName.Text; set => displayName.Text = value; }
		public string ExaminationTime { get => examinationTime.Text; set => examinationTime.Text = value; }
		public TestPatientInfoControl Info => testPatientInfoControl;
		public HQResultControl Result => hqResultControl;
		public bool IsShown { get => tableLayoutPanel.Visible; set => tableLayoutPanel.Visible = value; }
		// 一级关注 / 二级关注 / 噪声导联 (LeadConcerns.Summary), the whole 检查结果 line.
		public string Concerns
		{
			get => concerns;
			set
			{
				concerns = value ?? string.Empty;
				UpdateResultSummary();
			}
		}

		public InfoControl()
		{
			valueToolTip = new ToolTip(components);
			SuspendLayout();
			AutoScaleMode = AutoScaleMode.None;
			Name = "InfoControl";
			Size = new Size(1272, 134);
			BackColor = Color.FromArgb(253, 253, 255);
			Font = new Font("Microsoft YaHei UI", 9f);
			tableLayoutPanel.Name = "patientInformationGrid";
			tableLayoutPanel.Dock = DockStyle.Fill;
			tableLayoutPanel.Padding = new Padding(14, 0, 14, 0);
			tableLayoutPanel.Margin = Padding.Empty;
			tableLayoutPanel.ColumnCount = 12;
			tableLayoutPanel.RowCount = 4;
			// Value widths: the first column holds the longest values (医院名称).
			float[] valueWidths = { 19f, 16f, 15f, 16f, 17f, 17f };
			foreach (float width in valueWidths)
			{
				tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
				tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
			}
			for (int row = 0; row < 4; row++)
				tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 25f));
			tableLayoutPanel.CellPaint += PaintRowSeparator;
			Controls.Add(tableLayoutPanel);
			Controls.Add(patientName);
			testPatientInfoControl.Name = "testPatientInfoControl";
			testPatientInfoControl.Visible = false;
			Controls.Add(testPatientInfoControl);
			hqResultControl.Name = "hqResultControl";
			hqResultControl.Visible = false;
			Controls.Add(hqResultControl);

			AddField(new Label { Text = "ID" }, patientId, 0, 0);
			AddField(new Label { Text = EnsTexts.PatientName }, displayName, 1, 0);
			AddField(new Label { Text = EnsTexts.ExaminationTime }, examinationTime, 4, 0);
			AddField(new Label { Text = "当前用户" }, currentUser, 5, 0);
			currentUser.Text = LauncherGate.CurrentUser ?? string.Empty;
			testPatientInfoControl.AttachInformationFields(this);
			AddField(new Label { Text = EnsTexts.ExaminationResult }, resultSummary, 0, 3);
			tableLayoutPanel.SetColumnSpan(resultSummary, 11);
			resultSummary.Font = new Font(Font, FontStyle.Bold);
			hqResultControl.DisplayChanged += delegate { UpdateResultSummary(); };
			InitLabels();
			ResumeLayout(true);
		}

		// One table owns all caption/value pairs, so every row shares column boundaries.
		internal void AddField(Label caption, Label value, int column, int row)
		{
			ConfigureLabel(caption, true);
			ConfigureLabel(value, false);
			// The .lang captions come as "年龄: ", the others without a colon: one form for all
			// (as in Stress's InfoControl).
			caption.Text = caption.Text.Trim().TrimEnd(':', '：') + ":";
			if (string.IsNullOrEmpty(caption.Name)) caption.Name = value.Name + "Caption";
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
			label.ForeColor = caption ? Color.FromArgb(89, 106, 118) : Color.FromArgb(48, 48, 48);
			label.Margin = caption ? new Padding(0, 1, 8, 0) : new Padding(0, 1, 16, 0);
			label.UseMnemonic = false;
		}

		// 检查结果 shows only "一级关注：…    二级关注：…    噪声导联：…" (2026-11-15,
		// LeadConcerns.Summary): no HyperQ conclusion and description, which stay in the hidden
		// HQResultControl. Only when the index could not be computed (no lead results) does it
		// show HQResult, which then says why. The printed summary page copies this label by name.
		private void UpdateResultSummary()
		{
			string text = concerns.Length > 0 ? concerns : Result.HQResult;
			text = text.Replace("\r", " ").Replace("\n", " ").Trim();
			resultSummary.Text = text;
			// Red when the line lists a 一级关注 lead (2026-12-02), else black; the summary's own
			// colour only for the HQResult text shown when there are no lead results.
			resultSummary.ForeColor = concerns.Length > 0 ? (LeadConcerns.PrimaryLeads().Count > 0 ? Color.Red : Color.Black) : Result.ResultColor;
			valueToolTip.SetToolTip(resultSummary, text);
		}

		private void PaintRowSeparator(object sender, TableLayoutCellPaintEventArgs e)
		{
			if (e.Row == 0) return;
			using (var pen = new Pen(Color.FromArgb(225, 231, 236)))
				e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Top, e.CellBounds.Right, e.CellBounds.Top);
		}

		public void InitLabels()
		{
			PatientName = PatientId = DisplayName = ExaminationTime = string.Empty;
			concerns = string.Empty;
			Info.InitLabels();
			Result.InitLabels();
			UpdateResultSummary();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing) components.Dispose();
			base.Dispose(disposing);
		}
	}
}
