using System;
using System.Collections.Generic;
using System.Threading;
using GUIUtils;
using HyperQAnalysisRest.Events;
using HyperQAnalysisRest.Settings;
using log4net;

namespace HyperQAnalysisRest.UI
{
	public class HQGUIHandler : BaseGUIHandler
	{
		protected delegate void StopCallback(object sender, EventArgs e);
		private HQHandler _hqHandler;
		private float[] _displayEnv = new float[HQHandler.HF_DATA_LEN];
		private float[] _displayHF = new float[HQHandler.HF_DATA_LEN];
		private int[] _maxReduction = new int[BSPAppSettings.NUM_LEADS];
		private static readonly ILog _log = LogManager.GetLogger(typeof(HQGUIHandler));
		private int MARGIN = 100;
		private int ARTIFACT = 20;

		public List<Lead> PositiveLeads { get; set; }

		public static int ZoomMinimum { get; set; }

		public static int ZoomMaximum { get; set; }

		public HQGUIHandler(HyperQWin handleWin)
			: base(handleWin)
		{
			ZoomMinimum = 0;
			ZoomMaximum = 500;
		}

		public override void UpdateData(BaseEvent e)
		{
			if (e is HQDataEvent && ((HQDataEvent)e).ReCalc)
			{
				Thread.Sleep(2000);
				_hyperQWin.Invoke(new ReloadCallback(ReLoad), "");
			}
		}

		public override bool Init()
		{
			base.Init();
			PositiveLeads = new List<Lead>();
			_hqHandler = DataManager.GetInstance().HQHandler;
			InitHQGraphs();
			for (int leadIndex = 0; leadIndex < _maxReduction.Length; leadIndex++)
			{
				_maxReduction[leadIndex] = 0;
			}
			for (int sampleIndex = 0; sampleIndex < _displayEnv.Length; sampleIndex++)
			{
				_displayEnv[sampleIndex] = float.NaN;
				_displayHF[sampleIndex] = float.NaN;
			}
			for (int leadIndex = 0; leadIndex < BSPAppSettings.NUM_LEADS; leadIndex++)
			{
				((RestHQGraph)_displayedGraphs[leadIndex]).LoadHFData(_displayHF, HQHandler.HF_DATA_LEN);
			}
			return true;
		}

		public override string GetSummaryHeader()
		{
			return null;
		}

		public override string GetSummary()
		{
			return null;
		}

