using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using log4net;

namespace HyperQAnalysisRest.Ens
{
	/// <summary>
	/// The local copy of a test's ENS exam, kept inside the test's own _bsp file so the exam
	/// information is there when the database is not (another site, the server down, the exam
	/// since removed). It is the last element of the &lt;HyperQTest&gt; root:
	///
	///   &lt;EnsExamCache version="1" savedAt="2026-10-26T23:50:12" matchedBy="ExamId"&gt;
	///     &lt;Field name="ExamId" value="2026101600001" /&gt;
	///     &lt;Field name="HospitalName" value="..." /&gt;
	///     ...
	///   &lt;/EnsExamCache&gt;
	///
	/// Every program that reads _bsp files keeps working with it, old builds included:
	///   - Persistence.XmlLayer.ReadObject - behind StoreTests.Load and the history readers of
	///     both analyzers and their CLIs - takes an element for a data object only when its
	///     FIRST attribute is named "type"; this element starts with "version" and each Field
	///     with "name", so both are skipped. Neither may ever get a leading "type" attribute.
	///   - The XmlSerializer models (bspFileFormat in BspUniform1 and Rest's PrintPlugin)
	///     ignore elements they do not know.
	///   - The report CLIs' record probe skips any root child it is not looking for.
	///
	/// One Field per settable property of <see cref="EnsExamRecord"/>; a reader ignores
	/// names it does not know, so fields can be added later without a new version.
	/// </summary>
	public static class EnsExamCache
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(EnsExamCache));

		public const string ELEMENT = "EnsExamCache";
		private const string FIELD = "Field";
		private const string VERSION = "1";
		private const string TIME_FORMAT = "yyyy-MM-ddTHH:mm:ss";

		// The record's own values: strings, numbers and the exam time. MatchedBy and the save
		// time are attributes; derived values (Found, OutpatientNo, ...) have no setter.
		private static readonly PropertyInfo[] _fields = typeof(EnsExamRecord)
			.GetProperties(BindingFlags.Public | BindingFlags.Instance)
			.Where(p => p.CanRead && p.CanWrite
				&& p.Name != "MatchedBy" && p.Name != "CachedAt"
				&& (p.PropertyType == typeof(string) || p.PropertyType == typeof(int) || p.PropertyType == typeof(DateTime?)))
			.ToArray();

		/// <summary>
		/// The exam cached in <paramref name="bspFile"/>, with <see cref="EnsExamRecord.CachedAt"/>
		/// set; null when the file has none or cannot be read.
		/// </summary>
		public static EnsExamRecord Read(string bspFile)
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
					// The root's children; the analysis data (trends, waveforms) is most of the
					// file, so every child that is not the cache is stepped over whole.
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
				_log.Warn("Could not read the ENS exam cached in " + bspFile, ex);
			}
			return null;
		}

		// Reader positioned on <EnsExamCache>; consumes it.
		private static EnsExamRecord ReadElement(XmlReader reader)
		{
			EnsExamRecord record = new EnsExamRecord();
			if (Enum.TryParse(reader.GetAttribute("matchedBy"), out EnsExamMatch match))
			{
				record.MatchedBy = match;
			}
			if (DateTime.TryParseExact(reader.GetAttribute("savedAt"), TIME_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out var savedAt))
			{
				record.CachedAt = savedAt;
			}
			if (reader.IsEmptyElement)
			{
				return record;
			}
			int depth = reader.Depth;
			while (reader.Read() && reader.Depth > depth)
			{
				if (reader.NodeType == XmlNodeType.Element && reader.LocalName == FIELD)
				{
					SetField(record, reader.GetAttribute("name"), reader.GetAttribute("value") ?? string.Empty);
				}
			}
			return record;
		}

		/// <summary>Writes the cache element for <paramref name="record"/>, stamped <paramref name="savedAt"/>.</summary>
		public static void Write(XmlWriter writer, EnsExamRecord record, DateTime savedAt)
		{
			// Attribute order matters for old readers: never "type" first (see the class notes).
			writer.WriteStartElement(ELEMENT);
			writer.WriteAttributeString("version", VERSION);
			writer.WriteAttributeString("savedAt", savedAt.ToString(TIME_FORMAT, CultureInfo.InvariantCulture));
			writer.WriteAttributeString("matchedBy", record.MatchedBy.ToString());
			foreach (KeyValuePair<string, string> field in GetFields(record))
			{
				writer.WriteStartElement(FIELD);
				writer.WriteAttributeString("name", field.Key);
				writer.WriteAttributeString("value", field.Value);
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
		}

		/// <summary>True when both hold the same exam values (the save time and match kind aside).</summary>
		public static bool SameValues(EnsExamRecord a, EnsExamRecord b)
		{
			if (a == null || b == null)
			{
				return a == b;
			}
			return GetFields(a).SequenceEqual(GetFields(b));
		}

		private static IEnumerable<KeyValuePair<string, string>> GetFields(EnsExamRecord record)
		{
			foreach (PropertyInfo property in _fields)
			{
				object value = property.GetValue(record);
				string text;
				if (value is DateTime time)
				{
					text = time.ToString(TIME_FORMAT, CultureInfo.InvariantCulture);
				}
				else
				{
					text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
				}
				yield return new KeyValuePair<string, string>(property.Name, text);
			}
		}

		private static void SetField(EnsExamRecord record, string name, string value)
		{
			PropertyInfo property = _fields.FirstOrDefault(p => p.Name == name);
			if (property == null)
			{
				return;   // a field a newer build added
			}
			if (property.PropertyType == typeof(string))
			{
				property.SetValue(record, value);
			}
			else if (property.PropertyType == typeof(int))
			{
				int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number);
				property.SetValue(record, number);
			}
			else if (DateTime.TryParseExact(value, TIME_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
			{
				property.SetValue(record, (DateTime?)time);
			}
		}
	}
}
