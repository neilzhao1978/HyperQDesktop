using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using BSPResources;
using HyperQAnalysisRest;
using HyperQAnalysisRest.Settings;
using log4net;

namespace HyperQAnalysisRestCli
{
	// Headless port of the two GUI members that turn a finished analysis into
	// user-visible text and the side-car visualization file:
	//   HyperQWin.UpdateHQSummary  (HyperQWin.cs:219)  -> HQResult/HQDescription
	//   HQGUIHandler.Load          (HQGUIHandler.cs:76) -> PositiveLeads
	//   HyperQWin.CreateVisualizationFile (HyperQWin.cs:719) -> <name>_vis.xml
	// with the WinForms controls they write into replaced by plain fields.
	internal sealed class ResultSummary
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(ResultSummary));

		public string HQResult;
		public string HQDescription;
		public List<Lead> PositiveLeads = new List<Lead>();

		public bool IsHyperQPositive => HQResult == Texts.HyperQSummaryPos;

		public static ResultSummary Build(HQHandler hqHandler, int qrsDuration)
		{
			ResultSummary summary = new ResultSummary();
			summary.HQDescription = "";
			if (hqHandler.Summary != HQHandler.RMS_SUMMARY.INDEX_NOT_AVAILABLE_INSUFFICIENT_ECG_DATA && hqHandler.Summary != HQHandler.RMS_SUMMARY.INDEX_NOT_FINAL_REP)
			{
				ArrayList positiveLeads = new ArrayList();
				StringBuilder positiveLeadsText = new StringBuilder();
				for (int leadIndex = 0; leadIndex < BSPAppSettings.NUM_LEADS; leadIndex++)
				{
					if (hqHandler.GetLeadStatus(leadIndex) == BaseDataHandler.LEAD_STATUS.Positive)
					{
						positiveLeads.Add(leadIndex);
						positiveLeadsText.Append(BSPAppSettings.LEAD_NAMES[leadIndex] + ", ");
						if (positiveLeads.Count == 6)
						{
							positiveLeadsText.Remove(positiveLeadsText.Length - 2, 2);
							positiveLeadsText.AppendLine();
						}
					}
				}
				if (positiveLeadsText.ToString().EndsWith(", "))
				{
					positiveLeadsText.Remove(positiveLeadsText.Length - 2, 2);
				}
				summary.HQDescription = ((positiveLeads.Count == 0) ? "0" : positiveLeads.Count.ToString()) + " " + Texts.LabelPositiveLeads + "   \n";
				summary.HQDescription += positiveLeadsText.ToString();
			}
			switch (hqHandler.Summary)
			{
			case HQHandler.RMS_SUMMARY.INDEX_NOT_AVAILABLE_INSUFFICIENT_SIGNAL_QUALITY:
				summary.HQResult = Texts.SummaryECGInsufficientSignal;
				break;
			case HQHandler.RMS_SUMMARY.INDEX_NOT_AVAILABLE_WIDE_QRS_DURATION:
				summary.HQResult = Texts.HyperQSummaryNotAvailableWideQRS;
				break;
			case HQHandler.RMS_SUMMARY.INDEX_AVAILABLE_NEGATIVE:
				summary.HQResult = Texts.HyperQSummaryNeg;
				break;
			case HQHandler.RMS_SUMMARY.INDEX_AVAILABLE_POSITIVE:
				summary.HQResult = Texts.HyperQSummaryPos;
				break;
			default:
				summary.HQResult = Texts.SummaryECGInsufficient;
				break;
			}
			if (qrsDuration > BSPAppSettings.HQ_MaxQRSROI)
			{
				summary.HQResult = Texts.HyperQSummaryNotAvailableWideQRS;
			}
			// The per-lead list the visualization file needs: the GUI builds it
			// while painting the 12 HQ graphs (status 1 == positive, amount ==
			// the relative ICMI shown on the graph label).
			for (int leadIndex = 0; leadIndex < BSPAppSettings.NUM_LEADS; leadIndex++)
			{
				if (hqHandler.GetStatusICMI(leadIndex) == 1)
				{
					summary.PositiveLeads.Add(new Lead(BSPAppSettings.LEAD_NAMES[leadIndex].Trim(), hqHandler.GetRelICMI(leadIndex)));
				}
			}
			return summary;
		}

		private string GetHyperQResult()
		{
			if (HQResult == Texts.HyperQSummaryNeg)
			{
				return Texts.VisualizationHQResultNormal;
			}
			if (HQResult == Texts.HyperQSummaryPos)
			{
				return Texts.VisualizationHQResultSignificant;
			}
			return Texts.VisualizationHQResultNotAvailable;
		}

		// Port of HyperQWin.CreateVisualizationFile: writes <name>_vis.xml next
		// to the input metadata file. Returns the file written, or "".
		public string WriteVisualizationFile(string inputFilename, string bspFile)
		{
			try
			{
				string visualizationFilename = GetVisualizationFilename(inputFilename);
				if (string.IsNullOrEmpty(visualizationFilename))
				{
					return "";
				}
				if (StoreTests.GetLastAnalysisTime(bspFile, out var lastAnalysisDate))
				{
					inputFilename = inputFilename.Trim();
					StringBuilder xmlBuilder = new StringBuilder();
					xmlBuilder.Append("<HyperQ.BSP.Visualization>");
					xmlBuilder.Append("<source>" + inputFilename + "</source>");
					xmlBuilder.Append("<analysistime>" + string.Format("<date>{0:yyyyMMdd}</date><time>{0:HHmmss}</time>", lastAnalysisDate) + "</analysistime>");
					xmlBuilder.Append("<hyperqresult>" + GetHyperQResult() + "</hyperqresult>");
					xmlBuilder.Append("<suspectedregions>");
					if (IsHyperQPositive)
					{
						SuspectedRegions.Region[] suspectedRegions = SuspectedRegions.GetSuspectedRegions(PositiveLeads.ToArray());
						for (int regionIndex = 0; regionIndex < suspectedRegions.Length; regionIndex++)
						{
							SuspectedRegions.Region region = suspectedRegions[regionIndex];
							xmlBuilder.Append("<suspectedregion>" + region.ToString() + "</suspectedregion>");
						}
					}
					else
					{
						xmlBuilder.Append("<suspectedregion>" + SuspectedRegions.Region.None.ToString() + "</suspectedregion>");
					}
					xmlBuilder.Append("</suspectedregions>");
					xmlBuilder.Append("</HyperQ.BSP.Visualization>");
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.LoadXml(xmlBuilder.ToString());
					xmlDocument.Save(visualizationFilename);
					return visualizationFilename;
				}
				_log.Error("Couldn't find last analysis date in history");
			}
			catch (Exception ex)
			{
				_log.Error("Error creating visualization file: " + ex.Message);
			}
			return "";
		}

		private static string GetVisualizationFilename(string patientfilename)
		{
			if (!string.IsNullOrEmpty(patientfilename))
			{
				// Case-insensitive: acquisition software writes both .xml and
				// .XML, and a plain LastIndexOf(".xml") returns -1 on the latter,
				// which made Substring throw and no _vis.xml get written.
				int extIndex = patientfilename.LastIndexOf(".xml", StringComparison.OrdinalIgnoreCase);
				return ((extIndex < 0) ? patientfilename : patientfilename.Substring(0, extIndex)) + "_vis.xml";
			}
			return "";
		}
	}
}
