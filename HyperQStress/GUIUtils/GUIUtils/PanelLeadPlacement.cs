using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{
	public class PanelLeadPlacement : UserControl
	{
		public const int NUMBER_LEADS = 10;
		private readonly BSPLabel[] _labelLeads;
		private readonly bool[] _leadsConnected;
		private IContainer components;
		private BSPLabel labelRA;
		private BSPLabel labelV1;
		private BSPLabel labelV2;
		private BSPLabel labelLA;
		private BSPLabel labelV3;
		private BSPLabel labelV4;
		private BSPLabel labelV5;
		private BSPLabel labelV6;
		private BSPLabel labelLL;
		private BSPLabel labelRL;

		public PanelLeadPlacement()
		{
			InitializeComponent();
			_labelLeads = new BSPLabel[10] { labelRL, labelRA, labelLA, labelLL, labelV1, labelV2, labelV3, labelV4, labelV5, labelV6 };
			_leadsConnected = new bool[10];
			RedrawLeads();
		}

		private void RedrawLeads()
		{
			Bitmap bodyBitmap = new Bitmap(Resource._305_bg_lead_check_body);
			Graphics graphics = Graphics.FromImage(bodyBitmap);
			for (int i = 0; i < 10; i++)
			{
				if (_leadsConnected[i])
				{
					graphics.DrawImage(Resource._304_lead_blue, _labelLeads[i].Location);
				}
				else
				{
					graphics.DrawImage(Resource._304_lead_red, _labelLeads[i].Location);
				}
			}
			BackgroundImage = bodyBitmap;
		}

		public void SetLeadStatus(int lead, bool connected)
		{
			if ((lead < 0 && lead >= _labelLeads.Length) || _leadsConnected[lead] == connected)
			{
				return;
			}
			_leadsConnected[lead] = connected;
			bool anyLeadConnected = false;
			for (int i = 1; i < 10; i++)
			{
				if (_leadsConnected[i])
				{
					anyLeadConnected = true;
				}
			}
			_leadsConnected[0] = anyLeadConnected;
			RedrawLeads();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GUIUtils.PanelLeadPlacement));
			this.labelRL = new GUIUtils.BSPLabel();
			this.labelV5 = new GUIUtils.BSPLabel();
			this.labelLL = new GUIUtils.BSPLabel();
			this.labelV6 = new GUIUtils.BSPLabel();
			this.labelV4 = new GUIUtils.BSPLabel();
			this.labelV3 = new GUIUtils.BSPLabel();
			this.labelLA = new GUIUtils.BSPLabel();
			this.labelV2 = new GUIUtils.BSPLabel();
			this.labelV1 = new GUIUtils.BSPLabel();
			this.labelRA = new GUIUtils.BSPLabel();
			base.SuspendLayout();
			this.labelRL.AntiAlias = true;
			this.labelRL.ImagePosition = (System.Drawing.PointF)resources.GetObject("labelRL.ImagePosition");
			this.labelRL.Location = new System.Drawing.Point(87, 227);
			this.labelRL.Name = "labelRL";
			this.labelRL.Size = new System.Drawing.Size(30, 26);
			this.labelRL.TabIndex = 9;
			this.labelRL.Text = "RL";
			this.labelRL.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.labelV5.AntiAlias = true;
			this.labelV5.ImagePosition = (System.Drawing.PointF)resources.GetObject("labelV5.ImagePosition");
			this.labelV5.Location = new System.Drawing.Point(234, 165);
			this.labelV5.Name = "labelV5";
			this.labelV5.Size = new System.Drawing.Size(30, 26);
			this.labelV5.TabIndex = 6;
			this.labelV5.Text = "V5";
			this.labelV5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.labelLL.AntiAlias = true;
			this.labelLL.ImagePosition = (System.Drawing.PointF)resources.GetObject("labelLL.ImagePosition");
			this.labelLL.Location = new System.Drawing.Point(244, 227);
			this.labelLL.Name = "labelLL";
			this.labelLL.Size = new System.Drawing.Size(30, 26);
			this.labelLL.TabIndex = 8;
			this.labelLL.Text = "LL";
			this.labelLL.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.labelV6.AntiAlias = true;
			this.labelV6.ImagePosition = (System.Drawing.PointF)resources.GetObject("labelV6.ImagePosition");
			this.labelV6.Location = new System.Drawing.Point(256, 165);
			this.labelV6.Name = "labelV6";
			this.labelV6.Size = new System.Drawing.Size(30, 26);
			this.labelV6.TabIndex = 7;
			this.labelV6.Text = "V6";
			this.labelV6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.labelV4.AntiAlias = true;
			this.labelV4.ImagePosition = (System.Drawing.PointF)resources.GetObject("labelV4.ImagePosition");
			this.labelV4.Location = new System.Drawing.Point(213, 164);
			this.labelV4.Name = "labelV4";
			this.labelV4.Size = new System.Drawing.Size(30, 26);
			this.labelV4.TabIndex = 5;
			this.labelV4.Text = "V4";
			this.labelV4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.labelV3.AntiAlias = true;
			this.labelV3.ImagePosition = (System.Drawing.PointF)resources.GetObject("labelV3.ImagePosition");
			this.labelV3.Location = new System.Drawing.Point(192, 152);
			this.labelV3.Name = "labelV3";
			this.labelV3.Size = new System.Drawing.Size(30, 26);
			this.labelV3.TabIndex = 4;
			this.labelV3.Text = "V3";
			this.labelV3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.labelLA.AntiAlias = true;
			this.labelLA.ImagePosition = (System.Drawing.PointF)resources.GetObject("labelLA.ImagePosition");
			this.labelLA.Location = new System.Drawing.Point(239, 56);
			this.labelLA.Name = "labelLA";
			this.labelLA.Size = new System.Drawing.Size(30, 26);
			this.labelLA.TabIndex = 3;
			this.labelLA.Text = "LA";
			this.labelLA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.labelV2.AntiAlias = true;
			this.labelV2.ImagePosition = (System.Drawing.PointF)resources.GetObject("labelV2.ImagePosition");
			this.labelV2.Location = new System.Drawing.Point(179, 133);
			this.labelV2.Name = "labelV2";
			this.labelV2.Size = new System.Drawing.Size(30, 26);
			this.labelV2.TabIndex = 2;
			this.labelV2.Text = "V2";
			this.labelV2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.labelV1.AntiAlias = true;
			this.labelV1.ImagePosition = (System.Drawing.PointF)resources.GetObject("labelV1.ImagePosition");
			this.labelV1.Location = new System.Drawing.Point(136, 133);
			this.labelV1.Name = "labelV1";
			this.labelV1.Size = new System.Drawing.Size(30, 26);
			this.labelV1.TabIndex = 1;
			this.labelV1.Text = "V1";
			this.labelV1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.labelRA.AntiAlias = true;
			this.labelRA.ImagePosition = (System.Drawing.PointF)resources.GetObject("labelRA.ImagePosition");
			this.labelRA.Location = new System.Drawing.Point(79, 56);
			this.labelRA.Name = "labelRA";
			this.labelRA.Size = new System.Drawing.Size(30, 26);
			this.labelRA.TabIndex = 0;
			this.labelRA.Text = "RA";
			this.labelRA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Transparent;
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			base.Controls.Add(this.labelRL);
			base.Controls.Add(this.labelV5);
			base.Controls.Add(this.labelLL);
			base.Controls.Add(this.labelV6);
			base.Controls.Add(this.labelV4);
			base.Controls.Add(this.labelV3);
			base.Controls.Add(this.labelLA);
			base.Controls.Add(this.labelV2);
			base.Controls.Add(this.labelV1);
			base.Controls.Add(this.labelRA);
			this.Cursor = System.Windows.Forms.Cursors.Default;
			base.Name = "PanelLeadPlacement";
			base.Size = new System.Drawing.Size(366, 250);
			base.ResumeLayout(false);
		}
	}
}
