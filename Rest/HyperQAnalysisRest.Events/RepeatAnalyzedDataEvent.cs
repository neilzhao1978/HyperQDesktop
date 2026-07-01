using AlgorithmInterface;

namespace HyperQAnalysisRest.Events
{
	public class RepeatAnalyzedDataEvent : BaseEvent
	{
		private SegmentData _segData;

		private bool _begin;

		private bool _end;

		public SegmentData SegmentData => _segData;

		public bool End
		{
			get
			{
				return _end;
			}
			set
			{
				_end = value;
			}
		}

		public bool Begin
		{
			get
			{
				return _begin;
			}
			set
			{
				_begin = value;
			}
		}

		public RepeatAnalyzedDataEvent(ref SegmentData segData, bool end)
		{
			_segData = segData;
			_begin = true;
			_end = end;
		}

		public void SetSegmentData(ref SegmentData segData)
		{
			_segData = segData;
		}
	}
}
