namespace HyperQAnalysis
{
    using AlgorithmInterface;
    using HyperQAnalysis.Events;
    using log4net;
    using Persistence.DataObj;
    using System;
    using System.Collections.Generic;

    public class LeadResultHandler : BaseDataHandler
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(LeadResultHandler));
        public static string[] LEAD_NAMES = new string[] { "I", "II", "III", "aVR", "aVL", "aVF", "V1", "V2", "V3", "V4", "V5", "V6" };
        public static int NUM_LEADS = 12;
        private List<LeadResult> _leadResult = new List<LeadResult>();

        public LeadResultHandler()
        {
            try
            {
                if (this._leadResult == null)
                {
                    base.Init();
                }
            }
            catch (Exception exception)
            {
                _log.Error(exception);
            }
        }

        private void AddData(SegmentData segmentData)
        {
        }

        private float get_signal_quality(int leadnum)
        {
            float num = 0f;
            int num2 = 0;
            float[] rMSData = DataManager.GetInstance().HQHandler.GetRMSData(leadnum);
            int numSegments = DataManager.GetInstance().HQHandler.GetNumSegments();
            for (int i = 0; i < numSegments; i++)
            {
                if (double.IsNaN((double) rMSData[i]))
                {
                    num2++;
                }
            }
            if (numSegments > 0)
            {
                num = 1f - (((float) num2) / ((float) numSegments));
            }
            return (float) Math.Round((double) num, 2);
        }

        public List<LeadResult> GetLeadResultObj()
        {
            return this._leadResult;
        }

        public override bool Load(string testID)
        {
            return true;
        }

        public override void Save()
        {
        }

        public void update_lead_results()
        {
            LeadResult item = null;
            this._leadResult.Clear();
            for (int i = 0; i < NUM_LEADS; i++)
            {
                item = new LeadResult {
                    Name = LEAD_NAMES[i],
                    AbsoluteDecrease = DataManager.GetInstance().HQHandler.GetRCQDiff(i),
                    RelativeDecrease = DataManager.GetInstance().HQHandler.GetRCQRel(i),
                    SignalQuality = this.get_signal_quality(i)
                };
                this._leadResult.Add(item);
            }
        }

        public override void UpdateData(BaseEvent e)
        {
            if (e is AnalyzedDataEvent)
            {
                AnalyzedDataEvent event2 = (AnalyzedDataEvent) e;
                if (event2.SegmentData != null)
                {
                    this.AddData(event2.SegmentData);
                }
            }
        }

        public List<LeadResult> LeadResultsObj
        {
            get
            {
                return this._leadResult;
            }
            set
            {
                this._leadResult = value;
            }
        }
    }
}

