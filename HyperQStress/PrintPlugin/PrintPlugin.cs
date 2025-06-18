using BspUniform1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintPlugin
{
    public static class Plugin
    {
        // Called by the host program to show the form
        public static void Show()
        {
            using (var f = new MedicalAnalysisForm())
                f.ShowDialog();
        }
    }
}