		public override bool Load(string testID)
		{
			Init();
			InitHQGraphs();
			HQHandler hQHandler = DataManager.GetInstance().HQHandler;
			int usableLength = HQHandler.HF_DATA_LEN - MARGIN * 2;
			float peak = 0f;
			for (int leadIndex = 0; leadIndex < BSPAppSettings.NUM_LEADS; leadIndex++)
			{
				float[] hFData = hQHandler.GetHFData(leadIndex);
				for (int sampleIndex = ARTIFACT; sampleIndex < usableLength; sampleIndex++)
				{
					if (Math.Abs(hFData[sampleIndex]) > peak)
					{
						peak = Math.Abs(hFData[sampleIndex]);
					}
				}
			}
			for (int leadIndex = 0; leadIndex < BSPAppSettings.NUM_LEADS; leadIndex++)
			{
				RestHQGraph restHQGraph = (RestHQGraph)_displayedGraphs[leadIndex];
				float[] hFData2 = hQHandler.GetHFData(leadIndex);
				int destIndex = MARGIN;
				for (int sampleIndex = ARTIFACT; sampleIndex < usableLength; sampleIndex++)
				{
					_displayHF[destIndex] = hFData2[sampleIndex];
					destIndex++;
				}
				float[] envData = hQHandler.GetEnvData(leadIndex);
				int[] rQI = hQHandler.GetRQI();
				destIndex = MARGIN + rQI[0];
				int envLength = rQI[1] - rQI[0];
				for (int envIndex = 0; envIndex < envLength; envIndex++)
				{
					_displayEnv[destIndex - ARTIFACT] = envData[envIndex];
					destIndex++;
				}
				int statusICMI = hQHandler.GetStatusICMI(leadIndex);
				// HQ_COLOR_CURVES off: every envelope is drawn in the plain black of a negative
				// lead, so the ICMI classification shows up only in the per-lead label and the
				// summary. The classification itself is unaffected, and so is PositiveLeads below.
				int displayStatus = (BSPAppSettings.HQ_ColorCurves ? statusICMI : 0);
				restHQGraph.SetStatus(displayStatus);
				if (displayStatus == 2)
				{
					restHQGraph.EnvData.Color = System.Drawing.Color.FromArgb(255, 165, 0);
				}
				restHQGraph.LoadEnvData(_displayEnv, HQHandler.HF_DATA_LEN);
				restHQGraph.LoadHFData(_displayHF, HQHandler.HF_DATA_LEN, getAxisYValue(peak));
				int zoomStart = 0;
				int zoomEnd = 0;
				if (envLength + 1 <= HQHandler.QRS_MAX_LEN - HQHandler.QRS_OFFSET)
				{
					zoomStart = firstIndex(_displayEnv) - HQHandler.QRS_OFFSET;
					if (zoomStart < 0)
					{
						zoomStart = 0;
					}
					zoomEnd = zoomStart + HQHandler.QRS_MAX_LEN;
				}
				else if (envLength <= HQHandler.QRS_MAX_LEN)
				{
					zoomStart = firstIndex(_displayEnv) - (HQHandler.QRS_MAX_LEN - firstIndex(_displayEnv));
					zoomEnd = zoomStart + HQHandler.QRS_MAX_LEN;
				}
				else if (envLength > HQHandler.QRS_MAX_LEN)
				{
					zoomStart = firstIndex(_displayEnv);
					zoomEnd = zoomStart + HQHandler.QRS_MAX_LEN;
				}
				if (zoomEnd >= HQHandler.HF_DATA_LEN)
				{
					zoomEnd = HQHandler.HF_DATA_LEN - 1;
					zoomStart = HQHandler.QRS_MAX_LEN - HQHandler.QRS_OFFSET - 1;
				}
				if (zoomStart < 0)
				{
					zoomStart = 0;
				}
				if (zoomEnd > _displayEnv.Length)
				{
					zoomEnd = _displayEnv.Length;
				}
				ZoomMinimum = zoomStart;
				ZoomMaximum = zoomEnd;
				restHQGraph.SetAxisXZoom(zoomStart, zoomEnd);
				float relICMI = hQHandler.GetRelICMI(leadIndex);
				restHQGraph.UpdatHQLabel(relICMI);
				if (statusICMI == 1)
				{
					PositiveLeads.Add(new Lead(restHQGraph.LeadLabel.Trim(), relICMI));
				}
			}
			return true;
		}

		private int firstIndex(float[] data)
		{
			for (int i = 0; i < data.Length; i++)
			{
				if (!float.IsNaN(data[i]))
				{
					return i;
				}
			}
			return 0;
		}

		private int lastIndex(float[] data)
		{
			for (int i = data.Length - 1; i >= 0; i--)
			{
				if (!float.IsNaN(data[i]))
				{
					return i;
				}
			}
			return data.Length - 1;
		}

		private void InitHQGraphs()
		{
			if (_displayedGraphs != null)
			{
				for (int i = 0; i < _displayedGraphs.Length; i++)
				{
					RestHQGraph graph = (RestHQGraph)_displayedGraphs[i];
					graph.InitChart();
					string lead = " " + BSPAppSettings.LEAD_NAMES[i];
					graph.AddLeadLabel(lead);
				}
			}
		}

		private double getAxisYValue(float peak)
		{
			return Math.Ceiling((double)peak / 4.0) * 4.0 + 2.0;
		}
	}
}
