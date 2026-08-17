using System;

namespace License
{
	public class LicenseTypes
	{
		public static short Enterprise = 0;

		public static short NoHQ = 1;

		public static short NoResearch = 2;

		public static short NoArrhythmias = 4;

		public static short AddRest = 8;

		public static short NoPDF = 16;

		public static short Time = (short)Math.Pow(2.0, 14.0);
	}
}
