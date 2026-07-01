using AlgorithmInterface;

namespace HyperQAnalysisRest.Events
{
	public class AnalyzedDataEvent : BaseEvent
	{
		private SegmentData _segData;

		public SegmentData SegmentData => _segData;

		public AnalyzedDataEvent(ref SegmentData segData)
		{
			_segData = segData;
		}
	}
}
