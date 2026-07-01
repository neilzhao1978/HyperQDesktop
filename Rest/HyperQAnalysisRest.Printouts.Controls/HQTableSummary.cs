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
					DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle(rows[index].DefaultCellStyle);
					dataGridViewCellStyle2.Font = NORMAL_FONT;
					dataGridViewCellStyle2.ForeColor = Color.Gray;
					rows[index].Cells[j].Style = dataGridViewCellStyle2;
				}
				break;
			}
			case BaseDataHandler.LEAD_STATUS.Positive:
			{
				for (int k = 1; k < 3; k++)
				{
					DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle(rows[index].DefaultCellStyle);
					dataGridViewCellStyle3.Font = POSITIVE_FONT;
					dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
					rows[index].Cells[k].Style = dataGridViewCellStyle3;
				}
				break;
			}
			default:
			{
				for (int i = 1; i < 3; i++)
				{
					DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle(rows[index].DefaultCellStyle);
					dataGridViewCellStyle.Font = NORMAL_FONT;
					dataGridViewCellStyle.ForeColor = SystemColors.ControlText;
					rows[index].Cells[i].Style = dataGridViewCellStyle;
				}
				break;
			}
			}
		}
	}
}
