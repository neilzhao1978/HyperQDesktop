namespace HyperQAnalysis
{
    using HyperQAnalysis.Events;
    using System;

    public abstract class BaseDataHandler : IDataHandler
    {
        protected bool _registered;
        protected int _numVals = 1;
        protected static readonly int MAX_DATA_LEN = 360;

        protected BaseDataHandler()
        {
        }

        public virtual bool Init()
        {
            if (!this._registered)
            {
                EventsManager.GetInstance().Register(this);
                this._registered = true;
            }
            this._numVals = 1;
            return true;
        }

        public abstract bool Load(string testID);
        public abstract void Save();
        public virtual void SaveData(object obj)
        {
        }

        public abstract void UpdateData(BaseEvent e);

        public int NumVals
        {
            get
            {
                return this._numVals;
            }
        }

        public enum LEAD_STATUS
        {
            PostureChange = -2,
            Noisy = -1,
            Negative = 0,
            Positive = 1,
            NA = 2
        }
    }
}

