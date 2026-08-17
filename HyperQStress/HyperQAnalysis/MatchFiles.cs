using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using CommonUtils;
using HyperQAnalysis.Settings;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis
{
	public class MatchFiles
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(MatchFiles));

		private OrderedDictionary filesList = new OrderedDictionary();

		private Hashtable _unmatcedhRaw = new Hashtable();

		public MatchFiles(string path, bool bRemOldFile)
		{
			string path2 = Path.Combine(path, "Patients.csv");
			try
			{
				if (bRemOldFile)
				{
					File.Delete(path2);
				}
				filesList.Clear();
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
								if (empty.Length > 0)
								{
									List<string> list = new List<string>();
									list.AddRange(empty.Split(','));
									if (list.Count == 8 && list[5].EndsWith(".ful"))
									{
										list.Add(DeviceType.Schiller.ToString());
									}
									if (list.Count == 9)
									{
										string id = list[0];
										string text = list[4];
										string text2 = list[5];
										string date = list[3];
										if (File.Exists(text) && (string.IsNullOrEmpty(text2) || File.Exists(text2)))
										{
											filesList.Add(text, string.Join(",", list.ToArray()));
											GenerateKey(id, date);
											hashtable.Add(text2, text2);
										}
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
						if (!filesList.Contains(fileInfo2.FullName))
						{
							TestFilesInfo patientData = GetPatientData(fileInfo2.FullName);
							if (patientData != null)
							{
								string value = patientData.ToCsv();
								filesList.Add(fileInfo2.FullName, value);
								streamWriter.WriteLine(value);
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

		private TestFilesInfo GetPatientData(string patientFilename)
		{
			string text = (BSPAppSettings.SHORT_DATE_FORMAT.Contains("/") ? BSPAppSettings.SHORT_DATE_FORMAT.Replace("/", "'/'") : BSPAppSettings.SHORT_DATE_FORMAT);
			string sHORT_DATE_FORMAT = BSPAppSettings.SHORT_DATE_FORMAT;
			Path.GetExtension(patientFilename);
			AnalysisTestInfo testInfo = new AnalysisTestInfo();
			PatientInfo patientInfo = new PatientInfo();
			ClinicInfo clinicInfo = new ClinicInfo();
			TestMetaData testMetaData = new TestMetaData(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo);
			if (testMetaData.Parse(isSavedTest: true))
			{
				FileInfo fileInfo = new FileInfo(patientFilename);
				string text2 = ((!string.IsNullOrEmpty(testMetaData.EcgDataFile)) ? Path.Combine(fileInfo.DirectoryName, testMetaData.EcgDataFile) : "");
				return new TestFilesInfo
				{
					Id = patientInfo.Id,
					FirstName = patientInfo.FirstName,
					LastName = patientInfo.LastName,
					Date = testInfo.StartTime.ToString(text),
					PatientFilename = patientFilename,
					DataFilename = ((testMetaData.DeviceType == DeviceType.Biomedical || testMetaData.DeviceType == DeviceType.Edan) ? patientFilename : text2),
					DateFormat = sHORT_DATE_FORMAT,
					TestType = testInfo.TestType,
					DeviceType = testMetaData.DeviceType
				};
			}
			_log.Error("Error parsing the meta data file for file : " + patientFilename);
			return null;
		}

		public OrderedDictionary GetAllPatients()
		{
			OrderedDictionary orderedDictionary = new OrderedDictionary();
			foreach (string key in filesList.Keys)
			{
				if (IsValidRecord(filesList[key].ToString()))
				{
					orderedDictionary.Add(key, filesList[key]);
				}
			}
			return orderedDictionary;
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
			if (array[array.Length - 2] != "Stress")
			{
				return false;
			}
			return true;
		}

		private string GenerateKey(string id, string date)
		{
			return id + "|" + date;
		}

		public static void UpdatePatientECGFile(string path, string ecgFilename, string infoFilename)
		{
			string path2 = Path.Combine(path, "Patients.csv");
			string[] array = File.ReadAllLines(path2);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(',');
				if (array2[4] == infoFilename)
				{
					array2[5] = ecgFilename;
					array[i] = string.Join(",", array2);
					File.WriteAllLines(path2, array);
					break;
				}
			}
		}

		public static void UpdatePatientECGFile(int lineIndex, string path, string ecgFilename)
		{
			string path2 = Path.Combine(path, "Patients.csv");
			string[] array = File.ReadAllLines(path2);
			string[] array2 = array[lineIndex].Split(',');
			array2[5] = ecgFilename;
			array[lineIndex] = string.Join(",", array2);
			File.WriteAllLines(path2, array);
		}
	}
}
