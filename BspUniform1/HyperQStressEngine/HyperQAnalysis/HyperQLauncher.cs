namespace HyperQAnalysis
{
    using AlgorithmInterface;
    using BSPResources;
    using CommonUtils;
    using HyperQAnalysis.Settings;
    using HyperQAnalysis.TestMetaDataParsers;
    using log4net;
    using log4net.Config;

    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.IO;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using System.Security.Cryptography;
    using System.Text;
    using System.Windows.Forms;

    static class HyperQLauncher
    {
        [STAThread]
        private static void Main(string[] args)
        {
            try
            {
                if(true || args[0] == "-x" && args.Length == 2)
                {
                    DateTime dateTimeBegin = DateTime.Now;
                    string bspFile;
                    var x = "D:/testData/1.xml";
                    TestManager.GetInstance().PrepareMetaData(x);
                    TestManager.GetInstance().Run(x, x, null, 100, out bspFile);
                    TimeSpan timeSpan = DateTime.Now - dateTimeBegin;
                    MessageBox.Show("Time used:"+timeSpan.ToString());
                    return;
                }
                 

            }
            catch (Exception exception3)
            {
                EventLog.WriteLogErrorEntry(string.Format("{0}\r\nSOURCE: {1}\r\nINNER EXCEPTION: {2}", exception3.Message, exception3.Source, exception3.InnerException));
            }
        }
    }
}

