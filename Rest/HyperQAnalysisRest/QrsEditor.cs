using System;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BSPResources;
using CommonUtils;
using GUIUtils;
using GUIUtils.BSPChart;
using HyperQAnalysisRest.Settings;
using Persistence.DataObj;

namespace HyperQAnalysisRest
{
	public class QrsEditor : Form
	{
		private float[][] _longAveECGData = new float[BSPAppSettings.NUM_LEADS][];
		private float[] _qrsPos;
		private float[] _qrsPosOriginal;
		private float _inc;
		private int _prMousePosition;
		private bool _inDrag;
		private SingleAveECGChart _aveSingleChart;
		private BSPLeadPanel _panelSelectMiddleLead;
		private BSPLeadComboBox _comboBoxSelectMiddleLead;
		private RestHQGraph restHQGraph1;
		private Cursor _cursor;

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

		public float[] QrsPosOriginal => _qrsPosOriginal;

		public bool InDrag
		{
			get
			{
				return _inDrag;
			}
			set
			{
				_inDrag = value;
			}
		}

		public bool Init(Cursor cursor, SingleAveECGChart aveSingleChart, BSPLeadPanel panelSelectMiddleLead, BSPLeadComboBox comboBoxSelectMiddleLead)
		{
			bool success = true;
			try
			{
				_cursor = cursor;
				_aveSingleChart = aveSingleChart;
				_panelSelectMiddleLead = panelSelectMiddleLead;
				_comboBoxSelectMiddleLead = comboBoxSelectMiddleLead;
				_aveSingleChart.OnBeginDragMarker += OnDragQRSMarker;
				_aveSingleChart.OnDragMarker += OnDragQRSMarker;
				_aveSingleChart.OnEndDragMarker += OnDragQRSMarker;
				_comboBoxSelectMiddleLead.OnClickControl += comboBoxSelectMiddleLead_OnClickControl;
				_panelSelectMiddleLead.OnChangeLead += panelSelectMiddleLead_OnChangeLead;
				_panelSelectMiddleLead.Click += panelSelectMiddleLead_Click;
			}
			catch
			{
				success = false;
			}
			return success;
		}

		public void Clear()
		{
			_aveSingleChart.Signal.SetPoint(0, float.NaN);
			_aveSingleChart.Note(1).Text = "";
			_aveSingleChart.Invalidate();
			_comboBoxSelectMiddleLead.Visible = false;
		}

		public bool Refresh(int[] qrs, LongAveECGData longAveECGData)
		{
			bool success = true;
			try
			{
				_comboBoxSelectMiddleLead.Visible = false;
				_aveSingleChart.Visible = false;
				_prMousePosition = 0;
				_qrsPos = new float[2];
				_qrsPos[0] = (float)qrs[0] / 4f;
				_qrsPos[1] = (float)qrs[1] / 4f;
				_qrsPosOriginal = _qrsPos;
				float numerator = 1f;
				float denominator = 4f;
				_inc = numerator / denominator;
				int dataIndex = 0;
				for (int leadIndex = 0; leadIndex < BSPAppSettings.NUM_LEADS; leadIndex++)
				{
					_longAveECGData[leadIndex] = new float[BSPAppSettings.LONG_AVE_LEN];
					for (int sampleIndex = 0; sampleIndex < BSPAppSettings.LONG_AVE_LEN; sampleIndex++)
					{
						_longAveECGData[leadIndex][sampleIndex] = longAveECGData.Data[dataIndex];
						dataIndex++;
					}
				}
				_aveSingleChart.Markers.SetPosition(0, _qrsPos[0], 0f);
				_aveSingleChart.Markers.SetPosition(1, _qrsPos[1], 0f);
				viewDuration();
				SetSelectedMiddleLead(9);
			}
			catch
			{
				success = false;
			}
			return success;
		}

		private void SetSelectedMiddleLead(int lead)
		{
			_comboBoxSelectMiddleLead.LeadSelected = lead;
			_aveSingleChart.Lead = lead;
			SetRestData(_longAveECGData[lead], lead, 60f);
		}

