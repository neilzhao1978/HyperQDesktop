using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Management;
using System.Text;
using System.IO.Compression;
using dataMasker;
using System.Threading.Tasks;
using System.Configuration;
using System.Linq;
using Newtonsoft.Json;

namespace DataMasker
{
    static class Program
    {
        private const string DEFAULT_SE1515_DATA_PATH = "D:\\SE-1515\\DATA\\";
        private const string TOKEN_PREFIX = "Token_Client_";
        private const string TOKEN_FOR_DEFAULT = "123@Cwj";
        private const string TOKEN_KEY = "Token";

        private const string CONFIG_VAR_PATH_KEY = "SE1515DataPath";
        private const string NEED_ENCRYPTION = "NeedEncryption";
        private const string UPLOAD_URL_PREFIX = "https://hyperq.xyz:8443/web/api/ExamService/uploadRawFromOther/?token=";
        private const string UPLOAD_URL_PREFIX_REST = "https://hyperq.xyz:8443/web/api/ExamService/uploadFile/";
        private const int STRESS_FILE_SIZE = 30 * 1024 * 1024;
        private static System.Configuration.Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

        private static string encrypedName = "";

        [STAThread]
        static async private Task Main(string[] args)
        {
            try
            {
                var fdaStressFileName = "";
                var fdaRestFileName = "";
                if (args.Length == 0)
                {
                    //fdaStressFileName = "C:\\Users\\12590\\Desktop\\dat\\009余镇源-20231206-154646.XML";
                    Console.WriteLine("请在要发送的Stress文件上(XML格式)，右击鼠标，在弹出菜单选择“发送到”=>“HyperQ数据中心”");
                    return;
                }

               fdaStressFileName = args[0];
                
                Console.WriteLine("即将发送文件：" + fdaStressFileName);
                
                // test if the file exists  and is an XML file and size is bigger than 20*1024*1024
                if (!File.Exists(fdaStressFileName) || Path.GetExtension(fdaStressFileName).ToLower() != ".xml" || new FileInfo(fdaStressFileName).Length < STRESS_FILE_SIZE)
                {
                    Console.WriteLine("文件不存在或者不是XML文件或者文件大小小于30M，可能点击了错误的文件。");
                    if (new FileInfo(fdaStressFileName).Length < STRESS_FILE_SIZE)
                    {
                        Console.WriteLine("数据小于30M，将搜索当前路径下的同名Stress文件...");
                        var pureFileName = new FileInfo(fdaStressFileName).Name;
                        string patientName = pureFileName.Substring(0, pureFileName.IndexOf("-"));
                        List<string> files = Directory.GetFiles(Path.GetDirectoryName(fdaStressFileName), patientName + "*").Where(p => p.ToLower().EndsWith("xml")).ToList<string>();
                        if(files.Count<=1)
                        {
                            Console.WriteLine("未找到同名Stress文件，退出...");
                            return;
                        }
                        foreach(string a in files)
                        {
                            FileInfo fileInfo = new FileInfo(a);
                            if (fileInfo.Length > STRESS_FILE_SIZE)
                            {
                                fdaStressFileName = a;
                                Console.WriteLine("找到同名Stress文件：" + a);
                                break;
                            }
                        }
                    }

                }

                fdaRestFileName = SearchFdaRestFileName(fdaStressFileName);
                if (fdaRestFileName == "")
                {
                    Console.WriteLine("错误！没有找到Rest文件。请进行静息检查并导出成FDAXML文件。");
                    return;
                }

                var dataPath = GetSe1515DataPath();
                var token = GetToken();

                var respond = await EncrypteAndSendFiles(fdaStressFileName, token);

                if (!respond.Success)
                {
                    Console.WriteLine("文件上传失败。");
                    throw new Exception("文件上传失败。");
                }

                Console.WriteLine("Stress文件上传成功。");
                var pdfStressFileName = Path.ChangeExtension(fdaStressFileName, ".pdf");
                int stressUrlPlaceInResonse = 0;
                FileDownloader.Instance.DownloadFile(respond.Data[stressUrlPlaceInResonse], pdfStressFileName).Wait();
                var userTeleNum = respond.Data[2];


                respond = await EncrypteAndSendFiles(fdaRestFileName, token, isRest : true, examUuid : respond.Data[1]);
                
                if (!respond.Success)
                {
                    Console.WriteLine("Rest 文件上传失败。");
                    throw new Exception("Rest 文件上传失败。");
                }
                Console.WriteLine("Rest 文件上传成功。");
                var pdfRestFileName = Path.ChangeExtension(fdaRestFileName, ".pdf");
                int restUrlPlaceInResonse = 1;
                FileDownloader.Instance.DownloadFile(respond.Data[restUrlPlaceInResonse], pdfRestFileName).Wait();

                Console.WriteLine("等待最终报告产生。关闭此窗口，请手动网页上检查并下载最终报告，后续升级将自动下载。请记住病人虚拟电话号码：" + userTeleNum);
                Console.WriteLine("处理完成。");
            }
            catch (Exception exception3)
            {
                MessageBox.Show(string.Format("{0}\r\nSOURCE: {1}\r\nINNER EXCEPTION: {2}", exception3.Message, exception3.Source, exception3.InnerException));
                // EventLog.WriteLogErrorEntry(string.Format("{0}\r\nSOURCE: {1}\r\nINNER EXCEPTION: {2}", exception3.Message, exception3.Source, exception3.InnerException));
            }
            finally
            {
                Console.WriteLine("按回车键退出...");
                Console.ReadLine();
            }

            string GetSe1515DataPath()
            {
                bool hasSE1515DataPath = cfg.AppSettings.Settings[CONFIG_VAR_PATH_KEY] != null;
                if (!hasSE1515DataPath)
                {
                    cfg.AppSettings.Settings.Add(CONFIG_VAR_PATH_KEY, DEFAULT_SE1515_DATA_PATH);
                    cfg.Save();
                }

                bool needEncrptionExists = cfg.AppSettings.Settings[NEED_ENCRYPTION] != null;
                if (!needEncrptionExists)
                {
                    cfg.AppSettings.Settings.Add(NEED_ENCRYPTION, "true");
                    cfg.Save();
                }
                return cfg.AppSettings.Settings[CONFIG_VAR_PATH_KEY].Value;
            }

            string GetToken()
            {
                bool hasToken = cfg.AppSettings.Settings[TOKEN_KEY] != null;
                if (!hasToken)
                {
                    Console.WriteLine("没有设置令牌，请联系系统管理员。本次使用默认令牌。");
                    cfg.AppSettings.Settings.Add(TOKEN_KEY, TOKEN_FOR_DEFAULT);
                    cfg.Save();
                }
                return cfg.AppSettings.Settings[TOKEN_KEY].Value;
            }

            string ReadTimeFromXml(ref List<string> list)
            {
                string pattern = "<low value=\\\"(.*)\\\"/>"; // 正则表达式模式
                Regex regex = new Regex(pattern, RegexOptions.IgnoreCase); // 创建正则表达式对象
                
                foreach (var line in list)
                {
                    Match match = Regex.Match(line, pattern);
                    if (match.Success)
                    {
                        string time = match.Groups[1].Value;
                        return time;
                    }
                }
                return "";
            }
        }

