

using System.Security.Cryptography;
using LinkDotNet.NUniqueHardwareID;

namespace LicenseServer
{
    internal class Util
    {
        public string getMachineCode()
        {
            var hardwareIdGenerator = new UniqueHardwareId();
            return hardwareIdGenerator.CalculateHardwareId(SHA256.Create());
        }
        public string getAssemblyPath()
        {
            string modulePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            modulePath = modulePath.Substring(0, modulePath.LastIndexOf('\\'));
            return modulePath;
        }

        /// <summary>
        /// ///////////////////////////////create singleton
        /// </summary>
        private static Util instance = null;
        private static object obj = new object();

        private Util() {}

        public static Util Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (obj)
                    {
                        if (instance == null)
                        {
                            instance = new Util();
                        }
                    }
                }
                return instance;
            }
        }
    }
}
