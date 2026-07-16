using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using log4net;

namespace Persistence;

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
			FileStream f = ((fileName != null) ? File.Create(fileName) : _refGen.GenerateFile(columnName, tableName));
			using (f)
			{
				if (!SaveToFile(f, saveType, item))
				{
					return null;
				}
				return f.Name;
			}
		}
		catch (Exception e)
		{
			_log.Error("Error in saving into file object tableName:" + tableName + "  columnName: " + columnName, e);
			return null;
		}
	}

	public unsafe override object LoadItem(string Reference, DBField.SaveType saveType)
	{
		try
		{
			using FileStream f = File.Open(Reference, FileMode.Open);
			BinaryReader reader = new BinaryReader(f);
			switch (saveType)
			{
			case DBField.SaveType.Int:
			{
				int numbytes4 = (int)reader.BaseStream.Length;
				byte[] arr4 = _arrayPool.GetArray(numbytes4);
				reader.Read(arr4, 0, numbytes4);
				DecryptBuffer(ref arr4, ref numbytes4);
				int[] outArray3 = new int[numbytes4 / 4];
				fixed (byte* arrb3 = arr4)
				{
					Marshal.Copy((IntPtr)arrb3, outArray3, 0, outArray3.Length);
				}
				_arrayPool.ReleaseArray(arr4);
				return outArray3;
			}
			case DBField.SaveType.Float:
			{
				int numbytes2 = (int)reader.BaseStream.Length;
				byte[] arr3 = _arrayPool.GetArray(numbytes2);
				reader.Read(arr3, 0, numbytes2);
				DecryptBuffer(ref arr3, ref numbytes2);
				float[] outArray4 = new float[numbytes2 / 4];
				fixed (byte* arrb4 = arr3)
				{
					Marshal.Copy((IntPtr)arrb4, outArray4, 0, outArray4.Length);
				}
				_arrayPool.ReleaseArray(arr3);
				return outArray4;
			}
			case DBField.SaveType.Double:
			{
				int numbytes3 = (int)reader.BaseStream.Length;
				byte[] arr2 = _arrayPool.GetArray(numbytes3);
				reader.Read(arr2, 0, numbytes3);
				DecryptBuffer(ref arr2, ref numbytes3);
				double[] outArray2 = new double[numbytes3 / 8];
				fixed (byte* arrb2 = arr2)
				{
					Marshal.Copy((IntPtr)arrb2, outArray2, 0, outArray2.Length);
				}
				_arrayPool.ReleaseArray(arr2);
				return outArray2;
			}
			case DBField.SaveType.Short:
			{
				int numbytes = (int)reader.BaseStream.Length;
				byte[] arr = _arrayPool.GetArray(numbytes);
				reader.Read(arr, 0, numbytes);
				DecryptBuffer(ref arr, ref numbytes);
				short[] outArray = new short[numbytes / 2];
				fixed (byte* arrb = arr)
				{
					Marshal.Copy((IntPtr)arrb, outArray, 0, outArray.Length);
				}
				_arrayPool.ReleaseArray(arr);
				return outArray;
			}
			default:
				return null;
			}
		}
		catch (Exception e)
		{
			_log.Error("Error reading data from file.", e);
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
		catch (Exception ex)
		{
			_log.Error("Error in delete of " + Reference, ex);
			return false;
		}
	}

	private unsafe bool SaveToFile(Stream f, DBField.SaveType saveType, object p)
	{
		BinaryWriter writer = new BinaryWriter(f);
		switch (saveType)
		{
		case DBField.SaveType.Short:
		{
			short[] obj4 = (short[])p;
			fixed (short* arr = obj4)
			{
				int numbytes = obj4.Length * 2;
				byte[] arrb = _arrayPool.GetArray(numbytes);
				Marshal.Copy((IntPtr)arr, arrb, 0, numbytes);
				writer.Write(arrb, 0, numbytes);
				_arrayPool.ReleaseArray(arrb);
			}
			break;
		}
		case DBField.SaveType.Int:
		{
			int[] obj3 = (int[])p;
			fixed (int* arr3 = obj3)
			{
				int numbytes3 = obj3.Length * 4;
				byte[] arrb3 = _arrayPool.GetArray(numbytes3);
				Marshal.Copy((IntPtr)arr3, arrb3, 0, numbytes3);
				writer.Write(arrb3, 0, numbytes3);
				_arrayPool.ReleaseArray(arrb3);
			}
			break;
		}
		case DBField.SaveType.Float:
		{
			float[] obj2 = (float[])p;
			fixed (float* arr4 = obj2)
			{
				int numbytes4 = obj2.Length * 4;
				byte[] arrb4 = _arrayPool.GetArray(numbytes4);
				Marshal.Copy((IntPtr)arr4, arrb4, 0, numbytes4);
				writer.Write(arrb4, 0, numbytes4);
				_arrayPool.ReleaseArray(arrb4);
			}
			break;
		}
		case DBField.SaveType.Double:
		{
			double[] obj = (double[])p;
			fixed (double* arr2 = obj)
			{
				int numbytes2 = obj.Length * 8;
				byte[] arrb2 = _arrayPool.GetArray(numbytes2);
				Marshal.Copy((IntPtr)arr2, arrb2, 0, numbytes2);
				writer.Write(arrb2, 0, numbytes2);
				_arrayPool.ReleaseArray(arrb2);
			}
			break;
		}
		}
		return true;
	}

	[Conditional("ENCRYPT_REFERENCES")]
	private void EncryptBuffer(ref byte[] buffer, ref int count)
	{
		AesCryptoServiceProvider cipher = new AesCryptoServiceProvider();
		int lengthOfCiphertext = _signatureOfEncryptedFiles.Length + cipher.BlockSize / 8 + count + cipher.BlockSize / 8 - count % (cipher.BlockSize / 8);
		byte[] ciphertext = _arrayPool.GetArray(lengthOfCiphertext);
		try
		{
			cipher.Key = _key;
			using (ICryptoTransform encryptor = cipher.CreateEncryptor())
			{
				using MemoryStream ciphertextStream = new MemoryStream(ciphertext);
				using CryptoStream cryptoStream = new CryptoStream(ciphertextStream, encryptor, CryptoStreamMode.Write);
				ciphertextStream.Write(_signatureOfEncryptedFiles, 0, _signatureOfEncryptedFiles.Length);
				ciphertextStream.Write(cipher.IV, 0, cipher.IV.Length);
				cryptoStream.Write(buffer, 0, count);
			}
			_arrayPool.ReleaseArray(buffer);
			buffer = ciphertext;
			count = lengthOfCiphertext;
		}
		catch (Exception e)
		{
			_arrayPool.ReleaseArray(ciphertext);
			_log.Error("Cannot encrypt the contents of a reference file.", e);
		}
	}

	private void DecryptBuffer(ref byte[] buffer, ref int count)
	{
		byte[] cleartext = _arrayPool.GetArray(count);
		try
		{
			int newCount;
			using (MemoryStream ciphertextStream = new MemoryStream(buffer, 0, count))
			{
				for (int i = 0; i < _signatureOfEncryptedFiles.Length; i++)
				{
					if (ciphertextStream.ReadByte() != _signatureOfEncryptedFiles[i])
					{
						throw new InvalidSignatureException();
					}
				}
				AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
				byte[] iv = aesCryptoServiceProvider.IV;
				ciphertextStream.Read(iv, 0, iv.Length);
				aesCryptoServiceProvider.Key = _key;
				aesCryptoServiceProvider.IV = iv;
				using ICryptoTransform decryptor = aesCryptoServiceProvider.CreateDecryptor();
				using CryptoStream cryptoStream = new CryptoStream(ciphertextStream, decryptor, CryptoStreamMode.Read);
				newCount = cryptoStream.Read(cleartext, 0, count);
			}
			_arrayPool.ReleaseArray(buffer);
			buffer = cleartext;
			count = newCount;
		}
		catch (InvalidSignatureException)
		{
			_arrayPool.ReleaseArray(cleartext);
		}
		catch (Exception e)
		{
			_arrayPool.ReleaseArray(cleartext);
			_log.Error("Cannot decrypt the contents of a reference file.", e);
		}
	}
}
