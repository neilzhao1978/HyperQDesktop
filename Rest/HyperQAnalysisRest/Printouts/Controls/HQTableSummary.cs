using System.Drawing;
using System.Windows.Forms;
using GUIUtils;
using log4net;

namespace HyperQAnalysisRest.Printouts.Controls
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
			return true;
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
					DataGridViewCellStyle cellStyle = new DataGridViewCellStyle(rows[index].DefaultCellStyle);
					cellStyle.Font = NORMAL_FONT;
					cellStyle.ForeColor = Color.Gray;
					rows[index].Cells[j].Style = cellStyle;
				}
				break;
			}
			case BaseDataHandler.LEAD_STATUS.Positive:
			{
				for (int k = 1; k < 3; k++)
				{
					DataGridViewCellStyle cellStyle = new DataGridViewCellStyle(rows[index].DefaultCellStyle);
					cellStyle.Font = POSITIVE_FONT;
					cellStyle.ForeColor = SystemColors.ControlText;
					rows[index].Cells[k].Style = cellStyle;
				}
				break;
			}
			default:
			{
				for (int i = 1; i < 3; i++)
				{
					DataGridViewCellStyle cellStyle = new DataGridViewCellStyle(rows[index].DefaultCellStyle);
					cellStyle.Font = NORMAL_FONT;
					cellStyle.ForeColor = SystemColors.ControlText;
					rows[index].Cells[i].Style = cellStyle;
				}
				break;
			}
			}
		}
	}
}
