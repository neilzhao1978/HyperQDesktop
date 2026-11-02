namespace HyperQAnalysis
{
    using System;
    using System.Windows.Forms;

     class MouseWheelFilter : IMessageFilter
    {
        public bool PreFilterMessage(ref Message m)
        {
            return (m.Msg == 0x20a);
        }
    }
}

