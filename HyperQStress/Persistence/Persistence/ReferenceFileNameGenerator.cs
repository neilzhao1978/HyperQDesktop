using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Persistence
{
	internal class ReferenceFileNameGenerator
	{
		private string _rootDir;

		private string _currDirString;

		private int _depth;

		private List<int> _currentDir;

		private int _maxDirItemCount;

		private int _currentDirItemCount;

		public string CurrentDir => GenerateDirName(_currentDir);

		public ReferenceFileNameGenerator(string rootDir, int depth, int maxItemPerDir)
		{
			_currDirString = GetCurrDir(rootDir);
			string[] array = _currDirString.Substring(1).Split('\\');
			_currentDir = new List<int>(array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				_currentDir.Add(Convert.ToInt32(array[i]));
			}
			_rootDir = rootDir;
			_depth = depth;
			for (int j = _currentDir.Count; j < depth; j++)
			{
				_currentDir.Add(0);
			}
			_maxDirItemCount = maxItemPerDir;
			string path = GenerateDirName(rootDir, _currentDir);
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			_currentDirItemCount = Directory.GetFiles(path).Length;
		}

		public string FileName(string columnName, string tableName)
		{
			Guid guid = Guid.NewGuid();
			if (_currentDirItemCount >= _maxDirItemCount)
			{
				bool flag = false;
				int num = _depth;
				while (num > 0 && !flag)
				{
					if (_currentDir[num - 1] + 1 < _maxDirItemCount)
					{
						_currentDir[num - 1]++;
						for (int i = num; i < _depth; i++)
						{
							_currentDir[i] = 0;
						}
						_currentDirItemCount = 0;
						flag = true;
						_currDirString = CurrentDir;
					}
					num--;
				}
			}
			string text = GenerateDirName(_rootDir, _currentDir);
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string result = text + "\\" + tableName + "_" + columnName + "_" + guid.ToString() + ".dat";
			_currentDirItemCount++;
			return result;
		}

		public FileStream GenerateFile(string columnName, string tableName)
		{
			return File.Create(FileName(columnName, tableName));
		}

		private string GenerateDirName(string root, List<int> currDir)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(root);
			for (int i = 0; i < currDir.Count; i++)
			{
				stringBuilder.AppendFormat("\\{0}", currDir[i]);
			}
			return stringBuilder.ToString();
		}

		private string GenerateDirName(List<int> currDir)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < currDir.Count; i++)
			{
				stringBuilder.AppendFormat("\\{0}", currDir[i]);
			}
			return stringBuilder.ToString();
		}

		private string GetCurrDir(string rootDir)
		{
			string text = rootDir + "\\0";
			DirectoryInfo directoryInfo = new DirectoryInfo(text);
			if (!directoryInfo.Exists)
			{
				Directory.CreateDirectory(text);
			}
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			string text2 = text;
			while (directories.Length != 0)
			{
				DirectoryInfo directoryInfo2 = directories[0];
				for (int i = 0; i < directories.Length; i++)
				{
					if (directoryInfo2.CreationTime < directories[i].CreationTime)
					{
						directoryInfo2 = directories[i];
					}
				}
				text2 = directoryInfo2.FullName;
				directories = new DirectoryInfo(text2).GetDirectories();
			}
			return text2.Substring(rootDir.Length);
		}
	}
}
