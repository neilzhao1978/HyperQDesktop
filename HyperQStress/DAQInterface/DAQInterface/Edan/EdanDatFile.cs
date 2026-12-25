using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using log4net;

namespace DAQInterface.Edan
{
	// Reader for Edan's own recording file, the encrypted "<name>.dat" that the SE-1515
	// workstation keeps beside a small "<name>.xml" (root element <root>: patient, exam and
	// measurement fields, no samples). The format is described in
	// HyperQStress\doc\EDAN_DAT_READER_SPEC.md; this is that specification's reader:
	//
	//   records   : uint16 group, uint16 element, uint32 length, payload (little-endian), from byte 0
	//   markers   : record 0 = 003B,2001 "EDAN:125" or "EDAN:128", record 1 = 003B,2003 "KEP:101" (plaintext)
	//   payloads  : every later one AES-256-ECB with a fixed key, then uint32 length + zero padding
	//   waveforms : ten byte swaps, Edan's LZW (MSB-first codes), then int16 little-endian samples
	//
	// 003C,0051..005C holds the raw, unfiltered 12-lead rhythm whose int16 counts match the <digits>
	// of the HL7 aECG export sample for sample; 003C,0001..000C holds the display rhythm, which is
	// byte-identical when no display pre-filter is baked in (e.g. 350 Hz, 003B,4200 = NO) and
	// low-pass filtered otherwise (e.g. 100 Hz, 003B,4200 = YES, which attenuates the 150-250 Hz
	// HF-QRS band). ReadPrimaryLeads reads 003C,0051..005C when present (falling back to
	// 003C,0001..000C only if absent) and hands the counts to the analyzer like XmlFile.
	// Anything not as verified is rejected rather than guessed: another version marker, another lead
	// count, sample width, rate or scale.
	public static class EdanDatFile
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(EdanDatFile));

		public const string DAT_EXTENSION = ".dat";

		// The root element of the XML Edan writes beside the .dat.
		public const string COMPANION_XML_ROOT = "root";

		private const string VERSION_MARKER_125 = "EDAN:125";

		private const string VERSION_MARKER_128 = "EDAN:128";

		private const string KEY_MARKER = "KEP:101";

		private static readonly byte[] KEY = HexToBytes("883d5ed619385efa9e4d068f952b409a977910f3cf81aa64844351001d342f7a");

		private const int RECORD_HEADER_SIZE = 8;

		private const int AES_BLOCK = 16;

		// Tags (group, element). Scalars are ASCII decimal text.
		private const ushort META_GROUP = 0x003B;

		private const ushort LEAD_COUNT_GROUP = 0x003A;

		private const ushort LEAD_COUNT_ELEMENT = 0x0005;

		private const ushort SAMPLING_RATE_ELEMENT = 0x001A;      // group 003A

		private const ushort BITS_PER_SAMPLE_ELEMENT = 0x0021;    // group 003B

		private const ushort SCALE_NUMERATOR_ELEMENT = 0x0022;    // group 003B, uV per count numerator

		private const ushort SCALE_DENOMINATOR_ELEMENT = 0x0023;  // group 003B

		private const ushort RHYTHM_SAMPLES_ELEMENT = 0x0024;     // group 003B, samples per lead

		private const ushort WAVE_GROUP = 0x003C;

		// Display/filtered rhythm leads I, II, III, aVR, aVL, aVF, V1..V6 are 003C,0001..000C;
		// the raw unfiltered rhythm leads (matching the HL7 aECG export) are 003C,0051..005C.
		private const ushort RHYTHM_FIRST_ELEMENT = 0x0001;

		private const ushort RHYTHM_RAW_FIRST_ELEMENT = 0x0051;

		private const int PRIMARY_LEADS = 12;

		private const int BITS_PER_SAMPLE = 16;

		// What the analyzer's Edan path assumes (EdanECGInterface: 1000 Hz, 0.1575 uV per count).
		private const int SAMPLING_RATE = 1000;

		private const int SCALE_NUMERATOR = 1575;

		private const int SCALE_DENOMINATOR = 10000;

		// A resource limit of this reader, not a field of the format (16 M samples = 4.6 h at 1 kHz).
		private const int MAX_SAMPLES = 16000000;

		// The analyzer's eight leads in its order (EdanECGInterface._deviceLeads): I, II, V1..V6,
		// as 0-based columns of the twelve primary leads.
		private static readonly int[] ANALYZER_LEAD_COLUMNS = new int[8] { 0, 1, 6, 7, 8, 9, 10, 11 };

		// Byte swaps undone before the LZW decoder, for a payload longer than 200 bytes:
		// (position from the start, position from the end).
		private static readonly int[,] SWAPS = new int[10, 2]
		{
			{ 7, 82 }, { 14, 65 }, { 25, 9 }, { 37, 93 }, { 41, 14 },
			{ 50, 76 }, { 68, 27 }, { 72, 31 }, { 79, 48 }, { 93, 50 }
		};

		private const int SWAP_MIN_LENGTH = 200;

		// 003B,0012: the recording mode, "STRESS" for an exercise test ("AUTO" for a resting one).
		private const ushort MODE_ELEMENT = 0x0012;

		private const string STRESS_MODE = "STRESS";

		// 003B,3215 of a stress recording: the protocol name (UTF-8, zero-padded to 30 bytes), then
		// int32 seconds of pre-exercise, exercise and recovery (then fields not used here). Verified on
		// one SE-1515 recording: 女(30-70), 180 / 432 / 186 s, which add up to the 798 s recorded, the
		// exercise time matches the XML's ExerciseTotalTime, and the .dat's own heart-rate trend rises
		// from 180 s and peaks at 612 s.
		private const ushort PHASES_ELEMENT = 0x3215;

		private const int PHASES_NAME_LENGTH = 30;

		private const int PHASES_MIN_LENGTH = PHASES_NAME_LENGTH + 12;

		// How far the three phases may add up from the recorded length, in seconds.
		private const int PHASES_TOLERANCE_SECONDS = 2;

		// Maximum stored payload length decrypted during metadata-only scans (skips large waveforms).
		private const uint METADATA_MAX_RECORD_LENGTH = 4096;

		// Patient, exam, and acquisition metadata decrypted directly from an Edan .dat file.
		public sealed class DatMetadata
		{
			public string PatientId = string.Empty;           // 0010,0020
			public string PatientName = string.Empty;         // 0010,0010
			public string Sex = string.Empty;                 // 0010,0040
			public string BirthDate = string.Empty;           // 0010,0030
			public string Age = string.Empty;                 // 0010,1010
			public string AgeUnit = string.Empty;             // 003B,0073
			public string Stature = string.Empty;             // 0010,1020
			public string Weight = string.Empty;              // 0010,1030
			public string ExamId = string.Empty;              // 0020,0010
			public string ExamDateTime = string.Empty;        // 0008,0020 (yyyyMMddHHmmss)
			public string PatientSource = string.Empty;       // 003B,2202 (1=Inpatient, 2=Outpatient)
			public string VisitId = string.Empty;             // 003B,0006 (住院号/门诊号)
			public string BedNo = string.Empty;               // 003B,0005 (病床号)
			public string RequestDepartment = string.Empty;   // 003B,0009 (申请科室)
			public string PerformedDepartment = string.Empty; // 003B,2013 (检查科室)
			public string InstitutionName = string.Empty;     // 0008,0080
			public string DataMode = string.Empty;            // 003B,0012 (AUTO / STRESS)
			public int SamplingFreq;                          // 003A,001A
			public int SamplingPeriod;                        // 003B,0024
			public int HeartRate;                             // 003B,1050
			public string DiagnosisResult = string.Empty;     // 003B,4804
			public ExercisePhases Phases;                     // 003B,3215 (stress only)

			public bool IsStress => string.Equals(DataMode, STRESS_MODE, StringComparison.OrdinalIgnoreCase);

			public bool TryGetExamDateTime(out DateTime examTime)
			{
				if (!string.IsNullOrEmpty(ExamDateTime))
				{
					if (DateTime.TryParseExact(ExamDateTime, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out examTime))
					{
						return true;
					}
					if (DateTime.TryParseExact(ExamDateTime, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out examTime))
					{
						return true;
					}
				}
				examTime = DateTime.MinValue;
				return false;
			}
		}

		// Fast header-only check (reads the first 31 bytes) to distinguish an Edan SE-1515 .dat
		// recording from unrelated .dat files (e.g. simulator recordings).
		public static bool IsValidDatFile(string path)
		{
			try
			{
				if (string.IsNullOrEmpty(path) || !path.EndsWith(DAT_EXTENSION, StringComparison.OrdinalIgnoreCase) || !File.Exists(path))
				{
					return false;
				}
				using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
				{
					if (stream.Length < 31)
					{
						return false;
					}
					byte[] head = new byte[31];
					if (stream.Read(head, 0, head.Length) != head.Length)
					{
						return false;
					}
					ushort g0 = BitConverter.ToUInt16(head, 0);
					ushort e0 = BitConverter.ToUInt16(head, 2);
					uint l0 = BitConverter.ToUInt32(head, 4);
					if (g0 != META_GROUP || e0 != 0x2001 || l0 != 8)
					{
						return false;
					}
					string v0 = Encoding.ASCII.GetString(head, 8, 8);
					if (v0 != VERSION_MARKER_125 && v0 != VERSION_MARKER_128)
					{
						return false;
					}
					ushort g1 = BitConverter.ToUInt16(head, 16);
					ushort e1 = BitConverter.ToUInt16(head, 18);
					uint l1 = BitConverter.ToUInt32(head, 20);
					if (g1 != META_GROUP || e1 != 0x2003 || l1 != 7)
					{
						return false;
					}
					string v1 = Encoding.ASCII.GetString(head, 24, 7);
					return v1 == KEY_MARKER;
				}
			}
			catch (Exception)
			{
				return false;
			}
		}

		// Reads patient, exam, acquisition, diagnosis, and (for stress) exercise-phase metadata
		// directly from an Edan .dat file without decoding waveforms.
		public static DatMetadata ReadMetadata(string datFile, bool strictStressPhases = false)
		{
			DatMetadata meta = new DatMetadata();
			byte[] phasesRaw = null;
			using (FileStream stream = new FileStream(datFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
			using (Aes aes = Aes.Create())
			{
				aes.Key = KEY;
				aes.Mode = CipherMode.ECB;
				aes.Padding = PaddingMode.None;
				using (ICryptoTransform decryptor = aes.CreateDecryptor())
				{
					byte[] header = new byte[RECORD_HEADER_SIZE];
					int index = 0;
					while (stream.Position < stream.Length)
					{
						if (stream.Read(header, 0, RECORD_HEADER_SIZE) != RECORD_HEADER_SIZE)
						{
							throw new InvalidDataException("Edan .dat: truncated record header");
						}
						ushort group = BitConverter.ToUInt16(header, 0);
						ushort element = BitConverter.ToUInt16(header, 2);
						uint length = BitConverter.ToUInt32(header, 4);
						if (length > stream.Length - stream.Position)
						{
							throw new InvalidDataException("Edan .dat: a record runs past the end of the file");
						}
						bool wanted = index < 2 || (length <= METADATA_MAX_RECORD_LENGTH && IsMetadataTag(group, element));
						if (wanted)
						{
							byte[] payload = new byte[length];
							if (stream.Read(payload, 0, (int)length) != length)
							{
								throw new InvalidDataException("Edan .dat: truncated record");
							}
							Record record = new Record { Group = group, Element = element, Payload = payload };
							if (index < 2)
							{
								bool ok = (index == 0) ? IsVersionMarker(record) : IsMarker(record, 0x2003, KEY_MARKER);
								if (!ok)
								{
									throw new InvalidDataException("Unsupported Edan .dat version (expected " + VERSION_MARKER_125 + "/" + VERSION_MARKER_128 + " and " + KEY_MARKER + ")");
								}
							}
							else
							{
								byte[] plain = Unframe(decryptor, record);
								if (group == META_GROUP && element == PHASES_ELEMENT)
								{
									if (phasesRaw == null)
									{
										phasesRaw = plain;
									}
								}
								else
								{
									ApplyMetadataField(meta, group, element, Encoding.UTF8.GetString(plain).Trim());
								}
							}
						}
						else
						{
							stream.Seek(length, SeekOrigin.Current);
						}
						index++;
					}
				}
			}
			if (meta.IsStress)
			{
				if (phasesRaw == null || phasesRaw.Length < PHASES_MIN_LENGTH)
				{
					if (strictStressPhases)
					{
						throw new InvalidDataException("Edan .dat stress recording without its exercise phases (003B,3215)");
					}
				}
				else
				{
					int nameLength = Array.IndexOf(phasesRaw, (byte)0, 0, PHASES_NAME_LENGTH);
					ExercisePhases parsed = new ExercisePhases
					{
						Protocol = Encoding.UTF8.GetString(phasesRaw, 0, (nameLength < 0) ? PHASES_NAME_LENGTH : nameLength).Trim(),
						PreExerciseSeconds = BitConverter.ToInt32(phasesRaw, PHASES_NAME_LENGTH),
						ExerciseSeconds = BitConverter.ToInt32(phasesRaw, PHASES_NAME_LENGTH + 4),
						RecoverySeconds = BitConverter.ToInt32(phasesRaw, PHASES_NAME_LENGTH + 8)
					};
					int recordedSeconds = (meta.SamplingFreq > 0 && meta.SamplingPeriod > 0) ? (meta.SamplingPeriod / meta.SamplingFreq) : -1;
					bool valid = parsed.PreExerciseSeconds >= 0 && parsed.ExerciseSeconds > 0 && parsed.RecoverySeconds >= 0 && recordedSeconds >= 0 && Math.Abs(parsed.PreExerciseSeconds + parsed.ExerciseSeconds + parsed.RecoverySeconds - recordedSeconds) <= PHASES_TOLERANCE_SECONDS;
					if (!valid && strictStressPhases)
					{
						throw new InvalidDataException("Edan .dat: exercise phases " + parsed + " do not fit the " + recordedSeconds + " s recorded");
					}
					if (valid)
					{
						meta.Phases = parsed;
					}
				}
			}
			return meta;
		}

		private static bool IsMetadataTag(ushort group, ushort element)
		{
			switch (group)
			{
			case 0x0008:
				return element == 0x0020 || element == 0x0080;
			case 0x0010:
				return element == 0x0010 || element == 0x0020 || element == 0x0030 || element == 0x0040 || element == 0x1010 || element == 0x1020 || element == 0x1030;
			case 0x0020:
				return element == 0x0010;
			case 0x003A:
				return element == SAMPLING_RATE_ELEMENT;
			case 0x003B:
				return element == 0x0005 || element == 0x0006 || element == 0x0009 || element == MODE_ELEMENT || element == RHYTHM_SAMPLES_ELEMENT || element == 0x0073 || element == 0x1050 || element == 0x2013 || element == 0x2202 || element == PHASES_ELEMENT || element == 0x4804;
			default:
				return false;
			}
		}

		private static void ApplyMetadataField(DatMetadata meta, ushort group, ushort element, string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return;
			}
			switch ((group << 16) | element)
			{
			case 0x00080020:
				if (meta.ExamDateTime.Length == 0) meta.ExamDateTime = value;
				break;
			case 0x00080080:
				if (meta.InstitutionName.Length == 0) meta.InstitutionName = value;
				break;
			case 0x00100010:
				if (meta.PatientName.Length == 0) meta.PatientName = value;
				break;
			case 0x00100020:
				if (meta.PatientId.Length == 0) meta.PatientId = value;
				break;
			case 0x00100030:
				if (meta.BirthDate.Length == 0) meta.BirthDate = value;
				break;
			case 0x00100040:
				if (meta.Sex.Length == 0) meta.Sex = value;
				break;
			case 0x00101010:
				if (meta.Age.Length == 0) meta.Age = value;
				break;
			case 0x00101020:
				if (meta.Stature.Length == 0) meta.Stature = value;
				break;
			case 0x00101030:
				if (meta.Weight.Length == 0) meta.Weight = value;
				break;
			case 0x00200010:
				if (meta.ExamId.Length == 0) meta.ExamId = value;
				break;
			case 0x003A001A:
				if (meta.SamplingFreq <= 0) int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out meta.SamplingFreq);
				break;
			case 0x003B0005:
				if (meta.BedNo.Length == 0) meta.BedNo = value;
				break;
			case 0x003B0006:
				if (meta.VisitId.Length == 0) meta.VisitId = value;
				break;
			case 0x003B0009:
				if (meta.RequestDepartment.Length == 0) meta.RequestDepartment = value;
				break;
			case 0x003B0012:
				if (meta.DataMode.Length == 0) meta.DataMode = value;
				break;
			case 0x003B0024:
				if (meta.SamplingPeriod <= 0) int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out meta.SamplingPeriod);
				break;
			case 0x003B0073:
				if (meta.AgeUnit.Length == 0) meta.AgeUnit = value;
				break;
			case 0x003B1050:
				if (meta.HeartRate <= 0) int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out meta.HeartRate);
				break;
			case 0x003B2013:
				if (meta.PerformedDepartment.Length == 0) meta.PerformedDepartment = value;
				break;
			case 0x003B2202:
				if (meta.PatientSource.Length == 0) meta.PatientSource = value;
				break;
			case 0x003B4804:
				if (meta.DiagnosisResult.Length == 0) meta.DiagnosisResult = value;
				break;
			}
		}

		// The exercise test of a stress recording, in seconds from the start of the recording.
		public sealed class ExercisePhases
		{
			public string Protocol;

			public int PreExerciseSeconds;

			public int ExerciseSeconds;

			public int RecoverySeconds;

			// As the HL7 export's exerciseTime value="<onset> <recovery start>".
			public int StressOnsetSeconds => PreExerciseSeconds;

			public int RecoveryStartSeconds => PreExerciseSeconds + ExerciseSeconds;

			public override string ToString()
			{
				return Protocol + " " + PreExerciseSeconds + "/" + ExerciseSeconds + "/" + RecoverySeconds + " s";
			}
		}

		// The exercise phases of a stress .dat, or null for a resting one. Reads only the record headers
		// and the few small fields it needs, so it is quick on a 50 MB recording. A stress recording
		// whose phases are missing or do not add up to its length is refused (InvalidDataException).
		public static ExercisePhases ReadExercisePhases(string datFile)
		{
			string mode = null;
			int samples = -1;
			int rate = -1;
			byte[] phases = null;
			using (FileStream stream = new FileStream(datFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
			using (Aes aes = Aes.Create())
			{
				aes.Key = KEY;
				aes.Mode = CipherMode.ECB;
				aes.Padding = PaddingMode.None;
				using (ICryptoTransform decryptor = aes.CreateDecryptor())
				{
					byte[] header = new byte[RECORD_HEADER_SIZE];
					int index = 0;
					while (stream.Position < stream.Length)
					{
						if (stream.Read(header, 0, RECORD_HEADER_SIZE) != RECORD_HEADER_SIZE)
						{
							throw new InvalidDataException("Edan .dat: truncated record header");
						}
						ushort group = BitConverter.ToUInt16(header, 0);
						ushort element = BitConverter.ToUInt16(header, 2);
						uint length = BitConverter.ToUInt32(header, 4);
						if (length > stream.Length - stream.Position)
						{
							throw new InvalidDataException("Edan .dat: a record runs past the end of the file");
						}
						bool wanted = index >= 2 && ((group == META_GROUP && element == MODE_ELEMENT && mode == null) || (group == META_GROUP && element == RHYTHM_SAMPLES_ELEMENT && samples < 0) || (group == LEAD_COUNT_GROUP && element == SAMPLING_RATE_ELEMENT && rate < 0) || (group == META_GROUP && element == PHASES_ELEMENT && phases == null));
						if (index < 2 || wanted)
						{
							byte[] payload = new byte[length];
							if (stream.Read(payload, 0, (int)length) != length)
							{
								throw new InvalidDataException("Edan .dat: truncated record");
							}
							Record record = new Record { Group = group, Element = element, Payload = payload };
							if (index < 2)
							{
								bool ok = (index == 0) ? IsVersionMarker(record) : IsMarker(record, 0x2003, KEY_MARKER);
								if (!ok)
								{
									throw new InvalidDataException("Unsupported Edan .dat version (expected " + VERSION_MARKER_125 + "/" + VERSION_MARKER_128 + " and " + KEY_MARKER + ")");
								}
							}
							else
							{
								byte[] plain = Unframe(decryptor, record);
								if (element == MODE_ELEMENT)
								{
									mode = Encoding.ASCII.GetString(plain).Trim();
								}
								else if (element == RHYTHM_SAMPLES_ELEMENT)
								{
									int.TryParse(Encoding.ASCII.GetString(plain).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out samples);
								}
								else if (element == SAMPLING_RATE_ELEMENT)
								{
									int.TryParse(Encoding.ASCII.GetString(plain).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out rate);
								}
								else
								{
									phases = plain;
								}
							}
						}
						else
						{
							stream.Seek(length, SeekOrigin.Current);
						}
						index++;
					}
				}
			}
			if (mode != STRESS_MODE)
			{
				return null;
			}
			if (phases == null || phases.Length < PHASES_MIN_LENGTH)
			{
				throw new InvalidDataException("Edan .dat stress recording without its exercise phases (003B,3215)");
			}
			int nameLength = Array.IndexOf(phases, (byte)0, 0, PHASES_NAME_LENGTH);
			ExercisePhases result = new ExercisePhases
			{
				Protocol = Encoding.UTF8.GetString(phases, 0, (nameLength < 0) ? PHASES_NAME_LENGTH : nameLength).Trim(),
				PreExerciseSeconds = BitConverter.ToInt32(phases, PHASES_NAME_LENGTH),
				ExerciseSeconds = BitConverter.ToInt32(phases, PHASES_NAME_LENGTH + 4),
				RecoverySeconds = BitConverter.ToInt32(phases, PHASES_NAME_LENGTH + 8)
			};
			int recordedSeconds = (rate > 0 && samples > 0) ? (samples / rate) : -1;
			if (result.PreExerciseSeconds < 0 || result.ExerciseSeconds <= 0 || result.RecoverySeconds < 0 || recordedSeconds < 0 || Math.Abs(result.PreExerciseSeconds + result.ExerciseSeconds + result.RecoverySeconds - recordedSeconds) > PHASES_TOLERANCE_SECONDS)
			{
				throw new InvalidDataException("Edan .dat: exercise phases " + result + " do not fit the " + recordedSeconds + " s recorded");
			}
			return result;
		}

		private sealed class Record
		{
			public ushort Group;

			public ushort Element;

			public byte[] Payload;
		}

		// The .dat beside an Edan companion XML (root element <root>), else null. A path that is
		// itself a valid Edan .dat is returned as it is.
		public static string FindDatFile(string path)
		{
			try
			{
				if (string.IsNullOrEmpty(path))
				{
					return null;
				}
				if (path.EndsWith(DAT_EXTENSION, StringComparison.OrdinalIgnoreCase))
				{
					return IsValidDatFile(path) ? path : null;
				}
				string datFile = Path.ChangeExtension(path, DAT_EXTENSION);
				if (!File.Exists(datFile) || !File.Exists(path))
				{
					return null;
				}
				return IsCompanionXml(path) && IsValidDatFile(datFile) ? datFile : null;
			}
			catch (Exception ex)
			{
				_log.Warn("Cannot check " + path + " for an Edan .dat recording: " + ex.Message);
				return null;
			}
		}

		// Resolves the Edan .dat file associated with a recording path (.dat, companion .xml, or _bsp).
		public static string FindDatFileForTest(string path)
		{
			try
			{
				if (string.IsNullOrEmpty(path))
				{
					return null;
				}
				string direct = FindDatFile(path);
				if (direct != null)
				{
					return direct;
				}
				if (path.EndsWith("_bsp", StringComparison.OrdinalIgnoreCase))
				{
					string datFile = path.Substring(0, path.Length - "_bsp".Length) + DAT_EXTENSION;
					if (IsValidDatFile(datFile))
					{
						return datFile;
					}
				}
			}
			catch (Exception ex)
			{
				_log.Warn("Cannot check " + path + " for an associated Edan .dat recording: " + ex.Message);
			}
			return null;
		}

		// True for the XML Edan writes beside a .dat: root element <root>.
		public static bool IsCompanionXml(string xmlPath)
		{
			using (FileStream stream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
			using (XmlTextReader reader = new XmlTextReader(stream))
			{
				reader.WhitespaceHandling = WhitespaceHandling.None;
				reader.DtdProcessing = DtdProcessing.Ignore;
				reader.XmlResolver = null;
				while (reader.Read())
				{
					if (reader.NodeType == XmlNodeType.Element)
					{
						return reader.Name == COMPANION_XML_ROOT;
					}
				}
			}
			return false;
		}

		// The analyzer's eight leads (I, II, V1..V6) as float counts, like XmlFile.ReadFile.
		public static float[][] ReadAnalyzerLeads(string datFile)
		{
			short[][] primary = ReadPrimaryLeads(datFile);
			float[][] leads = new float[ANALYZER_LEAD_COLUMNS.Length][];
			for (int i = 0; i < ANALYZER_LEAD_COLUMNS.Length; i++)
			{
				short[] samples = primary[ANALYZER_LEAD_COLUMNS[i]];
				float[] values = new float[samples.Length];
				for (int s = 0; s < samples.Length; s++)
				{
					values[s] = samples[s];
				}
				leads[i] = values;
			}
			return leads;
		}

		// The twelve rhythm leads (I, II, III, aVR, aVL, aVF, V1..V6) as int16 counts.
		public static short[][] ReadPrimaryLeads(string datFile)
		{
			List<Record> records = ReadRecords(ReadAllBytesShared(datFile));
			Dictionary<int, List<byte[]>> index = new Dictionary<int, List<byte[]>>();
			foreach (Record record in records)
			{
				int tag = Tag(record.Group, record.Element);
				if (!index.TryGetValue(tag, out var list))
				{
					list = new List<byte[]>();
					index[tag] = list;
				}
				list.Add(record.Payload);
			}
			int leadCount = Scalar(index, LEAD_COUNT_GROUP, LEAD_COUNT_ELEMENT);
			int bits = Scalar(index, META_GROUP, BITS_PER_SAMPLE_ELEMENT);
			int rate = Scalar(index, LEAD_COUNT_GROUP, SAMPLING_RATE_ELEMENT);
			int numerator = Scalar(index, META_GROUP, SCALE_NUMERATOR_ELEMENT);
			int denominator = Scalar(index, META_GROUP, SCALE_DENOMINATOR_ELEMENT);
			int samples = Scalar(index, META_GROUP, RHYTHM_SAMPLES_ELEMENT);
			if (leadCount != PRIMARY_LEADS || bits != BITS_PER_SAMPLE)
			{
				throw new InvalidDataException("Unsupported Edan .dat: " + leadCount + " leads, " + bits + " bits per sample");
			}
			if (rate != SAMPLING_RATE || (long)numerator * SCALE_DENOMINATOR != (long)denominator * SCALE_NUMERATOR)
			{
				throw new InvalidDataException("Unsupported Edan .dat: " + rate + " Hz, scale " + numerator + "/" + denominator + " uV per count");
			}
			if (samples <= 0 || samples > MAX_SAMPLES)
			{
				throw new InvalidDataException("Unsupported Edan .dat: " + samples + " samples per lead");
			}
			bool hasRawSet = false;
			for (int lead = 0; lead < PRIMARY_LEADS; lead++)
			{
				if (index.ContainsKey(Tag(WAVE_GROUP, (ushort)(RHYTHM_RAW_FIRST_ELEMENT + lead))))
				{
					hasRawSet = true;
					break;
				}
			}
			ushort firstElement = hasRawSet ? RHYTHM_RAW_FIRST_ELEMENT : RHYTHM_FIRST_ELEMENT;
			bool displaySetDiffers = false;
			short[][] leads = new short[PRIMARY_LEADS][];
			for (int lead = 0; lead < PRIMARY_LEADS; lead++)
			{
				byte[] payload = Single(index, WAVE_GROUP, (ushort)(firstElement + lead));
				leads[lead] = DecodeWaveform(payload, samples);
				if (hasRawSet && index.TryGetValue(Tag(WAVE_GROUP, (ushort)(RHYTHM_FIRST_ELEMENT + lead)), out var displayCopies))
				{
					foreach (byte[] display in displayCopies)
					{
						if (!SameBytes(display, payload))
						{
							displaySetDiffers = true;
						}
					}
				}
			}
			string rhythmSource = hasRawSet ? (displaySetDiffers ? " (raw 003C,0051..005C; 003C,0001..000C is pre-filtered)" : " (003C,0051..005C)") : " (003C,0001..000C)";
			_log.Info("Read Edan .dat " + datFile + ": " + records.Count + " records, 12 leads x " + samples + " samples at " + rate + " Hz" + rhythmSource);
			return leads;
		}

		private static List<Record> ReadRecords(byte[] data)
		{
			List<Record> records = new List<Record>();
			int offset = 0;
			while (offset < data.Length)
			{
				if (data.Length - offset < RECORD_HEADER_SIZE)
				{
					throw new InvalidDataException("Edan .dat: truncated record header at byte " + offset);
				}
				ushort group = BitConverter.ToUInt16(data, offset);
				ushort element = BitConverter.ToUInt16(data, offset + 2);
				uint length = BitConverter.ToUInt32(data, offset + 4);
				if (length > (uint)(data.Length - offset - RECORD_HEADER_SIZE))
				{
					throw new InvalidDataException("Edan .dat: record at byte " + offset + " runs past the end of the file");
				}
				byte[] payload = new byte[length];
				Buffer.BlockCopy(data, offset + RECORD_HEADER_SIZE, payload, 0, (int)length);
				records.Add(new Record { Group = group, Element = element, Payload = payload });
				offset += RECORD_HEADER_SIZE + (int)length;
			}
			if (records.Count < 2 || !IsVersionMarker(records[0]) || !IsMarker(records[1], 0x2003, KEY_MARKER))
			{
				throw new InvalidDataException("Unsupported Edan .dat version (expected " + VERSION_MARKER_125 + "/" + VERSION_MARKER_128 + " and " + KEY_MARKER + ")");
			}
			using (Aes aes = Aes.Create())
			{
				aes.Key = KEY;
				aes.Mode = CipherMode.ECB;
				aes.Padding = PaddingMode.None;
				using (ICryptoTransform decryptor = aes.CreateDecryptor())
				{
					for (int i = 2; i < records.Count; i++)
					{
						records[i].Payload = Unframe(decryptor, records[i]);
					}
				}
			}
			return records;
		}

		private static bool IsMarker(Record record, ushort element, string text)
		{
			return record.Group == META_GROUP && record.Element == element && Encoding.ASCII.GetString(record.Payload) == text;
		}

		private static bool IsVersionMarker(Record record)
		{
			return IsMarker(record, 0x2001, VERSION_MARKER_125) || IsMarker(record, 0x2001, VERSION_MARKER_128);
		}

		// AES block decryption, then the uint32 length prefix and up to 15 zero bytes of padding.
		private static byte[] Unframe(ICryptoTransform decryptor, Record record)
		{
			byte[] stored = record.Payload;
			if (stored.Length == 0 || stored.Length % AES_BLOCK != 0)
			{
				throw new InvalidDataException("Edan .dat: record " + Tag(record.Group, record.Element).ToString("X8") + " has an invalid encrypted length " + stored.Length);
			}
			byte[] plain = new byte[stored.Length];
			int done = 0;
			while (done < stored.Length)
			{
				done += decryptor.TransformBlock(stored, done, stored.Length - done, plain, done);
			}
			uint size = BitConverter.ToUInt32(plain, 0);
			long padding = plain.Length - 4L - size;
			if (padding < 0 || padding >= AES_BLOCK)
			{
				throw new InvalidDataException("Edan .dat: record " + Tag(record.Group, record.Element).ToString("X8") + " has an invalid decrypted length");
			}
			for (int i = 4 + (int)size; i < plain.Length; i++)
			{
				if (plain[i] != 0)
				{
					throw new InvalidDataException("Edan .dat: record " + Tag(record.Group, record.Element).ToString("X8") + " has non-zero padding");
				}
			}
			byte[] payload = new byte[size];
			Buffer.BlockCopy(plain, 4, payload, 0, (int)size);
			return payload;
		}

		// Byte swaps, Edan's LZW, int16 little-endian. The output must be exactly the declared length.
		private static short[] DecodeWaveform(byte[] payload, int sampleCount)
		{
			byte[] data = (byte[])payload.Clone();
			int n = data.Length;
			if (n > SWAP_MIN_LENGTH)
			{
				for (int i = 0; i < SWAPS.GetLength(0); i++)
				{
					int a = SWAPS[i, 0];
					int b = n - SWAPS[i, 1];
					byte t = data[a];
					data[a] = data[b];
					data[b] = t;
				}
			}
			int expectedBytes = sampleCount * 2;
			byte[] output = new byte[expectedBytes];
			int outLength = 0;
			// Dictionary entries as (offset, length) into the output: every entry is a string that
			// was emitted at that position, so no strings need to be stored.
			int[] entryOffset = new int[4096];
			int[] entryLength = new int[4096];
			byte[] literal = new byte[256];
			for (int i = 0; i < 256; i++)
			{
				literal[i] = (byte)i;
			}
			int nextCode = 257;
			int width = 9;
			int position = 0;
			int buffer = 0;
			int bitCount = 0;
			int previousOffset = -1;
			int previousLength = 0;
			int previousWidth = 0;
			while (true)
			{
				// Edan's LZW encoder bumps bit width inside its main loop when nextCode hits 2^width,
				// so if the stream ends right after that entry (decoder nextCode == 2^oldWidth - 1),
				// the final flushed code is still written at the old width plus 0..7 zero pad bits.
				int readWidth = width;
				if (previousWidth > 0)
				{
					int rem = bitCount + (n - position) * 8;
					if (previousWidth < 12 && rem >= previousWidth && rem < previousWidth + 8)
					{
						readWidth = previousWidth;
					}
					else if (previousWidth == 12 && rem >= 12 && rem < 18)
					{
						readWidth = 12;
					}
				}
				previousWidth = 0;
				while (bitCount < readWidth && position < n)
				{
					buffer = (buffer << 8) | data[position];
					position++;
					bitCount += 8;
				}
				if (bitCount < readWidth)
				{
					break;
				}
				bitCount -= readWidth;
				int code = (buffer >> bitCount) & ((1 << readWidth) - 1);
				buffer &= (1 << bitCount) - 1;
				if (code == 256)
				{
					break;
				}
				int entryStart = outLength;
				int length;
				if (code < 256)
				{
					length = 1;
					Append(output, ref outLength, literal[code], expectedBytes);
				}
				else if (code < nextCode)
				{
					length = entryLength[code];
					if (length == 0)
					{
						throw new InvalidDataException("Edan .dat: empty LZW dictionary entry");
					}
					CopyOut(output, ref outLength, entryOffset[code], length, expectedBytes);
				}
				else if (code == nextCode && previousOffset >= 0)
				{
					// previous + its first byte
					length = previousLength + 1;
					CopyOut(output, ref outLength, previousOffset, previousLength, expectedBytes);
					Append(output, ref outLength, output[previousOffset], expectedBytes);
				}
				else
				{
					throw new InvalidDataException("Edan .dat: invalid LZW code " + code);
				}
				if (previousOffset >= 0)
				{
					// previous + first byte of the current entry: the previous string is followed in the
					// output by the current one, so the new entry is the output from previousOffset on.
					entryOffset[nextCode] = previousOffset;
					entryLength[nextCode] = previousLength + 1;
					nextCode++;
					if (nextCode == (1 << width) - 1)
					{
						previousWidth = width;
						width++;
						if (width == 13)
						{
							width = 9;
						}
					}
					if (nextCode >= 4096)
					{
						nextCode = 257;
						width = 9;
					}
				}
				previousOffset = entryStart;
				previousLength = length;
			}
			if (outLength != expectedBytes)
			{
				throw new InvalidDataException("Edan .dat: a waveform decodes to " + outLength / 2 + " samples, " + sampleCount + " declared");
			}
			short[] samples = new short[sampleCount];
			Buffer.BlockCopy(output, 0, samples, 0, expectedBytes);
			return samples;
		}

		private static void Append(byte[] output, ref int outLength, byte value, int limit)
		{
			if (outLength >= limit)
			{
				throw new InvalidDataException("Edan .dat: a waveform exceeds its declared sample count");
			}
			output[outLength++] = value;
		}

		// Copies an earlier stretch of the output to its end. Forward byte by byte, so an overlapping
		// source (only possible for the previous + first-byte case) still reads what was written.
		private static void CopyOut(byte[] output, ref int outLength, int from, int length, int limit)
		{
			if (outLength + length > limit)
			{
				throw new InvalidDataException("Edan .dat: a waveform exceeds its declared sample count");
			}
			for (int i = 0; i < length; i++)
			{
				output[outLength++] = output[from + i];
			}
		}

		private static int Scalar(Dictionary<int, List<byte[]>> index, ushort group, ushort element)
		{
			if (!index.TryGetValue(Tag(group, element), out var values) || values.Count == 0)
			{
				throw new InvalidDataException("Edan .dat: field " + Tag(group, element).ToString("X8") + " is missing");
			}
			string text = Encoding.ASCII.GetString(values[0]).Trim();
			foreach (byte[] value in values)
			{
				if (Encoding.ASCII.GetString(value).Trim() != text)
				{
					throw new InvalidDataException("Edan .dat: field " + Tag(group, element).ToString("X8") + " has conflicting copies");
				}
			}
			if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
			{
				throw new InvalidDataException("Edan .dat: field " + Tag(group, element).ToString("X8") + " is not a number: " + text);
			}
			return number;
		}

		private static byte[] Single(Dictionary<int, List<byte[]>> index, ushort group, ushort element)
		{
			if (!index.TryGetValue(Tag(group, element), out var values) || values.Count != 1)
			{
				throw new InvalidDataException("Edan .dat: waveform " + Tag(group, element).ToString("X8") + " is missing or repeated");
			}
			return values[0];
		}

		private static int Tag(ushort group, ushort element)
		{
			return (group << 16) | element;
		}

		private static bool SameBytes(byte[] a, byte[] b)
		{
			if (a.Length != b.Length)
			{
				return false;
			}
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i] != b[i])
				{
					return false;
				}
			}
			return true;
		}

		private static byte[] ReadAllBytesShared(string path)
		{
			using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
			{
				byte[] buffer = new byte[stream.Length];
				int offset = 0;
				while (offset < buffer.Length)
				{
					int read = stream.Read(buffer, offset, buffer.Length - offset);
					if (read <= 0)
					{
						break;
					}
					offset += read;
				}
				if (offset != buffer.Length)
				{
					Array.Resize(ref buffer, offset);
				}
				return buffer;
			}
		}

		private static byte[] HexToBytes(string hex)
		{
			byte[] bytes = new byte[hex.Length / 2];
			for (int i = 0; i < bytes.Length; i++)
			{
				bytes[i] = byte.Parse(hex.Substring(i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			}
			return bytes;
		}
	}
}
