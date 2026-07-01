using System;
using System.Drawing;
using System.Windows.Forms;
using AlgorithmInterface;
using HyperQAnalysisRest.Events;
using log4net;

namespace HyperQAnalysisRest.UI
{
	public abstract class BaseGUIHandler : IDataHandler
	{
		public delegate void UpdateAnalysisGraphsCallback(int numVals);

		public delegate void UpdateAxisXGraphsCallback();

		public delegate void ReloadCallback(string testID);

		protected delegate void UpdateLabelCallback(ref Label label, string text, Font font);

		private static readonly ILog _log = LogManager.GetLogger(typeof(BaseGUIHandler));

		protected Control[] _displayedGraphs;

		protected int[] _displayedLeadsIndex;

		protected bool _registered;

		protected HyperQWin _hyperQWin;

		public BaseGUIHandler(HyperQWin handleWin)
		{
			_hyperQWin = handleWin;
		}

		public virtual bool Init()
		{
			if (!_registered)
			{
				EventsManager.GetInstance().Register(this);
				_registered = true;
			}
			return true;
		}

		public virtual bool Init(Control[] controlGraphs, int[] graphsIndex)
		{
			SetDisplayedGraphs(controlGraphs, graphsIndex);
			Init();
			return true;
		}

		public virtual void ReLoad(string testID)
		{
			Load(testID);
		}

		public void SetDisplayedGraphs(Control[] graphs, int[] leadIndex)
		{
			_displayedGraphs = graphs;
			_displayedLeadsIndex = leadIndex;
		}

		public int DisplayedLeadsIndex(int index)
		{
			try
			{
				return _displayedLeadsIndex[index];
			}
			catch (Exception message)
			{
				_log.Error(message);
				return 0;
			}
		}

		protected virtual void UpdateGraphs(ECGData data)
		{
		}

		public abstract bool Load(string testID);

		public abstract void UpdateData(BaseEvent e);

		public abstract string GetSummaryHeader();

		public abstract string GetSummary();

		public virtual void GotFocus()
		{
		}

		protected void UpdateLabel(ref Label label, string text, Font font)
		{
			label.Text = text;
			if (font != null)
			{
				label.Font = font;
			}
		}
	}
}
