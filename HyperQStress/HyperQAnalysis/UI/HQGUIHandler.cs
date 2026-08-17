using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using BSPResources;
using GUIUtils;
using HyperQAnalysis.Events;
using HyperQAnalysis.Settings;
using License;
using log4net;

namespace HyperQAnalysis.UI
{
	public class HQGUIHandler : BaseGUIHandler
	{
		public delegate void ShowHyperMapGUIUpdateCallback(bool show);

		private HQHandler _hqHandler;

		private bool _showMaps;

		private bool _showHQ = true;

		private static readonly ILog _log = LogManager.GetLogger(typeof(HQGUIHandler));

		private int GetRelReduction => BSPAppSettings.HQ_MinRelReduction;

		public string LastHQSummary { get; private set; }

		private string newline
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine();
				return stringBuilder.ToString();
			}
		}

		public HQGUIHandler(HyperQWin handleWin)
			: base(handleWin)
		{
		}

		public override bool Init()
		{
			base.Init();
			_hqHandler = DataManager.GetInstance().HQHandler;
			InitHQGraphs();
			_showHQ = HyperQWin.SkipLicenseValidation || BSPLicense.DisplayHQ();
			return true;
		}

		public override string GetSummaryHeader()
		{
			return null;
		}

		public override string GetSummary()
		{
			return null;
		}

		public override void ReLoad(string testID)
		{
			InitHQGraphs();
			LoadGraphs();
		}

		public override void UpdateData(BaseEvent e)
		{
			if (e is HQDataEvent && ((HQDataEvent)e).ReCalc)
			{
				_hyperQWin.Invoke(new ReloadCallback(ReLoad), "");
				_hyperQWin.Invoke(new ShowHyperMapGUIUpdateCallback(ShowHyperMapGUIUpdate), _showMaps);
			}
		}

		public override bool Load(string testID)
		{
			return true;
		}

		public void UpdateHQSummary(out string hqResult, out string positiveLeadsText, out string hqDescription, out Color hqResultLabelColor)
		{
			hqResultLabelColor = SystemColors.ControlText;
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			ArrayList arrayList3 = new ArrayList();
			for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
			{
				switch (_hqHandler.GetRMSStatus(i))
				{
				case BaseDataHandler.LEAD_STATUS.Noisy:
					arrayList.Add(i);
					break;
				case BaseDataHandler.LEAD_STATUS.PostureChange:
					arrayList2.Add(i);
					break;
				case BaseDataHandler.LEAD_STATUS.Positive:
					arrayList3.Add(i);
					break;
				}
			}
			int summaryType = _hqHandler.SummaryType;
			_ = _hqHandler.SummaryAdjParam;
			_ = GetRelReduction;
			string text = string.Empty;
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			switch (summaryType)
			{
			case 8:
			case 9:
			case 10:
			case 11:
			case 14:
			case 15:
				switch (summaryType)
				{
				case 11:
					text = Texts.LabelHyperQPositive;
					hqResultLabelColor = Color.Red;
					break;
				case 10:
					text = Texts.LabelHyperQNegative;
					break;
				case 15:
					text = Texts.LabelHyperQNegative2;
					break;
				default:
					text = Texts.HyperQSummaryNotAvailable;
					break;
				}
				break;
			case 12:
				text = Texts.HyperQInconclusive;
				stringBuilder.Append(Texts.SummaryEquivocal);
				stringBuilder.Append("   \n");
				num++;
				break;
			case 3:
			case 4:
				text = Texts.HyperQSummaryNotAvailable;
				switch (summaryType)
				{
				case 3:
					stringBuilder.Append(Texts.SummaryRestECG);
					stringBuilder.Append("   \n");
					num++;
					break;
				case 4:
					stringBuilder.Append(Texts.SummaryRecoveryECG);
					stringBuilder.Append("   \n");
					num++;
					break;
				}
				break;
			case 1:
			case 2:
			case 5:
			case 6:
			case 7:
			case 13:
				text = Texts.HyperQNotAvailable;
				switch (summaryType)
				{
				case 13:
					stringBuilder.Append(Texts.SummaryInvalidTime);
					stringBuilder.Append("   \n");
					num++;
					break;
				case 1:
					stringBuilder.Append(Texts.SummaryQRS);
					stringBuilder.Append("   \n");
					num++;
					break;
				case 2:
					stringBuilder.Append(Texts.SummaryHR);
					stringBuilder.Append("   \n");
					num++;
					break;
				case 5:
					stringBuilder.Append(Texts.SummaryInvalidTime);
					stringBuilder.Append("   \n");
					num++;
					break;
				case 6:
					stringBuilder.Append(Texts.SummaryInvalidTime);
					stringBuilder.Append("   \n");
					num++;
					break;
				case 7:
					stringBuilder.Append(Texts.SummaryECGInsufficient);
					stringBuilder.Append("   \n");
					num++;
					break;
				}
				break;
			}
			if (arrayList2.Count >= 4)
			{
				stringBuilder.Append(Texts.SummaryPostureChange);
				stringBuilder.Append("\n");
				num++;
			}
			bool flag = stringBuilder.ToString().Trim() != "";
			positiveLeadsText = "";
			if (arrayList3.Count > 0)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				for (int j = 0; j < arrayList3.Count; j++)
				{
					int num2 = (int)arrayList3[j];
					string value = BSPAppSettings.LEAD_NAMES[num2];
					stringBuilder2.Append(value);
					if (j < arrayList3.Count - 1)
					{
						stringBuilder2.Append(", ");
					}
				}
				positiveLeadsText = $"{stringBuilder2} ({arrayList3.Count} {Texts.LabelPositiveLeads})";
			}
			if (arrayList.Count > 0 || arrayList2.Count > 0)
			{
				stringBuilder.Append(arrayList.Count + arrayList2.Count + Texts.NoisyLeads);
				num++;
			}
			_ = 5;
			HyperQWin.LastHQSummaryText = text;
			HyperQWin.LastHQSummaryDescriptionText = stringBuilder.ToString();
			LastHQSummary = "<HQSummary title=\"" + text + "\"";
			text += "   ";
			string[] array = stringBuilder.ToString().Split('\n');
			if (flag && array != null && array.Length != 0)
			{
				LastHQSummary = LastHQSummary + " description=\"" + array[0].Trim() + "\"";
			}
			LastHQSummary += "/>";
			hqResult = text;
			hqDescription = stringBuilder.ToString();
		}

		public void ShowHyperMap(bool show)
		{
			_showMaps = show;
			ShowHyperMapGUIUpdate(show);
		}

		private void ShowHyperMapGUIUpdate(bool show)
		{
			for (int i = 0; i < _displayedGraphs.Length; i++)
			{
				HQGraphControl hQGraphControl = (HQGraphControl)_displayedGraphs[i];
				if (show)
				{
					Bitmap bMP = GetBMP(i);
					if (bMP != null)
					{
						int width = hQGraphControl.GraphWidth + 10;
						int height = hQGraphControl.GraphHeight + 10;
						Bitmap bitmap = new Bitmap(width, height);
						using (Graphics graphics = Graphics.FromImage(bitmap))
						{
							graphics.DrawImage(bMP, 0, 0, width, height);
							hQGraphControl.DrawCorners(graphics, new Rectangle(0, 0, width, height));
						}
						hQGraphControl.UpdateBackImage(bitmap);
						hQGraphControl.DisplayRMS(show: false);
					}
				}
				else
				{
					hQGraphControl.ClearBackImage();
					hQGraphControl.DisplayRMS(show: true);
				}
			}
		}

		public bool LoadGraphs()
		{
			int startStress = TestManager.GetInstance().StartStress;
			int testDuration = TestManager.GetInstance().TestDuration;
			BSPGraph.SignificantReductionLeads = new List<string>();
			for (int i = 0; i < _displayedGraphs.Length; i++)
			{
				HQGraphControl hQGraphControl = (HQGraphControl)_displayedGraphs[i];
				float[] rMSData = _hqHandler.GetRMSData(i);
				if (rMSData != null)
				{
					BSPGraph.DATA_STATUS status = BaseGUIHandler.ConvertToGraphStatus(_hqHandler.GetRMSStatus(i));
					int numVals = _hqHandler.NumVals;
					hQGraphControl.LoadGraph(rMSData, status, numVals, startStress, testDuration, _hqHandler.GetRCQMinInd(i), _hqHandler.GetRCQMaxInd(i));
					string lead = BSPAppSettings.LEAD_NAMES[i];
					hQGraphControl.AddLeadLabel(lead);
					UpdateOnsetOffset(hQGraphControl);
					float rCQDiff = _hqHandler.GetRCQDiff(i);
					float rCQRel = _hqHandler.GetRCQRel(i);
					hQGraphControl.UpdateDiffRelLabel(rCQDiff, rCQRel, _hqHandler.GetMinRelReduction, _hqHandler.GetMinAbsReduction);
					hQGraphControl.SetStatus(status);
				}
			}
			if (RMSGraph.NeedToScaleAxisY())
			{
				for (int j = 0; j < _displayedGraphs.Length; j++)
				{
					((HQGraphControl)_displayedGraphs[j]).ScaleAxisY();
				}
			}
			return true;
		}

		private Bitmap GetBMP(int lead)
		{
			try
			{
				int numSamples;
				int height;
				float[] mapData = _hqHandler.GetMapData(lead, out numSamples, out height);
				int segmentShift = _hqHandler.SegmentShift;
				numSamples -= 2 * segmentShift;
				numSamples = Math.Max(1, numSamples);
				height = Math.Max(1, height);
				float num = float.MaxValue;
				float num2 = float.MinValue;
				int num3 = numSamples * height;
				for (int i = 0; i < num3; i++)
				{
					float num4 = mapData[i];
					if (num4 > num2)
					{
						num2 = num4;
					}
					else if (num4 < num)
					{
						num = num4;
					}
				}
				int num5 = segmentShift * height;
				Bitmap bitmap = new Bitmap(numSamples, height);
				BitmapData bitmapData = bitmap.LockBits(new Rectangle(default(Point), bitmap.Size), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
				byte[] array = new byte[bitmapData.Stride * height];
				ValueLegend valueLegend = new ValueLegend(num, num2);
				int num6 = 0;
				int num7 = 3;
				int num8 = bitmapData.Stride - numSamples * num7;
				for (int j = 0; j < height; j++)
				{
					int num9 = num5 + j;
					for (int k = 0; k < numSamples; k++)
					{
						float val = mapData[num9];
						num9 += height;
						byte[] rGB = valueLegend.GetRGB(val);
						for (int l = 0; l < 3; l++)
						{
							array[num6] = rGB[l];
							num6++;
						}
					}
					num6 += num8;
				}
				Marshal.Copy(array, 0, bitmapData.Scan0, array.Length);
				bitmap.UnlockBits(bitmapData);
				return bitmap;
			}
			catch (Exception message)
			{
				_log.Error(message);
				return null;
			}
		}

		private void InitHQGraphs()
		{
			if (_displayedGraphs == null)
			{
				return;
			}
			for (int i = 0; i < _displayedGraphs.Length; i++)
			{
				HQGraphControl graph = (HQGraphControl)_displayedGraphs[i];
				if (_hyperQWin.InvokeRequired)
				{
					_hyperQWin.Invoke((MethodInvoker)delegate
					{
						graph.InitChart();
					});
				}
				else
				{
					graph.InitChart();
				}
				graph.SetBackground();
				string leadStr = BSPAppSettings.LEAD_NAMES[i];
				if (_hyperQWin.InvokeRequired)
				{
					_hyperQWin.Invoke((MethodInvoker)delegate
					{
						graph.AddLeadLabel(leadStr);
						graph.RemoveMarker();
						graph.Refresh();
					});
				}
				else
				{
					graph.AddLeadLabel(leadStr);
					graph.RemoveMarker();
					graph.Refresh();
				}
			}
		}
	}
}
