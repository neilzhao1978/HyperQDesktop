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
			for (int num = 0; num < _maxReduction.Length; num++)
			{
				_maxReduction[num] = 0;
			}
			for (int num2 = 0; num2 < _displayEnv.Length; num2++)
			{
				_displayEnv[num2] = float.NaN;
				_displayHF[num2] = float.NaN;
			}
			for (int num3 = 0; num3 < BSPAppSettings.NUM_LEADS; num3++)
			{
				((RestHQGraph)_displayedGraphs[num3]).LoadHFData(_displayHF, HQHandler.HF_DATA_LEN);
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
			int num = HQHandler.HF_DATA_LEN - MARGIN * 2;
			float num2 = 0f;
			for (int num3 = 0; num3 < BSPAppSettings.NUM_LEADS; num3++)
			{
				float[] hFData = hQHandler.GetHFData(num3);
				for (int num4 = ARTIFACT; num4 < num; num4++)
				{
					if (Math.Abs(hFData[num4]) > num2)
					{
						num2 = Math.Abs(hFData[num4]);
					}
				}
			}
			for (int num5 = 0; num5 < BSPAppSettings.NUM_LEADS; num5++)
			{
				RestHQGraph restHQGraph = (RestHQGraph)_displayedGraphs[num5];
				float[] hFData2 = hQHandler.GetHFData(num5);
				int num6 = MARGIN;
				for (int num7 = ARTIFACT; num7 < num; num7++)
				{
					_displayHF[num6] = hFData2[num7];
					num6++;
				}
				float[] envData = hQHandler.GetEnvData(num5);
				int[] rQI = hQHandler.GetRQI();
				num6 = MARGIN + rQI[0];
				int num8 = rQI[1] - rQI[0];
				for (int num9 = 0; num9 < num8; num9++)
				{
					_displayEnv[num6 - ARTIFACT] = envData[num9];
					num6++;
				}
				int statusICMI = hQHandler.GetStatusICMI(num5);
				restHQGraph.SetStatus(statusICMI);
				if (statusICMI == 2)
				{
					restHQGraph.EnvData.Color = System.Drawing.Color.FromArgb(255, 165, 0); 
				}
				restHQGraph.LoadEnvData(_displayEnv, HQHandler.HF_DATA_LEN);
				restHQGraph.LoadHFData(_displayHF, HQHandler.HF_DATA_LEN, getAxisYValue(num2));
				int num10 = 0;
				int num11 = 0;
				if (num8 + 1 <= HQHandler.QRS_MAX_LEN - HQHandler.QRS_OFFSET)
				{
					num10 = firstIndex(_displayEnv) - HQHandler.QRS_OFFSET;
					if (num10 < 0)
					{
						num10 = 0;
					}
					num11 = num10 + HQHandler.QRS_MAX_LEN;
				}
				else if (num8 <= HQHandler.QRS_MAX_LEN)
				{
					num10 = firstIndex(_displayEnv) - (HQHandler.QRS_MAX_LEN - firstIndex(_displayEnv));
					num11 = num10 + HQHandler.QRS_MAX_LEN;
				}
				else if (num8 > HQHandler.QRS_MAX_LEN)
				{
					num10 = firstIndex(_displayEnv);
					num11 = num10 + HQHandler.QRS_MAX_LEN;
				}
				if (num11 >= HQHandler.HF_DATA_LEN)
				{
					num11 = HQHandler.HF_DATA_LEN - 1;
					num10 = HQHandler.QRS_MAX_LEN - HQHandler.QRS_OFFSET - 1;
				}
				if (num10 < 0)
				{
					num10 = 0;
				}
				if (num11 > _displayEnv.Length)
				{
					num11 = _displayEnv.Length;
				}
				ZoomMinimum = num10;
				ZoomMaximum = num11;
				restHQGraph.SetAxisXZoom(num10, num11);
				float relICMI = hQHandler.GetRelICMI(num5);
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
			for (int num = 0; num < data.Length; num++)
			{
				if (!float.IsNaN(data[num]))
				{
					return num;
				}
			}
			return 0;
		}

		private int lastIndex(float[] data)
		{
			for (int num = data.Length - 1; num >= 0; num--)
			{
				if (!float.IsNaN(data[num]))
				{
					return num;
				}
			}
			return data.Length - 1;
		}

		private void InitHQGraphs()
		{
			if (_displayedGraphs != null)
			{
				for (int num = 0; num < _displayedGraphs.Length; num++)
				{
					RestHQGraph obj = (RestHQGraph)_displayedGraphs[num];
					obj.InitChart();
					string lead = " " + BSPAppSettings.LEAD_NAMES[num];
					obj.AddLeadLabel(lead);
				}
			}
		}

		private double getAxisYValue(float peak)
		{
			return Math.Ceiling((double)peak / 4.0) * 4.0 + 2.0;
		}
	}
}
