using System.Drawing;
using System.Windows.Forms;

namespace CommonUtils
{
	public class ScreenManager
	{
		private Screen currentScreen;

		private Form owner;

		public Point CurrentScreenLocationOffset => new Point(currentScreen.WorkingArea.X, currentScreen.WorkingArea.Y);

		public static bool IsMultiDisplay => Screen.AllScreens.Length > 1;

		public ScreenManager(Form owner)
		{
			this.owner = owner;
			SelectPrimaryScreen();
		}

		public void SelectPrimaryScreen()
		{
			currentScreen = Screen.PrimaryScreen;
		}

		public void SelectCurrent()
		{
			currentScreen = Screen.FromControl(owner);
		}

		public void ApplyPrimaryScreen()
		{
			SelectPrimaryScreen();
			ApplyCurrent();
		}

		public void ApplyCurrent()
		{
			owner.Location = new Point(currentScreen.WorkingArea.X, currentScreen.WorkingArea.Y);
			owner.Size = currentScreen.WorkingArea.Size;
		}

		public void ApplyNextScreen()
		{
			if (!IsMultiDisplay)
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < Screen.AllScreens.Length; i++)
			{
				if (Screen.AllScreens[i] == currentScreen)
				{
					num = i;
					break;
				}
			}
			num++;
			if (num >= Screen.AllScreens.Length)
			{
				num = 0;
			}
			currentScreen = Screen.AllScreens[num];
			ApplyCurrent();
		}
	}
}
