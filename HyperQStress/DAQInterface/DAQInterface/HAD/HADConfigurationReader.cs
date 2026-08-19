using System;
using System.Globalization;
using System.IO;
using BSPAccess;
using log4net;

namespace DAQInterface.HAD
{
	internal class HADConfigurationReader
	{
		private static ILog _log = LogManager.GetLogger(typeof(HADConfigurationReader));

		private const string _nameOfConfigurationFile = "../config/had.properties";

		private static readonly DeviceSetup.SamplingRate _defaultSamplingRate = DeviceSetup.SamplingRate.OneKilohertz;

		private static readonly DeviceSetup.Resolution _defaultResolution = DeviceSetup.Resolution.SixteenBits;

		private const bool _isDigitalOutputActiveByDefault = true;

		private const bool _isAnalogOutputActiveByDefault = true;

		private const bool _isPacemakerDetectorActiveByDefault = true;

		private const bool _isLeadCheckActiveByDefault = false;

		private static readonly DeviceSetup.Lead _defaultSyncLead = DeviceSetup.Lead.L2;

		private DeviceSetup.SamplingRate _samplingRate;

		private DeviceSetup.Resolution _resolution;

		private bool _isDigitalOutputActive;

		private bool _isAnalogOutputActive;

		private bool _isPacemakerDetectorActive;

		private bool _isLeadCheckActive;

		private DeviceSetup.Lead _syncLead;

		private DeviceSetup _deviceSetup;

		private string _line;

		private string[] _words;

		public static DeviceSetup ReadFromFile()
		{
			HADConfigurationReader hADConfigurationReader = new HADConfigurationReader();
			hADConfigurationReader.Read();
			return hADConfigurationReader._deviceSetup;
		}

		private HADConfigurationReader()
		{
		}

		private void Read()
		{
			try
			{
				SetupDefaultSettings();
				ReadLines();
				_deviceSetup = new DeviceSetup(_samplingRate, _resolution, _isDigitalOutputActive, _isAnalogOutputActive, _isPacemakerDetectorActive, _isLeadCheckActive, _syncLead);
			}
			catch (IOException exception)
			{
				_log.Warn("Cannot read HAD configuration file. Default settings are used.", exception);
				_deviceSetup = new DeviceSetup(_defaultSamplingRate, _defaultResolution, isDigitalOutputActive: true, isAnalogOutputActive: true, isPacemakerDetectorActive: true, isLeadCheckActive: false, _defaultSyncLead);
			}
		}

		private void SetupDefaultSettings()
		{
			_samplingRate = _defaultSamplingRate;
			_resolution = _defaultResolution;
			_isDigitalOutputActive = true;
			_isAnalogOutputActive = true;
			_isPacemakerDetectorActive = true;
			_isLeadCheckActive = false;
			_syncLead = _defaultSyncLead;
		}

		private void ReadLines()
		{
			using (StreamReader reader = new StreamReader("../config/had.properties"))
			{
				int numberOfProcessedLines = 0;
				for (_line = reader.ReadLine(); _line != null; _line = reader.ReadLine())
				{
					if (!ParseLine())
					{
						_log.WarnFormat("Cannot parse line {0} of HAD configuration file.", numberOfProcessedLines + 1);
					}
					numberOfProcessedLines++;
				}
				reader.Close();
			}
		}

		private bool ParseLine()
		{
			_words = _line.Split((string[])null, StringSplitOptions.RemoveEmptyEntries);
			if (_words.Length != 2)
			{
				return false;
			}
			bool hasParsed = false;
			switch (_words[0].ToUpperInvariant())
			{
			case "SAMPLING_RATE_IN_HERTZ":
				hasParsed = ParseSamplingRate();
				break;
			case "RESOLUTION_IN_BITS":
				hasParsed = ParseResolution();
				break;
			case "IS_DIGITAL_OUTPUT_ACTIVE":
				hasParsed = bool.TryParse(_words[1], out _isDigitalOutputActive);
				break;
			case "IS_ANALOG_OUTPUT_ACTIVE":
				hasParsed = bool.TryParse(_words[1], out _isAnalogOutputActive);
				break;
			case "IS_PACEMAKER_DETECTOR_ACTIVE":
				hasParsed = bool.TryParse(_words[1], out _isPacemakerDetectorActive);
				break;
			case "IS_LEAD_CHECK_ACTIVE":
				hasParsed = bool.TryParse(_words[1], out _isLeadCheckActive);
				break;
			case "SYNC_LEAD":
				hasParsed = ParseSyncLead();
				break;
			}
			return hasParsed;
		}

		private bool ParseSamplingRate()
		{
			int samplingRateInHertz;
			bool hasParsed = int.TryParse(_words[1], NumberStyles.None, CultureInfo.InvariantCulture, out samplingRateInHertz);
			if (hasParsed)
			{
				switch (samplingRateInHertz)
				{
				case 1000:
					_samplingRate = DeviceSetup.SamplingRate.OneKilohertz;
					break;
				case 2000:
					_samplingRate = DeviceSetup.SamplingRate.TwoKilohertz;
					break;
				default:
					hasParsed = false;
					break;
				}
			}
			return hasParsed;
		}

		private bool ParseResolution()
		{
			int resolutionInBits;
			bool hasParsed = int.TryParse(_words[1], NumberStyles.None, CultureInfo.InvariantCulture, out resolutionInBits);
			if (hasParsed)
			{
				switch (resolutionInBits)
				{
				case 16:
					_resolution = DeviceSetup.Resolution.SixteenBits;
					break;
				case 24:
					_resolution = DeviceSetup.Resolution.TwentyFourBits;
					break;
				default:
					hasParsed = false;
					break;
				}
			}
			return hasParsed;
		}

		private bool ParseSyncLead()
		{
			bool hasParsed = true;
			switch (_words[1].ToUpperInvariant())
			{
			case "L1":
			case "I":
				_syncLead = DeviceSetup.Lead.L1;
				break;
			case "L2":
			case "II":
				_syncLead = DeviceSetup.Lead.L2;
				break;
			case "V1":
				_syncLead = DeviceSetup.Lead.V1;
				break;
			case "V2":
				_syncLead = DeviceSetup.Lead.V2;
				break;
			case "V3":
				_syncLead = DeviceSetup.Lead.V3;
				break;
			case "V4":
				_syncLead = DeviceSetup.Lead.V4;
				break;
			case "V5":
				_syncLead = DeviceSetup.Lead.V5;
				break;
			case "V6":
				_syncLead = DeviceSetup.Lead.V6;
				break;
			default:
				hasParsed = false;
				break;
			}
			return hasParsed;
		}
	}
}
