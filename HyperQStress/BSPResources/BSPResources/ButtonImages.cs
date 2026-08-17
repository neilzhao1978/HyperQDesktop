namespace BSPResources
{
	public class ButtonImages
	{
		public enum State
		{
			Clicked,
			Hover,
			Default
		}

		public static string PrintMenuItem(State state)
		{
			return ResourceManager.GetResourceName("PrintMenuItem." + state, "PrintMenuItem_en_white");
		}

		public static string OpenTestMenuItem(State state)
		{
			return ResourceManager.GetResourceName("OpenTestMenuItem." + state, "OpenMenuItem_en_white");
		}

		public static string HistoryMenuItem(State state)
		{
			return ResourceManager.GetResourceName("HistoryMenuItem." + state, "HistoryMenuItem_en_white");
		}

		public static string SettingsMenuItem(State state)
		{
			return ResourceManager.GetResourceName("SettingsMenuItem." + state, "SettingMenuItem_en_white");
		}

		public static string HelpMenuItem(State state)
		{
			return ResourceManager.GetResourceName("HelpMenuItem." + state, "HelpMenuItem_en_white");
		}

		public static string ExitMenuItem(State state)
		{
			return ResourceManager.GetResourceName("ExitMenuItem." + state, "ExitMenuItem_en_white");
		}

		public static string AboutSubMenuItem(State state)
		{
			return ResourceManager.GetResourceName("AboutSubMenuItem." + state, "About_en_SubMenu_Default");
		}

		public static string UpdateLicenseSubMenuItem(State state)
		{
			return ResourceManager.GetResourceName("UpdateLicenseSubMenuItem." + state, "Update_License_en_SubMenu_Default");
		}

		public static string SwitchLanguageSubMenuItem(State state)
		{
			return ResourceManager.GetResourceName("SwitchLanguageSubMenuItem." + state, "Switch_to_chinese");
		}

		public static string UserGuideSubMenuItem(State state)
		{
			return ResourceManager.GetResourceName("UserGuideSubMenuItem." + state, "User_Guide_en_SubMenu_Default");
		}

		public static string ChangePasswordSubMenuItem(State state)
		{
			return ResourceManager.GetResourceName("ChangePasswordSubMenuItem." + state, "Change_Password_en_SubMenu_Default");
		}
	}
}
