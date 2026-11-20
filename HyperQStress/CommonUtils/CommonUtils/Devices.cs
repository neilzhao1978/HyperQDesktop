using System;
using System.Linq;

namespace CommonUtils
{
	public class Devices
	{
		private const string SCHILLER_XML_ROOT_ELEMENT = "com.xiriuz.sema.xml.schillerEDI.SchillerEDI";
		private const string GE_NORAV_XML_ROOT_ELEMENT = "CardiologyXML";
		private const string BIOMEDICAL_XML_ROOT_ELEMENT = "AnnotatedECG";
		private const string EDAN_XML_ROOT_ELEMENT = "AnnotatedECG";
		private const string EDAN_MANUFACTOR = "EDAN";
		private const string EDAN_MANUFACTOR_PATH = "/*[name()='AnnotatedECG']/*[name()='component']/*[name()='series']/*[name()='author']/*[name()='seriesAuthor']/*[name()='manufacturerOrganization']/*[name()='name']";
		private const string EDAN_MANUFACTOR_PATH2 = "/*[name()='AnnotatedECG']/*[name()='author']/*[name()='seriesAuthor']/*[name()='manufacturerOrganization']/*[name()='name']";
		private static readonly string[] LANDCOM_XML_ROOT_ELEMENT = new string[2] { "Acquisition", "EcgResults" };
		private const string GE_DEVICE_NAME = "CardioSoft";
		private const string DEVICE_XPATH = "/CardiologyXML/ClinicalInfo/DeviceInfo/Desc";

		public static DeviceType GetDeviceTypeFromXml(string xmlFilename)
		{
			string rootElement = XmlHelper.GetRootElement(xmlFilename);
			switch (rootElement)
			{
			case "com.xiriuz.sema.xml.schillerEDI.SchillerEDI":
				return DeviceType.Schiller;
			case "CardiologyXML":
				if (XmlHelper.GetString(xmlFilename, "/CardiologyXML/ClinicalInfo/DeviceInfo/Desc") == "CardioSoft")
				{
					return DeviceType.GE;
				}
				return DeviceType.Norav;
			case "AnnotatedECG":
			{
				string manufacturerName = XmlHelper.GetString(xmlFilename, "/*[name()='AnnotatedECG']/*[name()='component']/*[name()='series']/*[name()='author']/*[name()='seriesAuthor']/*[name()='manufacturerOrganization']/*[name()='name']");
				if (manufacturerName != null && manufacturerName.Contains("EDAN"))
				{
					return DeviceType.Edan;
				}
				manufacturerName = XmlHelper.GetString(xmlFilename, "/*[name()='AnnotatedECG']/*[name()='author']/*[name()='seriesAuthor']/*[name()='manufacturerOrganization']/*[name()='name']");
				if (manufacturerName != null && manufacturerName.Contains("EDAN"))
				{
					return DeviceType.Edan;
				}
				return DeviceType.Biomedical;
			}
			case "root":
				// Edan's own recording: this XML beside the encrypted <name>.dat with the samples
				// (DAQInterface.Edan.EdanDatFile).
				if (System.IO.File.Exists(System.IO.Path.ChangeExtension(xmlFilename, ".dat")))
				{
					return DeviceType.Edan;
				}
				return DeviceType.Unknown;
			default:
				if (LANDCOM_XML_ROOT_ELEMENT.Contains(rootElement))
				{
					return DeviceType.LandCom;
				}
				return DeviceType.Unknown;
			}
		}

		public static DeviceType GetDeviceTypeFromString(string value)
		{
			if (Enum.TryParse<DeviceType>(value, out var deviceType))
			{
				return deviceType;
			}
			return DeviceType.Unknown;
		}
	}
}
