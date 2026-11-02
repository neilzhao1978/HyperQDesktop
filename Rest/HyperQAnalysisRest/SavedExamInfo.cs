using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using log4net;

namespace HyperQAnalysisRest
{
	/// <summary>
	/// The 检查信息 values the operator saved in the print form (保存), kept in the test's own
	/// _bsp file so they come back whenever the test is opened again. They win over the
	/// recording, the ENS database and the settings. Like EnsExamCache it is a child of the
	/// &lt;HyperQTest&gt; root:
	///
	///   &lt;SavedExamInfo version="1" savedAt="2026-11-01T10:20:30" savedBy="admin"&gt;
	///     &lt;Field name="Department" value="心内科" /&gt;
	///     ...
	///   &lt;/SavedExamInfo&gt;
	///
	/// The names are the print plugin's ExamInfoField names. The element starts with
	/// "version" and each Field with "name", never with "type", so Persistence.XmlLayer and
	/// older builds skip it (see EnsExamCache). StoreTests.Save carries it over. The Stress
	/// and Rest analyzers carry the same file, apart from the namespace.
	/// </summary>
	public static class SavedExamInfo
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(SavedExamInfo));

		public const string ELEMENT = "SavedExamInfo";
		private const string FIELD = "Field";
		private const string VERSION = "1";
		private const string TIME_FORMAT = "yyyy-MM-ddTHH:mm:ss";

		/// <summary>The saved values (field name → value); null when the file has none or cannot be read.</summary>
		public static Dictionary<string, string> Read(string bspFile)
		{
			if (string.IsNullOrEmpty(bspFile) || !File.Exists(bspFile))
			{
				return null;
			}
			try
			{
				XmlReaderSettings settings = new XmlReaderSettings
				{
					ConformanceLevel = ConformanceLevel.Fragment,
					IgnoreWhitespace = true,
					IgnoreComments = true
				};
				using (FileStream stream = new FileStream(bspFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
				using (XmlReader reader = XmlReader.Create(stream, settings))
				{
					// The root's children; the analysis data is stepped over whole.
					reader.MoveToContent();
					reader.Read();
					while (!reader.EOF)
					{
						if (reader.NodeType == XmlNodeType.Element && reader.Depth == 1)
						{
							if (reader.LocalName == ELEMENT)
							{
								return ReadElement(reader);
							}
							reader.Skip();
						}
						else
						{
							reader.Read();
						}
					}
				}
			}
			catch (Exception ex)
			{
				_log.Warn("Could not read the exam information saved in " + bspFile, ex);
			}
			return null;
		}

		// Reader positioned on <SavedExamInfo>; consumes it.
		private static Dictionary<string, string> ReadElement(XmlReader reader)
		{
			Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			if (reader.IsEmptyElement)
			{
				return values;
			}
			int depth = reader.Depth;
			while (reader.Read() && reader.Depth > depth)
			{
				if (reader.NodeType == XmlNodeType.Element && reader.LocalName == FIELD)
				{
					string name = reader.GetAttribute("name");
					if (!string.IsNullOrEmpty(name))
					{
						values[name] = reader.GetAttribute("value") ?? string.Empty;
					}
				}
			}
			return values;
		}

		/// <summary>Writes the element for <paramref name="values"/>.</summary>
		public static void Write(XmlWriter writer, IDictionary<string, string> values, DateTime savedAt, string savedBy)
		{
			// Attribute order matters for old readers: never "type" first.
			writer.WriteStartElement(ELEMENT);
			writer.WriteAttributeString("version", VERSION);
			writer.WriteAttributeString("savedAt", savedAt.ToString(TIME_FORMAT, CultureInfo.InvariantCulture));
			writer.WriteAttributeString("savedBy", savedBy ?? string.Empty);
			foreach (KeyValuePair<string, string> field in values)
			{
				writer.WriteStartElement(FIELD);
				writer.WriteAttributeString("name", field.Key);
				writer.WriteAttributeString("value", field.Value ?? string.Empty);
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
		}

		// The save time and user of the element in bspFile, for carrying it over unchanged.
		internal static void ReadStamp(string bspFile, out DateTime savedAt, out string savedBy)
		{
			savedAt = DateTime.Now;
			savedBy = string.Empty;
			try
			{
				XmlDocument document = new XmlDocument();
				document.Load(bspFile);
				XmlElement element = document.DocumentElement?[ELEMENT];
				if (element == null)
				{
					return;
				}
				DateTime.TryParseExact(element.GetAttribute("savedAt"), TIME_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out savedAt);
				savedBy = element.GetAttribute("savedBy");
			}
			catch (Exception ex)
			{
				_log.Warn("Could not read the save stamp of the exam information in " + bspFile, ex);
			}
		}
	}
}
