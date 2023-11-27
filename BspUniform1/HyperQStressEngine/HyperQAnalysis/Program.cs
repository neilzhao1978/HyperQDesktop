namespace HyperQAnalysis
{
    using BSPResources;
    using CommonUtils;
    using HyperQAnalysis.Settings;
    using HyperQAnalysis.TestMetaDataParsers;

    using HyperQAnalysis.Utils;
    using log4net;
    using log4net.Config;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.IO;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    static class Program
    {

        [STAThread]
        private static void Main(string[] args)
        {
            if (true || args[0] == "-x" && args.Length == 2)
            {
                DateTime dateTimeBegin = DateTime.Now;
                string bspFile;
                var x = "D:/testData/1.xml";
                TestManager.GetInstance().PrepareMetaData(x);
                TestManager.GetInstance().Run(x, x, null, 100, out bspFile);
                TimeSpan timeSpan = DateTime.Now - dateTimeBegin;
                MessageBox.Show("Time used:" + timeSpan.ToString());
                return;
            }
        }
    }
}

