using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace dataMasker
{    internal class FileDownloader
    {
        private static FileDownloader instance;

        private FileDownloader()
        {
            // Private constructor to prevent instantiation from outside the class
        }

        public static FileDownloader Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new FileDownloader();
                }
                return instance;
            }
        }

        public async Task DownloadFile(string url, string savePath)
        {
            using (var client = new HttpClient())
            {
                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                var content = response.Content.ReadAsByteArrayAsync().Result;
                File.WriteAllBytes(savePath, content);
            }

            Console.WriteLine("pdf文件下载成功："+ savePath);
        }
    }
}
