using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace DAQInterface.Norav
{
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resource
	{
		private static ResourceManager resourceMan;

		private static CultureInfo resourceCulture;

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(resourceMan, null))
				{
					ResourceManager temp = new ResourceManager("DAQInterface.Norav.Resource", typeof(Resource).Assembly);
					resourceMan = temp;
				}
				return resourceMan;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return resourceCulture;
			}
			set
			{
				resourceCulture = value;
			}
		}

		internal static string ErrorAllOK => ResourceManager.GetString("ErrorAllOK", resourceCulture);

		internal static string ErrorConnectingToUsb => ResourceManager.GetString("ErrorConnectingToUsb", resourceCulture);

		internal static string ErrorInitializationParameters => ResourceManager.GetString("ErrorInitializationParameters", resourceCulture);

		internal static string ErrorInvalidData => ResourceManager.GetString("ErrorInvalidData", resourceCulture);

		internal static string ErrorMemory => ResourceManager.GetString("ErrorMemory", resourceCulture);

		internal static string ErrorNotConnected => ResourceManager.GetString("ErrorNotConnected", resourceCulture);

		internal static string ErrorOpen => ResourceManager.GetString("ErrorOpen", resourceCulture);

		internal static string ErrorReading => ResourceManager.GetString("ErrorReading", resourceCulture);

		internal static string ErrorSending => ResourceManager.GetString("ErrorSending", resourceCulture);

		internal static string ErrorSettingsBNC => ResourceManager.GetString("ErrorSettingsBNC", resourceCulture);

		internal static string ErrorStarting => ResourceManager.GetString("ErrorStarting", resourceCulture);

		internal static string ErrorStopping => ResourceManager.GetString("ErrorStopping", resourceCulture);

		internal static string ErrorTwoDevices => ResourceManager.GetString("ErrorTwoDevices", resourceCulture);

		internal static string StartingAcquisition => ResourceManager.GetString("StartingAcquisition", resourceCulture);

		internal Resource()
		{
		}
	}
}
