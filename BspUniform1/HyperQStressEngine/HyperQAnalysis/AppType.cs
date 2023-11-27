namespace HyperQAnalysis
{
    using BSPResources;
    using System;
    using System.Windows.Forms;

     class AppType
    {
        public static ApplicationType CurrentAppType;

        public static bool CanSwitchLanguage
        {
            get
            {
                return (CurrentAppType != ApplicationType.HyperQCQ);
            }
        }

        public static bool DisplayLogoSubtitle
        {
            get
            {
                return (CurrentAppType == ApplicationType.HyperQCQ);
            }
        }

        public static bool AllowPowerLineSelection
        {
            get
            {
                return (CurrentAppType != ApplicationType.HyperQCQ);
            }
        }

        public static bool LoginRequired
        {
            get
            {
                return (CurrentAppType == ApplicationType.HyperQCQ);
            }
        }

        public static string ProductVersion
        {
            get
            {
                switch (CurrentAppType)
                {
                    case ApplicationType.HyperBio:
                        return Texts.ProductVersionHyperBio;

                    case ApplicationType.HyperQCQ:
                        return Texts.ProductVersionHyperQCQ;
                }
                return Texts.ProductVersion;
            }
        }

        public enum ApplicationType
        {
            HyperQ,
            HyperBio,
            HyperQCQ
        }
    }
}

