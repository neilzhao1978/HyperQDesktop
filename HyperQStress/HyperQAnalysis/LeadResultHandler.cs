using System;
using System.Collections.Generic;
using AlgorithmInterface;
using HyperQAnalysis.Events;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis
{
	public class LeadResultHandler : BaseDataHandler
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(LeadResultHandler));

		public static string[] LEAD_NAMES = new string[12]
		{
			"I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4",
			"V5", "V6"
		};
		public static int NUM_LEADS = 12;
		private List<LeadResult> _leadResult = new List<LeadResult>();

		public List<LeadResult> LeadResultsObj
		{
			get
			{
				return _leadResult;
			}
			set
			{
				_leadResult = value;
			}
		}

		public LeadResultHandler()
		{
			try
			{
				if (_leadResult == null)
				{
					base.Init();
				}
			}
			catch (Exception ex)
			{
				_log.Error(ex);
			}
		}

		public override void Save()
		{
		}

		public override bool Load(string testID)
		{
			return true;
		}

		public override void UpdateData(BaseEvent e)
		{
			if (e is AnalyzedDataEvent)
			{
				AnalyzedDataEvent analyzedDataEvent = (AnalyzedDataEvent)e;
				if (analyzedDataEvent.SegmentData != null)
				{
					AddData(analyzedDataEvent.SegmentData);
				}
			}
		}

		private void AddData(SegmentData segmentData)
		{
		}

		public List<LeadResult> GetLeadResultObj()
		{
			return _leadResult;
		}

		public void update_lead_results()
		{
			LeadResult leadResult = null;
			_leadResult.Clear();
			for (int i = 0; i < NUM_LEADS; i++)
			{
				leadResult = new LeadResult();
				leadResult.Name = LEAD_NAMES[i];
				leadResult.AbsoluteDecrease = DataManager.GetInstance().HQHandler.GetRCQDiff(i);
				leadResult.RelativeDecrease = DataManager.GetInstance().HQHandler.GetRCQRel(i);
				leadResult.SignalQuality = get_signal_quality(i);
				_leadResult.Add(leadResult);
			}
		}

		private float get_signal_quality(int leadnum)
		{
			float quality = 0f;
			int nanSegmentCount = 0;
			float[] rMSData = DataManager.GetInstance().HQHandler.GetRMSData(leadnum);
			int numSegments = DataManager.GetInstance().HQHandler.GetNumSegments();
			for (int i = 0; i < numSegments; i++)
			{
				if (double.IsNaN(rMSData[i]))
				{
					nanSegmentCount++;
				}
			}
			if (numSegments > 0)
			{
				quality = 1f - (float)nanSegmentCount / (float)numSegments;
			}
			return (float)Math.Round(quality, 2);
		}
	}
}
