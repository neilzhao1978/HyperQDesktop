using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CommonUtils
{
	public class FileCommands
	{
		public static string AppendPath(string path1, string path2)
		{
			return Path.Combine(path1, path2);
		}

		public static FileInfo[] GetFilesInDir(string path, string postfix)
		{
			FileInfo[] files = null;
			DirectoryInfo directory = new DirectoryInfo(path);
			if (directory.Exists)
			{
				if (postfix == null)
				{
					postfix = "*";
				}
				files = directory.GetFiles(postfix);
			}
			return files;
		}

		public static FileInfo[] GetFilesInDir(string path, string postfix, string ignoreExtension)
		{
			FileInfo[] files = null;
			DirectoryInfo directory = new DirectoryInfo(path);
			if (directory.Exists)
			{
				if (postfix == null)
				{
					postfix = "*";
				}
				files = directory.GetFiles(postfix);
				List<FileInfo> filteredFiles = new List<FileInfo>();
				FileInfo[] allFiles = files;
				foreach (FileInfo file in allFiles)
				{
					if (!file.FullName.EndsWith(ignoreExtension))
					{
						filteredFiles.Add(file);
					}
				}
				return filteredFiles.ToArray();
			}
			return files;
		}

		private static void DeleteFile(FileInfo file)
		{
			if (file.Exists)
			{
				file.Delete();
			}
		}

		public static void DeleteStudy(string path, string name)
		{
			FileInfo[] filesInDir = GetFilesInDir(path, name + ".*");
			for (int i = 0; i < filesInDir.Length; i++)
			{
				DeleteFile(filesInDir[i]);
			}
		}

		public static void AppendTextToFile(string filename, string text)
		{
			File.AppendAllText(filename, text);
		}

		public static string GetLine(string filename, int lineIndex)
		{
			return File.ReadLines(filename).Skip(lineIndex).Take(1)
				.First();
		}

		public static void ReplaceLine(string filename, int lineIndex, string newLine)
		{
			string[] lines = File.ReadAllLines(filename);
			lines[lineIndex] = newLine;
			File.WriteAllLines(filename, lines);
		}
	}
}
