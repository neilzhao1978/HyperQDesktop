using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Management;
using System.Text;
using System.IO.Compression;

namespace DataMasker
{
    static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            try
            {
                if (args.Length == 0)
                {
                    var file = @"C:\Users\12590\Desktop\dat\1.xml";
                    MessageBox.Show(file);

                    var list = ReadXmlFileIntoListByLine(file);
                    ReplaceNameInList(ref list);
                    writeListToFile(file, ref list);
                    zip(file);
                    MessageBox.Show("finished");
                }
                else
                {
                    MessageBox.Show("nono");
                }
            }
            catch (Exception exception3)
            {
                MessageBox.Show(string.Format("{0}\r\nSOURCE: {1}\r\nINNER EXCEPTION: {2}", exception3.Message, exception3.Source, exception3.InnerException));
                // EventLog.WriteLogErrorEntry(string.Format("{0}\r\nSOURCE: {1}\r\nINNER EXCEPTION: {2}", exception3.Message, exception3.Source, exception3.InnerException));
            }
        }

        // create a function to read xml file
        static public List<string> ReadXmlFileIntoListByLine(string filePath)
        {
            //test if the file exists
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("File not found", filePath);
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
                MessageBox.Show("The file could not be read:");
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
            // create a regular expression for <name> * </name>

            string pattern = @"<name>(.*)</name>"; // 正则表达式模式
            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase); // 创建正则表达式对象

            for (int i = 0; i < linesOfFile.Count; i++)
            {
                var line = linesOfFile[i];

                Match match = Regex.Match(line, pattern);

                if (match.Success)
                {
                    // get the part of the string that matches the pattern
                    string middlePart = match.Groups[1].Value;
                    var pass = getCpuSerialNumber();
                    var encrpyted = Encrypt(middlePart, pass);
                    //var plain = Decrypt(encrpyted, pass);

                    // encrypt the middle part 
                    //string encryptedMiddlePart = Encrypt(middlePart);
                    linesOfFile[i] = regex.Replace(line, "<name>" + encrpyted + "</name>");
                    break;
                }
            }
        }
        
        static public void writeListToFile(string filePath,ref List<string> linesOfFile)
        {
            try
            {
                using (StreamWriter sr = new StreamWriter(filePath))
                {
                    linesOfFile.ForEach(sr.WriteLine);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("The file could not be read:");
            }
        }

        static private string zip(string sourceFileName)
        {
            //remove extension from the file name
            string zipFileName = sourceFileName.Substring(0, sourceFileName.LastIndexOf('.')) + ".zip";

            // 创建压缩文件
            using (FileStream sourceStream = new FileStream(sourceFileName, FileMode.Open))
            {
                using (FileStream targetStream = File.Create(zipFileName))
                {
                    using (ZipArchive archive = new ZipArchive(targetStream, ZipArchiveMode.Update))
                    {
                        ZipArchiveEntry entry = archive.CreateEntry(Path.GetFileName(sourceFileName));
                        using (Stream entryStream = entry.Open())
                        {
                            sourceStream.CopyTo(entryStream);
                        }
                    }
                }
            }
            return zipFileName;
        }
    }
}
