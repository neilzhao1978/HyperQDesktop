using System.IO;
using System.Xml;
using CommonUtils;

namespace DAQInterface.Edan
{
	internal class XmlFile
	{
		public static float[][] ReadFile(string filename)
		{
			// Edan's own recording: the samples are in the encrypted .dat beside the small <root> XML.
			string datFile = EdanDatFile.FindDatFile(filename);
			if (datFile != null)
			{
				return EdanDatFile.ReadAnalyzerLeads(datFile);
			}
			float[][] leads = new float[8][];
			int leadInd = -1;
			using (FileStream stream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
			using (XmlTextReader _textReader = new XmlTextReader(stream))
			{
				_textReader.WhitespaceHandling = WhitespaceHandling.None;
				_textReader.Read();
				while (_textReader.Read() && !_textReader.EOF && !StringUtils.TextEquals(_textReader.Name, "derivation"))
				{
					_textReader.MoveToElement();
					if (!StringUtils.TextEquals(_textReader.Name, "sequence"))
					{
						continue;
					}
					XmlNodeType nodeType = _textReader.NodeType;
					while (nodeType != XmlNodeType.EndElement || !StringUtils.TextEquals(_textReader.Name, "sequence"))
					{
						_textReader.Read();
						nodeType = _textReader.NodeType;
						if (nodeType != XmlNodeType.EndElement && StringUtils.TextEquals(_textReader.Name, "code"))
						{
							_textReader.GetAttribute("code");
							leadInd = ((!StringUtils.TextEquals(_textReader.GetAttribute("code"), "MDC_ECG_LEAD_I")) ? (StringUtils.TextEquals(_textReader.GetAttribute("code"), "MDC_ECG_LEAD_II") ? 1 : (StringUtils.TextEquals(_textReader.GetAttribute("code"), "MDC_ECG_LEAD_V1") ? 2 : (StringUtils.TextEquals(_textReader.GetAttribute("code"), "MDC_ECG_LEAD_V2") ? 3 : (StringUtils.TextEquals(_textReader.GetAttribute("code"), "MDC_ECG_LEAD_V3") ? 4 : (StringUtils.TextEquals(_textReader.GetAttribute("code"), "MDC_ECG_LEAD_V4") ? 5 : (StringUtils.TextEquals(_textReader.GetAttribute("code"), "MDC_ECG_LEAD_V5") ? 6 : ((!StringUtils.TextEquals(_textReader.GetAttribute("code"), "MDC_ECG_LEAD_V6")) ? (-1) : 7))))))) : 0);
						}
						if (nodeType != XmlNodeType.EndElement && StringUtils.TextEquals(_textReader.Name, "digits") && leadInd != -1)
						{
							_textReader.Read();
							string[] leadValVec = _textReader.Value.Trim().Split(' ');
							int numberOfSamples = leadValVec.Length;
							leads[leadInd] = new float[numberOfSamples];
							for (int s = 0; s < numberOfSamples; s++)
							{
								leads[leadInd][s] = float.Parse(leadValVec[s]);
							}
						}
					}
				}
			}
			return leads;
		}
	}
}
