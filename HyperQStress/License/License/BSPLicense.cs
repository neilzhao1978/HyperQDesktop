using System;

namespace License
{
	public class BSPLicense
	{
		public static long UNLIMETED_TEST_COUNT = 1000000L;
		public static int NUM_TEST_WARNING = 100;
		private static bool _haspConnected = false;
		public static long RemainedTestNumber => HaspLicenseWrapper.TestCounter;
		public static short LicenseMode => HaspLicenseWrapper.LicenseMode;

		public static bool IsSoftHaspConnected()
		{
			return true;
		}

		public static bool IsHaspConnected()
		{
			_haspConnected = HaspLicenseWrapper.IsHaspConnected();
			return _haspConnected;
		}

		public static bool LowTestRemained()
		{
			bool lowRemained = false;
			if (HaspLicenseWrapper.LicenseMode != LicenseTypes.Time)
			{
				int remaining = (int)RemainedTestNumber;
				if (remaining <= NUM_TEST_WARNING)
				{
					if (remaining <= 25)
					{
						lowRemained = true;
					}
					else if (remaining <= 50)
					{
						if (remaining == 50 || remaining == 45 || remaining == 40 || remaining == 35 || remaining == 30)
						{
							lowRemained = true;
						}
					}
					else if (remaining <= NUM_TEST_WARNING)
					{
						int remainder = 0;
						Math.DivRem(remaining, 10, out remainder);
						if (remainder == 0)
						{
							lowRemained = true;
						}
					}
				}
			}
			return lowRemained;
		}

		public static bool TestPerformed()
		{
			bool success = true;
			if (RemainedTestNumber != UNLIMETED_TEST_COUNT)
			{
				success = HaspLicenseWrapper.DecrementCounter();
			}
			RegistryLicenseWrapper.HaspNumber = HaspLicenseWrapper.HaspNumber();
			RegistryLicenseWrapper.LicenseMode = HaspLicenseWrapper.LicenseMode;
			RegistryLicenseWrapper.TestCounter = HaspLicenseWrapper.TestCounter;
			return success;
		}

		public static bool CanDoTest()
		{
			if (HaspLicenseWrapper.LicenseMode == LicenseTypes.Time)
			{
				return DateTime.Compare(ExpirationDate(), HaspLicenseWrapper.CurrentDateTime()) > 0;
			}
			return RemainedTestNumber > 0;
		}

		public static DateTime ExpirationDate()
		{
			if (HaspLicenseWrapper.LicenseMode == LicenseTypes.Time)
			{
				return HaspLicenseWrapper.ExpirationDate();
			}
			return new DateTime(3000, 12, 30);
		}

		public static bool CanWriteLicenseFlag()
		{
			return RemainedTestNumber > 0;
		}

		public static bool CanOpenTest(bool payed)
		{
			if (HaspLicenseWrapper.LicenseMode == LicenseTypes.Time)
			{
				return true;
			}
			return payed;
		}

		public static bool DisplayHQ()
		{
			if ((HaspLicenseWrapper.LicenseMode & LicenseTypes.NoHQ) == 0)
			{
				return true;
			}
			return false;
		}

		public static bool DisplayArrhythmias()
		{
			if ((HaspLicenseWrapper.LicenseMode & LicenseTypes.NoArrhythmias) == 0)
			{
				return true;
			}
			return false;
		}

		public static bool DisplayResearch()
		{
			if ((HaspLicenseWrapper.LicenseMode & LicenseTypes.NoResearch) == 0)
			{
				return true;
			}
			return false;
		}

		public static bool DisplayRest()
		{
			if ((HaspLicenseWrapper.LicenseMode & LicenseTypes.AddRest) != 0)
			{
				return true;
			}
			return false;
		}

		public static bool DisplayPDF()
		{
			if ((HaspLicenseWrapper.LicenseMode & LicenseTypes.NoPDF) == 0)
			{
				return true;
			}
			return false;
		}

		public static bool CanSaveData()
		{
			return _haspConnected;
		}

		public static bool CanSeeRawGraph()
		{
			return _haspConnected;
		}

		public static bool CanSeeSTGraph()
		{
			return _haspConnected;
		}

		public static bool LicenseFlag()
		{
			return true;
		}

		public static bool DemoFlag()
		{
			return false;
		}

		public static bool ViewOnlyFlag()
		{
			return false;
		}
	}
}
