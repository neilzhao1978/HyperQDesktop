using System.Collections;
using System.Text;
using BSPResources;
using HyperQAnalysis;
using HyperQAnalysis.Settings;

namespace HyperQAnalysisCli
{
	// Faithful port of the summary-text assembly in HQGUIHandler.UpdateHQSummary
	// (HyperQAnalysis\UI\HQGUIHandler.cs). The GUI-only outputs (label color,
	// positive-leads label text) are dropped; the produced <HQSummary .../>
	// element string must stay byte-compatible with what the GUI appends to the
	// _bsp file via StoreTests.AddHQData.
	internal static class HQSummaryBuilder
	{
		public static string Build(HQHandler hqHandler, out string resultText)
		{
			ArrayList noisyLeads = new ArrayList();
			ArrayList postureChangeLeads = new ArrayList();
			ArrayList positiveLeads = new ArrayList();
			for (int i = 0; i < BSPAppSettings.NUM_LEADS; i++)
			{
				switch (hqHandler.GetRMSStatus(i))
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
			int summaryType = hqHandler.SummaryType;
			resultText = string.Empty;
			StringBuilder descriptionBuilder = new StringBuilder();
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
				break;
			case 3:
			case 4:
				resultText = Texts.HyperQSummaryNotAvailable;
				switch (summaryType)
				{
				case 3:
					descriptionBuilder.Append(Texts.SummaryRestECG);
					descriptionBuilder.Append("   \n");
					break;
				case 4:
					descriptionBuilder.Append(Texts.SummaryRecoveryECG);
					descriptionBuilder.Append("   \n");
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
					break;
				case 1:
					descriptionBuilder.Append(Texts.SummaryQRS);
					descriptionBuilder.Append("   \n");
					break;
				case 2:
					descriptionBuilder.Append(Texts.SummaryHR);
					descriptionBuilder.Append("   \n");
					break;
				case 5:
					descriptionBuilder.Append(Texts.SummaryInvalidTime);
					descriptionBuilder.Append("   \n");
					break;
				case 6:
					descriptionBuilder.Append(Texts.SummaryInvalidTime);
					descriptionBuilder.Append("   \n");
					break;
				case 7:
					descriptionBuilder.Append(Texts.SummaryECGInsufficient);
					descriptionBuilder.Append("   \n");
					break;
				}
				break;
			}
			if (postureChangeLeads.Count >= 4)
			{
				descriptionBuilder.Append(Texts.SummaryPostureChange);
				descriptionBuilder.Append("\n");
			}
			bool hasDescription = descriptionBuilder.ToString().Trim() != "";
			if (noisyLeads.Count > 0 || postureChangeLeads.Count > 0)
			{
				descriptionBuilder.Append(noisyLeads.Count + postureChangeLeads.Count + Texts.NoisyLeads);
			}
			string summary = "<HQSummary title=\"" + resultText + "\"";
			string[] descriptionLines = descriptionBuilder.ToString().Split('\n');
			if (hasDescription && descriptionLines != null && descriptionLines.Length != 0)
			{
				summary = summary + " description=\"" + descriptionLines[0].Trim() + "\"";
			}
			return summary + "/>";
		}
	}
}
