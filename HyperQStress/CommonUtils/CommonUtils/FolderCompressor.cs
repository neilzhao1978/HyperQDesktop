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
			DateTime startTime = DateTime.Now;
			lock (this)
			{
				_actionCanceled = false;
				_filesCompleted = 0;
				ArrayList fileList = GenerateFileList(inputFolderPath);
				_totalFiles = fileList.Count;
				int folderPathLength = inputFolderPath.Length;
				folderPathLength++;
				ZipOutputStream zipStream = new ZipOutputStream(File.Create(outputPathAndFile));
				if (password != null && password != string.Empty)
				{
					zipStream.Password = password;
				}
				zipStream.SetLevel(4);
				byte[] buffer = new byte[16777216];
				foreach (string filePath in fileList)
				{
					ZipEntry entry = new ZipEntry(filePath.Substring(folderPathLength));
					zipStream.PutNextEntry(entry);
					if (!filePath.EndsWith("/"))
					{
						FileStream inputStream = File.OpenRead(filePath);
						int bytesRead;
						do
						{
							bytesRead = inputStream.Read(buffer, 0, buffer.Length);
							if (bytesRead > 0)
							{
								zipStream.Write(buffer, 0, bytesRead);
							}
						}
						while (bytesRead > 0);
						inputStream.Close();
						_filesCompleted++;
					}
					if (_actionCanceled)
					{
						zipStream.Finish();
						zipStream.Close();
						File.Delete(outputPathAndFile);
						return false;
					}
				}
				zipStream.Finish();
				zipStream.Close();
			}
			DateTime endTime = DateTime.Now;
			startTime.Subtract(endTime);
			return true;
		}

		public bool UnZipFiles(string zipPathAndFile, string outputFolder, string password, bool deleteZipFile)
		{
			lock (this)
			{
				_actionCanceled = false;
				_filesCompleted = 0;
				_totalFiles = GetNumEntries(zipPathAndFile, password);
				ZipInputStream zipStream = new ZipInputStream(File.OpenRead(zipPathAndFile));
				if (password != null && password != string.Empty)
				{
					zipStream.Password = password;
				}
				_ = string.Empty;
				ZipEntry nextEntry;
				while ((nextEntry = zipStream.GetNextEntry()) != null)
				{
					string fileName = Path.GetFileName(nextEntry.Name);
					if (outputFolder != "")
					{
						Directory.CreateDirectory(outputFolder);
					}
					if (fileName != string.Empty && nextEntry.Name.IndexOf(".ini") < 0)
					{
						string outputFilePath = (outputFolder + "\\" + nextEntry.Name).Replace("\\ ", "\\");
						string directoryName = Path.GetDirectoryName(outputFilePath);
						if (!Directory.Exists(directoryName))
						{
							Directory.CreateDirectory(directoryName);
						}
						FileStream outputStream = File.Create(outputFilePath);
						int bytesRead = 2048;
						byte[] buffer = new byte[2048];
						while (true)
						{
							bytesRead = zipStream.Read(buffer, 0, buffer.Length);
							if (bytesRead <= 0)
							{
								break;
							}
							outputStream.Write(buffer, 0, bytesRead);
						}
						outputStream.Close();
					}
					if (_actionCanceled)
					{
						zipStream.Close();
						return false;
					}
					_filesCompleted++;
				}
				zipStream.Close();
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
			ZipInputStream zipStream = new ZipInputStream(File.OpenRead(zipPathAndFile));
			if (password != null && password != string.Empty)
			{
				zipStream.Password = password;
			}
			int entryCount = 0;
			while (zipStream.GetNextEntry() != null)
			{
				entryCount++;
			}
			zipStream.Close();
			return entryCount;
		}

		private ArrayList GenerateFileList(string dir)
		{
			ArrayList fileList = new ArrayList();
			bool isEmpty = true;
			FileInfo[] files = new DirectoryInfo(dir).GetFiles();
			for (int i = 0; i < files.Length; i++)
			{
				string fullName = files[i].FullName;
				fileList.Add(fullName);
				isEmpty = false;
			}
			if (isEmpty && Directory.GetDirectories(dir).Length == 0)
			{
				fileList.Add(dir + "/");
			}
			string[] directories = Directory.GetDirectories(dir);
			foreach (string subDir in directories)
			{
				foreach (object subDirEntry in GenerateFileList(subDir))
				{
					fileList.Add(subDirEntry);
				}
			}
			return fileList;
		}
	}
}
