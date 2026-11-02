using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;
using GUIUtils;
using GUIUtils.BSPChart;
using HyperQAnalysisRest.Properties;
using HyperQAnalysisRest.Settings;
using log4net;
using Persistence.DataObj;

namespace HyperQAnalysisRest.UI.Dialogs
{
	public class QRSEditWin : BSPBaseForm
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(QRSEditWin));
		private BSPMessageBox.MessageBoxIcon _icon;
		private float[][] _longAveECGData = new float[BSPAppSettings.NUM_LEADS][];
		private float[] _qrsPos;
		private float _inc;
		private int _prMousePosition;
		private int temp;
		private IContainer components;
		protected Panel panelBackButtons;
		protected BSPImageButton OKbutton;
		protected BSPImageButton buttonCancel;
		private Label label12;
		private ToolTip toolTip1;
		private SingleAveECGChart aveSingleChart;
		private BSPLeadComboBox comboBoxSelectMiddleLead;
		private BSPLeadPanel panelSelectMiddleLead;

		public float[] QrsPos
		{
			get
			{
				return _qrsPos;
			}
			set
			{
				_qrsPos = value;
			}
		}

		public new BSPMessageBox.MessageBoxIcon Icon
		{
			get
			{
				return _icon;
			}
			set
			{
				_icon = value;
			}
		}

		public QRSEditWin()
		{
			InitializeComponent();
			panelSelectMiddleLead.Visible = false;
		}

		private void QRSEditWin_Load(object sender, EventArgs e)
		{
			Init();
		}

		protected void Init()
		{
			if (!base.DesignMode)
			{
				Cursor = Cursors.WaitCursor;
				Cursor = Cursors.Default;
				aveSingleChart.Markers.SetPosition(0, _qrsPos[0], 0f);
				aveSingleChart.Markers.SetPosition(1, _qrsPos[1], 0f);
				viewDuration();
				SetSelectedMiddleLead(0);
				aveSingleChart.OnBeginDragMarker += OnDragQRSMarker;
				aveSingleChart.OnDragMarker += OnDragQRSMarker;
				aveSingleChart.OnEndDragMarker += OnDragQRSMarker;
			}
		}

		public bool Init(int[] qrs, LongAveECGData longAveECGData)
		{
			bool success = true;
			try
			{
				_qrsPos = new float[2];
				_qrsPos[0] = (float)qrs[0] / 4f;
				_qrsPos[1] = (float)qrs[1] / 4f;
				float numerator = 1f;
				float denominator = 4f;
				_inc = numerator / denominator;
				int sampleIndex = 0;
				for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
				{
					_longAveECGData[i] = new float[BSPAppSettings.LONG_AVE_LEN];
					for (int j = 0; j < BSPAppSettings.LONG_AVE_LEN; j++)
					{
						_longAveECGData[i][j] = longAveECGData.Data[sampleIndex];
						sampleIndex++;
					}
				}
			}
			catch
			{
				success = false;
			}
			return success;
		}

		private void OnDragQRSMarker(object sender, EventArgs e)
		{
			if (((MultiAveChart)sender).DragMarker == 0)
			{
				if (Control.MousePosition.X > _prMousePosition)
				{
					_qrsPos[0] += _inc;
				}
				else
				{
					_qrsPos[0] -= _inc;
				}
			}
			else if (Control.MousePosition.X > _prMousePosition)
			{
				_qrsPos[1] += _inc;
			}
			else
			{
				_qrsPos[1] -= _inc;
			}
			_prMousePosition = Control.MousePosition.X;
			aveSingleChart.Markers.SetPosition(0, _qrsPos[0], 0f);
			aveSingleChart.Markers.SetPosition(1, _qrsPos[1], 0f);
			viewDuration();
		}

		private void viewDuration()
		{
			temp++;
			float startMarkerX = aveSingleChart.Markers.GetPosition(0).X;
			_ = aveSingleChart.Markers.GetPosition(1).X;
			int qrsRemainder = TestManager.GetInstance().GetQRSDuration() % 4;
			if (temp > 7)
			{
				startMarkerX = startMarkerX;
			}
			int qrsDurationMs = (int)(aveSingleChart.Markers.GetPosition(1).X - aveSingleChart.Markers.GetPosition(0).X) * 4 + TestManager.GetInstance().GetQRSDuration() % 4;
			_ = 110;
			_ = (int)(aveSingleChart.Markers.GetPosition(1).X - aveSingleChart.Markers.GetPosition(0).X) * 4;
			aveSingleChart.Note(1).Text = Texts.QRSDuration + qrsDurationMs + $" {Texts.Milliseconds}";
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

		protected virtual void OKbutton_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.OK;
			Close();
		}

		private void textBox1_TextChanged(object sender, EventArgs e)
		{
		}

		private void comboBoxSelectMiddleLead_OnClickControl(object sender)
		{
			panelSelectMiddleLead.LeadSelected = comboBoxSelectMiddleLead.LeadSelected;
			panelSelectMiddleLead.Visible = !panelSelectMiddleLead.Visible;
			if (panelSelectMiddleLead.Visible)
			{
				Cursor.Position = new Point(Cursor.Position.X, Cursor.Position.Y + 15);
			}
		}

		private void panelSelectMiddleLead_Click(object sender, EventArgs e)
		{
			panelSelectMiddleLead.Visible = false;
		}

		private void panelSelectMiddleLead_OnChangeLead(object sender, int lead)
		{
			SetSelectedMiddleLead(lead);
		}

		private void SetSelectedMiddleLead(int lead)
		{
			comboBoxSelectMiddleLead.LeadSelected = lead;
			aveSingleChart.Lead = lead;
			SetRestData(_longAveECGData[lead], lead, 60f);
		}

		private unsafe void SetRestData(float[] restAveData, int lead, float heartRate)
		{
			try
			{
				int beatPeriodSamples = (int)(60000f / (heartRate * 4f));
				int startIndex = 125 - beatPeriodSamples / 3;
				if (startIndex < 0 || startIndex >= restAveData.Length || lead != aveSingleChart.Lead)
				{
					return;
				}
				fixed (float* dataPtr = &restAveData[startIndex])
				{
					if (float.IsNaN(restAveData[0]))
					{
						aveSingleChart.Signal.SetPoint(0, float.NaN);
					}
					else
					{
						aveSingleChart.Signal.IndexDisplacement = beatPeriodSamples / 3;
						aveSingleChart.Signal.SetPointArray(dataPtr, beatPeriodSamples);
					}
				}
				aveSingleChart.Invalidate();
			}
			catch (Exception ex)
			{
				_log.Error(ex);
			}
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
			System.ComponentModel.ComponentResourceManager componentResourceManager = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysisRest.UI.Dialogs.QRSEditWin));
			this.panelBackButtons = new System.Windows.Forms.Panel();
			this.OKbutton = new GUIUtils.BSPImageButton();
			this.buttonCancel = new GUIUtils.BSPImageButton();
			this.label12 = new System.Windows.Forms.Label();
			this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.aveSingleChart = new GUIUtils.BSPChart.SingleAveECGChart();
			this.comboBoxSelectMiddleLead = new GUIUtils.BSPLeadComboBox();
			this.panelSelectMiddleLead = new GUIUtils.BSPLeadPanel();
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).BeginInit();
			base.pictureBackground.SuspendLayout();
			this.panelBackButtons.SuspendLayout();
			base.SuspendLayout();
			componentResourceManager.ApplyResources(base.labelTitle, "labelTitle");
			componentResourceManager.ApplyResources(base.pictureBackground, "pictureBackground");
			base.buttonClose.FlatAppearance.BorderSize = 0;
			componentResourceManager.ApplyResources(base.buttonClose, "buttonClose");
			componentResourceManager.ApplyResources(this.panelBackButtons, "panelBackButtons");
			this.panelBackButtons.Controls.Add(this.OKbutton);
			this.panelBackButtons.Controls.Add(this.buttonCancel);
			this.panelBackButtons.Name = "panelBackButtons";
			componentResourceManager.ApplyResources(this.OKbutton, "OKbutton");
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
			this.OKbutton.Image = null;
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
			componentResourceManager.ApplyResources(this.buttonCancel, "buttonCancel");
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
			this.buttonCancel.Image = null;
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
			componentResourceManager.ApplyResources(this.label12, "label12");
			this.label12.ForeColor = System.Drawing.Color.FromArgb(62, 101, 129);
			this.label12.Name = "label12";
			this.aveSingleChart.BackColor = System.Drawing.Color.SteelBlue;
			this.aveSingleChart.DragMarker = 0;
			this.aveSingleChart.DragMarkerEnabled = true;
			this.aveSingleChart.Lead = 0;
			componentResourceManager.ApplyResources(this.aveSingleChart, "aveSingleChart");
			this.aveSingleChart.MarkerDraged = false;
			this.aveSingleChart.Name = "aveSingleChart";
			this.aveSingleChart.NotesCount = 5;
			this.aveSingleChart.ShowMultiCycle = false;
			this.aveSingleChart.ShowQRSMarkers = true;
			this.aveSingleChart.ShowRest = true;
			this.aveSingleChart.ShowZoomCursor = false;
			this.aveSingleChart.XScale = 8f;
			this.aveSingleChart.YScale = 8f;
			componentResourceManager.ApplyResources(this.comboBoxSelectMiddleLead, "comboBoxSelectMiddleLead");
			this.comboBoxSelectMiddleLead.LeadSelected = 0;
			this.comboBoxSelectMiddleLead.Name = "comboBoxSelectMiddleLead";
			this.comboBoxSelectMiddleLead.OnClickControl += new GUIUtils.BSPLeadComboBox.ClickControl(comboBoxSelectMiddleLead_OnClickControl);
			this.panelSelectMiddleLead.BackColor = System.Drawing.Color.Transparent;
			componentResourceManager.ApplyResources(this.panelSelectMiddleLead, "panelSelectMiddleLead");
			this.panelSelectMiddleLead.LeadSelected = 0;
			this.panelSelectMiddleLead.LeadSelectedColor = System.Drawing.Color.FromArgb(166, 190, 209);
			this.panelSelectMiddleLead.Name = "panelSelectMiddleLead";
			this.panelSelectMiddleLead.OnChangeLead += new GUIUtils.BSPLeadPanel.ChangeLead(panelSelectMiddleLead_OnChangeLead);
			this.panelSelectMiddleLead.Click += new System.EventHandler(panelSelectMiddleLead_Click);
			base.AcceptButton = this.OKbutton;
			componentResourceManager.ApplyResources(this, "$this");
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(255, 255, 254);
			base.Controls.Add(this.panelSelectMiddleLead);
			base.Controls.Add(this.comboBoxSelectMiddleLead);
			base.Controls.Add(this.aveSingleChart);
			base.Controls.Add(this.panelBackButtons);
			base.Controls.Add(this.label12);
			base.Name = "QRSEditWin";
			base.ShowInTaskbar = false;
			base.Transparent = true;
			base.Load += new System.EventHandler(QRSEditWin_Load);
			base.Controls.SetChildIndex(this.label12, 0);
			base.Controls.SetChildIndex(base.pictureBackground, 0);
			base.Controls.SetChildIndex(this.panelBackButtons, 0);
			base.Controls.SetChildIndex(this.aveSingleChart, 0);
			base.Controls.SetChildIndex(this.comboBoxSelectMiddleLead, 0);
			base.Controls.SetChildIndex(this.panelSelectMiddleLead, 0);
			((System.ComponentModel.ISupportInitialize)base.pictureBackground).EndInit();
			base.pictureBackground.ResumeLayout(false);
			base.pictureBackground.PerformLayout();
			this.panelBackButtons.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
