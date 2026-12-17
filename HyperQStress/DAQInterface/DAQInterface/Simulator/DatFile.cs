using System;
using System.IO;
using System.Text;
using log4net;

namespace DAQInterface.Simulator
{
	public class DatFile
	{
		public class HeaderReadError : Exception
		{
		}

		private static readonly ILog _log = LogManager.GetLogger(typeof(DatFile));

		public static int LEADS_NUM = 12;

		public static int SAMPLE_RATE = 1000;

		private string _fileName;

		private byte[] _data;

		private int _singleDataInterval;

		private int _numOfSeconds;

		private int _samplesOffset;

		private int _headerSize;

		public int NumOfSeconds => _numOfSeconds;

		public void Init(string inputFilename, int sampleStep, int samplesOffset)
		{
			string name = Path.GetFileNameWithoutExtension(inputFilename);
			_fileName = Path.GetDirectoryName(inputFilename) + Path.DirectorySeparatorChar + name + ".dat";
			if (samplesOffset > 0)
			{
				_samplesOffset = samplesOffset * 26;
			}
			_headerSize = GetHeaderSize(_fileName);
			_samplesOffset += _headerSize;
			_singleDataInterval = sampleStep * 26;
		}

		private static int GetHeaderSize(string _fileName)
		{
			int headerSize = 0;
			using (FileStream file = new FileStream(_fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
			{
				int strToRead = 160;
				byte[] header = new byte[strToRead];
				file.Read(header, 0, strToRead);
				new BinaryReader(file);
				string s = Encoding.ASCII.GetString(header);
				if (s[8] == '-' && s[13] == '-' && s[18] == '-')
				{
					headerSize = 121;
				}
			}
			return headerSize;
		}

		public byte[] GetData(int timePoint)
		{
			Load(timePoint);
			return _data;
		}

		private bool Load(int startTime)
		{
			bool succ = true;
			try
			{
				using (FileStream inStream = new FileStream(_fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
				{
					long len = inStream.Length;
					_numOfSeconds = (int)((len - _samplesOffset) / _singleDataInterval);
					int _loadDataSize = (int)(len - _samplesOffset - startTime * _singleDataInterval);
					_data = new byte[_loadDataSize];
					inStream.Position = _samplesOffset + startTime * _singleDataInterval;
					inStream.Read(_data, 0, _loadDataSize);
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

		private static int MinArrayPos(float[] arr)
		{
			if (arr == null)
			{
				return -1;
			}
			int minItemPos = 0;
			for (int i = 1; i < arr.Length; i++)
			{
				if (arr[i] < arr[minItemPos])
				{
					minItemPos = i;
				}
			}
			return minItemPos;
		}
	}
}
