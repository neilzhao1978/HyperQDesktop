using System.Globalization;

namespace Persistence
{
	public class SaveLocalization
	{
		public static string SAVED_DATE_FORMAT = "dd/MM/yyyy HH:mm";

		public static CultureInfo SAVED_CULTURE = new CultureInfo("en-GB", useUserOverride: false);
	}
}
