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
			string csvPath = Path.Combine(path, "Patients.csv");
			try
			{
				if (bRemOldFile)
				{
					File.Delete(csvPath);
				}
				filesList.Clear();
				_unmatcedhRaw.Clear();
				Hashtable matchedEcgFiles = new Hashtable();
				bool foundEmptyLine = false;
				if (File.Exists(csvPath))
				{
					using (StreamReader csvReader = File.OpenText(csvPath))
					{
						string line = string.Empty;
						while ((line = csvReader.ReadLine()) != null && !foundEmptyLine)
						{
							try
							{
								if (line.Length > 0)
								{
									List<string> fields = new List<string>();
									fields.AddRange(line.Split(','));
									if (fields.Count == 8 && fields[5].EndsWith(".ful"))
									{
										fields.Add(DeviceType.Schiller.ToString());
									}
									if (fields.Count == 9)
									{
										string id = fields[0];
										string patientFilePath = fields[4];
										string ecgFilePath = fields[5];
										string date = fields[3];
										if (File.Exists(patientFilePath) && (string.IsNullOrEmpty(ecgFilePath) || File.Exists(ecgFilePath)))
										{
											filesList.Add(patientFilePath, string.Join(",", fields.ToArray()));
											GenerateKey(id, date);
											matchedEcgFiles.Add(ecgFilePath, ecgFilePath);
										}
									}
								}
								else
								{
									foundEmptyLine = true;
								}
							}
							catch (Exception lineEx)
							{
								_log.Warn(lineEx);
							}
						}
						csvReader.Close();
						if (foundEmptyLine)
						{
							File.Delete(csvPath);
						}
					}
				}
				FileInfo[] ecgFiles = FileCommands.GetFilesInDir(path, "*" + StoreTests.ECG_FILE_EXT);
				foreach (FileInfo ecgFile in ecgFiles)
				{
					if (!matchedEcgFiles.ContainsKey(ecgFile.FullName))
					{
						_unmatcedhRaw.Add(ecgFile.Name, ecgFile.FullName);
					}
				}
				using (StreamWriter csvWriter = new StreamWriter(csvPath, append: true))
				{
					FileInfo[] metaFiles = FileCommands.GetFilesInDir(path, "*" + StoreTests.META_FILE_EXT, StoreTests.VIS_FILE_EXT);
					foreach (FileInfo metaFile in metaFiles)
					{
						if (!filesList.Contains(metaFile.FullName))
						{
							TestFilesInfo patientData = GetPatientData(metaFile.FullName);
							if (patientData != null)
							{
								string csvLine = patientData.ToCsv();
								filesList.Add(metaFile.FullName, csvLine);
								csvWriter.WriteLine(csvLine);
							}
						}
					}
					csvWriter.Close();
				}
			}
			catch (Exception ex)
			{
				_log.Error(ex);
			}
		}

		private TestFilesInfo GetPatientData(string patientFilename)
		{
			string dateFormat = (BSPAppSettings.SHORT_DATE_FORMAT.Contains("/") ? BSPAppSettings.SHORT_DATE_FORMAT.Replace("/", "'/'") : BSPAppSettings.SHORT_DATE_FORMAT);
			string shortDateFormat = BSPAppSettings.SHORT_DATE_FORMAT;
			Path.GetExtension(patientFilename);
			AnalysisTestInfo testInfo = new AnalysisTestInfo();
			PatientInfo patientInfo = new PatientInfo();
			ClinicInfo clinicInfo = new ClinicInfo();
			TestMetaData testMetaData = new TestMetaData(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo);
			if (testMetaData.Parse(isSavedTest: true))
			{
				FileInfo metaFileInfo = new FileInfo(patientFilename);
				string ecgFilePath = ((!string.IsNullOrEmpty(testMetaData.EcgDataFile)) ? Path.Combine(metaFileInfo.DirectoryName, testMetaData.EcgDataFile) : "");
				return new TestFilesInfo
				{
					Id = patientInfo.Id,
					FirstName = patientInfo.FirstName,
					LastName = patientInfo.LastName,
					Date = testInfo.StartTime.ToString(dateFormat),
					PatientFilename = patientFilename,
					DataFilename = ((testMetaData.DeviceType == DeviceType.Biomedical || testMetaData.DeviceType == DeviceType.Edan) ? patientFilename : ecgFilePath),
					DateFormat = shortDateFormat,
					TestType = testInfo.TestType,
					DeviceType = testMetaData.DeviceType
				};
			}
			_log.Error("Error parsing the meta data file for file : " + patientFilename);
			return null;
		}

		public OrderedDictionary GetAllPatients()
		{
			OrderedDictionary validPatients = new OrderedDictionary();
			foreach (string key in filesList.Keys)
			{
				if (IsValidRecord(filesList[key].ToString()))
				{
					validPatients.Add(key, filesList[key]);
				}
			}
			return validPatients;
		}

		private bool IsValidRecord(string record)
		{
			if (record.Length == 0)
			{
				return false;
			}
			string[] fields = record.Split(',');
			if (fields.Length < 3)
			{
				return false;
			}
			if (fields[fields.Length - 2] != "Stress")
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
			string csvPath = Path.Combine(path, "Patients.csv");
			string[] lines = File.ReadAllLines(csvPath);
			for (int i = 0; i < lines.Length; i++)
			{
				string[] fields = lines[i].Split(',');
				if (fields[4] == infoFilename)
				{
					fields[5] = ecgFilename;
					lines[i] = string.Join(",", fields);
					File.WriteAllLines(csvPath, lines);
					break;
				}
			}
		}

		public static void UpdatePatientECGFile(int lineIndex, string path, string ecgFilename)
		{
			string csvPath = Path.Combine(path, "Patients.csv");
			string[] lines = File.ReadAllLines(csvPath);
			string[] fields = lines[lineIndex].Split(',');
			fields[5] = ecgFilename;
			lines[lineIndex] = string.Join(",", fields);
			File.WriteAllLines(csvPath, lines);
		}
	}
}