        private static async Task<ResponseData> EncrypteAndSendFiles(string fdaFileName, string token, bool isRest = false,string examUuid = "")
        {
            var listStress = ReadXmlFileIntoListByLine(fdaFileName);
            ReplaceNameInList(ref listStress);
            var newFdaStressFileName = writeListToFile(fdaFileName, ref listStress);

            string se1515DatFile = "";
            string se1515XmlFile = "";
            SearchSe1515DatFile(fdaFileName, out se1515DatFile, out se1515XmlFile);
            if (se1515XmlFile == "")
            {
                throw new Exception("错误！没有发现SE1515文件，上传终止。");
            }
            // copy se1515DatFile and se1515XmlFile to fdaFileName directory
            string destinationNewSe1515DatFile = Path.Combine(Path.GetDirectoryName(fdaFileName), Path.GetFileName(se1515DatFile));
            File.Copy(se1515DatFile, destinationNewSe1515DatFile,overwrite:true);


            string destinationNewSe1515XmlFile = Path.Combine(Path.GetDirectoryName(fdaFileName), Path.GetFileName(se1515XmlFile));
            File.Copy(se1515XmlFile, destinationNewSe1515XmlFile, overwrite: true);

            var listSe1515XmlFile = ReadXmlFileIntoListByLine(destinationNewSe1515XmlFile);
            ReplaceNameInList(ref listSe1515XmlFile);
            var newSe1515XmlFilename = writeListToFile(destinationNewSe1515XmlFile, ref listSe1515XmlFile,false);

            var zipFile = zip(newFdaStressFileName, destinationNewSe1515DatFile, destinationNewSe1515XmlFile);

            File.Delete(newFdaStressFileName);
            File.Delete(newSe1515XmlFilename);
            File.Delete(destinationNewSe1515XmlFile);
            File.Delete(destinationNewSe1515DatFile);
            string response = "";
            if (examUuid == "")
            {
                response = await FileUploader.GetInstance().SetUrl(UPLOAD_URL_PREFIX + TOKEN_PREFIX + token).UploadFile(zipFile);
            }else
            {
                response = await FileUploader.GetInstance().SetUrl(UPLOAD_URL_PREFIX_REST + examUuid + "/zip/true").UploadFile(zipFile);
            }
            
            ResponseData responseData = JsonConvert.DeserializeObject<ResponseData>(response);
            if (!responseData.Success )
            {
                File.Delete(zipFile);
                throw new Exception("错误！返回错误，上传操作终止。");
            }
            File.Delete(zipFile);
            return responseData;
        }

