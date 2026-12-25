using System;
using System.Drawing;
using System.Windows.Forms;
using BSPResources;
using CommonUtils;
using GUIUtils;
using HyperQAnalysis.Settings;
using log4net;

namespace HyperQAnalysis.Printouts.Controls
{
	public class HQTableSummary : BSPDataGridView, BasePrintControl
	{
		public enum LEAD_SET
		{
			I_aVF,
			V1_V6
		}

		private static readonly ILog _log = LogManager.GetLogger(typeof(HQTableSummary));
		private static Font NORMAL_FONT = new Font("Arial", 8.25f, FontStyle.Regular);
		private static Font POSITIVE_FONT = new Font("Arial", 9.25f, FontStyle.Bold);
		private LEAD_SET _leadSet;

		public LEAD_SET LeadSet
		{
			get
			{
				return _leadSet;
			}
			set
			{
				_leadSet = value;
			}
		}

		public HQTableSummary()
		{
			BSPDataGridView.DARK_GRAY = Color.FromArgb(255, 239, 208);
			BSPDataGridView.LIGHT_GRAY = Color.FromArgb(253, 247, 234);
		}

		public bool PopulateData(HyperQWin appWin)
		{
			bool success = true;
			HQHandler hqHandler = DataManager.GetInstance().HQHandler;
			base.Rows.Clear();
			DataGridViewRowCollection rows = base.Rows;
			object[] rowValues = new object[base.ColumnCount];
			try
			{
				int startLead = 0;
				int endLead = 6;
				if (_leadSet == LEAD_SET.V1_V6)
				{
					startLead = 6;
					endLead = 12;
				}
				int rowIndex = 0;
				for (int i = startLead; i < endLead; i++)
				{
					float rcqRelVal = hqHandler.GetRCQRel(i);
					string rcqRel = (float.IsNaN(rcqRelVal) ? 0f : rcqRelVal).ToString("0.0");
					float rcqDiff = hqHandler.GetRCQDiff(i);
					string rcqDiffText = NumberConverter.Display(Math.Abs(rcqDiff), 1, round: true);
					if (float.IsNaN(rcqDiff))
					{
						rcqDiffText = Texts.NoReduction;
					}
					BaseDataHandler.LEAD_STATUS rmsStatus = hqHandler.GetRMSStatus(i);
					rowValues[0] = BSPAppSettings.LEAD_NAMES[i];
					if (rmsStatus == BaseDataHandler.LEAD_STATUS.Noisy || rmsStatus == BaseDataHandler.LEAD_STATUS.PostureChange)
					{
						rowValues[1] = "[" + rcqRel + "]";
						rowValues[2] = "[" + rcqDiffText + "]";
					}
					else
					{
						rowValues[1] = rcqRel;
						rowValues[2] = rcqDiffText;
					}
					rows.Add(rowValues);
					UpdateRow(rmsStatus, ref rows, rowIndex);
					rowIndex++;
				}
			}
			catch (Exception ex)
			{
				_log.Error(ex);
			}
			return success;
		}

		private void UpdateRow(BaseDataHandler.LEAD_STATUS status, ref DataGridViewRowCollection rows, int index)
		{
			switch (status)
			{
			case BaseDataHandler.LEAD_STATUS.PostureChange:
			case BaseDataHandler.LEAD_STATUS.Noisy:
			{
				for (int j = 1; j < 3; j++)
				{
					DataGridViewCellStyle noisyStyle = new DataGridViewCellStyle(rows[index].DefaultCellStyle);
					noisyStyle.Font = NORMAL_FONT;
					noisyStyle.ForeColor = Color.Gray;
					rows[index].Cells[j].Style = noisyStyle;
				}
				break;
			}
			case BaseDataHandler.LEAD_STATUS.Positive:
			{
				for (int k = 1; k < 3; k++)
				{
					DataGridViewCellStyle positiveStyle = new DataGridViewCellStyle(rows[index].DefaultCellStyle);
					positiveStyle.Font = POSITIVE_FONT;
					positiveStyle.ForeColor = SystemColors.ControlText;
					rows[index].Cells[k].Style = positiveStyle;
				}
				break;
			}
			default:
			{
				for (int i = 1; i < 3; i++)
				{
					DataGridViewCellStyle defaultStyle = new DataGridViewCellStyle(rows[index].DefaultCellStyle);
					defaultStyle.Font = NORMAL_FONT;
					defaultStyle.ForeColor = SystemColors.ControlText;
					rows[index].Cells[i].Style = defaultStyle;
				}
				break;
			}
			}
		}
	}
}
