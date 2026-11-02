using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace dataMasker
{
    internal class FileUploader
    {
        private static FileUploader instance;
        private readonly HttpClient client;
        private string serverUrl;

        private FileUploader()
        {
            client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(300);
        }

        public static FileUploader GetInstance()
        {
            if (instance == null)
            {
                instance = new FileUploader();
            }
            return instance;
        }

        public FileUploader SetUrl(string serverUrl)
        {
            this.serverUrl = serverUrl;
            return this;
        }

        public async Task<string> UploadFile(string filePath)
        {
            using (var content = new MultipartFormDataContent())
            {
                using (var fileStream = File.OpenRead(filePath))
                {
                    var fileName = Path.GetFileName(filePath);
                    content.Add(new StreamContent(fileStream), "file", fileName);

                    var response = await client.PostAsync(serverUrl, content);

                    if (response.IsSuccessStatusCode)
                    {
                        var s = await response.Content.ReadAsStringAsync();
                        return s;
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }
    }
}
