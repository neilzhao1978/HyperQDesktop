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
			XmlDocument xmlDoc = new XmlDocument();
			// The .lang files used to be AES-encrypted (StringCipher, key "bspresources"); they are
			// plain XML now, exactly like the ones the Rest analyzer's BSPResources build reads.
			xmlDoc.LoadXml(File.ReadAllText(Path.Combine(resourcesFolder, filename)));
			foreach (XmlNode labelNode in xmlDoc.SelectNodes("//Label"))
			{
				values[labelNode.Attributes["name"].Value] = labelNode.Attributes["value"].Value;
			}
			foreach (XmlNode imageNode in xmlDoc.SelectNodes("//Image"))
			{
				imageButtons[imageNode.Attributes["name"].Value + "." + imageNode.Attributes["state"].Value] = imageNode.Attributes["resourceName"].Value;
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
