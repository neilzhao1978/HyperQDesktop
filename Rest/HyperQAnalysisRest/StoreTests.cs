using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using log4net;
using Persistence;
using Persistence.DataObj;

namespace HyperQAnalysisRest
{
	internal class StoreTests
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(StoreTests));
		public static string FILE_SUFFIX = "_bsp";
		public static string META_FILE_EXT = ".xml";
		public static string VIS_FILE_EXT = "_vis.xml";
		private static string TEST_TAG = "HyperQTest";

		public static bool Save(AnalysisTestInfo testInfo, PatientInfo patientInfo, RestHQData restHQData, LongAveECGData longAveECGData, string patientMetaFile, List<RestTestHistory> restTestHistorys, List<LeadResult> leadResults, out string bspFile)
		{
			bool success = true;
			bspFile = string.Empty;
			try
			{
				XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
				xmlWriterSettings.Indent = true;
				xmlWriterSettings.OmitXmlDeclaration = true;
				xmlWriterSettings.NewLineOnAttributes = true;
				xmlWriterSettings.Encoding = Encoding.UTF8;
				xmlWriterSettings.ConformanceLevel = ConformanceLevel.Fragment;
				if (testInfo != null && testInfo.ID != null && testInfo.ID.Length > 0)
				{
					string directoryName = Path.GetDirectoryName(patientMetaFile);
					bspFile = Path.Combine(directoryName, GetFileName(patientMetaFile));
					using (XmlWriter xmlWriter = XmlWriter.Create(bspFile, xmlWriterSettings))
					{
						xmlWriter.WriteStartElement(TEST_TAG);
						if (testInfo != null)
						{
							xmlWriter.WriteStartElement(typeof(AnalysisTestInfo).Name + "s");
							testInfo.Export(xmlWriter);
							xmlWriter.WriteEndElement();
						}
						if (patientInfo != null)
						{
							xmlWriter.WriteStartElement(typeof(PatientInfo).Name + "s");
							patientInfo.Export(xmlWriter);
							xmlWriter.WriteEndElement();
						}
						if (restHQData != null)
						{
							xmlWriter.WriteStartElement(typeof(RestHQData).Name + "s");
							restHQData.Export(xmlWriter);
							xmlWriter.WriteEndElement();
						}
						if (longAveECGData != null)
						{
							xmlWriter.WriteStartElement(typeof(LongAveECGData).Name + "s");
							longAveECGData.Export(xmlWriter);
							xmlWriter.WriteEndElement();
						}
						if (restTestHistorys != null)
						{
							for (int i = 0; i < restTestHistorys.Count; i++)
							{
								xmlWriter.WriteStartElement(typeof(RestTestHistory).Name + "s");
								restTestHistorys[i].Export(xmlWriter);
								xmlWriter.WriteEndElement();
							}
						}
						xmlWriter.WriteStartElement(typeof(LeadResult).Name + "s");
						for (int j = 0; j < leadResults.Count; j++)
						{
							leadResults[j].Export(xmlWriter);
						}
						xmlWriter.WriteEndElement();
						xmlWriter.Close();
					}
				}
			}
			catch (Exception exception)
			{
				_log.Error("Error in exporting tests", exception);
				success = false;
			}
			return success;
		}

		public static bool GetLastAnalysisTime(string filename, out DateTime lastAnalysisDate)
		{
			lastAnalysisDate = DateTime.MinValue;
			if (LoadRestTestHistorys(filename, out var restTestHistorys) && restTestHistorys.Count > 0)
			{
				lastAnalysisDate = restTestHistorys[restTestHistorys.Count - 1].Created;
				return true;
			}
			return false;
		}

		public static bool LoadRestTestHistorys(string filename, out List<RestTestHistory> restTestHistorys)
		{
			bool success = true;
			restTestHistorys = new List<RestTestHistory>();
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
			XmlLayer xmlLayer = XmlLayer.GetInstance();
			try
			{
				using (XmlReader xmlReader = XmlReader.Create(filename, xmlReaderSettings))
				{
					while (xmlReader.Read())
					{
						if (xmlReader.NodeType != XmlNodeType.Element)
						{
							continue;
						}
						string name = xmlReader.Name;
						while (xmlReader.Read() && xmlReader.NodeType != XmlNodeType.EndElement && !xmlReader.Name.Equals(name))
						{
							if (xmlReader.NodeType == XmlNodeType.Element && xmlLayer.ReadObject(xmlReader, out var dataObj) && dataObj is RestTestHistory)
							{
								restTestHistorys.Add((RestTestHistory)dataObj);
							}
						}
					}
					xmlReader.Close();
				}
			}
			catch (Exception exception)
			{
				_log.Error("Error in importing file " + filename, exception);
				success = false;
			}
			return success;
		}

		public static bool LoadTestHistorys(string filename, out List<RestTestHistory> restTestHistorys)
		{
			bool success = true;
			restTestHistorys = new List<RestTestHistory>();
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
			XmlLayer xmlLayer = XmlLayer.GetInstance();
			try
			{
				using (XmlReader xmlReader = XmlReader.Create(filename, xmlReaderSettings))
				{
					while (xmlReader.Read())
					{
						if (xmlReader.NodeType != XmlNodeType.Element)
						{
							continue;
						}
						string name = xmlReader.Name;
						while (xmlReader.Read() && xmlReader.NodeType != XmlNodeType.EndElement && !xmlReader.Name.Equals(name))
						{
							if (xmlReader.NodeType == XmlNodeType.Element && xmlLayer.ReadObject(xmlReader, out var dataObj) && dataObj is RestTestHistory)
							{
								restTestHistorys.Add((RestTestHistory)dataObj);
							}
						}
					}
					xmlReader.Close();
				}
			}
			catch (Exception exception)
			{
				_log.Error("Error in importing file " + filename, exception);
				success = false;
			}
			return success;
		}

		public static bool Load(string filename, out AnalysisTestInfo testInfo, out PatientInfo patientInfo, out RestHQData restHQData, out LongAveECGData longAveECGData, out List<RestTestHistory> restTestHistorys, out List<LeadResult> leadResults)
		{
			bool success = true;
			testInfo = null;
			restHQData = null;
			longAveECGData = null;
			patientInfo = null;
			restTestHistorys = new List<RestTestHistory>();
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
			XmlLayer xmlLayer = XmlLayer.GetInstance();
			leadResults = new List<LeadResult>();
			try
			{
				using (XmlReader xmlReader = XmlReader.Create(filename, xmlReaderSettings))
				{
					while (xmlReader.Read())
					{
						if (xmlReader.NodeType != XmlNodeType.Element)
						{
							continue;
						}
						string name = xmlReader.Name;
						while (xmlReader.Read() && xmlReader.NodeType != XmlNodeType.EndElement && !xmlReader.Name.Equals(name))
						{
							if (xmlReader.NodeType == XmlNodeType.Element && xmlLayer.ReadObject(xmlReader, out var dataObj))
							{
								if (dataObj is AnalysisTestInfo)
								{
									testInfo = (AnalysisTestInfo)dataObj;
								}
								else if (dataObj is PatientInfo)
								{
									patientInfo = (PatientInfo)dataObj;
								}
								else if (dataObj is RestHQData)
								{
									restHQData = (RestHQData)dataObj;
								}
								else if (dataObj is LongAveECGData)
								{
									longAveECGData = (LongAveECGData)dataObj;
								}
								else if (dataObj is RestTestHistory)
								{
									restTestHistorys.Add((RestTestHistory)dataObj);
								}
								else if (dataObj is LeadResult)
								{
									leadResults.Add((LeadResult)dataObj);
								}
							}
						}
					}
					xmlReader.Close();
				}
			}
			catch (Exception exception)
			{
				_log.Error("Error in importing file " + filename, exception);
				success = false;
			}
			return success;
		}

		public static string GetFulFile(string xmlFile)
		{
			string[] fulSplit = Regex.Split(File.ReadAllText(xmlFile), ".ful<");
			if (fulSplit.Length != 0)
			{
				string[] nameParts = fulSplit[0].Split('>');
				string[] pathParts = xmlFile.Split('\\');
				return xmlFile.Replace(pathParts[pathParts.Length - 1], nameParts[nameParts.Length - 1] + ".ful");
			}
			return "";
		}

		public static int GetDiagCode(string bspFile)
		{
			if (File.Exists(bspFile))
			{
				return Convert.ToInt32(Regex.Split(File.ReadAllText(bspFile), "<ICMIDiagCode")[1].Split('>')[0].Split('"')[3]);
			}
			return -1;
		}

		public static int GetQRS(string bspFile)
		{
			if (File.Exists(bspFile))
			{
				string[] qrsSplit = Regex.Split(File.ReadAllText(bspFile), "<QRSPos1")[1].Split('>');
				string[] startAttrParts = qrsSplit[0].Split('"');
				string[] endAttrParts = qrsSplit[1].Split('"');
				return 1 + Convert.ToInt32(endAttrParts[3]) - Convert.ToInt32(startAttrParts[3]);
			}
			return -1;
		}

		public static string GetFileName(string file)
		{
			if (file.EndsWith("_bsp"))
			{
				return Path.GetFileName(file);
			}
			return Path.GetFileNameWithoutExtension(file) + FILE_SUFFIX;
		}

		// One row of the saved-test list, held only while the list is on screen.
		public class SavedTestInfo
		{
			public string Id { get; set; }

			public string FirstName { get; set; }

			public string LastName { get; set; }

			public DateTime Date { get; set; }

			public string MetaFilename { get; set; }

			public string EcgFilename { get; set; }

			public string TestType { get; set; }

			public string DeviceName { get; set; }
		}

		// The list of saved tests is built by scanning the data folder each time it is
		// shown, keyed by meta file. It used to be cached in a Patients.csv index written
		// next to the data, which the stress analyzer wrote its own rows into as well: a
		// folder it indexed first cached the rest recordings as "Stress" and they went
		// missing from 打开测试 until the index was deleted. Nothing is cached now, so there
		// is no index left to disagree with the files it describes.
		public static OrderedDictionary SavedTestsList(string path)
		{
			OrderedDictionary savedTests = new OrderedDictionary();
			FileInfo[] metaFiles = CommonUtils.FileCommands.GetFilesInDir(path, "*" + META_FILE_EXT, VIS_FILE_EXT);
			if (metaFiles == null)
			{
				return savedTests;
			}
			foreach (FileInfo metaFile in metaFiles)
			{
				SavedTestInfo savedTest = GetSavedTestInfo(metaFile.FullName);
				// Stress recordings share the folder; they belong to the stress analyzer's list.
				if (savedTest != null && savedTest.TestType == "Rest")
				{
					savedTests.Add(metaFile.FullName, savedTest);
				}
			}
			return savedTests;
		}

		private static SavedTestInfo GetSavedTestInfo(string metaFilename)
		{
			AnalysisTestInfo testInfo = new AnalysisTestInfo();
			PatientInfo patientInfo = new PatientInfo();
			ClinicInfo clinicInfo = new ClinicInfo();
			bool isEdan = EdanMetaData.IsEdanFile(metaFilename);
			bool parsed;
			string ecgFilename;
			if (isEdan)
			{
				// Edan FDA-XML: the metadata file carries the waveform data too.
				parsed = new EdanMetaData(metaFilename, ref testInfo, ref patientInfo, ref clinicInfo).Parse();
				ecgFilename = metaFilename;
			}
			else
			{
				TestMetaData testMetaData = new TestMetaData(metaFilename, ref testInfo, ref patientInfo, ref clinicInfo);
				parsed = testMetaData.Parse(bSavedTest: true);
				ecgFilename = (string.IsNullOrEmpty(testMetaData.EcgDataFile) ? "" : Path.Combine(Path.GetDirectoryName(metaFilename), testMetaData.EcgDataFile));
			}
			if (!parsed)
			{
				_log.Error("Error parsing the meta data file for file : " + metaFilename);
				return null;
			}
			return new SavedTestInfo
			{
				Id = patientInfo.Id,
				FirstName = patientInfo.FirstName,
				LastName = patientInfo.LastName,
				Date = testInfo.StartTime,
				MetaFilename = metaFilename,
				EcgFilename = ecgFilename,
				TestType = testInfo.TestType,
				DeviceName = (isEdan ? "Edan" : "Schiller")
			};
		}
	}
}
