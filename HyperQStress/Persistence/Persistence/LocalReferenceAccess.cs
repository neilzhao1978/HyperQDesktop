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
				FileStream referenceStream = ((fileName != null) ? File.Create(fileName) : _refGen.GenerateFile(columnName, tableName));
				using (referenceStream)
				{
					if (!SaveToFile(referenceStream, saveType, item))
					{
						return null;
					}
					return referenceStream.Name;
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
				using (FileStream referenceStream = File.Open(Reference, FileMode.Open))
				{
					BinaryReader referenceReader = new BinaryReader(referenceStream);
					switch (saveType)
					{
					case DBField.SaveType.Int:
					{
						int intByteCount = (int)referenceReader.BaseStream.Length;
						byte[] intBuffer = _arrayPool.GetArray(intByteCount);
						referenceReader.Read(intBuffer, 0, intByteCount);
						DecryptBuffer(ref intBuffer, ref intByteCount);
						int[] intValues = new int[intByteCount / 4];
						fixed (byte* intBufferPtr = intBuffer)
						{
							Marshal.Copy((IntPtr)intBufferPtr, intValues, 0, intValues.Length);
						}
						_arrayPool.ReleaseArray(intBuffer);
						return intValues;
					}
					case DBField.SaveType.Float:
					{
						int floatByteCount = (int)referenceReader.BaseStream.Length;
						byte[] floatBuffer = _arrayPool.GetArray(floatByteCount);
						referenceReader.Read(floatBuffer, 0, floatByteCount);
						DecryptBuffer(ref floatBuffer, ref floatByteCount);
						float[] floatValues = new float[floatByteCount / 4];
						fixed (byte* floatBufferPtr = floatBuffer)
						{
							Marshal.Copy((IntPtr)floatBufferPtr, floatValues, 0, floatValues.Length);
						}
						_arrayPool.ReleaseArray(floatBuffer);
						return floatValues;
					}
					case DBField.SaveType.Double:
					{
						int doubleByteCount = (int)referenceReader.BaseStream.Length;
						byte[] doubleBuffer = _arrayPool.GetArray(doubleByteCount);
						referenceReader.Read(doubleBuffer, 0, doubleByteCount);
						DecryptBuffer(ref doubleBuffer, ref doubleByteCount);
						double[] doubleValues = new double[doubleByteCount / 8];
						fixed (byte* doubleBufferPtr = doubleBuffer)
						{
							Marshal.Copy((IntPtr)doubleBufferPtr, doubleValues, 0, doubleValues.Length);
						}
						_arrayPool.ReleaseArray(doubleBuffer);
						return doubleValues;
					}
					case DBField.SaveType.Short:
					{
						int shortByteCount = (int)referenceReader.BaseStream.Length;
						byte[] shortBuffer = _arrayPool.GetArray(shortByteCount);
						referenceReader.Read(shortBuffer, 0, shortByteCount);
						DecryptBuffer(ref shortBuffer, ref shortByteCount);
						short[] shortValues = new short[shortByteCount / 2];
						fixed (byte* shortBufferPtr = shortBuffer)
						{
							Marshal.Copy((IntPtr)shortBufferPtr, shortValues, 0, shortValues.Length);
						}
						_arrayPool.ReleaseArray(shortBuffer);
						return shortValues;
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
			using (FileStream referenceStream = File.Open(Reference, FileMode.Create))
			{
				if (!SaveToFile(referenceStream, saveType, item))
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
			BinaryWriter referenceWriter = new BinaryWriter(f);
			switch (saveType)
			{
			case DBField.SaveType.Short:
			{
				short[] shortValues = (short[])p;
				fixed (short* shortValuesPtr = shortValues)
				{
					int shortByteCount = shortValues.Length * 2;
					byte[] shortBuffer = _arrayPool.GetArray(shortByteCount);
					Marshal.Copy((IntPtr)shortValuesPtr, shortBuffer, 0, shortByteCount);
					referenceWriter.Write(shortBuffer, 0, shortByteCount);
					_arrayPool.ReleaseArray(shortBuffer);
				}
				break;
			}
			case DBField.SaveType.Int:
			{
				int[] intValues = (int[])p;
				fixed (int* intValuesPtr = intValues)
				{
					int intByteCount = intValues.Length * 4;
					byte[] intBuffer = _arrayPool.GetArray(intByteCount);
					Marshal.Copy((IntPtr)intValuesPtr, intBuffer, 0, intByteCount);
					referenceWriter.Write(intBuffer, 0, intByteCount);
					_arrayPool.ReleaseArray(intBuffer);
				}
				break;
			}
			case DBField.SaveType.Float:
			{
				float[] floatValues = (float[])p;
				fixed (float* floatValuesPtr = floatValues)
				{
					int floatByteCount = floatValues.Length * 4;
					byte[] floatBuffer = _arrayPool.GetArray(floatByteCount);
					Marshal.Copy((IntPtr)floatValuesPtr, floatBuffer, 0, floatByteCount);
					referenceWriter.Write(floatBuffer, 0, floatByteCount);
					_arrayPool.ReleaseArray(floatBuffer);
				}
				break;
			}
			case DBField.SaveType.Double:
			{
				double[] doubleValues = (double[])p;
				fixed (double* doubleValuesPtr = doubleValues)
				{
					int doubleByteCount = doubleValues.Length * 8;
					byte[] doubleBuffer = _arrayPool.GetArray(doubleByteCount);
					Marshal.Copy((IntPtr)doubleValuesPtr, doubleBuffer, 0, doubleByteCount);
					referenceWriter.Write(doubleBuffer, 0, doubleByteCount);
					_arrayPool.ReleaseArray(doubleBuffer);
				}
				break;
			}
			}
			return true;
		}

		[Conditional("ENCRYPT_REFERENCES")]
		private void EncryptBuffer(ref byte[] buffer, ref int count)
		{
			AesCryptoServiceProvider aes = new AesCryptoServiceProvider();
			int encryptedSize = _signatureOfEncryptedFiles.Length + aes.BlockSize / 8 + count + aes.BlockSize / 8 - count % (aes.BlockSize / 8);
			byte[] encryptedBuffer = _arrayPool.GetArray(encryptedSize);
			try
			{
				aes.Key = _key;
				using (ICryptoTransform transform = aes.CreateEncryptor())
				{
					using (MemoryStream outputStream = new MemoryStream(encryptedBuffer))
					{
						using (CryptoStream encryptStream = new CryptoStream(outputStream, transform, CryptoStreamMode.Write))
						{
							outputStream.Write(_signatureOfEncryptedFiles, 0, _signatureOfEncryptedFiles.Length);
							outputStream.Write(aes.IV, 0, aes.IV.Length);
							encryptStream.Write(buffer, 0, count);
						}
					}
				}
				_arrayPool.ReleaseArray(buffer);
				buffer = encryptedBuffer;
				count = encryptedSize;
			}
			catch (Exception exception)
			{
				_arrayPool.ReleaseArray(encryptedBuffer);
				_log.Error("Cannot encrypt the contents of a reference file.", exception);
			}
		}

		private void DecryptBuffer(ref byte[] buffer, ref int count)
		{
			byte[] decryptedBuffer = _arrayPool.GetArray(count);
			try
			{
				int decryptedCount;
				using (MemoryStream inputStream = new MemoryStream(buffer, 0, count))
				{
					for (int i = 0; i < _signatureOfEncryptedFiles.Length; i++)
					{
						if (inputStream.ReadByte() != _signatureOfEncryptedFiles[i])
						{
							throw new InvalidSignatureException();
						}
					}
					AesCryptoServiceProvider aes = new AesCryptoServiceProvider();
					byte[] iv = aes.IV;
					inputStream.Read(iv, 0, iv.Length);
					aes.Key = _key;
					aes.IV = iv;
					using (ICryptoTransform transform = aes.CreateDecryptor())
					{
						using (CryptoStream decryptStream = new CryptoStream(inputStream, transform, CryptoStreamMode.Read))
						{
							decryptedCount = decryptStream.Read(decryptedBuffer, 0, count);
						}
					}
				}
				_arrayPool.ReleaseArray(buffer);
				buffer = decryptedBuffer;
				count = decryptedCount;
			}
			catch (InvalidSignatureException)
			{
				_arrayPool.ReleaseArray(decryptedBuffer);
			}
			catch (Exception exception)
			{
				_arrayPool.ReleaseArray(decryptedBuffer);
				_log.Error("Cannot decrypt the contents of a reference file.", exception);
			}
		}
	}
}