        private static string SearchFdaRestFileName(string fdaStressFile)
        {
            var pureFileName = Path.GetFileNameWithoutExtension(fdaStressFile);
            var directory = Path.GetDirectoryName(fdaStressFile);
            string pattern = @"^(.*)-\d{8}";

            MatchCollection matches = Regex.Matches(pureFileName, pattern);

            var nameAndDate = "";
            foreach (Match match in matches)
            {
                nameAndDate = match.Value;
                break;
            }

            string[] files = Directory.GetFiles(directory)
                          .Where(file => Path.GetFileName(file).Contains(nameAndDate))
                          .Where(file => new FileInfo(file).Length < 20*1024*1024)
                          .Where(file => Path.GetExtension(file).ToLower() == ".xml")
                          .ToArray();
            if(files.Length > 1)
            {
                Console.WriteLine("发现当日同名病人，请移出其中一个的数据，或联系系统管理员。");
                return "";
            }

            if (files.Length == 0)
            {
                Console.WriteLine("没有发现此病人相关的Rest文件，请完成此病人Rest检查，并手动上传到数据中心。");
                return "";
            }
            return files[0];
        }

        private static void SearchSe1515DatFile(string fdaFileName, out string se1515DatFile, out string se1515XmlFile)
        {
            var innerPart = getInnerPartOfFdaFileName(fdaFileName);
            if (innerPart == "")
            {
                throw new Exception("导出的XML文件名不符合约定，请检查或联系系统管理员。");
            }

            string dateString = innerPart.Substring(0, 8);
            var folderPath = Path.Combine(DEFAULT_SE1515_DATA_PATH, dateString.Substring(0, 4) + "\\", dateString.Substring(4, 2) + "\\", dateString.Substring(6, 2) + "\\");
            se1515DatFile = SearchFile(folderPath, innerPart, "dat");
            se1515XmlFile = SearchFile(folderPath, innerPart, "xml");
            return;

            string getInnerPartOfFdaFileName(string subfdaFileName)
            {
                string input = subfdaFileName;
                string pattern = @"\d{8}-\d{6}";

                MatchCollection matches = Regex.Matches(input, pattern);

                foreach (Match match in matches)
                {
                    return match.Value;
                }
                return "";
            }

            string SearchFile(string folderPath1, string innerPart1,string suffix)
            {
                if (Directory.Exists(folderPath1))
                {
                    string[] files = Directory.GetFiles(folderPath1);

                    foreach (string file in files)
                    {
                        var fileName = Path.GetFileName(file);
                        var extension = Path.GetExtension(file);
                        innerPart1 = innerPart1.Replace("-", "_");
                        if(fileName.StartsWith(innerPart1) && extension.EndsWith(suffix))
                        {
                            return file;
                        }
                    }
                    Console.WriteLine("找不到文件。文件路径：" + folderPath1 + "文件时间戳：" + innerPart1+ "文件类型：" + suffix);
                    return "";
                }
                else
                {
                    Console.WriteLine("文件夹不存在，请检查Se1515的数据文件夹，或者联系系统管理员。文件夹路径：" + folderPath1);
                    return "";
                }
            }

        }

        // create a function to read xml file
        static public List<string> ReadXmlFileIntoListByLine(string filePath)
        {
            //test if the file exists
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("文件不存在：", filePath);
            }

            List<string> lines = new List<string>(1024 * 10);
            try
            {
                using (StreamReader sr = new StreamReader(filePath))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        lines.Add(line);
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("文件读取失败。");
                MessageBox.Show(string.Format("{0}\r\nSOURCE: {1}\r\nINNER EXCEPTION: {2}", e.Message, e.Source, e.InnerException));
            }
            return lines;
        }

        static string getCpuSerialNumber()
        {
            // 创建一个 ManagementObjectSearcher 对象，用于执行 WMI 查询
            ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor");

            // 执行查询
            ManagementObjectCollection managementObjects = searcher.Get();

            // 遍历查询结果
            foreach (ManagementObject obj in managementObjects)
            {
                // 获取 CPU 序列号
                string cpuSerial = obj["ProcessorId"].ToString();
                return cpuSerial;
            }
            return "";
        }
        static string Encrypt(string input, string pass)
        {
            string plainText = input;
            using (Aes aes = Aes.Create())
            {
                // 设置加密密钥和初始化向量
                aes.Key = Encoding.UTF8.GetBytes(pass);
                aes.IV = Encoding.UTF8.GetBytes("1234567890ABCDEF");

                // 创建加密器
                ICryptoTransform encryptor = aes.CreateEncryptor();

                // 加密
                byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                byte[] encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

                // 将加密后的数据转换为Base64字符串
                string encryptedText = Convert.ToBase64String(encryptedBytes);
                return encryptedText;
            }
        }

