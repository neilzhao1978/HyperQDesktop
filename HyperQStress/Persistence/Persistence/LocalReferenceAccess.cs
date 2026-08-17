using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using log4net;

namespace Persistence
{
	internal class LocalReferenceAccess : ReferenceAccess
	{
		private class InvalidSignatureException : Exception
		{
			public InvalidSignatureException()
			{
			}

			public InvalidSignatureException(string message)
				: base(message)
			{
			}

			public InvalidSignatureException(string message, Exception innerException)
				: base(message, innerException)
			{
			}
		}

		private static readonly ILog _log = LogManager.GetLogger(typeof(LocalReferenceAccess));

		private readonly ReferenceFileNameGenerator _refGen;

		private readonly ByteArrayPool _arrayPool;

		public LocalReferenceAccess(string root, int depth, int maxItemPerDir)
		{
			_refGen = new ReferenceFileNameGenerator(root, depth, maxItemPerDir);
			_arrayPool = new ByteArrayPool();
		}

		public override string SaveItem(string tableName, string columnName, object item, DBField.SaveType saveType, string fileName)
		{
			try
			{
				FileStream fileStream = ((fileName != null) ? File.Create(fileName) : _refGen.GenerateFile(columnName, tableName));
				using (fileStream)
				{
					if (!SaveToFile(fileStream, saveType, item))
					{
						return null;
					}
					return fileStream.Name;
				}
			}
			catch (Exception exception)
			{
				_log.Error("Error in saving into file object tableName:" + tableName + "  columnName: " + columnName, exception);
				return null;
			}
		}

		public unsafe override object LoadItem(string Reference, DBField.SaveType saveType)
		{
			try
			{
				using (FileStream input = File.Open(Reference, FileMode.Open))
				{
					BinaryReader binaryReader = new BinaryReader(input);
					switch (saveType)
					{
					case DBField.SaveType.Int:
					{
						int count4 = (int)binaryReader.BaseStream.Length;
						byte[] buffer4 = _arrayPool.GetArray(count4);
						binaryReader.Read(buffer4, 0, count4);
						DecryptBuffer(ref buffer4, ref count4);
						int[] array4 = new int[count4 / 4];
						fixed (byte* ptr4 = buffer4)
						{
							Marshal.Copy((IntPtr)ptr4, array4, 0, array4.Length);
						}
						_arrayPool.ReleaseArray(buffer4);
						return array4;
					}
					case DBField.SaveType.Float:
					{
						int count2 = (int)binaryReader.BaseStream.Length;
						byte[] buffer2 = _arrayPool.GetArray(count2);
						binaryReader.Read(buffer2, 0, count2);
						DecryptBuffer(ref buffer2, ref count2);
						float[] array2 = new float[count2 / 4];
						fixed (byte* ptr2 = buffer2)
						{
							Marshal.Copy((IntPtr)ptr2, array2, 0, array2.Length);
						}
						_arrayPool.ReleaseArray(buffer2);
						return array2;
					}
					case DBField.SaveType.Double:
					{
						int count3 = (int)binaryReader.BaseStream.Length;
						byte[] buffer3 = _arrayPool.GetArray(count3);
						binaryReader.Read(buffer3, 0, count3);
						DecryptBuffer(ref buffer3, ref count3);
						double[] array3 = new double[count3 / 8];
						fixed (byte* ptr3 = buffer3)
						{
							Marshal.Copy((IntPtr)ptr3, array3, 0, array3.Length);
						}
						_arrayPool.ReleaseArray(buffer3);
						return array3;
					}
					case DBField.SaveType.Short:
					{
						int count = (int)binaryReader.BaseStream.Length;
						byte[] buffer = _arrayPool.GetArray(count);
						binaryReader.Read(buffer, 0, count);
						DecryptBuffer(ref buffer, ref count);
						short[] array = new short[count / 2];
						fixed (byte* ptr = buffer)
						{
							Marshal.Copy((IntPtr)ptr, array, 0, array.Length);
						}
						_arrayPool.ReleaseArray(buffer);
						return array;
					}
					default:
						return null;
					}
				}
			}
			catch (Exception exception)
			{
				_log.Error("Error reading data from file.", exception);
			}
			return null;
		}

		public override bool UpdateItem(object item, string Reference, DBField.SaveType saveType)
		{
			using (FileStream f = File.Open(Reference, FileMode.Create))
			{
				if (!SaveToFile(f, saveType, item))
				{
					return false;
				}
			}
			return true;
		}

		public override bool RemoveReference(string Reference)
		{
			try
			{
				if (Reference != null)
				{
					File.Delete(Reference);
				}
				return true;
			}
			catch (Exception exception)
			{
				_log.Error("Error in delete of " + Reference, exception);
				return false;
			}
		}

