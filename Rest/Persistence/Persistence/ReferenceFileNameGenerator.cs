using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Persistence;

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
		string[] dir = _currDirString.Substring(1).Split('\\');
		_currentDir = new List<int>(dir.Length);
		for (int j = 0; j < dir.Length; j++)
		{
			_currentDir.Add(Convert.ToInt32(dir[j]));
		}
		_rootDir = rootDir;
		_depth = depth;
		for (int i = _currentDir.Count; i < depth; i++)
		{
			_currentDir.Add(0);
		}
		_maxDirItemCount = maxItemPerDir;
		string currDir = GenerateDirName(rootDir, _currentDir);
		if (!Directory.Exists(currDir))
		{
			Directory.CreateDirectory(currDir);
		}
		_currentDirItemCount = Directory.GetFiles(currDir).Length;
	}

	public string FileName(string columnName, string tableName)
	{
		Guid guid = Guid.NewGuid();
		if (_currentDirItemCount >= _maxDirItemCount)
		{
			bool dirChangeDone = false;
			int pos = _depth;
			while (pos > 0 && !dirChangeDone)
			{
				if (_currentDir[pos - 1] + 1 < _maxDirItemCount)
				{
					_currentDir[pos - 1]++;
					for (int i = pos; i < _depth; i++)
					{
						_currentDir[i] = 0;
					}
					_currentDirItemCount = 0;
					dirChangeDone = true;
					_currDirString = CurrentDir;
				}
				pos--;
			}
		}
		string dir = GenerateDirName(_rootDir, _currentDir);
		if (!Directory.Exists(dir))
		{
			Directory.CreateDirectory(dir);
		}
		string result = dir + "\\" + tableName + "_" + columnName + "_" + guid.ToString() + ".dat";
		_currentDirItemCount++;
		return result;
	}

	public FileStream GenerateFile(string columnName, string tableName)
	{
		return File.Create(FileName(columnName, tableName));
	}

	private string GenerateDirName(string root, List<int> currDir)
	{
		StringBuilder dirName = new StringBuilder();
		dirName.Append(root);
		for (int i = 0; i < currDir.Count; i++)
		{
			dirName.AppendFormat("\\{0}", currDir[i]);
		}
		return dirName.ToString();
	}

	private string GenerateDirName(List<int> currDir)
	{
		StringBuilder dirName = new StringBuilder();
		for (int i = 0; i < currDir.Count; i++)
		{
			dirName.AppendFormat("\\{0}", currDir[i]);
		}
		return dirName.ToString();
	}

	private string GetCurrDir(string rootDir)
	{
		string baseDir = rootDir + "\\0";
		DirectoryInfo directoryInfo = new DirectoryInfo(baseDir);
		if (!directoryInfo.Exists)
		{
			Directory.CreateDirectory(baseDir);
		}
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		string dirName = baseDir;
		while (directories.Length != 0)
		{
			DirectoryInfo latest = directories[0];
			for (int i = 0; i < directories.Length; i++)
			{
				if (latest.CreationTime < directories[i].CreationTime)
				{
					latest = directories[i];
				}
			}
			dirName = latest.FullName;
			directories = new DirectoryInfo(dirName).GetDirectories();
		}
		return dirName.Substring(rootDir.Length);
	}
}
