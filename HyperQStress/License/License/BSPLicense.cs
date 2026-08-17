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
			bool result = false;
			if (HaspLicenseWrapper.LicenseMode != LicenseTypes.Time)
			{
				int num = (int)RemainedTestNumber;
				if (num <= NUM_TEST_WARNING)
				{
					if (num <= 25)
					{
						result = true;
					}
					else if (num <= 50)
					{
						if (num == 50 || num == 45 || num == 40 || num == 35 || num == 30)
						{
							result = true;
						}
					}
					else if (num <= NUM_TEST_WARNING)
					{
						int result2 = 0;
						Math.DivRem(num, 10, out result2);
						if (result2 == 0)
						{
							result = true;
						}
					}
				}
			}
			return result;
		}

		public static bool TestPerformed()
		{
			bool result = true;
			if (RemainedTestNumber != UNLIMETED_TEST_COUNT)
			{
				result = HaspLicenseWrapper.DecrementCounter();
			}
			RegistryLicenseWrapper.HaspNumber = HaspLicenseWrapper.HaspNumber();
			RegistryLicenseWrapper.LicenseMode = HaspLicenseWrapper.LicenseMode;
			RegistryLicenseWrapper.TestCounter = HaspLicenseWrapper.TestCounter;
			return result;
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
