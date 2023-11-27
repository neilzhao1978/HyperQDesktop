namespace HyperQAnalysis.Events
{
    using AlgorithmInterface;
    using System;

    public class RepeatAnalyzedDataEvent : BaseEvent
    {
        private AlgorithmInterface.SegmentData _segData;
        private bool _begin;
        private bool _end;

        public RepeatAnalyzedDataEvent(ref AlgorithmInterface.SegmentData segData, bool end)
        {
            this._segData = segData;
            this._begin = true;
            this._end = end;
        }

        public void SetSegmentData(ref AlgorithmInterface.SegmentData segData)
        {
            this._segData = segData;
        }

        public AlgorithmInterface.SegmentData SegmentData
        {
            get
            {
                return this._segData;
            }
        }

        public bool End
        {
            get
            {
                return this._end;
            }
            set
            {
                this._end = value;
            }
        }

        public bool Begin
        {
            get
            {
                return this._begin;
            }
            set
            {
                this._begin = value;
            }
        }
    }
}

