using System;
using System.Globalization;
using System.IO;
using System.Xml;
using log4net;

namespace HyperQAnalysisRest.Ens
{
	/// <summary>
	/// What identifies one recording's exam in the ENS database, strongest first:
	///
	///   ExamId    - exam_master.exam_id, unique. The Edan XML carries it as the code of the
	///               timepointEvent ("&lt;timepointEvent&gt;&lt;code code="2026101600001"/&gt;").
	///   PatientId - exam_master.patient_id, NOT unique (a patient can have several exams, and
	///               test ids such as "DEMOTest" are reused). The middle segment of the Edan id
	///               "1.&lt;patient_id&gt;.&lt;yyyyMMdd&gt;.&lt;HHmmss&gt;", or the id as it is for other formats.
	///   ExamTime  - exam_master.exam_date_time. The last two segments of that same id, which
	///               ENS stores to the second; the recording's start time otherwise.
	///
	/// SiteName is the testing site Edan writes into the recording; it is not a match key, but
	/// the last fallback for the hospital name when ENS and the settings have none.
	/// </summary>
	public sealed class EnsExamKey
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(EnsExamKey));

		// The exam id and site name sit in the first few dozen elements of an Edan XML; the
		// waveform (tens of MB) follows. Reading stops at the first sequenceSet, or after this
		// many elements for a file laid out differently, so the lookup never scans the waveform.
		private const int MAX_HEADER_ELEMENTS = 400;

		public string ExamId { get; private set; } = string.Empty;

		public string PatientId { get; private set; } = string.Empty;

		/// <summary>The id exactly as the recording holds it, e.g. "1.202610160000.20261016.153626".</summary>
		public string RawPatientId { get; private set; } = string.Empty;

		public DateTime? ExamTime { get; private set; }

		public string SiteName { get; private set; } = string.Empty;

		public bool IsEmpty => ExamId.Length == 0 && PatientId.Length == 0;

		/// <summary>
		/// Builds the key for a loaded test. <paramref name="testFile"/> is the recording or its
		/// "&lt;name&gt;_bsp" result (the XML is then looked for next to it);
		/// <paramref name="patientId"/> and <paramref name="startTime"/> come from the parsed test.
		/// </summary>
		public static EnsExamKey FromTest(string testFile, string patientId, DateTime startTime)
		{
			EnsExamKey key = new EnsExamKey();
			key.RawPatientId = (patientId ?? string.Empty).Trim();
			key.PatientId = EnsDbReader.ExtractEnsPatientId(key.RawPatientId);
			key.ExamTime = ParseIdTime(key.RawPatientId);
			if (!key.ExamTime.HasValue && startTime != DateTime.MinValue)
			{
				key.ExamTime = startTime;
			}
			string datFile = DAQInterface.Edan.EdanDatFile.FindDatFileForTest(testFile);
			if (datFile != null)
			{
				key.ReadDatHeader(datFile);
			}
			string xmlFile = FindRecordingXml(testFile);
			if (xmlFile != null && (key.ExamId.Length == 0 || key.SiteName.Length == 0))
			{
				key.ReadXmlHeader(xmlFile);
			}
			return key;
		}

		private void ReadDatHeader(string datFile)
		{
			try
			{
				DAQInterface.Edan.EdanDatFile.DatMetadata meta = DAQInterface.Edan.EdanDatFile.ReadMetadata(datFile, strictStressPhases: false);
				if (ExamId.Length == 0 && meta.ExamId.Length > 0)
				{
					ExamId = meta.ExamId;
				}
				if (SiteName.Length == 0 && meta.InstitutionName.Length > 0)
				{
					SiteName = meta.InstitutionName;
				}
			}
			catch (Exception ex)
			{
				_log.Warn("Could not read the exam id from " + datFile, ex);
			}
		}

		public override bool Equals(object obj)
		{
			EnsExamKey other = obj as EnsExamKey;
			return other != null && other.ExamId == ExamId && other.PatientId == PatientId && other.ExamTime == ExamTime;
		}

		public override int GetHashCode()
		{
			return (ExamId + "|" + PatientId + "|" + ExamTime).GetHashCode();
		}

		public override string ToString()
		{
			return "exam id '" + ExamId + "', patient id '" + PatientId + "', exam time " + (ExamTime.HasValue ? ExamTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "(unknown)");
		}

		// "1.<patient_id>.<yyyyMMdd>.<HHmmss>" -> the date and time; null for any other id.
		private static DateTime? ParseIdTime(string rawPatientId)
		{
			string[] segments = rawPatientId.Split('.');
			if (segments.Length == 4 && DateTime.TryParseExact(segments[2] + segments[3], "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var examTime))
			{
				return examTime;
			}
			return null;
		}

		// The vendor XML of a test: the file itself, or "<name>.xml" next to a "<name>_bsp" result.
		private static string FindRecordingXml(string testFile)
		{
			if (string.IsNullOrEmpty(testFile))
			{
				return null;
			}
			try
			{
				if (testFile.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
				{
					return File.Exists(testFile) ? testFile : null;
				}
				if (testFile.EndsWith("_bsp", StringComparison.OrdinalIgnoreCase))
				{
					string xmlFile = testFile.Substring(0, testFile.Length - "_bsp".Length) + ".xml";
					return File.Exists(xmlFile) ? xmlFile : null;
				}
			}
			catch (Exception ex)
			{
				_log.Warn("Could not locate the recording XML for " + testFile, ex);
			}
			return null;
		}

		// Reads timepointEvent/code@code (the ENS exam id) and the first site name from the
		// header of an Edan HL7 aECG file. Other XML formats have neither and leave both empty.
		private void ReadXmlHeader(string xmlFile)
		{
			try
			{
				XmlReaderSettings settings = new XmlReaderSettings
				{
					DtdProcessing = DtdProcessing.Ignore,
					XmlResolver = null,
					IgnoreComments = true,
					IgnoreWhitespace = true
				};
				using (FileStream stream = new FileStream(xmlFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
				using (XmlReader reader = XmlReader.Create(stream, settings))
				{
					bool inTimepointEvent = false;
					bool inSiteLocation = false;
					int elements = 0;
					while (reader.Read())
					{
						if (reader.NodeType != XmlNodeType.Element)
						{
							continue;
						}
						string name = reader.LocalName;
						if (name == "sequenceSet" || ++elements > MAX_HEADER_ELEMENTS)
						{
							break;
						}
						if (name == "timepointEvent")
						{
							inTimepointEvent = true;
						}
						else if (inTimepointEvent && name == "code")
						{
							ExamId = (reader.GetAttribute("code") ?? string.Empty).Trim();
							inTimepointEvent = false;
						}
						else if (name == "ExamID" && ExamId.Length == 0)
						{
							// The <root> XML beside an Edan .dat recording: ExamInfo/ExamID.
							ExamId = reader.ReadElementContentAsString().Trim();
						}
						else if (name == "InstitutionName" && SiteName.Length == 0)
						{
							// The same XML: Hardware/InstitutionName.
							SiteName = reader.ReadElementContentAsString().Trim();
						}
						else if (name == "trialSite" || name == "testingSite")
						{
							inSiteLocation = true;
						}
						else if (inSiteLocation && name == "name" && SiteName.Length == 0)
						{
							SiteName = reader.ReadElementContentAsString().Trim();
							inSiteLocation = false;
						}
					}
				}
			}
			catch (Exception ex)
			{
				_log.Warn("Could not read the exam id from " + xmlFile, ex);
			}
		}
	}
}
