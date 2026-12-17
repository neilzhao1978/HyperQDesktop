using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;
using CommonUtils;
using DAQInterface.Edan;
using Persistence;
using Persistence.DataObj;
using log4net;

namespace HyperQAnalysis
{
	public class StoreTests
	{
		private static readonly ILog _log;
		public static string FILE_SUFFIX;
		public static string META_FILE_EXT;
		public static string VIS_FILE_EXT;
		private static string TEST_TAG;

		// One writer at a time for the _bsp files of this process: Save, AddHQData and the
		// ENS cache (SaveEnsExamCache, written from a worker thread) each rewrite a whole file,
		// and two of them interleaved would lose one's changes.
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
					Thread.Sleep(250);
				}
			}
		}

		public static bool Save(ref AnalysisTestInfo testInfo, ref PatientInfo patientInfo, ref ClinicInfo clinicInfo, ref HQTrend hqTrend, ref HRTrend hrTrend, string patientMetaFile, List<StressTestHistory> stressTestHistorys, LongAveECGData longAveECGData, ExerciseEcg exerciseECG, List<LeadResult> leadResults, out string bspFile)
		{
			lock (_fileLock)
			{
				return SaveLocked(ref testInfo, ref patientInfo, ref clinicInfo, ref hqTrend, ref hrTrend, patientMetaFile, stressTestHistorys, longAveECGData, exerciseECG, leadResults, out bspFile);
			}
		}

		private static bool SaveLocked(ref AnalysisTestInfo testInfo, ref PatientInfo patientInfo, ref ClinicInfo clinicInfo, ref HQTrend hqTrend, ref HRTrend hrTrend, string patientMetaFile, List<StressTestHistory> stressTestHistorys, LongAveECGData longAveECGData, ExerciseEcg exerciseECG, List<LeadResult> leadResults, out string bspFile)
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
				if (patientInfo != null && patientInfo.Id != null)
				{
					string directoryName = Path.GetDirectoryName(patientMetaFile);
					bspFile = Path.Combine(directoryName, GetFileName(patientMetaFile));
					// Write to a temp file and swap it in afterwards: creating the
					// _bsp directly would make it visible (empty, then partial) for
					// the whole multi-second export, and anything keying on the
					// file's existence (CalcAnalysisWork's cache check, external
					// watchers) could pick up an incomplete file.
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
						xmlWriter.WriteStartElement(typeof(AnalysisTestInfo).Name + "s");
						testInfo.Export(xmlWriter);
						xmlWriter.WriteEndElement();
						xmlWriter.WriteStartElement(typeof(PatientInfo).Name + "s");
						patientInfo.Export(xmlWriter);
						xmlWriter.WriteEndElement();
						xmlWriter.WriteStartElement(typeof(ClinicInfo).Name + "s");
						clinicInfo.Export(xmlWriter);
						xmlWriter.WriteEndElement();
						xmlWriter.WriteStartElement(typeof(HQTrend).Name + "s");
						hqTrend.Export(xmlWriter);
						xmlWriter.WriteEndElement();
						xmlWriter.WriteStartElement(typeof(HRTrend).Name + "s");
						hrTrend.Export(xmlWriter);
						xmlWriter.WriteEndElement();
						if (longAveECGData != null)
						{
							xmlWriter.WriteStartElement(typeof(LongAveECGData).Name + "s");
							longAveECGData.Export(xmlWriter);
							xmlWriter.WriteEndElement();
						}
						for (int i = 0; i < stressTestHistorys.Count; i++)
						{
							xmlWriter.WriteStartElement(typeof(StressTestHistory).Name + "s");
							stressTestHistorys[i].Export(xmlWriter);
							xmlWriter.WriteEndElement();
						}
						xmlWriter.WriteStartElement(typeof(LeadResult).Name + "s");
						for (int j = 0; j < leadResults.Count; j++)
						{
							leadResults[j].Export(xmlWriter);
						}
						xmlWriter.WriteEndElement();
						if (exerciseECG != null)
						{
							xmlWriter.WriteStartElement(typeof(ExerciseEcg).Name + "s");
							exerciseECG.Export(xmlWriter);
							xmlWriter.WriteEndElement();
						}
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

		// Moves a fully written temp file over the target, retrying while the
		// target is locked by a concurrent reader. The target either keeps its
		// previous content or is the complete new file -- never a partial one.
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
					Thread.Sleep(500);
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

		/// <summary>
		/// Stores <paramref name="record"/> as the ENS exam cached in <paramref name="bspFile"/>
		/// (see <see cref="EnsExamCache"/>), replacing any earlier copy; the analysis data is
		/// left as it is. Returns false, after logging, when the file cannot be rewritten.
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
					// The same layout Save writes, and the same temp-then-swap.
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
					DeleteQuietly(tempFile);
					return false;
				}
			}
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
					// The same layout Save writes, and the same temp-then-swap.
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
					DeleteQuietly(tempFile);
					return false;
				}
			}
		}

		public static void AddHQData(string filename, string xmlData)
		{
			lock (_fileLock)
			{
				AddHQDataLocked(filename, xmlData);
			}
		}

		private static void AddHQDataLocked(string filename, string xmlData)
		{
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (FileStream stream = OpenForReading(filename))
				{
					xmlDocument.Load(stream);
				}
				XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//StressTestHistory");
				if (xmlNodeList != null && xmlNodeList.Count > 0)
				{
					xmlNodeList[xmlNodeList.Count - 1].AppendChild(xmlDocument.ImportNode(XmlHelper.GetElement(xmlData), deep: true));
					// Same temp-then-swap as Save: an in-place rewrite would leave
					// the _bsp truncated/partial while XmlDocument streams it out.
					string tempFile = TempFileFor(filename);
					try
					{
						xmlDocument.Save(tempFile);
						ReplaceFile(tempFile, filename);
					}
					catch (Exception)
					{
						DeleteQuietly(tempFile);
						throw;
					}
				}
			}
			catch (Exception ex)
			{
				_log.Error("Failed to append HQ data to " + filename, ex);
			}
		}

		public static bool Load(string filename, out AnalysisTestInfo testInfo, out PatientInfo patientInfo, out ClinicInfo clinicInfo, out HQTrend hqTrend, out HRTrend hrTrend, out LongAveECGData longAveECGData, out List<StressTestHistory> stressTestHistorys, out ExerciseEcg exerciseEcg, out List<LeadResult> leadResults)
		{
			bool success = true;
			testInfo = null;
			hqTrend = null;
			hrTrend = null;
			patientInfo = null;
			clinicInfo = null;
			longAveECGData = null;
			exerciseEcg = null;
			stressTestHistorys = new List<StressTestHistory>();
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
			XmlLayer instance = XmlLayer.GetInstance();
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
							if (xmlReader.NodeType == XmlNodeType.Element && instance.ReadObject(xmlReader, out var dataObj))
							{
								if (dataObj is AnalysisTestInfo)
								{
									testInfo = (AnalysisTestInfo)dataObj;
								}
								else if (dataObj is PatientInfo)
								{
									patientInfo = (PatientInfo)dataObj;
								}
								else if (dataObj is ClinicInfo)
								{
									clinicInfo = (ClinicInfo)dataObj;
								}
								else if (dataObj is HQTrend)
								{
									hqTrend = (HQTrend)dataObj;
								}
								else if (dataObj is HRTrend)
								{
									hrTrend = (HRTrend)dataObj;
								}
								else if (dataObj is LongAveECGData)
								{
									longAveECGData = (LongAveECGData)dataObj;
								}
								else if (dataObj is StressTestHistory)
								{
									stressTestHistorys.Add((StressTestHistory)dataObj);
								}
								else if (dataObj is ExerciseEcg)
								{
									exerciseEcg = (ExerciseEcg)dataObj;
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
			string content;
			using (FileStream stream = OpenForReading(xmlFile))
			using (StreamReader reader = new StreamReader(stream))
			{
				content = reader.ReadToEnd();
			}
			string[] segments = Regex.Split(content, ".ful<");
			if (segments.Length != 0)
			{
				string[] nameParts = segments[0].Split('>');
				string[] pathParts = xmlFile.Split('\\');
				return xmlFile.Replace(pathParts[pathParts.Length - 1], nameParts[nameParts.Length - 1] + ".ful");
			}
			return "";
		}

		public static bool LoadStressTestHistorys(string filename, out List<StressTestHistory> stressTestHistorys)
		{
			bool success = true;
			stressTestHistorys = new List<StressTestHistory>();
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
			XmlLayer instance = XmlLayer.GetInstance();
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
							if (xmlReader.NodeType == XmlNodeType.Element && instance.ReadObject(xmlReader, out var dataObj) && dataObj is StressTestHistory)
							{
								stressTestHistorys.Add((StressTestHistory)dataObj);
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

		public static string GetFileName(string file)
		{
			if (file.EndsWith("_bsp"))
			{
				return Path.GetFileName(file);
			}
			return Path.GetFileNameWithoutExtension(file) + FILE_SUFFIX;
		}

		// The list of saved tests is built by scanning the data folder each time it is
		// shown, keyed by meta file. It used to be cached in a Patients.csv index written
		// next to the data, but the index was thrown away and rebuilt from scratch
		// whenever a row disagreed with the file it described, so opening a test
		// re-parsed the whole folder anyway -- and the stress and the rest analyzer both
		// wrote their rows into that one file and trusted each other's.
		public static OrderedDictionary SavedTestsList(string path)
		{
			OrderedDictionary savedTests = new OrderedDictionary();
			FileInfo[] metaFiles = FileCommands.GetFilesInDir(path, "*" + META_FILE_EXT, VIS_FILE_EXT);
			if (metaFiles == null)
			{
				return savedTests;
			}
			foreach (FileInfo metaFile in metaFiles)
			{
				TestFilesInfo testFiles = GetTestFilesInfo(metaFile.FullName);
				// Rest recordings share the folder; they belong to the rest analyzer's list.
				if (testFiles != null && testFiles.TestType == "Stress")
				{
					savedTests.Add(metaFile.FullName, testFiles);
				}
			}
			return savedTests;
		}

		private static TestFilesInfo GetTestFilesInfo(string patientFilename)
		{
			AnalysisTestInfo testInfo = new AnalysisTestInfo();
			PatientInfo patientInfo = new PatientInfo();
			ClinicInfo clinicInfo = new ClinicInfo();
			TestMetaData testMetaData = new TestMetaData(patientFilename, ref testInfo, ref patientInfo, ref clinicInfo);
			if (!testMetaData.Parse(isSavedTest: true))
			{
				_log.Error("Error parsing the meta data file for file : " + patientFilename);
				return null;
			}
			string ecgFile = (string.IsNullOrEmpty(testMetaData.EcgDataFile) ? "" : Path.Combine(Path.GetDirectoryName(patientFilename), testMetaData.EcgDataFile));
			return new TestFilesInfo
			{
				Id = patientInfo.Id,
				FirstName = patientInfo.FirstName,
				LastName = patientInfo.LastName,
				Date = testInfo.StartTime,
				PatientFilename = patientFilename,
				// Edan and Biomedical keep the samples in the meta file itself.
				DataFilename = ((testMetaData.DeviceType == DeviceType.Biomedical || testMetaData.DeviceType == DeviceType.Edan) ? patientFilename : ecgFile),
				TestType = testInfo.TestType,
				DeviceType = testMetaData.DeviceType
			};
		}

		static StoreTests()
		{
			_log = LogManager.GetLogger(typeof(StoreTests));
			FILE_SUFFIX = "_bsp";
			META_FILE_EXT = ".xml";
			VIS_FILE_EXT = "_vis.xml";
			TEST_TAG = "HyperQTest";
		}
	}
}
