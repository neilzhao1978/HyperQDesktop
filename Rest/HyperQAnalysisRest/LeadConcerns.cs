using System;
using System.Collections.Generic;
using System.Linq;
using BSPResources;
using HyperQAnalysisRest.Settings;
using Persistence.DataObj;

namespace HyperQAnalysisRest
{
	// The leads the print form lists as 一级关注, 二级关注 and 噪声导联, for the main window's
	// 检查结果 line as well. The print form (RestMedicalAnalysisForm) asks the same rules here,
	// so the two never disagree.
	//   一级关注  HFMI (the lead's RAZ, rounded to 2 places) >= LeadThreshold.Primary
	//             (HQ_RAZThreshold, or the age curve with HQ_AGE_THRESHOLD on, the default)
	//   二级关注  HQ_Borderline <= HFMI < LeadThreshold.Primary
	//   噪声导联  the engine gave the lead no noise value (NaN)
	public static class LeadConcerns
	{
		public static string PrimaryCaption => ResourceManager.GetValue("PrimaryConcern", "一级关注");

		public static string SecondaryCaption => ResourceManager.GetValue("SecondaryConcern", "二级关注");

		public static string NoisyCaption => ResourceManager.GetValue("NoisyLeadsCaption", "噪声导联");

		public static string None => ResourceManager.GetValue("NoneValue", "无");

		public static bool IsPrimary(float hfmi)
		{
			return hfmi >= LeadThreshold.Primary;
		}

		public static bool IsSecondary(float hfmi)
		{
			return hfmi >= BSPAppSettings.HQ_Borderline && hfmi < LeadThreshold.Primary;
		}

		public static List<string> PrimaryLeads()
		{
			return LeadsWhere(IsPrimary);
		}

		public static List<string> SecondaryLeads()
		{
			return LeadsWhere(IsSecondary);
		}

		public static List<string> NoisyLeads()
		{
			List<string> leads = new List<string>();
			float[] noise = DataManager.GetInstance().HQHandler?.RestHQData?.ICMINoiseData;
			if (noise == null || noise.Length < LeadResultHandler.NUM_LEADS)
			{
				return leads;
			}
			for (int i = 0; i < LeadResultHandler.NUM_LEADS; i++)
			{
				if (float.IsNaN(noise[i]))
				{
					leads.Add(LeadResultHandler.LEAD_NAMES[i]);
				}
			}
			return leads;
		}

		// "一级关注：V2, V3    二级关注：无    噪声导联：aVR", or empty without lead results.
		public static string Summary()
		{
			if (LeadResults().Count == 0)
			{
				return string.Empty;
			}
			return string.Join("    ", new string[3]
			{
				Part(PrimaryCaption, PrimaryLeads()),
				Part(SecondaryCaption, SecondaryLeads()),
				Part(NoisyCaption, NoisyLeads())
			});
		}

		private static string Part(string caption, List<string> leads)
		{
			return caption + "：" + ((leads.Count == 0) ? None : string.Join(", ", leads));
		}

		// In lead order, with the canonical names (aVR, not AVR).
		private static List<string> LeadsWhere(Func<float, bool> rule)
		{
			Dictionary<string, float> hfmi = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
			foreach (LeadResult leadResult in LeadResults())
			{
				if (leadResult != null && !string.IsNullOrWhiteSpace(leadResult.Name) && !hfmi.ContainsKey(leadResult.Name.Trim()))
				{
					hfmi[leadResult.Name.Trim()] = leadResult.RAZ;
				}
			}
			return LeadResultHandler.LEAD_NAMES.Where((string lead) => hfmi.TryGetValue(lead, out float value) && rule(value)).ToList();
		}

		private static List<LeadResult> LeadResults()
		{
			return DataManager.GetInstance().LeadResults?.GetLeadResultObj() ?? new List<LeadResult>();
		}
	}
}
