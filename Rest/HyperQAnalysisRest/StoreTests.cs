using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using HyperQAnalysisRest.Ens;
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

		// One writer at a time for the _bsp files of this process: Save and the ENS cache
		// (SaveEnsExamCache, written from a worker thread) each rewrite a whole file, and the
		// two interleaved would lose one's changes.
		private static readonly object _fileLock = new object();

		// A process's own temp file: the launcher runs this code in-process too, and two processes
		// sharing one name could overwrite each other's half-written file.
		private static string TempFileFor(string bspFile)
		{
			return bspFile + "." + System.Diagnostics.Process.GetCurrentProcess().Id + ".tmp";
		}

		// Opens a _bsp without getting in the way of a writer's File.Replace. Another process may be
		// swapping the file at this moment, when Windows refuses it or reports it missing, so a
		// few tries.
		private static FileStream OpenForReading(string filename)
		{
			for (int attempt = 1; ; attempt++)
			{
				try
				{
					return new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
				}
				catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) && attempt < 20)
				{
					System.Threading.Thread.Sleep(250);
				}
			}
		}

		private static void DeleteQuietly(string file)
		{
			try
			{
				if (file != null && File.Exists(file))
				{
					File.Delete(file);
				}
			}
			catch (Exception)
			{
			}
		}

		public static bool Save(AnalysisTestInfo testInfo, PatientInfo patientInfo, RestHQData restHQData, HRTrend hrTrend, LongAveECGData longAveECGData, string patientMetaFile, List<RestTestHistory> restTestHistorys, List<LeadResult> leadResults, out string bspFile)
		{
			lock (_fileLock)
			{
				return SaveLocked(testInfo, patientInfo, restHQData, hrTrend, longAveECGData, patientMetaFile, restTestHistorys, leadResults, out bspFile);
			}
		}

		private static bool SaveLocked(AnalysisTestInfo testInfo, PatientInfo patientInfo, RestHQData restHQData, HRTrend hrTrend, LongAveECGData longAveECGData, string patientMetaFile, List<RestTestHistory> restTestHistorys, List<LeadResult> leadResults, out string bspFile)
		{
			bool success = true;
			bspFile = string.Empty;
			string tempFile = null;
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
					tempFile = TempFileFor(bspFile);
					// The ENS exam cached in the record being replaced (re-analysis, a history
					// entry appended) is not part of the analysis data; it is carried over.
					EnsExamRecord cachedExam = EnsExamCache.Read(bspFile);
					// So is the exam information the operator saved in the print form.
					Dictionary<string, string> savedExamInfo = SavedExamInfo.Read(bspFile);
					DateTime savedExamInfoAt = DateTime.Now;
					string savedExamInfoBy = string.Empty;
					if (savedExamInfo != null)
					{
						SavedExamInfo.ReadStamp(bspFile, out savedExamInfoAt, out savedExamInfoBy);
					}
					using (XmlWriter xmlWriter = XmlWriter.Create(tempFile, xmlWriterSettings))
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
						// The heart rate per 10 s block, as the Stress analyzer writes it (HRHandler). A
						// _bsp written before 2026-11-29 has none; it is read back as null and not written.
						if (hrTrend != null)
						{
							xmlWriter.WriteStartElement(typeof(HRTrend).Name + "s");
							hrTrend.Export(xmlWriter);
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
						if (cachedExam != null)
						{
							EnsExamCache.Write(xmlWriter, cachedExam, cachedExam.CachedAt ?? DateTime.Now);
						}
						if (savedExamInfo != null)
						{
							SavedExamInfo.Write(xmlWriter, savedExamInfo, savedExamInfoAt, savedExamInfoBy);
						}
						xmlWriter.Close();
					}
					ReplaceFile(tempFile, bspFile);
				}
			}
			catch (Exception exception)
			{
				_log.Error("Error in exporting tests", exception);
				success = false;
				DeleteQuietly(tempFile);
			}
			return success;
		}

		/// <summary>
		/// Stores the operator's exam information in <paramref name="bspFile"/> (see
		/// <see cref="SavedExamInfo"/>), replacing any earlier copy; the analysis data is left as
		/// it is. Returns false, after logging, when the file cannot be rewritten.
		/// </summary>
		public static bool SaveExamInfo(string bspFile, IDictionary<string, string> values, string savedBy)
		{
			lock (_fileLock)
			{
				string tempFile = TempFileFor(bspFile);
				try
				{
					XmlDocument xmlDocument = new XmlDocument();
					using (FileStream stream = OpenForReading(bspFile))
					{
						xmlDocument.Load(stream);
					}
					XmlElement root = xmlDocument.DocumentElement;
					foreach (XmlNode oldInfo in root.SelectNodes(SavedExamInfo.ELEMENT).Cast<XmlNode>().ToList())
					{
						root.RemoveChild(oldInfo);
					}
					using (XmlWriter infoWriter = root.CreateNavigator().AppendChild())
					{
						SavedExamInfo.Write(infoWriter, values, DateTime.Now, savedBy);
					}
					// The same layout Save writes.
					XmlWriterSettings xmlWriterSettings = new XmlWriterSettings
					{
						Indent = true,
						OmitXmlDeclaration = true,
						NewLineOnAttributes = true,
						Encoding = Encoding.UTF8
					};
					using (XmlWriter xmlWriter = XmlWriter.Create(tempFile, xmlWriterSettings))
					{
						xmlDocument.Save(xmlWriter);
					}
					ReplaceFile(tempFile, bspFile);
					return true;
				}
				catch (Exception ex)
				{
					_log.Error("Failed to save the exam information in " + bspFile, ex);
					try
					{
						if (File.Exists(tempFile))
						{
							File.Delete(tempFile);
						}
					}
					catch (Exception)
					{
					}
					return false;
				}
			}
		}

		/// <summary>
		/// Stores <paramref name="record"/> as the ENS exam cached in <paramref name="bspFile"/>
		/// (see <see cref="EnsExamCache"/>), replacing any earlier copy; the analysis data is
		/// left as it is. Written to a temp file and swapped in, so the record is never seen
		/// half-written. Returns false, after logging, when the file cannot be rewritten.
		/// </summary>
		public static bool SaveEnsExamCache(string bspFile, EnsExamRecord record)
		{
			lock (_fileLock)
			{
				string tempFile = TempFileFor(bspFile);
				try
				{
					XmlDocument xmlDocument = new XmlDocument();
					using (FileStream stream = OpenForReading(bspFile))
					{
						xmlDocument.Load(stream);
					}
					XmlElement root = xmlDocument.DocumentElement;
					foreach (XmlNode oldCache in root.SelectNodes(EnsExamCache.ELEMENT).Cast<XmlNode>().ToList())
					{
						root.RemoveChild(oldCache);
					}
					using (XmlWriter cacheWriter = root.CreateNavigator().AppendChild())
					{
						EnsExamCache.Write(cacheWriter, record, DateTime.Now);
					}
					// The same layout Save writes.
					XmlWriterSettings xmlWriterSettings = new XmlWriterSettings
					{
						Indent = true,
						OmitXmlDeclaration = true,
						NewLineOnAttributes = true,
						Encoding = Encoding.UTF8
					};
					using (XmlWriter xmlWriter = XmlWriter.Create(tempFile, xmlWriterSettings))
					{
						xmlDocument.Save(xmlWriter);
					}
					ReplaceFile(tempFile, bspFile);
					return true;
				}
				catch (Exception ex)
				{
					_log.Error("Failed to save the ENS exam cache in " + bspFile, ex);
					try
					{
						if (File.Exists(tempFile))
						{
							File.Delete(tempFile);
						}
					}
					catch (Exception)
					{
					}
					return false;
				}
			}
		}

		// Moves a fully written temp file over the target, retrying while the target is locked
		// by a concurrent reader. The target either keeps its previous content or is the
		// complete new file -- never a partial one. (The Stress analyzer's StoreTests has the same.)
		private static void ReplaceFile(string tempFile, string targetFile)
		{
			int attempt = 0;
			while (true)
			{
				try
				{
					if (File.Exists(targetFile))
					{
						File.Replace(tempFile, targetFile, null);
					}
					else
					{
						File.Move(tempFile, targetFile);
					}
					return;
				}
				catch (IOException)
				{
					attempt++;
					if (attempt > 10)
					{
						throw;
					}
					System.Threading.Thread.Sleep(500);
				}
			}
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
				using (FileStream bspStream = OpenForReading(filename))
				using (XmlReader xmlReader = XmlReader.Create(bspStream, xmlReaderSettings))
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
				using (FileStream bspStream = OpenForReading(filename))
				using (XmlReader xmlReader = XmlReader.Create(bspStream, xmlReaderSettings))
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

		public static bool Load(string filename, out AnalysisTestInfo testInfo, out PatientInfo patientInfo, out RestHQData restHQData, out HRTrend hrTrend, out LongAveECGData longAveECGData, out List<RestTestHistory> restTestHistorys, out List<LeadResult> leadResults)
		{
			bool success = true;
			testInfo = null;
			restHQData = null;
			hrTrend = null;
			longAveECGData = null;
			patientInfo = null;
			restTestHistorys = new List<RestTestHistory>();
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
			XmlLayer xmlLayer = XmlLayer.GetInstance();
			leadResults = new List<LeadResult>();
			try
			{
				using (FileStream bspStream = OpenForReading(filename))
				using (XmlReader xmlReader = XmlReader.Create(bspStream, xmlReaderSettings))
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
								else if (dataObj is HRTrend)
								{
									hrTrend = (HRTrend)dataObj;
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

		private static string ReadAllTextShared(string path)
		{
			using (FileStream stream = OpenForReading(path))
			using (StreamReader reader = new StreamReader(stream))
			{
				return reader.ReadToEnd();
			}
		}

		public static string GetFulFile(string xmlFile)
		{
			string[] fulSplit = Regex.Split(ReadAllTextShared(xmlFile), ".ful<");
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
				return Convert.ToInt32(Regex.Split(ReadAllTextShared(bspFile), "<ICMIDiagCode")[1].Split('>')[0].Split('"')[3]);
			}
			return -1;
		}

		public static int GetQRS(string bspFile)
		{
			if (File.Exists(bspFile))
			{
				string[] qrsSplit = Regex.Split(ReadAllTextShared(bspFile), "<QRSPos1")[1].Split('>');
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
