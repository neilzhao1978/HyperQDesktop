using System;
using System.IO;
using System.Xml;
using CommonUtils;
using log4net;

namespace HyperQAnalysisRest
{
	// Tells an exercise (stress) recording from a resting one without running
	// the full metadata parse. A folder handed to this analyzer often holds
	// both kinds side by side -- the acquisition software writes
	// <name>_rest.XML and <name>_stress.XML for the same patient -- and a
	// stress recording is not a rest test: analyzing it here would consume a
	// license test and leave a _bsp result for a test this analyzer was never
	// asked to judge. Used by the CLI to skip such files in folder inputs.
	//
	// The two criteria are the ones the pipeline's own parsers key on:
	// EdanMetaData.Parse turns an Edan FDA-XML into a stress test when its
	// <exerciseTime> carries a non-zero stress onset, and
	// TestMetaData.ParseTestInfo turns a Schiller file into one when its
	// <rectype> is EXERCISE_ECG rather than RESTING_RHYTHM.
	internal static class TestFileType
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(TestFileType));

		private const string EXERCISE_TIME = "exerciseTime";

		private const string REC_TYPE = "rectype";

		private const string EXERCISE_ECG = "EXERCISE_ECG";

		// The elements the waveform data starts with in the two formats.
		// Nothing past them says anything about the test type, and a recording
		// runs to tens of megabytes -- stop instead of streaming all of it.
		private const string SEQUENCE_SET = "sequenceSet";

		private const string EVENT_DATA = "eventdata";

		// detail carries a short reason for the log line ("exerciseTime
		// 181 574"); it stays null when the file is not a stress recording.
		public static bool IsStressFile(string filePath, out string detail)
		{
			detail = null;
			try
			{
				// Edan's own .dat recording: the .dat says whether it is an exercise test.
				string datFile = DAQInterface.Edan.EdanDatFile.FindDatFile(filePath);
				if (datFile != null)
				{
					DAQInterface.Edan.EdanDatFile.ExercisePhases phases = DAQInterface.Edan.EdanDatFile.ReadExercisePhases(datFile);
					if (phases != null && phases.StressOnsetSeconds > 0)
					{
						detail = "Edan .dat exercise " + phases.StressOnsetSeconds + " " + phases.RecoveryStartSeconds;
						return true;
					}
					return false;
				}
				using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
				using (XmlTextReader reader = new XmlTextReader(stream))
				{
					reader.WhitespaceHandling = WhitespaceHandling.None;
					while (reader.Read())
					{
						if (reader.NodeType != XmlNodeType.Element)
						{
							continue;
						}
						if (StringUtils.TextEquals(reader.Name, EXERCISE_TIME))
						{
							// value="<stress onset> <recovery onset>", seconds
							// from the start of the recording. A rest file
							// either has no such element or carries "0 0".
							string exerciseTimeValue = reader.GetAttribute("value");
							int stressStartSec;
							if (TryGetStressOnset(exerciseTimeValue, out stressStartSec) && stressStartSec > 0)
							{
								detail = EXERCISE_TIME + " " + exerciseTimeValue.Trim();
								return true;
							}
						}
						else if (StringUtils.TextEquals(reader.Name, REC_TYPE))
						{
							reader.Read();
							string recType = (reader.Value ?? "").Trim();
							if (StringUtils.TextEquals(recType, EXERCISE_ECG))
							{
								detail = REC_TYPE + " " + recType;
								return true;
							}
						}
						else if (StringUtils.TextEquals(reader.Name, SEQUENCE_SET) || StringUtils.TextEquals(reader.Name, EVENT_DATA))
						{
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				// Unreadable, or not XML at all: leave the file in the batch
				// and let the analysis report the real error.
				_log.Warn("Cannot determine the test type of " + filePath + ": " + ex.Message);
			}
			return false;
		}

		private static bool TryGetStressOnset(string exerciseTimeValue, out int stressStartSec)
		{
			stressStartSec = 0;
			if (string.IsNullOrEmpty(exerciseTimeValue))
			{
				return false;
			}
			string[] exerciseTimeParts = exerciseTimeValue.Trim().Split(' ');
			return exerciseTimeParts.Length > 1 && int.TryParse(exerciseTimeParts[0], out stressStartSec);
		}
	}
}
