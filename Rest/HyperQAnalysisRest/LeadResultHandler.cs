using System;
using System.Collections.Generic;
using AlgorithmInterface;
using HyperQAnalysisRest.Events;
using log4net;
using Persistence.DataObj;

namespace HyperQAnalysisRest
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
			catch (Exception message)
			{
				_log.Error(message);
			}
		}

		public override void Save()
		{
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
				leadResult.RAZ = (float)Math.Round(DataManager.GetInstance().HQHandler.GetRelICMI(i), 2);
				_leadResult.Add(leadResult);
			}
		}
	}
}
