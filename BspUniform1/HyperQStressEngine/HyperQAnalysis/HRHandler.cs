namespace HyperQAnalysis
{
    using AlgorithmInterface;
    using HyperQAnalysis.Events;
    using log4net;
    using Persistence.DataObj;
    using System;

    public class HRHandler : BaseDataHandler
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(HRHandler));
        private Persistence.DataObj.HRTrend _hrTrend;

        private void AddData(SegmentData segData)
        {
            if (segData == null)
            {
                int length = this._hrTrend.ValData.Length;
                if (length < base._numVals)
                {
                    length = Math.Max(2 * length, base._numVals);
                    this.ReallocateSpace(length);
                }
                this._hrTrend.ValData[base._numVals - 1] = float.NaN;
                this._hrTrend.NoisyData[base._numVals - 1] = float.NaN;
            }
            else
            {
                int numSegment = segData.GetNumSegment();
                int length = this._hrTrend.ValData.Length;
                if (length < Math.Max(base._numVals, numSegment))
                {
                    length = Math.Max(2 * length, Math.Max(base._numVals, numSegment));
                    this.ReallocateSpace(length);
                }
                while (numSegment > base._numVals)
                {
                    this._hrTrend.ValData[base._numVals - 1] = float.NaN;
                    this._hrTrend.NoisyData[base._numVals - 1] = float.NaN;
                    base._numVals++;
                }
                float hRVal = segData.GetHRVal();
                float noisyHRVal = segData.GetNoisyHRVal();
                if (hRVal == EngineSettings.ES_INVALID_HR)
                {
                    hRVal = float.NaN;
                }
                if (noisyHRVal == EngineSettings.ES_INVALID_HR)
                {
                    noisyHRVal = float.NaN;
                }
                this._hrTrend.ValData[base._numVals - 1] = hRVal;
                this._hrTrend.NoisyData[base._numVals - 1] = noisyHRVal;
            }
            base._numVals++;
            this._hrTrend.NumOfSamples = base._numVals;
        }

        public int GetAlgTargetHR()
        {
            int patientAge = TestManager.GetInstance().GetPatientAge();
            patientAge = Math.Max(0, patientAge);
            if (patientAge > 150)
            {
                patientAge = 0;
            }
            return (220 - patientAge);
        }

        public float[] GetHRData()
        {
            return this._hrTrend.ValData;
        }

        public float GetHRData(int index)
        {
            float naN = float.NaN;
            if (((this._hrTrend.ValData != null) && (index >= 0)) && (index < this._hrTrend.ValData.Length))
            {
                naN = this._hrTrend.ValData[index];
            }
            return naN;
        }

        public bool[] GetIsNoisy()
        {
            bool[] flagArray = new bool[base._numVals];
            for (int i = 0; i < base._numVals; i++)
            {
                if (float.IsNaN(this._hrTrend.ValData[i]))
                {
                    flagArray[i] = true;
                }
                else
                {
                    flagArray[i] = false;
                }
            }
            return flagArray;
        }

        public int GetMaxHR()
        {
            float num = 0f;
            for (int i = 0; i < base._numVals; i++)
            {
                float num3 = this._hrTrend.NoisyData[i];
                if (num3 > num)
                {
                    num = num3;
                }
            }
            return (int) num;
        }

        public float[] GetNoisyHRData()
        {
            return this._hrTrend.NoisyData;
        }

        public float GetNoisyHRData(int index)
        {
            float naN = float.NaN;
            if (((this._hrTrend.NoisyData != null) && (index >= 0)) && (this._hrTrend.NoisyData.Length > index))
            {
                naN = this._hrTrend.NoisyData[index];
            }
            return naN;
        }

        public override bool Init()
        {
            base.Init();
            this.ReallocateSpace(BaseDataHandler.MAX_DATA_LEN);
            for (int i = 0; i < BaseDataHandler.MAX_DATA_LEN; i++)
            {
                this._hrTrend.ValData[i] = float.NaN;
                this._hrTrend.NoisyData[i] = float.NaN;
            }
            return true;
        }

        public override bool Load(string testID)
        {
            return true;
        }

        private void ReallocateSpace(int count)
        {
            if (this._hrTrend == null)
            {
                this._hrTrend = new Persistence.DataObj.HRTrend();
                this._hrTrend.ValData = new float[count];
                this._hrTrend.NoisyData = new float[count];
            }
            int length = this._hrTrend.ValData.Length;
            if (length < count)
            {
                float[] valData = this._hrTrend.ValData;
                float[] noisyData = this._hrTrend.NoisyData;
                Array.Resize<float>(ref valData, count);
                Array.Resize<float>(ref noisyData, count);
                this._hrTrend.ValData = valData;
                this._hrTrend.NoisyData = noisyData;
                for (int i = length; i < count; i++)
                {
                    this._hrTrend.ValData[i] = float.NaN;
                    this._hrTrend.NoisyData[i] = float.NaN;
                }
            }
        }

        public override void Save()
        {
        }

        public override void UpdateData(BaseEvent e)
        {
            if (e is AnalyzedDataEvent)
            {
                SegmentData segmentData = ((AnalyzedDataEvent) e).SegmentData;
                this.AddData(segmentData);
            }
        }

        public Persistence.DataObj.HRTrend HRTrend
        {
            get
            {
                return this._hrTrend;
            }
            set
            {
                this._hrTrend = value;
                base._numVals = this._hrTrend.NumOfSamples;
            }
        }
    }
}

