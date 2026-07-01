using System.Collections;

namespace HyperQAnalysisRest.Events
{
	public class EventsManager
	{
		private static EventsManager _eventManager;

		private ArrayList _registered = new ArrayList();

		private EventsManager()
		{
		}

		public static EventsManager GetInstance()
		{
			if (_eventManager == null)
			{
				_eventManager = new EventsManager();
			}
			return _eventManager;
		}

		public void Register(IDataHandler handler)
		{
			_registered.Add(handler);
		}

		public void Publish(BaseEvent e)
		{
			IEnumerator enumerator = _registered.GetEnumerator();
			while (enumerator.MoveNext())
			{
				((IDataHandler)enumerator.Current).UpdateData(e);
			}
		}
	}
}
