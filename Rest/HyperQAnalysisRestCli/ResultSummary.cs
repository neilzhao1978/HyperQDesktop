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
	// Headless port of the GUI member that turns a finished analysis into
	// user-visible text:
	//   HyperQWin.UpdateHQSummary  (HyperQWin.cs:219)  -> HQResult/HQDescription
	// with the WinForms controls it writes into replaced by plain fields.
	// (The <name>_vis.xml port was removed 2026-11-18: nothing reads the file.)
	internal sealed class ResultSummary
	{
		public string HQResult;
		public string HQDescription;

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
			return summary;
		}

	}
}
