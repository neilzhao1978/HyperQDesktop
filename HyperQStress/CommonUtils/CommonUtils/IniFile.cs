using System.Runtime.InteropServices;
using System.Text;

namespace CommonUtils
{
	public class IniFile
	{
		private readonly string _fileName;

		[DllImport("kernel32")]
		private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

		[DllImport("kernel32")]
		private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

		public IniFile(string fileName)
		{
			_fileName = fileName;
		}

		public void WriteValue(string Section, string Key, string Value)
		{
			WritePrivateProfileString(Section, Key, Value, _fileName);
		}

		public string ReadValue(string Section, string Key, string defaultValue)
		{
			StringBuilder stringBuilder = new StringBuilder(255);
			GetPrivateProfileString(Section, Key, defaultValue, stringBuilder, 255, _fileName);
			if (string.Empty.CompareTo(stringBuilder.ToString()) == 0)
			{
				return defaultValue;
			}
			return stringBuilder.ToString();
		}
	}
}
