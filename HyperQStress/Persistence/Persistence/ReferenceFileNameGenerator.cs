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
			string[] dirParts = _currDirString.Substring(1).Split('\\');
			_currentDir = new List<int>(dirParts.Length);
			for (int i = 0; i < dirParts.Length; i++)
			{
				_currentDir.Add(Convert.ToInt32(dirParts[i]));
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
				bool movedToNextDir = false;
				int level = _depth;
				while (level > 0 && !movedToNextDir)
				{
					if (_currentDir[level - 1] + 1 < _maxDirItemCount)
					{
						_currentDir[level - 1]++;
						for (int i = level; i < _depth; i++)
						{
							_currentDir[i] = 0;
						}
						_currentDirItemCount = 0;
						movedToNextDir = true;
						_currDirString = CurrentDir;
					}
					level--;
				}
			}
			string dirPath = GenerateDirName(_rootDir, _currentDir);
			if (!Directory.Exists(dirPath))
			{
				Directory.CreateDirectory(dirPath);
			}
			string filePath = dirPath + "\\" + tableName + "_" + columnName + "_" + guid.ToString() + ".dat";
			_currentDirItemCount++;
			return filePath;
		}

		public FileStream GenerateFile(string columnName, string tableName)
		{
			return File.Create(FileName(columnName, tableName));
		}

		private string GenerateDirName(string root, List<int> currDir)
		{
			StringBuilder pathBuilder = new StringBuilder();
			pathBuilder.Append(root);
			for (int i = 0; i < currDir.Count; i++)
			{
				pathBuilder.AppendFormat("\\{0}", currDir[i]);
			}
			return pathBuilder.ToString();
		}

		private string GenerateDirName(List<int> currDir)
		{
			StringBuilder pathBuilder = new StringBuilder();
			for (int i = 0; i < currDir.Count; i++)
			{
				pathBuilder.AppendFormat("\\{0}", currDir[i]);
			}
			return pathBuilder.ToString();
		}

		private string GetCurrDir(string rootDir)
		{
			string topDirPath = rootDir + "\\0";
			DirectoryInfo topDirInfo = new DirectoryInfo(topDirPath);
			if (!topDirInfo.Exists)
			{
				Directory.CreateDirectory(topDirPath);
			}
			DirectoryInfo[] directories = topDirInfo.GetDirectories();
			string deepestDirPath = topDirPath;
			while (directories.Length != 0)
			{
				DirectoryInfo newestSubDir = directories[0];
				for (int i = 0; i < directories.Length; i++)
				{
					if (newestSubDir.CreationTime < directories[i].CreationTime)
					{
						newestSubDir = directories[i];
					}
				}
				deepestDirPath = newestSubDir.FullName;
				directories = new DirectoryInfo(deepestDirPath).GetDirectories();
			}
			return deepestDirPath.Substring(rootDir.Length);
		}
	}
}
