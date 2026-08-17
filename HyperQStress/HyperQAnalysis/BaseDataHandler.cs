using HyperQAnalysis.Events;

namespace HyperQAnalysis
{
	public abstract class BaseDataHandler : IDataHandler
	{
		public enum LEAD_STATUS
		{
			PostureChange = -2,
			Noisy,
			Negative,
			Positive,
			NA
		}

		protected bool _registered;

		protected int _numVals = 1;

		protected static readonly int MAX_DATA_LEN = 360;

		public int NumVals => _numVals;

		public virtual bool Init()
		{
			if (!_registered)
			{
				EventsManager.GetInstance().Register(this);
				_registered = true;
			}
			_numVals = 1;
			return true;
		}

		public abstract bool Load(string testID);

		public abstract void UpdateData(BaseEvent e);

		public abstract void Save();

		public virtual void SaveData(object obj)
		{
		}
	}
}
