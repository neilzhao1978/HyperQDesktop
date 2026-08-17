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
			bool result = true;
			HQHandler hQHandler = DataManager.GetInstance().HQHandler;
			base.Rows.Clear();
			DataGridViewRowCollection rows = base.Rows;
			object[] array = new object[base.ColumnCount];
			try
			{
				int num = 0;
				int num2 = 6;
				if (_leadSet == LEAD_SET.V1_V6)
				{
					num = 6;
					num2 = 12;
				}
				int num3 = 0;
				for (int i = num; i < num2; i++)
				{
					int num4 = (int)Math.Round(hQHandler.GetRCQRel(i));
					if (num4 == int.MinValue)
					{
						num4 = 0;
					}
					float rCQDiff = hQHandler.GetRCQDiff(i);
					string text = NumberConverter.Display(Math.Abs(rCQDiff), 1, round: true);
					if (float.IsNaN(rCQDiff))
					{
						text = Texts.NoReduction;
					}
					BaseDataHandler.LEAD_STATUS rMSStatus = hQHandler.GetRMSStatus(i);
					array[0] = BSPAppSettings.LEAD_NAMES[i];
					if (rMSStatus == BaseDataHandler.LEAD_STATUS.Noisy || rMSStatus == BaseDataHandler.LEAD_STATUS.PostureChange)
					{
						array[1] = "[" + num4 + "]";
						array[2] = "[" + text + "]";
					}
					else
					{
						array[1] = num4;
						array[2] = text;
					}
					rows.Add(array);
					UpdateRow(rMSStatus, ref rows, num3);
					num3++;
				}
			}
			catch (Exception message)
			{
				_log.Error(message);
			}
			return result;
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
