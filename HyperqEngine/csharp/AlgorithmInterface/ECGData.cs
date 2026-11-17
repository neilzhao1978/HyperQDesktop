using System;
using System.Globalization;
using System.IO;

namespace AlgorithmInterface
{
    /// <summary>
    /// The 12 leads the device readers (DAQInterface's *DataTransform) fill and <see cref="HyperQEngineAdaptor.SetData"/>
    /// takes: one float buffer of <c>bufferSize</c> samples per lead and a pacemaker flag per sample.
    /// </summary>
    public class ECGData
    {
        private const int LeadCount = 12;
        private readonly int _leadSize;
        private int _numSamples;
        private DateTime _timeTag;
        private readonly NativeFloatArrays _leads;
        private readonly NativeBuffer _pacemakerIndicator;

        public ECGData(int bufferSize)
        {
            _leadSize = bufferSize;
            _leads = new NativeFloatArrays(LeadCount, bufferSize);
            _pacemakerIndicator = new NativeBuffer(bufferSize);
        }

        public void SetTimeTag(DateTime timeTag) { _timeTag = timeTag; }

        public void SetNumSamples(int numSamples) { _numSamples = numSamples; }

        public DateTime GetTimeTag() { return _timeTag; }

        public unsafe float* GetLead(int lead) { return _leads[lead]; }

        public int GetLeadSize() { return _leadSize; }

        public unsafe float** GetAllLeads() { return _leads.Table; }

        public unsafe bool* GetPacemakerIndicator() { return (bool*)_pacemakerIndicator.Pointer; }

        public int GetNumSamples() { return _numSamples; }

        /// <summary>Debug dump of the buffer (the original wrote a text file in the working directory).</summary>
        public unsafe void OutToFile()
        {
            using (var w = new StreamWriter("ECGData.txt", false))
            {
                w.WriteLine("LeadSize " + _leadSize);
                w.WriteLine("NumSamples " + _numSamples);
                bool* pacemaker = GetPacemakerIndicator();
                for (int i = 0; i < _leadSize; i++) w.Write(pacemaker[i] ? "1 " : "0 ");
                w.WriteLine();
                for (int lead = 0; lead < LeadCount; lead++)
                {
                    float* p = _leads[lead];
                    for (int i = 0; i < _leadSize; i++) w.Write(p[i].ToString("R", CultureInfo.InvariantCulture) + " ");
                    w.WriteLine();
                }
            }
        }
    }
}
