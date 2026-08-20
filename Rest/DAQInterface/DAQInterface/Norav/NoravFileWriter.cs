using System;
using System.IO;
using CommonUtils;

namespace DAQInterface.Norav
{
	internal class NoravFileWriter
	{
		private const string _formatPattern = "yyyyMMdd_HHmmss.\\d\\a\\t";

		private BinaryWriter _writer;

		public bool Start()
		{
			if (_writer != null)
			{
				return true;
			}
			string fileName = DateTime.Now.ToString("yyyyMMdd_HHmmss.\\d\\a\\t");
			FileStream fileStream;
			try
			{
				fileStream = new FileStream(fileName, FileMode.CreateNew, FileAccess.Write);
			}
			catch (IOException)
			{
				return false;
			}
			_writer = new BinaryWriter(fileStream);
			return true;
		}

		public bool Write(NoravData data)
		{
			try
			{
				for (int i = 0; i < data.NumberOfSamples; i++)
				{
					ECGSettings.Leads[] physicalLeads = Driver.PhysicalLeads;
					foreach (ECGSettings.Leads j in physicalLeads)
					{
						int lead = Driver.GetChannelIndex(j);
						_writer.Write(data.Data[lead, i]);
					}
				}
			}
			catch (IOException)
			{
				return false;
			}
			return true;
		}

		public void Stop()
		{
			if (_writer != null)
			{
				_writer.Close();
				_writer = null;
			}
		}
	}
}
