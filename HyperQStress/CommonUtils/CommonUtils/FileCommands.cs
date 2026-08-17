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
			FileInfo[] result = null;
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			if (directoryInfo.Exists)
			{
				if (postfix == null)
				{
					postfix = "*";
				}
				result = directoryInfo.GetFiles(postfix);
			}
			return result;
		}

		public static FileInfo[] GetFilesInDir(string path, string postfix, string ignoreExtension)
		{
			FileInfo[] result = null;
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			if (directoryInfo.Exists)
			{
				if (postfix == null)
				{
					postfix = "*";
				}
				result = directoryInfo.GetFiles(postfix);
				List<FileInfo> list = new List<FileInfo>();
				FileInfo[] array = result;
				foreach (FileInfo fileInfo in array)
				{
					if (!fileInfo.FullName.EndsWith(ignoreExtension))
					{
						list.Add(fileInfo);
					}
				}
				return list.ToArray();
			}
			return result;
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
			string[] array = File.ReadAllLines(filename);
			array[lineIndex] = newLine;
			File.WriteAllLines(filename, array);
		}
	}
}
