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
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			Hashtable hashtable3 = new Hashtable();
			List<Region> list = new List<Region>();
			foreach (Lead lead in positiveLeads)
			{
				foreach (Region value in Enum.GetValues(typeof(Region)))
				{
					if (GetLeads(value).Contains(lead.Name))
					{
						if (hashtable2[value] == null)
						{
							hashtable2[value] = 0f;
						}
						if (hashtable3[value] == null)
						{
							hashtable3[value] = 0f;
						}
						if (hashtable[value] == null)
						{
							hashtable[value] = 0;
						}
						hashtable[value] = (int)hashtable[value] + 1;
						hashtable2[value] = (float)hashtable2[value] + 1f / (float)GetLeads(value).Length;
						hashtable3[value] = (float)hashtable3[value] + lead.Amount;
					}
				}
			}
			foreach (Region key in hashtable.Keys)
			{
				if (list.Count > 0 && !list.Contains(key))
				{
					if ((int)hashtable[key] > (int)hashtable[list[0]])
					{
						list.Clear();
						list.Add(key);
					}
					else
					{
						if ((int)hashtable[key] != (int)hashtable[list[0]])
						{
							continue;
						}
						if ((float)hashtable2[key] > (float)hashtable2[list[0]])
						{
							list.Clear();
							list.Add(key);
						}
						else if ((float)hashtable2[key] == (float)hashtable2[list[0]])
						{
							if ((float)hashtable3[key] > (float)hashtable3[list[0]])
							{
								list.Clear();
								list.Add(key);
							}
							else if ((float)hashtable3[key] == (float)hashtable3[list[0]])
							{
								list.Add(key);
							}
						}
					}
				}
				else if (list.Count == 0)
				{
					list.Add(key);
				}
			}
			return list.ToArray();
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
