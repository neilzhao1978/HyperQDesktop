using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;
using GUIUtils;
using GUIUtils.BSPChart;
using HyperQAnalysis.Properties;
using HyperQAnalysis.Settings;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis.UI.Dialogs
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
			LayoutDialog();
		}

		private void LayoutDialog()
		{
			// The designer left the title "Select Patient" and English buttons.
			labelTitle.Text = Texts.QRSEdit;
			OKbutton.Text = Texts.OK;
			buttonCancel.Text = Texts.Cancel;
			DialogLayout layout = new DialogLayout(this);
			layout.Row(comboBoxSelectMiddleLead);
			comboBoxSelectMiddleLead.Margin = new Padding(0, 0, 0, 8);
			layout.Row(aveSingleChart);
			layout.Buttons(OKbutton, buttonCancel);
			layout.Finish();
			// The lead list drops down over the dialog, below the lead box.
			base.Controls.Add(panelSelectMiddleLead);
			panelSelectMiddleLead.BringToFront();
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
			bool initSucceeded = true;
			try
			{
				_qrsPos = new float[2];
				_qrsPos[0] = (float)qrs[0] / 4f;
				_qrsPos[1] = (float)qrs[1] / 4f;
				float incNumerator = 1f;
				float incDenominator = 4f;
				_inc = incNumerator / incDenominator;
				int dataIndex = 0;
				for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
				{
					_longAveECGData[i] = new float[BSPAppSettings.LONG_AVE_LEN];
					for (int j = 0; j < BSPAppSettings.LONG_AVE_LEN; j++)
					{
						_longAveECGData[i][j] = longAveECGData.Data[dataIndex];
						dataIndex++;
					}
				}
			}
			catch
			{
				initSucceeded = false;
			}
			return initSucceeded;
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
			_ = aveSingleChart.Markers.GetPosition(0).X;
			_ = aveSingleChart.Markers.GetPosition(1).X;
			int qrsDurationRemainder = TestManager.GetInstance().GetQRSDuration() % 4;
			int qrsDurationMs = (int)(aveSingleChart.Markers.GetPosition(1).X - aveSingleChart.Markers.GetPosition(0).X) * 4 + TestManager.GetInstance().GetQRSDuration() % 4;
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
			panelSelectMiddleLead.Location = PointToClient(comboBoxSelectMiddleLead.PointToScreen(new Point(0, comboBoxSelectMiddleLead.Height)));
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
				int samplesPerBeat = (int)(60000f / (heartRate * 4f));
				int startIndex = 125 - samplesPerBeat / 3;
				if (startIndex < 0 || startIndex >= restAveData.Length || lead != aveSingleChart.Lead)
				{
					return;
				}
				fixed (float* values = &restAveData[startIndex])
				{
					if (float.IsNaN(restAveData[0]))
					{
						aveSingleChart.Signal.SetPoint(0, float.NaN);
					}
					else
					{
						aveSingleChart.Signal.IndexDisplacement = samplesPerBeat / 3;
						aveSingleChart.Signal.SetPointArray(values, samplesPerBeat);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysis.UI.Dialogs.QRSEditWin));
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
			this.OKbutton.BackgroundImage = HyperQAnalysis.Properties.Resources._902_btn_opencancel;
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
			this.OKbutton.ImageMouseOver = HyperQAnalysis.Properties.Resources._902_btn_opencancel_MO;
			this.OKbutton.ImageNormal = HyperQAnalysis.Properties.Resources._902_btn_opencancel;
			this.OKbutton.ImagePressed = HyperQAnalysis.Properties.Resources._902_btn_opencancel_P;
			this.OKbutton.Name = "OKbutton";
			this.OKbutton.OffsetPressedContent = true;
			this.OKbutton.PressedDisable = 0;
			this.OKbutton.Shape = GUIUtils.BtnShape.Rectangle;
			this.OKbutton.StretchImage = false;
			this.OKbutton.UseVisualStyleBackColor = false;
			this.OKbutton.Click += new System.EventHandler(OKbutton_Click);
			this.buttonCancel.BackColor = System.Drawing.Color.Transparent;
			this.buttonCancel.BackgroundImage = HyperQAnalysis.Properties.Resources._902_btn_opencancel;
			resources.ApplyResources(this.buttonCancel, "buttonCancel");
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
			this.buttonCancel.ImageMouseOver = HyperQAnalysis.Properties.Resources._902_btn_opencancel_MO;
			this.buttonCancel.ImageNormal = HyperQAnalysis.Properties.Resources._902_btn_opencancel;
			this.buttonCancel.ImagePressed = HyperQAnalysis.Properties.Resources._902_btn_opencancel_P;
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
			this.aveSingleChart.BackColor = System.Drawing.Color.SteelBlue;
			this.aveSingleChart.DragMarkerEnabled = true;
			this.aveSingleChart.Lead = 0;
			resources.ApplyResources(this.aveSingleChart, "aveSingleChart");
			this.aveSingleChart.MarkerDraged = false;
			this.aveSingleChart.Name = "aveSingleChart";
			this.aveSingleChart.NotesCount = 5;
			this.aveSingleChart.ShowMultiCycle = false;
			this.aveSingleChart.ShowQRSMarkers = true;
			this.aveSingleChart.ShowRest = true;
			this.aveSingleChart.ShowZoomCursor = false;
			this.aveSingleChart.XScale = 8f;
			this.aveSingleChart.YScale = 8f;
			resources.ApplyResources(this.comboBoxSelectMiddleLead, "comboBoxSelectMiddleLead");
			this.comboBoxSelectMiddleLead.LeadSelected = 0;
			this.comboBoxSelectMiddleLead.Name = "comboBoxSelectMiddleLead";
			this.comboBoxSelectMiddleLead.OnClickControl += new GUIUtils.BSPLeadComboBox.ClickControl(comboBoxSelectMiddleLead_OnClickControl);
			this.panelSelectMiddleLead.BackColor = System.Drawing.Color.Transparent;
			resources.ApplyResources(this.panelSelectMiddleLead, "panelSelectMiddleLead");
			this.panelSelectMiddleLead.LeadSelected = 0;
			this.panelSelectMiddleLead.LeadSelectedColor = System.Drawing.Color.FromArgb(166, 190, 209);
			this.panelSelectMiddleLead.Name = "panelSelectMiddleLead";
			this.panelSelectMiddleLead.OnChangeLead += new GUIUtils.BSPLeadPanel.ChangeLead(panelSelectMiddleLead_OnChangeLead);
			this.panelSelectMiddleLead.Click += new System.EventHandler(panelSelectMiddleLead_Click);
			base.AcceptButton = this.OKbutton;
			resources.ApplyResources(this, "$this");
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
