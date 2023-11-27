namespace HyperQAnalysis
{
    using HyperQAnalysis.Events;
    using System;

    public interface IDataHandler
    {
        bool Init();
        bool Load(string testID);
        void UpdateData(BaseEvent e);
    }
}

