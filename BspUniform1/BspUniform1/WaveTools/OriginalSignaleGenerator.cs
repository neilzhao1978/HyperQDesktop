using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BspUniform1.WaveTools
{
    internal class OriginalSignaleGenerator
    {
        private static string CMD_TEMPLATE = "ecgdataproc_v1.0.exe --xmlfile {0} --start {1} --end {2} --wavetype {3}  --outputpath {4}";
        private static string FILENAME_TEMPLATE = "xmlfile={0}&start={1}&end={2}&wavetype={3}_data.json";
        private string getOriginalWaveFileName(string xmlFileName, int start, int end, int type)
        {
            return String.Format(FILENAME_TEMPLATE, xmlFileName, start, end, type);
        }

        private string getOriginalWaveGeneratingCmdLine(string xmlFileName, int start, int end, int type, string outputPath)
        {
            return String.Format(CMD_TEMPLATE, xmlFileName, start, end, type, outputPath);
        }
        static int totalTask = 0;
        static object locker = new object();

        static int REST_START = 60 * 1000;
        static int REST_END = 90 * 1000;
        static int PART_REST_START = 60 * 1000;
        static int PART_REST_END = 90 * 1000;
        static int PART_EXEC_START = 480 * 1000;
        static int PART_EXEC_END = 480 * 1000 + 30 * 1000;
        static int PART_RECOVERY_START = 600 * 1000;
        static int PART_RECOVERY_END = 600 * 1000 + 30 * 1000;

        static int WAVETYPE_NO_FILTER = 1;
        static int WAVETYPE_LOW_FILTER = 2;
        static int WAVETYPE_HIGH_FILTER = 3;

        private static OriginalSignaleGenerator instance = null;
        private static object obj = new object();

        private OriginalSignaleGenerator() { }

        public static OriginalSignaleGenerator Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (obj)
                    {
                        if (instance == null)
                        {
                            instance = new OriginalSignaleGenerator();
                        }
                    }
                }
                return instance;
            }
        }

        private void BatchOriginalWaveGenerate(string fileName)
        {
            Tuple<int, int> getRange(string partFileName)
            {
                Tuple<int, int> ret = new Tuple<int, int>(REST_START, REST_END);
                ret = partFileName.EndsWith(FileExtractor.REST_SUFFIX) ? new Tuple<int, int>(PART_REST_START, PART_REST_END) : ret;
                ret = partFileName.EndsWith(FileExtractor.EXERCISE_SUFFIX) ? new Tuple<int, int>(PART_EXEC_START, PART_EXEC_END) : ret;
                ret = partFileName.EndsWith(FileExtractor.RECOVER_SUFFIX) ? new Tuple<int, int>(PART_RECOVERY_START, PART_RECOVERY_END) : ret;
                return ret;
            }

            try
            {
                ThreadPool.SetMaxThreads(5, 5);
                totalTask = 3;
                ThreadPool.QueueUserWorkItem(new WaitCallback(originalWaveGenerating),
                                    getOriginalWaveGeneratingCmdLine(fileName, getRange(fileName).Item1, getRange(fileName).Item2, WAVETYPE_NO_FILTER, Path.GetDirectoryName(fileName))
                                    );
                ThreadPool.QueueUserWorkItem(new WaitCallback(originalWaveGenerating),
                    getOriginalWaveGeneratingCmdLine(fileName, getRange(fileName).Item1, getRange(fileName).Item2, WAVETYPE_LOW_FILTER, Path.GetDirectoryName(fileName))
                    );
                ThreadPool.QueueUserWorkItem(new WaitCallback(originalWaveGenerating),
                    getOriginalWaveGeneratingCmdLine(fileName, getRange(fileName).Item1, getRange(fileName).Item2, WAVETYPE_HIGH_FILTER, Path.GetDirectoryName(fileName))
                   );
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            lock (locker)
            {
                while (totalTask > 0)
                {
                    Monitor.Wait(locker);
                }
            }
        }
        private void originalWaveGenerating(object cmdLine)
        {
            string path = Assembly.GetExecutingAssembly().Location;
            string dir = Path.GetDirectoryName(path);


            Process pro = new Process();
            string workpath = Path.GetDirectoryName(dir);

            pro.StartInfo.UseShellExecute = true;
            pro.StartInfo.CreateNoWindow = false;
            pro.StartInfo.ErrorDialog = false;
            pro.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            pro.StartInfo.WorkingDirectory = workpath;
            pro.StartInfo.FileName = "cmd.exe";
            // pro.StartInfo.Verb = "runas";
            pro.StartInfo.Arguments = " /c " + cmdLine;
            pro.Start();
            pro.WaitForExit();
            lock (locker)
            {
                totalTask--;
                Monitor.Pulse(locker);
            }
            // pro.Close();
        }

    }
}