        static string Decrypt(string input, string pass)
        {
            using (Aes aes = Aes.Create())
            {
                // 设置解密密钥和初始化向量
                aes.Key = Encoding.UTF8.GetBytes(pass);
                aes.IV = Encoding.UTF8.GetBytes("1234567890ABCDEF");

                // 创建解密器
                ICryptoTransform decryptor = aes.CreateDecryptor();

                // 解密
                byte[] encryptedBytes = Convert.FromBase64String(input);
                byte[] plainBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);

                // 将解密后的数据转换为字符串
                string plainText = Encoding.UTF8.GetString(plainBytes);
                return plainText;
            }
        }
        static public void ReplaceNameInList(ref List<string> linesOfFile)
        {
            bool needEncrption = Convert.ToBoolean(cfg.AppSettings.Settings[NEED_ENCRYPTION].Value);
            if (!needEncrption)
            {
                encrypedName = "";
                return;
            }

            // create a regular expression for <name> * </name>

            string pattern = @"<name>(.*)</name>"; // 正则表达式模式
            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase); // 创建正则表达式对象

            for (int i = 0; i < linesOfFile.Count; i++)
            {
                var line = linesOfFile[i].ToLower().Trim();

                Match match = Regex.Match(line, pattern);

                if (match.Success)
                {
                    // get the part of the string that matches the pattern
                    string middlePart = match.Groups[1].Value;
                    if (middlePart.Length > 16)
                    {
                        MessageBox.Show("病人名字超长，请检查是否反复操作。");
                        throw new Exception("病人名字超长，请检查是否反复操作。");
                    }
                    var pass = getCpuSerialNumber();
                    var encrpyted = Encrypt(middlePart, pass);
                    encrypedName = encrpyted;
                    //var plain = Decrypt(encrpyted, pass);

                    // encrypt the middle part 
                    //string encryptedMiddlePart = Encrypt(middlePart);
                    linesOfFile[i] = regex.Replace(line, "<name>" + encrpyted + "</name>");
                    break;
                }
            }
            encrypedName = "";
        }
        
        static public string writeListToFile(string filePath,ref List<string> linesOfFile, bool newFile = true)
        {
            try
            {
                var fileName = Path.GetFileNameWithoutExtension(filePath);
                var encrpytedFileName = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var extension = Path.GetExtension(filePath);

                var newFileName = Path.GetDirectoryName(filePath)+"\\" + encrpytedFileName + extension;
                var targetFileName = filePath;
                if(newFile)
                {
                    targetFileName = newFileName;
                }

                using (StreamWriter sr = new StreamWriter(targetFileName, false))
                {
                    linesOfFile.ForEach(sr.WriteLine);
                    return targetFileName;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("文件读取失败。");
                return "";
            }
        }

        static private string zip(string sourceFdaFileName, string se1515DatFileName, string se1515XmlFileName)
        {
            //remove extension from the file name
            string zipFileName = sourceFdaFileName.Substring(0, sourceFdaFileName.LastIndexOf('.')) + ".zip";

            // 创建压缩文件
            using (FileStream sourceFdaStream = new FileStream(sourceFdaFileName, FileMode.Open),
                 se1515DatStream = new FileStream(se1515DatFileName, FileMode.Open),
                 se1515XmlStream = new FileStream(se1515XmlFileName, FileMode.Open)
                )
            {
                using (FileStream targetStream = File.Create(zipFileName))
                {
                    using (ZipArchive archive = new ZipArchive(targetStream, ZipArchiveMode.Update))
                    {
                        ZipArchiveEntry entryFda = archive.CreateEntry(Path.GetFileName(sourceFdaFileName));
                        ZipArchiveEntry entryDat = archive.CreateEntry(Path.GetFileName(se1515DatFileName));
                        ZipArchiveEntry entryXml = archive.CreateEntry(Path.GetFileName(se1515XmlFileName));
                        using (Stream entryFdaStream = entryFda.Open(),
                            entryDatStream = entryDat.Open(),
                            entryXmlStream = entryXml.Open())
                        {
                            sourceFdaStream.CopyTo(entryFdaStream);
                            se1515DatStream.CopyTo(entryDatStream);
                            se1515XmlStream.CopyTo(entryXmlStream);
                        }
                    }
                }
            }
            return zipFileName;
        }
    }
}
