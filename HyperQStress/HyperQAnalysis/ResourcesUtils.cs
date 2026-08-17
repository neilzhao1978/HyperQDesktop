using System.Drawing;
using System.Reflection;
using System.Resources;

namespace HyperQAnalysis
{
	public class ResourcesUtils
	{
		public static Bitmap GetImageByName(string imageName)
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			return (Bitmap)new ResourceManager(executingAssembly.GetName().Name + ".Properties.Resources", executingAssembly).GetObject(imageName);
		}
	}
}
