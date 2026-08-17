using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GUIUtils;
using HyperQAnalysis.Printouts.Controls;
using log4net;

namespace HyperQAnalysis.Printouts
{
	public class BasePrintForm : Form
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(BasePrintForm));

		protected Hashtable _hrGraphControls = new Hashtable();

		protected Hashtable _chartControls = new Hashtable();

		protected bool _initialized;

		private Control _basePrintControl;

		protected static PrintManager _printManager = new PrintManager();

		private IContainer components;

		public bool Initialized => _initialized;

		public Control BasePrintControl
		{
			get
			{
				if (_basePrintControl == null)
				{
					return this;
				}
				return _basePrintControl;
			}
			set
			{
				_basePrintControl = value;
			}
		}

		public BasePrintForm()
		{
			InitializeComponent();
		}

		public virtual string GetDisplayName()
		{
			return "";
		}

		public virtual PrintManager GetPrintManager()
		{
			return _printManager;
		}

		public virtual bool SupportVerticalLogo()
		{
			return true;
		}

		public virtual bool ColorLogo()
		{
			return true;
		}

		public BaseTrendControl GetGraphControl(BaseTrendControl orgCtl)
		{
			BaseTrendControl baseTrendControl = null;
			if (_chartControls[orgCtl.Name] is BaseTrendControl baseTrendControl2 && baseTrendControl2.GetType().Name.Equals(orgCtl.GetType().Name))
			{
				return baseTrendControl2;
			}
			return orgCtl;
		}

		public virtual void UpdateComponents(HyperQWin appWin)
		{
			PopulateControls(this, appWin);
			_initialized = true;
		}

		protected virtual void PopulateControls(Control parent, HyperQWin appWin)
		{
			foreach (Control control3 in parent.Controls)
			{
				if (control3 is BasePrintControl)
				{
					((BasePrintControl)control3).PopulateData(appWin);
					continue;
				}
				Control control2 = (Control)appWin.Components[control3.Name];
				if (control2 != null)
				{
					if (control3 is BaseTrendControl)
					{
						_chartControls[control3.Name] = control2;
					}
					else if (!(control3 is CheckBox))
					{
						control3.Text = control2.Text;
					}
				}
			}
		}

		public void Clear()
		{
			_chartControls.Clear();
			_initialized = false;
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
			base.SuspendLayout();
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.White;
			base.ClientSize = new System.Drawing.Size(292, 266);
			base.Name = "BasePrintForm";
			this.Text = "BasePrintForm";
			base.ResumeLayout(false);
		}
	}
}
