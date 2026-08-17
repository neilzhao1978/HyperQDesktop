using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;
using GUIUtils;
using log4net;

namespace HyperQAnalysis.UI.Controls
{
	public class LanguagesMenu : MenuForm, IResourceLoadable
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(LanguagesMenu));

		private readonly HyperQWin _hyperQWin;

		private IContainer components;

		public LanguagesMenu(HyperQWin hyperQWin)
		{
			InitializeComponent();
			_hyperQWin = hyperQWin;
		}

		public void LoadResources()
		{
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			new System.ComponentModel.ComponentResourceManager(typeof(HyperQAnalysis.UI.Controls.MenuHelp));
			base.panelBackground.SuspendLayout();
			base.SuspendLayout();
			base.panelBackground.Size = new System.Drawing.Size(176, 158);
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(176, 158);
			base.Name = "MenuHelp";
			this.Text = "MenuHelp";
			base.panelBackground.ResumeLayout(false);
			base.ResumeLayout(false);
		}
	}
}
