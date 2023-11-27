namespace HyperQAnalysis.Events
{
    using System;

     class HQDataEvent : BaseEvent
    {
        private readonly bool _posLeads;
        private readonly int _numVals;
        private bool _recalc;

        public HQDataEvent(int numVals, bool positiveLeads)
        {
            this._numVals = numVals;
            this._posLeads = positiveLeads;
        }

        public bool PositiveLeads
        {
            get
            {
                return this._posLeads;
            }
        }

        public int NumVals
        {
            get
            {
                return this._numVals;
            }
        }

        public bool ReCalc
        {
            get
            {
                return this._recalc;
            }
            set
            {
                this._recalc = value;
            }
        }
    }
}

