namespace HyperQAnalysis.Events
{
    using AlgorithmInterface;
    using System;

    public class AnalyzedDataEvent : BaseEvent
    {
        private AlgorithmInterface.SegmentData _segData;

        public AnalyzedDataEvent(ref AlgorithmInterface.SegmentData segData)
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
    }
}

