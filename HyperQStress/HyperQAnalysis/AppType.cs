using System.Windows.Forms;
using HyperQAnalysis.UI.Dialogs;

namespace HyperQAnalysis
{
	internal class AppType
	{
		public enum ApplicationType
		{
			HyperQ,
			HyperBio,
			HyperQCQ
		}

		public static ApplicationType CurrentAppType;

		public static Form AboutForm
		{
			get
			{
				switch (CurrentAppType)
				{
				case ApplicationType.HyperBio:
					return new HyperBioAbout();
				case ApplicationType.HyperQCQ:
					return new HyperQCQAbout();
				default:
					return new About();
				}
			}
		}

		public static bool CanSwitchLanguage => CurrentAppType != ApplicationType.HyperQCQ;

		public static bool DisplayLogoSubtitle => CurrentAppType == ApplicationType.HyperQCQ;

		public static bool AllowPowerLineSelection => CurrentAppType != ApplicationType.HyperQCQ;

		public static bool LoginRequired => CurrentAppType == ApplicationType.HyperQCQ;

		public static string ProductVersion => "2.2.0";
	}
}
