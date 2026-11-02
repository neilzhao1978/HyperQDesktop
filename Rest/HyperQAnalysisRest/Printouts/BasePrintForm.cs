using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using GUIUtils;
using HyperQAnalysisRest.Printouts.Controls;
using log4net;

namespace HyperQAnalysisRest.Printouts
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

		public BSPGraph GetGraphControl(BSPGraph orgCtl)
		{
			BSPGraph graph = null;
			if (_chartControls[orgCtl.Name] is BSPGraph cachedGraph && cachedGraph.GetType().Name.Equals(orgCtl.GetType().Name))
			{
				return cachedGraph;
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
			int controlCount = 0;
			foreach (Control control in parent.Controls)
			{
				if (control is BasePrintControl)
				{
					((BasePrintControl)control).PopulateData(appWin);
				}
				else
				{
					Control appComponent = (Control)appWin.Components[control.Name];
					if (appComponent != null)
					{
						if (control is BSPGraph)
						{
							_chartControls[control.Name] = appComponent;
							continue;
						}
						if (!(control is CheckBox))
						{
							control.Text = appComponent.Text;
						}
					}
				}
				controlCount++;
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
