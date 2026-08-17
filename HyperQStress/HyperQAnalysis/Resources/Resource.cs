using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace HyperQAnalysis.Resources
{
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0")]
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
				if (resourceMan == null)
				{
					resourceMan = new ResourceManager("HyperQAnalysis.Resources.Resource", typeof(Resource).Assembly);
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

		internal static Bitmap _402_graph_row => (Bitmap)ResourceManager.GetObject("_402_graph_row", resourceCulture);

		internal static Bitmap _402_graph_row_big => (Bitmap)ResourceManager.GetObject("_402_graph_row_big", resourceCulture);

		internal static Bitmap _402_small_graph_row_big => (Bitmap)ResourceManager.GetObject("_402_small_graph_row_big", resourceCulture);

		internal static Bitmap _801_fg_top => (Bitmap)ResourceManager.GetObject("_801_fg_top", resourceCulture);

		internal static Bitmap BSP_logo_full_vertical => (Bitmap)ResourceManager.GetObject("BSP_logo_full_vertical", resourceCulture);

		internal static Bitmap BSP_logo_horiz => (Bitmap)ResourceManager.GetObject("BSP_logo_horiz", resourceCulture);

		internal Resource()
		{
		}
	}
}
