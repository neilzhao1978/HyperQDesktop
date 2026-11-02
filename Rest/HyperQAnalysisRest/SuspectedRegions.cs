using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace HyperQAnalysisRest
{
	internal class SuspectedRegions
	{
		public enum Region
		{
			None,
			Anterior,
			Anterolateral,
			Anteroseptal,
			Inferior,
			Inferolateral,
			Lateral,
			Posterior,
			Posterolateral
		}

		public static Region[] GetSuspectedRegions(Lead[] positiveLeads)
		{
			Hashtable regionCounts = new Hashtable();
			Hashtable coverageScores = new Hashtable();
			Hashtable amountSums = new Hashtable();
			List<Region> bestRegions = new List<Region>();
			foreach (Lead lead in positiveLeads)
			{
				foreach (Region region in Enum.GetValues(typeof(Region)))
				{
					if (GetLeads(region).Contains(lead.Name))
					{
						if (coverageScores[region] == null)
						{
							coverageScores[region] = 0f;
						}
						if (amountSums[region] == null)
						{
							amountSums[region] = 0f;
						}
						if (regionCounts[region] == null)
						{
							regionCounts[region] = 0;
						}
						regionCounts[region] = (int)regionCounts[region] + 1;
						coverageScores[region] = (float)coverageScores[region] + 1f / (float)GetLeads(region).Length;
						amountSums[region] = (float)amountSums[region] + lead.Amount;
					}
				}
			}
			foreach (Region region in regionCounts.Keys)
			{
				if (bestRegions.Count > 0 && !bestRegions.Contains(region))
				{
					if ((int)regionCounts[region] > (int)regionCounts[bestRegions[0]])
					{
						bestRegions.Clear();
						bestRegions.Add(region);
					}
					else
					{
						if ((int)regionCounts[region] != (int)regionCounts[bestRegions[0]])
						{
							continue;
						}
						if ((float)coverageScores[region] > (float)coverageScores[bestRegions[0]])
						{
							bestRegions.Clear();
							bestRegions.Add(region);
						}
						else if ((float)coverageScores[region] == (float)coverageScores[bestRegions[0]])
						{
							if ((float)amountSums[region] > (float)amountSums[bestRegions[0]])
							{
								bestRegions.Clear();
								bestRegions.Add(region);
							}
							else if ((float)amountSums[region] == (float)amountSums[bestRegions[0]])
							{
								bestRegions.Add(region);
							}
						}
					}
				}
				else if (bestRegions.Count == 0)
				{
					bestRegions.Add(region);
				}
			}
			return bestRegions.ToArray();
		}

		public static string[] GetLeads(Region region)
		{
			switch (region)
			{
			case Region.Anterior:
				return new string[8] { "V1", "V2", "V3", "V4", "V5", "V6", "I", "aVL" };
			case Region.Anteroseptal:
				return new string[3] { "V1", "V2", "V3" };
			case Region.Inferior:
				return new string[3] { "II", "III", "aVF" };
			case Region.Lateral:
				return new string[3] { "V4", "V5", "V6" };
			default:
				return new string[0];
			}
		}
	}
}
