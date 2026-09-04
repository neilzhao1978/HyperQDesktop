using System;
using System.Collections;
using System.Collections.Generic;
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
			string patientsFilePath = Path.Combine(path, PATIENT_FILENAME);
			try
			{
				if (bRemOldFile)
				{
					File.Delete(patientsFilePath);
				}
				_strNameToData.Clear();
				_unmatcedhRaw.Clear();
				Hashtable matchedEcgFiles = new Hashtable();
				bool corruptLine = false;
				// The rows kept from the existing file, in file order. The file is rewritten from
				// them when a row had to be dropped (see IsMislabelledRestRecording): the scan
				// below appends the re-parsed row, and on the next read the stale row would win
				// over an appended duplicate of the same path.
				List<string> keptLines = new List<string>();
				bool droppedLine = false;
				if (File.Exists(patientsFilePath))
				{
					using (StreamReader streamReader = File.OpenText(patientsFilePath))
					{
						string line = string.Empty;
						while ((line = streamReader.ReadLine()) != null && !corruptLine)
						{
							try
							{
								if (line.Length <= 0)
								{
									continue;
								}
								string[] fields = line.Split(',');
								// Legacy 8-field rows predate the device column; they
								// were always Schiller (.ful data files).
								if (fields.Length == 8 && fields[5].ToLower().EndsWith(".ful"))
								{
									line = line + "," + "Schiller";
									fields = line.Split(',');
								}
								if (fields.Length == 9)
								{
									string id = fields[0];
									string metaFilePath = fields[4];
									string ecgFilePath = fields[5];
									string date = fields[3];
									if (File.Exists(metaFilePath) && File.Exists(ecgFilePath))
									{
										if (IsMislabelledRestRecording(fields))
										{
											droppedLine = true;
											continue;
										}
										_strNameToData.Add(metaFilePath, line);
										keptLines.Add(line);
										GenerateKey(id, date);
										if (!matchedEcgFiles.ContainsKey(ecgFilePath))
										{
											matchedEcgFiles.Add(ecgFilePath, ecgFilePath);
										}
									}
								}
								else
								{
									corruptLine = true;
								}
							}
							catch (Exception message)
							{
								_log.Warn(message);
							}
						}
						streamReader.Close();
						if (corruptLine)
						{
							File.Delete(patientsFilePath);
						}
						else if (droppedLine)
						{
							File.WriteAllLines(patientsFilePath, keptLines.ToArray());
						}
					}
				}
				FileInfo[] filesInDir = FileCommands.GetFilesInDir(path, "*" + StoreTests.ECG_FILE_EXT);
				foreach (FileInfo fileInfo in filesInDir)
				{
					if (!matchedEcgFiles.ContainsKey(fileInfo.FullName))
					{
						_unmatcedhRaw.Add(fileInfo.Name, fileInfo.FullName);
					}
				}
				using (StreamWriter streamWriter = new StreamWriter(patientsFilePath, append: true))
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
			StringBuilder record = new StringBuilder();
			string dateFormatPattern = (BSPAppSettings.DATE_FORMAT.Contains("/") ? BSPAppSettings.DATE_FORMAT.Replace("/", "'/'") : BSPAppSettings.DATE_FORMAT);
			string startTime = DateTime.Now.ToString(dateFormatPattern);
			string patientId = string.Empty;
			string firstName = string.Empty;
			string lastName = string.Empty;
			string testType = string.Empty;
			string dateFormat = BSPAppSettings.DATE_FORMAT;
			Path.GetExtension(parientFilename);
			AnalysisTestInfo testInfo = new AnalysisTestInfo();
			PatientInfo patientInfo = new PatientInfo();
			ClinicInfo clinicInfo = new ClinicInfo();
			bool isEdan = EdanMetaData.IsEdanFile(parientFilename);
			bool parsed;
			string ecgFilePath;
			if (isEdan)
			{
				// Edan FDA-XML: the metadata file carries the waveform data too.
				parsed = new EdanMetaData(parientFilename, ref testInfo, ref patientInfo, ref clinicInfo).Parse();
				ecgFilePath = parientFilename;
			}
			else
			{
				TestMetaData testMetaData = new TestMetaData(parientFilename, ref testInfo, ref patientInfo, ref clinicInfo);
				parsed = testMetaData.Parse(bSavedTest: true);
				ecgFilePath = new FileInfo(parientFilename).DirectoryName + Path.DirectorySeparatorChar + testMetaData.EcgDataFile;
			}
			if (parsed)
			{
				startTime = testInfo.StartTime.ToString(dateFormatPattern);
				patientId = patientInfo.Id;
				firstName = patientInfo.FirstName;
				lastName = patientInfo.LastName;
				testType = testInfo.TestType;
			}
			else
			{
				_log.Error("Error parsing the meta data file for file : " + parientFilename);
			}
			record.Append(patientId);
			record.Append(",");
			record.Append(firstName);
			record.Append(",");
			record.Append(lastName);
			new FileInfo(ecgFilePath);
			record.Append(",");
			record.Append(startTime);
			record.Append(",");
			record.Append(parientFilename);
			record.Append(",");
			record.Append(ecgFilePath);
			record.Append(",");
			record.Append(dateFormat);
			record.Append(",");
			record.Append(testType);
			record.Append(",");
			record.Append(isEdan ? "Edan" : "Schiller");
			GenerateKey(patientId, startTime);
			return record;
		}

		// Both analyzers keep the test index of a data folder in the same Patients.csv, and
		// the Stress analyzer's Edan parser used to label every Edan recording "Stress"
		// whatever it contained. A folder it indexed first therefore had its rest recordings
		// cached as Stress rows, which the constructor trusts without re-parsing and
		// IsValidRecord then filters out - the tests were missing from 打开测试 until the
		// index was deleted. Such a row is only believed when the file really has an
		// exercise phase; otherwise it is dropped so the scan re-parses the file. The probe
		// reads only the file header, so genuine stress recordings cost little to re-check.
		private static bool IsMislabelledRestRecording(string[] fields)
		{
			if (fields[7] != "Stress" || fields[8] != "Edan")
			{
				return false;
			}
			string detail;
			return !TestFileType.IsStressFile(fields[4], out detail);
		}

		public Hashtable GetAllPatients()
		{
			Hashtable validPatients = new Hashtable();
			foreach (string key in _strNameToData.Keys)
			{
				if (IsValidRecord(_strNameToData[key].ToString()))
				{
					validPatients.Add(key, _strNameToData[key]);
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
			// Records now end with <testType>,<device>; legacy rows end with <testType>.
			if (fields[fields.Length - 2] != "Rest" && fields[fields.Length - 1] != "Rest")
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
