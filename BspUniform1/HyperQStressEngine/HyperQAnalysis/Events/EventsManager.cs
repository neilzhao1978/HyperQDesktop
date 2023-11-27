namespace HyperQAnalysis.Events
{
    using HyperQAnalysis;
    using System;
    using System.Collections;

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

        public void Publish(BaseEvent e)
        {
            IEnumerator enumerator = this._registered.GetEnumerator();
            while (enumerator.MoveNext())
            {
                ((IDataHandler) enumerator.Current).UpdateData(e);
            }
        }

        public void Register(IDataHandler handler)
        {
            this._registered.Add(handler);
        }
    }
}