		private unsafe bool SaveToFile(Stream f, DBField.SaveType saveType, object p)
		{
			BinaryWriter binaryWriter = new BinaryWriter(f);
			switch (saveType)
			{
			case DBField.SaveType.Short:
			{
				short[] obj4 = (short[])p;
				fixed (short* ptr4 = obj4)
				{
					int num4 = obj4.Length * 2;
					byte[] array4 = _arrayPool.GetArray(num4);
					Marshal.Copy((IntPtr)ptr4, array4, 0, num4);
					binaryWriter.Write(array4, 0, num4);
					_arrayPool.ReleaseArray(array4);
				}
				break;
			}
			case DBField.SaveType.Int:
			{
				int[] obj3 = (int[])p;
				fixed (int* ptr3 = obj3)
				{
					int num3 = obj3.Length * 4;
					byte[] array3 = _arrayPool.GetArray(num3);
					Marshal.Copy((IntPtr)ptr3, array3, 0, num3);
					binaryWriter.Write(array3, 0, num3);
					_arrayPool.ReleaseArray(array3);
				}
				break;
			}
			case DBField.SaveType.Float:
			{
				float[] obj2 = (float[])p;
				fixed (float* ptr2 = obj2)
				{
					int num2 = obj2.Length * 4;
					byte[] array2 = _arrayPool.GetArray(num2);
					Marshal.Copy((IntPtr)ptr2, array2, 0, num2);
					binaryWriter.Write(array2, 0, num2);
					_arrayPool.ReleaseArray(array2);
				}
				break;
			}
			case DBField.SaveType.Double:
			{
				double[] obj = (double[])p;
				fixed (double* ptr = obj)
				{
					int num = obj.Length * 8;
					byte[] array = _arrayPool.GetArray(num);
					Marshal.Copy((IntPtr)ptr, array, 0, num);
					binaryWriter.Write(array, 0, num);
					_arrayPool.ReleaseArray(array);
				}
				break;
			}
			}
			return true;
		}

		[Conditional("ENCRYPT_REFERENCES")]
		private void EncryptBuffer(ref byte[] buffer, ref int count)
		{
			AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
			int num = _signatureOfEncryptedFiles.Length + aesCryptoServiceProvider.BlockSize / 8 + count + aesCryptoServiceProvider.BlockSize / 8 - count % (aesCryptoServiceProvider.BlockSize / 8);
			byte[] array = _arrayPool.GetArray(num);
			try
			{
				aesCryptoServiceProvider.Key = _key;
				using (ICryptoTransform transform = aesCryptoServiceProvider.CreateEncryptor())
				{
					using (MemoryStream memoryStream = new MemoryStream(array))
					{
						using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
						{
							memoryStream.Write(_signatureOfEncryptedFiles, 0, _signatureOfEncryptedFiles.Length);
							memoryStream.Write(aesCryptoServiceProvider.IV, 0, aesCryptoServiceProvider.IV.Length);
							cryptoStream.Write(buffer, 0, count);
						}
					}
				}
				_arrayPool.ReleaseArray(buffer);
				buffer = array;
				count = num;
			}
			catch (Exception exception)
			{
				_arrayPool.ReleaseArray(array);
				_log.Error("Cannot encrypt the contents of a reference file.", exception);
			}
		}

		private void DecryptBuffer(ref byte[] buffer, ref int count)
		{
			byte[] array = _arrayPool.GetArray(count);
			try
			{
				int num;
				using (MemoryStream memoryStream = new MemoryStream(buffer, 0, count))
				{
					for (int i = 0; i < _signatureOfEncryptedFiles.Length; i++)
					{
						if (memoryStream.ReadByte() != _signatureOfEncryptedFiles[i])
						{
							throw new InvalidSignatureException();
						}
					}
					AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
					byte[] iV = aesCryptoServiceProvider.IV;
					memoryStream.Read(iV, 0, iV.Length);
					aesCryptoServiceProvider.Key = _key;
					aesCryptoServiceProvider.IV = iV;
					using (ICryptoTransform transform = aesCryptoServiceProvider.CreateDecryptor())
					{
						using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Read))
						{
							num = cryptoStream.Read(array, 0, count);
						}
					}
				}
				_arrayPool.ReleaseArray(buffer);
				buffer = array;
				count = num;
			}
			catch (InvalidSignatureException)
			{
				_arrayPool.ReleaseArray(array);
			}
			catch (Exception exception)
			{
				_arrayPool.ReleaseArray(array);
				_log.Error("Cannot decrypt the contents of a reference file.", exception);
			}
		}
	}
}
