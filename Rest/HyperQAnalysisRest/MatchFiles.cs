using System;
using System.Collections;
using System.IO;
using System.Text;
using CommonUtils;
using HyperQAnalysisRest.Settings;
using log4net;
using Persistence.DataObj;

namespace HyperQAnalysisRest
{
	public class MatchFiles
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(MatchFiles));

		private static readonly string PATIENT_FILENAME = "Patients.csv";

		private Hashtable _strNameToData = new Hashtable();

		private Hashtable _unmatcedhRaw = new Hashtable();

		public MatchFiles(string path, bool bRemOldFile)
		{
			string path2 = Path.Combine(path, PATIENT_FILENAME);
			try
			{
				if (bRemOldFile)
				{
					File.Delete(path2);
				}
				_strNameToData.Clear();
				_unmatcedhRaw.Clear();
				Hashtable hashtable = new Hashtable();
				bool flag = false;
				if (File.Exists(path2))
				{
					using (StreamReader streamReader = File.OpenText(path2))
					{
						string empty = string.Empty;
						while ((empty = streamReader.ReadLine()) != null && !flag)
						{
							try
							{
								if (empty.Length <= 0)
								{
									continue;
								}
								string[] array = empty.Split(',');
								if (array.Length == 8)
								{
									string id = array[0];
									string text = array[4];
									string text2 = array[5];
									string date = array[3];
									if (File.Exists(text) && File.Exists(text2))
									{
										_strNameToData.Add(text, empty);
										GenerateKey(id, date);
										hashtable.Add(text2, text2);
									}
								}
								else
								{
									flag = true;
								}
							}
							catch (Exception message)
							{
								_log.Warn(message);
							}
						}
						streamReader.Close();
						if (flag)
						{
							File.Delete(path2);
						}
					}
				}
				FileInfo[] filesInDir = FileCommands.GetFilesInDir(path, "*" + StoreTests.ECG_FILE_EXT);
				foreach (FileInfo fileInfo in filesInDir)
				{
					if (!hashtable.ContainsKey(fileInfo.FullName))
					{
						_unmatcedhRaw.Add(fileInfo.Name, fileInfo.FullName);
					}
				}
				using (StreamWriter streamWriter = new StreamWriter(path2, append: true))
				{
					FileInfo[] filesInDir2 = FileCommands.GetFilesInDir(path, "*" + StoreTests.META_FILE_EXT, StoreTests.VIS_FILE_EXT);
					foreach (FileInfo fileInfo2 in filesInDir2)
					{
						if (!_strNameToData.Contains(fileInfo2.FullName))
						{
							StringBuilder patientData = GetPatientData(fileInfo2.FullName);
							if (patientData.Length > 0)
							{
								_strNameToData.Add(fileInfo2.FullName, patientData.ToString());
								streamWriter.WriteLine(patientData);
							}
						}
					}
					streamWriter.Close();
				}
			}
			catch (Exception message2)
			{
				_log.Error(message2);
			}
		}

		private StringBuilder GetPatientData(string parientFilename)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = (BSPAppSettings.DATE_FORMAT.Contains("/") ? BSPAppSettings.DATE_FORMAT.Replace("/", "'/'") : BSPAppSettings.DATE_FORMAT);
			string text2 = DateTime.Now.ToString(text);
			string text3 = string.Empty;
			string value = string.Empty;
			string value2 = string.Empty;
			string value3 = string.Empty;
			string dATE_FORMAT = BSPAppSettings.DATE_FORMAT;
			Path.GetExtension(parientFilename);
			AnalysisTestInfo testInfo = new AnalysisTestInfo();
			PatientInfo patientInfo = new PatientInfo();
			ClinicInfo clinicInfo = new ClinicInfo();
			TestMetaData testMetaData = new TestMetaData(parientFilename, ref testInfo, ref patientInfo, ref clinicInfo);
			bool num = testMetaData.Parse(bSavedTest: true);
			string text4 = new FileInfo(parientFilename).DirectoryName + Path.DirectorySeparatorChar + testMetaData.EcgDataFile;
			if (num)
			{
				text2 = testInfo.StartTime.ToString(text);
				text3 = patientInfo.Id;
				value = patientInfo.FirstName;
				value2 = patientInfo.LastName;
				value3 = testInfo.TestType;
			}
			else
			{
				_log.Error("Error parsing the meta data file for file : " + parientFilename);
			}
			stringBuilder.Append(text3);
			stringBuilder.Append(",");
			stringBuilder.Append(value);
			stringBuilder.Append(",");
			stringBuilder.Append(value2);
			new FileInfo(text4);
			stringBuilder.Append(",");
			stringBuilder.Append(text2);
			stringBuilder.Append(",");
			stringBuilder.Append(parientFilename);
			stringBuilder.Append(",");
			stringBuilder.Append(text4);
			stringBuilder.Append(",");
			stringBuilder.Append(dATE_FORMAT);
			stringBuilder.Append(",");
			stringBuilder.Append(value3);
			GenerateKey(text3, text2);
			return stringBuilder;
		}

		public Hashtable GetAllPatients()
		{
			Hashtable hashtable = new Hashtable();
			foreach (string key in _strNameToData.Keys)
			{
				if (IsValidRecord(_strNameToData[key].ToString()))
				{
					hashtable.Add(key, _strNameToData[key]);
				}
			}
			return hashtable;
		}

		private bool IsValidRecord(string record)
		{
			if (record.Length == 0)
			{
				return false;
			}
			string[] array = record.Split(',');
			if (array.Length < 3)
			{
				return false;
			}
			if (array[array.Length - 1] != "Rest")
			{
				return false;
			}
			return true;
		}

		private string GenerateKey(string id, string date)
		{
			return id + "|" + date;
		}
	}
}