		private unsafe void SetRestData(float[] restAveData, int lead, float heartRate)
		{
			try
			{
				int pointCount = (int)(60000f / (heartRate * 4f));
				int startIndex = 125 - pointCount / 3;
				if (startIndex < 0 || startIndex >= restAveData.Length || lead != _aveSingleChart.Lead)
				{
					return;
				}
				fixed (float* values = &restAveData[startIndex])
				{
					if (float.IsNaN(restAveData[0]))
					{
						_aveSingleChart.Signal.SetPoint(0, float.NaN);
					}
					else
					{
						_aveSingleChart.Signal.IndexDisplacement = pointCount / 3;
						_aveSingleChart.Signal.SetPointArray(values, pointCount);
					}
				}
				_aveSingleChart.Invalidate();
			}
			catch (Exception)
			{
			}
		}

		private void OnDragQRSMarker(object sender, EventArgs e)
		{
			_inDrag = true;
			MultiAveChart multiAveChart = (MultiAveChart)sender;
			float rightDelta = Control.MousePosition.X - _prMousePosition;
			float leftDelta = _prMousePosition - Control.MousePosition.X;
			if (_prMousePosition != 0)
			{
				if (multiAveChart.DragMarker == 0)
				{
					if (Control.MousePosition.X > _prMousePosition)
					{
						if (_qrsPos[0] < -0.5f)
						{
							_qrsPos[0] += rightDelta / 2f;
						}
					}
					else
					{
						_qrsPos[0] -= leftDelta / 2f;
					}
				}
				else if (Control.MousePosition.X > _prMousePosition)
				{
					_qrsPos[1] += rightDelta / 2f;
				}
				else if (_qrsPos[1] > 0.5f)
				{
					_qrsPos[1] -= leftDelta / 2f;
				}
			}
			_prMousePosition = Control.MousePosition.X;
			_aveSingleChart.Markers.SetPosition(0, _qrsPos[0], 0f);
			_aveSingleChart.Markers.SetPosition(1, _qrsPos[1], 0f);
			viewDuration();
		}

		private void viewDuration()
		{
			int qrsDuration = (int)Math.Floor((double)(_aveSingleChart.Markers.GetPosition(1).X - _aveSingleChart.Markers.GetPosition(0).X) + 0.25) * 4 + TestManager.GetInstance().GetQRSDuration() % 4;
			_aveSingleChart.Note(1).Text = Texts.QRSDuration + qrsDuration + $" {Texts.Milliseconds}";
		}

		private void comboBoxSelectMiddleLead_OnClickControl(object sender)
		{
			_panelSelectMiddleLead.LeadSelected = _comboBoxSelectMiddleLead.LeadSelected;
			_panelSelectMiddleLead.Visible = !_panelSelectMiddleLead.Visible;
			if (_panelSelectMiddleLead.Visible)
			{
				Cursor.Position = new Point(Cursor.Position.X, Cursor.Position.Y + 15);
			}
		}

		private void panelSelectMiddleLead_Click(object sender, EventArgs e)
		{
			_panelSelectMiddleLead.Visible = false;
		}

		private void panelSelectMiddleLead_OnChangeLead(object sender, int lead)
		{
			SetSelectedMiddleLead(lead);
		}

		private void WriteData(object data)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine($"{DateTime.Now:MM/dd/yy HH:mm:ss.fff} {data}");
			FileCommands.AppendTextToFile("C:\\Temp\\Roei\\CustomLog.txt", stringBuilder.ToString());
		}

		private void InitializeComponent()
		{
			this.restHQGraph1 = new GUIUtils.RestHQGraph();
			((System.ComponentModel.ISupportInitialize)this.restHQGraph1).BeginInit();
			base.SuspendLayout();
			this.restHQGraph1.GraphLocation = GUIUtils.BSPGraph.GRAPH_LOCATION.Level_1;
			this.restHQGraph1.Location = new System.Drawing.Point(0, 0);
			this.restHQGraph1.Name = "restHQGraph1";
			this.restHQGraph1.TabIndex = 0;
			base.ClientSize = new System.Drawing.Size(278, 244);
			base.Name = "QrsEditor";
			((System.ComponentModel.ISupportInitialize)this.restHQGraph1).EndInit();
			base.ResumeLayout(false);
		}
	}
}
