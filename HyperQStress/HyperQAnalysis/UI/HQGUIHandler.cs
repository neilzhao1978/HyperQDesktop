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
				StringBuilder builder = new StringBuilder();
				builder.AppendLine();
				return builder.ToString();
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

		// The main window's 检查结果 line (2026-11-15): only the leads, no HyperQ conclusion
		// ("HyperQ重大变化" and the like), in the layout of Rest's line (LeadConcerns.Summary):
		//   阳性导联：I, III, aVL    临界导联：V5    噪声导联：无
		// Every part is always shown, 无 when it has no lead. 阳性 is the lead status (red); 临界
		// the graphs' orange rule (RMSGraph.IsSignificantReduction on a lead that is not Positive
		// or Noisy), computed here so the line does not depend on the graphs having been drawn
		// first; 噪声 the lead status Noisy (grey).
		public string GetLeadFindingsText()
		{
			List<string> positive = new List<string>();
			List<string> borderline = new List<string>();
			List<string> noisy = new List<string>();
			for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
			{
				string leadName = BSPAppSettings.LEAD_NAMES[i];
				BaseDataHandler.LEAD_STATUS status = _hqHandler.GetRMSStatus(i);
				if (status == BaseDataHandler.LEAD_STATUS.Positive)
				{
					positive.Add(leadName);
				}
				else if (status == BaseDataHandler.LEAD_STATUS.Noisy)
				{
					noisy.Add(leadName);
				}
				else if (_hqHandler.GetRMSData(i) != null
					&& RMSGraph.IsSignificantReduction(_hqHandler.GetRCQDiff(i), _hqHandler.GetRCQRel(i), _hqHandler.GetMinRelReduction, _hqHandler.GetMinAbsReduction))
				{
					borderline.Add(leadName);
				}
			}
			return string.Join("    ", new string[3]
			{
				LeadPart("阳性导联", positive),
				LeadPart("临界导联", borderline),
				LeadPart("噪声导联", noisy)
			});
		}

		// True when GetLeadFindingsText lists at least one 阳性导联 (the 检查结果 line is then red).
		public bool HasPositiveLeads()
		{
			for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
			{
				if (_hqHandler.GetRMSStatus(i) == BaseDataHandler.LEAD_STATUS.Positive)
				{
					return true;
				}
			}
			return false;
		}

		private static string LeadPart(string caption, List<string> leads)
		{
			return caption + "：" + ((leads.Count == 0) ? "无" : string.Join(", ", leads));
		}

		public void UpdateHQSummary(out string hqResult, out string positiveLeadsText, out string hqDescription, out Color hqResultLabelColor)
		{
			hqResultLabelColor = SystemColors.ControlText;
			ArrayList noisyLeads = new ArrayList();
			ArrayList postureChangeLeads = new ArrayList();
			ArrayList positiveLeads = new ArrayList();
			for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
			{
				switch (_hqHandler.GetRMSStatus(i))
				{
				case BaseDataHandler.LEAD_STATUS.Noisy:
					noisyLeads.Add(i);
					break;
				case BaseDataHandler.LEAD_STATUS.PostureChange:
					postureChangeLeads.Add(i);
					break;
				case BaseDataHandler.LEAD_STATUS.Positive:
					positiveLeads.Add(i);
					break;
				}
			}
			int summaryType = _hqHandler.SummaryType;
			_ = _hqHandler.SummaryAdjParam;
			_ = GetRelReduction;
			string resultText = string.Empty;
			StringBuilder descriptionBuilder = new StringBuilder();
			int messageCount = 0;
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
					resultText = Texts.LabelHyperQPositive;
					hqResultLabelColor = Color.Red;
					break;
				case 10:
					resultText = Texts.LabelHyperQNegative;
					break;
				case 15:
					resultText = Texts.LabelHyperQNegative2;
					break;
				default:
					resultText = Texts.HyperQSummaryNotAvailable;
					break;
				}
				break;
			case 12:
				resultText = Texts.HyperQInconclusive;
				descriptionBuilder.Append(Texts.SummaryEquivocal);
				descriptionBuilder.Append("   \n");
				messageCount++;
				break;
			case 3:
			case 4:
				resultText = Texts.HyperQSummaryNotAvailable;
				switch (summaryType)
				{
				case 3:
					descriptionBuilder.Append(Texts.SummaryRestECG);
					descriptionBuilder.Append("   \n");
					messageCount++;
					break;
				case 4:
					descriptionBuilder.Append(Texts.SummaryRecoveryECG);
					descriptionBuilder.Append("   \n");
					messageCount++;
					break;
				}
				break;
			case 1:
			case 2:
			case 5:
			case 6:
			case 7:
			case 13:
				resultText = Texts.HyperQNotAvailable;
				switch (summaryType)
				{
				case 13:
					descriptionBuilder.Append(Texts.SummaryInvalidTime);
					descriptionBuilder.Append("   \n");
					messageCount++;
					break;
				case 1:
					descriptionBuilder.Append(Texts.SummaryQRS);
					descriptionBuilder.Append("   \n");
					messageCount++;
					break;
				case 2:
					descriptionBuilder.Append(Texts.SummaryHR);
					descriptionBuilder.Append("   \n");
					messageCount++;
					break;
				case 5:
					descriptionBuilder.Append(Texts.SummaryInvalidTime);
					descriptionBuilder.Append("   \n");
					messageCount++;
					break;
				case 6:
					descriptionBuilder.Append(Texts.SummaryInvalidTime);
					descriptionBuilder.Append("   \n");
					messageCount++;
					break;
				case 7:
					descriptionBuilder.Append(Texts.SummaryECGInsufficient);
					descriptionBuilder.Append("   \n");
					messageCount++;
					break;
				}
				break;
			}
			if (postureChangeLeads.Count >= 4)
			{
				descriptionBuilder.Append(Texts.SummaryPostureChange);
				descriptionBuilder.Append("\n");
				messageCount++;
			}
			bool hasDescription = descriptionBuilder.ToString().Trim() != "";
			positiveLeadsText = "";
			if (positiveLeads.Count > 0)
			{
				StringBuilder leadsBuilder = new StringBuilder();
				for (int j = 0; j < positiveLeads.Count; j++)
				{
					int leadIndex = (int)positiveLeads[j];
					string leadName = BSPAppSettings.LEAD_NAMES[leadIndex];
					leadsBuilder.Append(leadName);
					if (j < positiveLeads.Count - 1)
					{
						leadsBuilder.Append(", ");
					}
				}
				positiveLeadsText = $"{leadsBuilder} ({positiveLeads.Count} {Texts.LabelPositiveLeads})";
			}
			if (noisyLeads.Count > 0 || postureChangeLeads.Count > 0)
			{
				descriptionBuilder.Append(noisyLeads.Count + postureChangeLeads.Count + Texts.NoisyLeads);
				messageCount++;
			}
			_ = 5;
			HyperQWin.LastHQSummaryText = resultText;
			HyperQWin.LastHQSummaryDescriptionText = descriptionBuilder.ToString();
			LastHQSummary = "<HQSummary title=\"" + resultText + "\"";
			resultText += "   ";
			string[] descriptionLines = descriptionBuilder.ToString().Split('\n');
			if (hasDescription && descriptionLines != null && descriptionLines.Length != 0)
			{
				LastHQSummary = LastHQSummary + " description=\"" + descriptionLines[0].Trim() + "\"";
			}
			LastHQSummary += "/>";
			hqResult = resultText;
			hqDescription = descriptionBuilder.ToString();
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
				HQGraphControl graphControl = (HQGraphControl)_displayedGraphs[i];
				if (show)
				{
					Bitmap mapBitmap = GetBMP(i);
					if (mapBitmap != null)
					{
						int width = graphControl.GraphWidth + 10;
						int height = graphControl.GraphHeight + 10;
						Bitmap composedBitmap = new Bitmap(width, height);
						using (Graphics graphics = Graphics.FromImage(composedBitmap))
						{
							graphics.DrawImage(mapBitmap, 0, 0, width, height);
							graphControl.DrawCorners(graphics, new Rectangle(0, 0, width, height));
						}
						graphControl.UpdateBackImage(composedBitmap);
						graphControl.DisplayRMS(show: false);
					}
				}
				else
				{
					graphControl.ClearBackImage();
					graphControl.DisplayRMS(show: true);
				}
			}
		}

		public bool LoadGraphs()
		{
			int startStress = TestManager.GetInstance().StartStress;
			int testDuration = TestManager.GetInstance().TestDuration;
			BSPGraph.SignificantReductionLeads = new List<string>();
			BSPGraph.COLOR_CURVES = BSPAppSettings.HQ_ColorCurves;
			for (int i = 0; i < _displayedGraphs.Length; i++)
			{
				HQGraphControl graphControl = (HQGraphControl)_displayedGraphs[i];
				float[] rmsData = _hqHandler.GetRMSData(i);
				if (rmsData != null)
				{
					BSPGraph.DATA_STATUS status = BaseGUIHandler.ConvertToGraphStatus(_hqHandler.GetRMSStatus(i));
					int numVals = _hqHandler.NumVals;
					graphControl.LoadGraph(rmsData, status, numVals, startStress, testDuration, _hqHandler.GetRCQMinInd(i), _hqHandler.GetRCQMaxInd(i));
					string leadName = BSPAppSettings.LEAD_NAMES[i];
					graphControl.AddLeadLabel(leadName);
					UpdateOnsetOffset(graphControl);
					float rcqDiff = _hqHandler.GetRCQDiff(i);
					float rcqRel = _hqHandler.GetRCQRel(i);
					graphControl.UpdateDiffRelLabel(rcqDiff, rcqRel, _hqHandler.GetMinRelReduction, _hqHandler.GetMinAbsReduction);
					graphControl.SetStatus(status);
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
				float minValue = float.MaxValue;
				float maxValue = float.MinValue;
				int cellCount = numSamples * height;
				for (int i = 0; i < cellCount; i++)
				{
					float cellValue = mapData[i];
					if (cellValue > maxValue)
					{
						maxValue = cellValue;
					}
					else if (cellValue < minValue)
					{
						minValue = cellValue;
					}
				}
				int startOffset = segmentShift * height;
				Bitmap bitmap = new Bitmap(numSamples, height);
				BitmapData bitmapData = bitmap.LockBits(new Rectangle(default(Point), bitmap.Size), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
				byte[] pixels = new byte[bitmapData.Stride * height];
				ValueLegend valueLegend = new ValueLegend(minValue, maxValue);
				int pixelIndex = 0;
				int bytesPerPixel = 3;
				int rowPadding = bitmapData.Stride - numSamples * bytesPerPixel;
				for (int j = 0; j < height; j++)
				{
					int sourceIndex = startOffset + j;
					for (int k = 0; k < numSamples; k++)
					{
						float mapValue = mapData[sourceIndex];
						sourceIndex += height;
						byte[] rgb = valueLegend.GetRGB(mapValue);
						for (int l = 0; l < 3; l++)
						{
							pixels[pixelIndex] = rgb[l];
							pixelIndex++;
						}
					}
					pixelIndex += rowPadding;
				}
				Marshal.Copy(pixels, 0, bitmapData.Scan0, pixels.Length);
				bitmap.UnlockBits(bitmapData);
				return bitmap;
			}
			catch (Exception ex)
			{
				_log.Error(ex);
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
				string leadName = BSPAppSettings.LEAD_NAMES[i];
				if (_hyperQWin.InvokeRequired)
				{
					_hyperQWin.Invoke((MethodInvoker)delegate
					{
						graph.AddLeadLabel(leadName);
						graph.RemoveMarker();
						graph.Refresh();
					});
				}
				else
				{
					graph.AddLeadLabel(leadName);
					graph.RemoveMarker();
					graph.Refresh();
				}
			}
		}
	}
}
