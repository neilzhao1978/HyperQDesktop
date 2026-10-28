using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;

namespace HyperQAnalysis.UI.Controls
{
	public class HQResultControl : UserControl
	{
		private IContainer components;
		private Label hqDescription;
		private Label hqResult;
		private Label hqPositiveLeads;
		private Label hqPositiveLeadsLabel;
		private Label hqResultLabel;
		private Label label2;
		private TableLayoutPanel tableLayoutPanel;

		// InfoControl shows the result inline in its own row and follows these.
		internal event System.EventHandler DisplayChanged;
		internal Color ResultColor => hqResult.ForeColor;

		public string HQResult
		{
			get
			{
				return hqResult.Text;
			}
			set
			{
				hqResultLabel.Visible = !string.IsNullOrEmpty(value);
				hqResult.Text = value;
				DisplayChanged?.Invoke(this, System.EventArgs.Empty);
			}
		}

		public string HQDescription
		{
			get
			{
				return hqDescription.Text;
			}
			set
			{
				hqDescription.Text = value;
				DisplayChanged?.Invoke(this, System.EventArgs.Empty);
			}
		}

		public string HQPositiveLeads
		{
			get
			{
				return hqPositiveLeads.Text;
			}
			set
			{
				hqPositiveLeadsLabel.Visible = !string.IsNullOrEmpty(value);
				hqPositiveLeads.Text = value;
				DisplayChanged?.Invoke(this, System.EventArgs.Empty);
			}
		}

		public HQResultControl()
		{
			InitializeComponent();
			LoadResources();
		}

		private void LoadResources()
		{
			hqPositiveLeadsLabel.Text = Texts.PositiveLeads;
			hqResultLabel.Text = Texts.HyperQResult;
		}

		public void InitLabels()
		{
			hqResultLabel.Visible = false;
			hqPositiveLeadsLabel.Visible = false;
			hqResult.Text = "";
			hqDescription.Text = "";
			hqPositiveLeads.Text = "";
			DisplayChanged?.Invoke(this, System.EventArgs.Empty);
		}

		public void SetHQResultColor(Color resultLabelColor)
		{
			hqResult.ForeColor = resultLabelColor;
			DisplayChanged?.Invoke(this, System.EventArgs.Empty);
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
			this.tableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
			this.hqPositiveLeads = new System.Windows.Forms.Label();
			this.hqDescription = new System.Windows.Forms.Label();
			this.hqResult = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.hqPositiveLeadsLabel = new System.Windows.Forms.Label();
			this.hqResultLabel = new System.Windows.Forms.Label();
			this.tableLayoutPanel.SuspendLayout();
			base.SuspendLayout();
			this.tableLayoutPanel.ColumnCount = 2;
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
			this.tableLayoutPanel.Controls.Add(this.hqPositiveLeads, 1, 2);
			this.tableLayoutPanel.Controls.Add(this.hqDescription, 1, 1);
			this.tableLayoutPanel.Controls.Add(this.hqResult, 1, 0);
			this.tableLayoutPanel.Controls.Add(this.label2, 0, 1);
			this.tableLayoutPanel.Controls.Add(this.hqPositiveLeadsLabel, 0, 2);
			this.tableLayoutPanel.Controls.Add(this.hqResultLabel, 0, 0);
			this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.tableLayoutPanel.Name = "tableLayoutPanel";
			this.tableLayoutPanel.RowCount = 3;
			this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
			this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
			this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
			this.tableLayoutPanel.Size = new System.Drawing.Size(752, 234);
			this.tableLayoutPanel.TabIndex = 0;
			this.hqPositiveLeads.AutoSize = true;
			this.hqPositiveLeads.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqPositiveLeads.Font = new System.Drawing.Font("Verdana", 11.25f);
			this.hqPositiveLeads.ForeColor = System.Drawing.Color.Red;
			this.hqPositiveLeads.Location = new System.Drawing.Point(179, 156);
			this.hqPositiveLeads.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.hqPositiveLeads.Name = "hqPositiveLeads";
			this.hqPositiveLeads.Size = new System.Drawing.Size(569, 78);
			this.hqPositiveLeads.TabIndex = 265;
			this.hqPositiveLeads.Text = "I, II, II, IV, V (5 Leads)";
			this.hqPositiveLeads.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.hqDescription.AutoSize = true;
			this.hqDescription.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqDescription.Font = new System.Drawing.Font("Verdana", 11.25f);
			this.hqDescription.ForeColor = System.Drawing.Color.FromArgb(48, 48, 48);
			this.hqDescription.Location = new System.Drawing.Point(179, 78);
			this.hqDescription.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.hqDescription.Name = "hqDescription";
			this.hqDescription.Size = new System.Drawing.Size(569, 78);
			this.hqDescription.TabIndex = 264;
			this.hqDescription.Text = "Invalid test onset/offset points";
			this.hqDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.hqResult.AutoSize = true;
			this.hqResult.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqResult.Font = new System.Drawing.Font("Verdana", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.hqResult.ForeColor = System.Drawing.Color.FromArgb(48, 48, 48);
			this.hqResult.Location = new System.Drawing.Point(179, 0);
			this.hqResult.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.hqResult.Name = "hqResult";
			this.hqResult.Size = new System.Drawing.Size(569, 78);
			this.hqResult.TabIndex = 262;
			this.hqResult.Text = "HyperQ Changes within Normal Range";
			this.hqResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label2.AutoSize = true;
			this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.label2.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.label2.Location = new System.Drawing.Point(4, 78);
			this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(167, 78);
			this.label2.TabIndex = 263;
			this.label2.Text = "Description:";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label2.Visible = false;
			this.hqPositiveLeadsLabel.AutoSize = true;
			this.hqPositiveLeadsLabel.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqPositiveLeadsLabel.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.hqPositiveLeadsLabel.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.hqPositiveLeadsLabel.Location = new System.Drawing.Point(4, 156);
			this.hqPositiveLeadsLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.hqPositiveLeadsLabel.Name = "hqPositiveLeadsLabel";
			this.hqPositiveLeadsLabel.Size = new System.Drawing.Size(167, 78);
			this.hqPositiveLeadsLabel.TabIndex = 261;
			this.hqPositiveLeadsLabel.Text = "Positive Leads:";
			this.hqPositiveLeadsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.hqResultLabel.AutoSize = true;
			this.hqResultLabel.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hqResultLabel.Font = new System.Drawing.Font("Verdana", 9.75f);
			this.hqResultLabel.ForeColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.hqResultLabel.Location = new System.Drawing.Point(4, 0);
			this.hqResultLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.hqResultLabel.Name = "hqResultLabel";
			this.hqResultLabel.Size = new System.Drawing.Size(167, 78);
			this.hqResultLabel.TabIndex = 260;
			this.hqResultLabel.Text = "HyperQ Result:";
			this.hqResultLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			base.AutoScaleDimensions = new System.Drawing.SizeF(9f, 20f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Transparent;
			base.Controls.Add(this.tableLayoutPanel);
			base.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			base.Name = "HQResultControl";
			base.Size = new System.Drawing.Size(752, 234);
			this.tableLayoutPanel.ResumeLayout(false);
			this.tableLayoutPanel.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
