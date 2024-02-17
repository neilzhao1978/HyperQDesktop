using System;
using System.IO;
using Ionic.Zip;

namespace dataMasker
{
    public class ZipHelper
    {
        private static ZipHelper instance;
        private static readonly object padlock = new object();

        private ZipHelper() { }

        public static ZipHelper Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new ZipHelper();
                    }
                    return instance;
                }
            }
        }
        public void CreateZipWithPassword(string[] sourceFiles, string destinationZipFile, string password)
        {
            using (ZipFile zip = new ZipFile())
            {
                zip.Password = password;
                foreach (string file in sourceFiles)
                {
                    zip.AddFile(file, "");
                }
                zip.Save(destinationZipFile);
            }
        }
    }
}
