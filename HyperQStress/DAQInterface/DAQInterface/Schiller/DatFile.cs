using System;
using System.IO;
using log4net;

namespace DAQInterface.Schiller
{
	public class DatFile
	{
		public class HeaderReadError : Exception
		{
		}

		private static readonly ILog _log = LogManager.GetLogger(typeof(DatFile));

		public static int SAMPLE_RATE = 1000;

		private string _fileName;

		private byte[] _data;

		private int _singleDataInterval;

		private int _numOfSeconds;

		public int NumOfSeconds => _numOfSeconds;

		public void Init(string inputFilename, int sampleStep)
		{
			_fileName = inputFilename;
			_singleDataInterval = sampleStep * 16;
		}

		public byte[] GetData()
		{
			Load();
			return _data;
		}

		private bool Load()
		{
			bool succ = true;
			try
			{
				using (FileStream inStream = new FileStream(_fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
				{
					int len = (int)inStream.Length;
					_numOfSeconds = len / _singleDataInterval;
					_data = new byte[len];
					int numRead = inStream.Read(_data, 0, len);
					_log.Debug(numRead);
					inStream.Close();
				}
			}
			catch (FileNotFoundException fileExc)
			{
				_log.Error(fileExc);
				succ = false;
			}
			catch (IOException ioExc)
			{
				_log.Error(ioExc);
				succ = false;
			}
			return succ;
		}
	}
}
