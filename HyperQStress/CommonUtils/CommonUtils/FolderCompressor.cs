using System;
using System.Collections;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;

namespace CommonUtils
{
	public class FolderCompressor
	{
		private bool _actionCanceled;

		private int _totalFiles;

		private int _filesCompleted;

		public int PercentCompleted
		{
			get
			{
				return _filesCompleted * 100 / _totalFiles;
			}
			set
			{
				_filesCompleted = value;
				_totalFiles = 100;
			}
		}

		public int TotalFiles => _totalFiles;

		public int FilesCompleted => _filesCompleted;

		public FolderCompressor()
		{
			_totalFiles = 1;
		}

		public void ResetProgress()
		{
			_filesCompleted = 0;
		}

		public bool ZipFiles(string inputFolderPath, string outputPathAndFile, string password)
		{
			DateTime now = DateTime.Now;
			lock (this)
			{
				_actionCanceled = false;
				_filesCompleted = 0;
				ArrayList arrayList = GenerateFileList(inputFolderPath);
				_totalFiles = arrayList.Count;
				int length = inputFolderPath.Length;
				length++;
				ZipOutputStream zipOutputStream = new ZipOutputStream(File.Create(outputPathAndFile));
				if (password != null && password != string.Empty)
				{
					zipOutputStream.Password = password;
				}
				zipOutputStream.SetLevel(4);
				byte[] array = new byte[16777216];
				foreach (string item in arrayList)
				{
					ZipEntry entry = new ZipEntry(item.Substring(length));
					zipOutputStream.PutNextEntry(entry);
					if (!item.EndsWith("/"))
					{
						FileStream fileStream = File.OpenRead(item);
						int num;
						do
						{
							num = fileStream.Read(array, 0, array.Length);
							if (num > 0)
							{
								zipOutputStream.Write(array, 0, num);
							}
						}
						while (num > 0);
						fileStream.Close();
						_filesCompleted++;
					}
					if (_actionCanceled)
					{
						zipOutputStream.Finish();
						zipOutputStream.Close();
						File.Delete(outputPathAndFile);
						return false;
					}
				}
				zipOutputStream.Finish();
				zipOutputStream.Close();
			}
			DateTime now2 = DateTime.Now;
			now.Subtract(now2);
			return true;
		}

		public bool UnZipFiles(string zipPathAndFile, string outputFolder, string password, bool deleteZipFile)
		{
			lock (this)
			{
				_actionCanceled = false;
				_filesCompleted = 0;
				_totalFiles = GetNumEntries(zipPathAndFile, password);
				ZipInputStream zipInputStream = new ZipInputStream(File.OpenRead(zipPathAndFile));
				if (password != null && password != string.Empty)
				{
					zipInputStream.Password = password;
				}
				_ = string.Empty;
				ZipEntry nextEntry;
				while ((nextEntry = zipInputStream.GetNextEntry()) != null)
				{
					string fileName = Path.GetFileName(nextEntry.Name);
					if (outputFolder != "")
					{
						Directory.CreateDirectory(outputFolder);
					}
					if (fileName != string.Empty && nextEntry.Name.IndexOf(".ini") < 0)
					{
						string path = (outputFolder + "\\" + nextEntry.Name).Replace("\\ ", "\\");
						string directoryName = Path.GetDirectoryName(path);
						if (!Directory.Exists(directoryName))
						{
							Directory.CreateDirectory(directoryName);
						}
						FileStream fileStream = File.Create(path);
						int num = 2048;
						byte[] array = new byte[2048];
						while (true)
						{
							num = zipInputStream.Read(array, 0, array.Length);
							if (num <= 0)
							{
								break;
							}
							fileStream.Write(array, 0, num);
						}
						fileStream.Close();
					}
					if (_actionCanceled)
					{
						zipInputStream.Close();
						return false;
					}
					_filesCompleted++;
				}
				zipInputStream.Close();
				if (deleteZipFile)
				{
					File.Delete(zipPathAndFile);
				}
			}
			return true;
		}

		public void Cancel()
		{
			_actionCanceled = true;
		}

		private int GetNumEntries(string zipPathAndFile, string password)
		{
			ZipInputStream zipInputStream = new ZipInputStream(File.OpenRead(zipPathAndFile));
			if (password != null && password != string.Empty)
			{
				zipInputStream.Password = password;
			}
			int num = 0;
			while (zipInputStream.GetNextEntry() != null)
			{
				num++;
			}
			zipInputStream.Close();
			return num;
		}

		private ArrayList GenerateFileList(string dir)
		{
			ArrayList arrayList = new ArrayList();
			bool flag = true;
			FileInfo[] files = new DirectoryInfo(dir).GetFiles();
			for (int i = 0; i < files.Length; i++)
			{
				string fullName = files[i].FullName;
				arrayList.Add(fullName);
				flag = false;
			}
			if (flag && Directory.GetDirectories(dir).Length == 0)
			{
				arrayList.Add(dir + "/");
			}
			string[] directories = Directory.GetDirectories(dir);
			foreach (string dir2 in directories)
			{
				foreach (object item in GenerateFileList(dir2))
				{
					arrayList.Add(item);
				}
			}
			return arrayList;
		}
	}
}
