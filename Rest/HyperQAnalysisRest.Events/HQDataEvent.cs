namespace HyperQAnalysisRest.Events
{
	internal class HQDataEvent : BaseEvent
	{
		private readonly bool _posLeads;

		private readonly int _numVals;

		private bool _recalc;

		public bool PositiveLeads => _posLeads;

		public int NumVals => _numVals;

		public bool ReCalc
		{
			get
			{
				return _recalc;
			}
			set
			{
				_recalc = value;
			}
		}

		public HQDataEvent(int numVals, bool positiveLeads)
		{
			_numVals = numVals;
			_posLeads = positiveLeads;
		}
	}
}
