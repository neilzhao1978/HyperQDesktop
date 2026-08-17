using System.Collections;
using System.IO;
using System.Xml;

namespace BSPResources
{
	public class ResourceManager
	{
		public enum ProductType
		{
			Stress,
			Rest
		}

		private static Hashtable values;

		private static Hashtable imageButtons;

		public static string LanguageName { get; private set; }

		static ResourceManager()
		{
			values = new Hashtable();
			imageButtons = new Hashtable();
		}

		public static void LoadDefault(string resourcesFolder, ProductType productType)
		{
			LoadResource(resourcesFolder, "Resources.en.lang", appendMode: false, productType);
		}

		public static void LoadResource(string resourcesFolder, string filename, ProductType productType)
		{
			LoadResource(resourcesFolder, filename, appendMode: true, productType);
		}

		private static void LoadResource(string resourcesFolder, string filename, bool appendMode, ProductType productType)
		{
			if (!appendMode)
			{
				values.Clear();
			}
			else
			{
				LoadDefault(resourcesFolder, productType);
			}
			values["ProductName"] = ((productType == ProductType.Stress) ? "HyperQ Analayzer Stress" : "HyperQ Analayzer Rest");
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(StringCipher.Decrypt(File.ReadAllText(Path.Combine(resourcesFolder, filename)), "bspresources"));
			foreach (XmlNode item in xmlDocument.SelectNodes("//Label"))
			{
				values[item.Attributes["name"].Value] = item.Attributes["value"].Value;
			}
			foreach (XmlNode item2 in xmlDocument.SelectNodes("//Image"))
			{
				imageButtons[item2.Attributes["name"].Value + "." + item2.Attributes["state"].Value] = item2.Attributes["resourceName"].Value;
			}
		}

		public static string GetValue(string key, string defaultValue)
		{
			if (!values.ContainsKey(key))
			{
				return defaultValue;
			}
			return (string)values[key];
		}

		public static string GetResourceName(string key, string defaultValue)
		{
			if (!imageButtons.ContainsKey(key))
			{
				return defaultValue;
			}
			return (string)imageButtons[key];
		}
	}
}
