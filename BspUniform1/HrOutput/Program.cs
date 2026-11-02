using BspUniform1;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Configuration;
using BspUniform1.bspFileFormat;
using System.Xml;

namespace HrOutput
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>        
        static private Configuration cfg = ConfigurationManager.OpenMappedExeConfiguration(new ExeConfigurationFileMap { ExeConfigFilename = "BspUniform1.exe.config" }, ConfigurationUserLevel.None);


        static void Main()
        {
            // Specify the path to your XML file
            string filePath = "C:\\Users\\Administrator\\Desktop\\1.xml";

            // Load the XML document
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(filePath);

            // Define the namespace manager to resolve the default namespace
            XmlNamespaceManager nsmgr = new XmlNamespaceManager(xmlDoc.NameTable);
            nsmgr.AddNamespace("hl7", "urn:hl7-org:v3");

            // XPath query to find the MDC_ECG_HEART_RATE annotation value
            string xpath = "//hl7:annotationSet/hl7:component/hl7:annotation[hl7:code[@code='MDC_ECG_HEART_RATE']]/hl7:value";

            // Select the node using XPath
            XmlNode heartRateNode = xmlDoc.SelectSingleNode(xpath, nsmgr);

            // Check if the node was found and print the heart rate value
            if (heartRateNode != null && heartRateNode.Attributes["value"] != null)
            {
                string heartRate = heartRateNode.Attributes["value"].Value;
                Console.WriteLine("Heart rate (MDC_ECG_HEART_RATE): " + heartRate + " bpm");
            }
            else
            {
                Console.WriteLine("Heart rate (MDC_ECG_HEART_RATE) not found.");
            }
        }

        static void Main1()
        {
            handleExport(ECG_TYPE.STRESS);
            MessageBox.Show("finished");
        }

        public static void handleExport(ECG_TYPE ecgType)
        {
            String path = cfg.AppSettings.Settings["FilePath"].Value;
            bool hasFilePath = path != null && path.Length > 0;
            if (!hasFilePath)
            {
                MessageBox.Show("没有设置数据文件路径。");
                return;
            }
            string targetTxtFileName = ecgType == ECG_TYPE.STRESS ? "exportStressHr.txt" : "exportRestHr.txt";
            bool hasBackLash = path.EndsWith("\\");
            string fullTargetTxtFileName = path + (hasBackLash ? "" : "\\") + targetTxtFileName;
            string errTxtFileName = path + (hasBackLash ? "" : "\\") + "./error.txt";

            DialogResult result = MessageBox.Show("数据将导出到路径:" + fullTargetTxtFileName + ",如有此文件，将被覆盖。", "提示", MessageBoxButtons.OKCancel);

            if (DialogResult.Cancel == result)
            {
                return;
            }

            DirectoryInfo info = new DirectoryInfo(path);
            bool hasFile = info.GetFiles().Length > 0;

            List<FileInfo> bspFiles = null;
            if (hasFile)
            {
                if (ecgType == ECG_TYPE.STRESS)
                {
                    bspFiles = info.GetFiles()
                    .Where(x => (x.FullName.ToLower().Contains("bsp")))
                    .Where(x => (x.Length >= MainForm.BSP_EXERCISE_FILE_SIZE_THRESHOLD))
                    .ToList();
                }
                else if (ecgType == ECG_TYPE.REST)
                {
                    bspFiles = info.GetFiles()
                    .Where(x => (x.FullName.ToLower().Contains("bsp")))
                    .Where(x => (x.Length <= MainForm.BSP_EXERCISE_FILE_SIZE_THRESHOLD))
                    .ToList();
                }
            }
            else
            {
                MessageBox.Show("没有数据文件,请确认路径是否正确。");
                return;
            }

            bool hasBspFile = bspFiles != null && bspFiles.Count > 0;

            if (!hasBspFile)
            {
                return;
            }
            if (ecgType == ECG_TYPE.STRESS)
            {
                exportStressHrBsp(fullTargetTxtFileName, errTxtFileName, bspFiles);
            }
            else if (ecgType == ECG_TYPE.REST)
            {
                //exportRestBsp(targetExcelFileName, bspFiles);
            }
        }

        static private void exportStressHrBsp(string targetTxtFileName, string errTxtFileName, List<FileInfo> bspFiles)
        {
            // check if all input parameters are valid
            if (string.IsNullOrEmpty(targetTxtFileName) || string.IsNullOrEmpty(errTxtFileName) || bspFiles == null || bspFiles.Count == 0)
            {
                MessageBox.Show("参数错误，无法导出。");
                return;
            }

            // test if the target file exists, if so, delete it
            if (File.Exists(targetTxtFileName))
            {
                File.Delete(targetTxtFileName);
            }

            // test if the error file exists, if so, delete it
            if (File.Exists(errTxtFileName))
            {
                File.Delete(errTxtFileName);
            }


            using (var errWriter = new StreamWriter(errTxtFileName, append: false))
            using (var hrWriter = new StreamWriter(targetTxtFileName, append: false))
            {
                for (int i = 0; i < bspFiles.Count; i++)
                {
                    FileInfo fi = null;
                    try
                    {
                        fi = bspFiles[i];
                        BspUniform1.HyperQTest hyperQTest = null;
                        Util.Instance.parseBspfile(fi.FullName, out hyperQTest);
                        hrWriter.AutoFlush = true;
                        errWriter.AutoFlush = true;

                        hrWriter.WriteLine("文件：" + fi.FullName);

                        var hrData = hyperQTest.getHeartRateCurve();
                        if (hrData != null)
                        {
                            while (hrData.Count > 0 && hrData[hrData.Count - 1] <= float.Epsilon)
                            {
                                hrData.RemoveAt(hrData.Count - 1);
                            }
                            List<string> floatStrings = hrData.ConvertAll(x => x.ToString());
                            string result = string.Join(",", floatStrings);
                            hrWriter.WriteLine("心率曲线:" + result);

                            // Get the maximum and minimum values of hrData
                            float maxHr = hrData.Max();
                            int maxHrIndex = hrData.IndexOf(maxHr);

                            // Get the sub list of hrData from begin to maxHrIndex
                            List<float> subHrData = hrData.GetRange(0, maxHrIndex + 1);
                            subHrData.RemoveAll(x => x <= float.Epsilon);

                            float minHr = subHrData.Min();

                            // Get the positions of the maximum and minimum values in hrData
                            int minHrIndex = hrData.IndexOf(minHr);
                            var xxly = Math.Abs((maxHr - minHr) / ((maxHrIndex - minHrIndex) * 10)).ToString("F3");

                            hrWriter.WriteLine("最大心率值: " + maxHr + ", 位置: " + maxHrIndex*10
                                + "s;" + "最小心率值: " + minHr + ", 位置: " + minHrIndex*10
                                + "s;" + "斜率:" + xxly);

                            string maxOutput = "最大心率HyperQ值:";
                            foreach (LeadName leadName in Enum.GetValues(typeof(LeadName)))
                            {
                                var curveData = hyperQTest.getCurve(leadName);
                                if (curveData != null)
                                {
                                    var trendValue = curveData[maxHrIndex].ToString();
                                    maxOutput += (leadName.ToString() + ":" + trendValue + ",");
                                }
                            }
                            hrWriter.WriteLine(maxOutput);

                            string minOutput = "最小心率HyperQ值:";
                            foreach (LeadName leadName in Enum.GetValues(typeof(LeadName)))
                            {
                                var curveData = hyperQTest.getCurve(leadName);
                                if (curveData != null)
                                {
                                    var trendValue = curveData[minHrIndex].ToString();
                                    minOutput += (leadName.ToString() + ":" + trendValue + ",");
                                }
                            }
                            hrWriter.WriteLine(minOutput);

                        }

                        foreach (LeadName leadName in Enum.GetValues(typeof(LeadName)))
                        {
                            var curveData = hyperQTest.getCurve(leadName);
                            // remove the ending 0s
                            if (curveData != null)
                            {
                                while (curveData.Count > 0 && curveData[curveData.Count - 1] <= float.Epsilon)
                                {
                                    curveData.RemoveAt(curveData.Count - 1);
                                }

                                List<string> floatStrings = curveData.ConvertAll(x => x.ToString());
                                string result = string.Join(",", floatStrings);
                                hrWriter.WriteLine(leadName.ToString() + "趋势:" + result);
                            }
                        }

                        hrWriter.WriteLine("-------------------------------------------------");
                    }
                    catch (Exception err)
                    {
                        MessageBox.Show("文件：" + fi.FullName + "存在问题。未能导出，确定后继续。错误消息："
                            + err.Message + "innerException:" + (err.InnerException == null ? "" : err.InnerException.Message));
                    }
                }
            }
        }
    }
}
