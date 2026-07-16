using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using MySql.Data.MySqlClient;
using log4net;

namespace Persistence;

internal class ServerReferenceAccess : ReferenceAccess
{
	private static readonly ILog _log = LogManager.GetLogger(typeof(ServerReferenceAccess));

	private readonly ReferenceFileNameGenerator _refGen;

	protected PersistenceLayer _factory;

	private readonly ByteArrayPool _arrayPool;

	public ServerReferenceAccess(string root, int depth, int maxItemPerDir)
	{
		_refGen = new ReferenceFileNameGenerator(root, depth, maxItemPerDir);
		_factory = PersistenceLayer.GetInstance();
		_arrayPool = new ByteArrayPool();
	}

	public override string SaveItem(string tableName, string columnName, object item, DBField.SaveType saveType, string fileName)
	{
		if (fileName == null)
		{
			fileName = _refGen.FileName(columnName, tableName);
		}
		UpdateItem(item, fileName, saveType);
		return fileName;
	}

	public override object LoadItem(string Reference, DBField.SaveType saveType)
	{
		Reference = Reference.Replace("\\", "\\\\");
		object item = null;
		try
		{
			using MySqlConnection conn = (MySqlConnection)_factory.CreateConnection();
			try
			{
				conn.ConnectionString = _factory.ConnectionString;
				conn.Open();
				MySqlCommand obj = (MySqlCommand)_factory.CreateCommand();
				obj.CommandText = "select file_to_blob(\"" + Reference + "\")";
				obj.Connection = conn;
				MySqlDataReader mySqlDataReader = obj.ExecuteReader();
				if (!mySqlDataReader.HasRows)
				{
					throw new Exception("");
				}
				mySqlDataReader.Read();
				byte[] buffer = (byte[])mySqlDataReader[0];
				DecryptBuffer(ref buffer);
				item = GetDataItem(buffer, saveType);
			}
			finally
			{
				conn.Close();
			}
		}
		catch (Exception e)
		{
			_log.Error("Error reading data from file " + Reference, e);
		}
		return item;
	}

	public override bool UpdateItem(object item, string Reference, DBField.SaveType saveType)
	{
		Reference = Reference.Replace("\\", "\\\\");
		int posSep = Reference.LastIndexOf("\\") + 1;
		string path = Reference.Substring(0, posSep);
		try
		{
			using MySqlConnection conn = new MySqlConnection(_factory.ConnectionString);
			conn.ConnectionString = _factory.ConnectionString;
			conn.Open();
			MySqlCommand cmd = new MySqlCommand();
			cmd.Connection = conn;
			try
			{
				byte[] data = GetArray(item, saveType);
				if (data != null)
				{
					cmd.CommandText = "select blob_to_file(\"" + path + "\", \"" + Reference + "\", ?Data)";
					cmd.Parameters.Add("?Data", MySqlDbType.Binary).Value = data;
					if ((long)cmd.ExecuteScalar() != data.Length)
					{
						_log.Error("Error in saving into file " + Reference);
					}
				}
			}
			finally
			{
				conn.Close();
			}
		}
		catch (Exception)
		{
			_log.Error("Error in saving into file " + Reference);
			return false;
		}
		return true;
	}

	public override bool RemoveReference(string Reference)
	{
		Reference = Reference.Replace("\\", "\\\\");
		try
		{
			using IDbConnection conn = _factory.CreateConnection();
			try
			{
				conn.ConnectionString = _factory.ConnectionString;
				conn.Open();
				IDbCommand dbCommand = _factory.CreateCommand();
				dbCommand.CommandText = "select remove_file(\"" + Reference + "\")";
				dbCommand.Connection = conn;
				dbCommand.ExecuteNonQuery();
			}
			finally
			{
				conn.Close();
			}
		}
		catch (Exception e)
		{
			_log.Error("Error removing file " + Reference, e);
			return false;
		}
		return true;
	}

	private unsafe byte[] GetArray(object p, DBField.SaveType saveType)
	{
		byte[] arrayData = null;
		switch (saveType)
		{
		case DBField.SaveType.Short:
		{
			short[] obj4 = (short[])p;
			int size = obj4.Length * 2;
			arrayData = _arrayPool.GetExactArray(size);
			fixed (short* arr = obj4)
			{
				Marshal.Copy((IntPtr)arr, arrayData, 0, size);
			}
			break;
		}
		case DBField.SaveType.Int:
		{
			int[] obj3 = (int[])p;
			int size = obj3.Length * 4;
			arrayData = _arrayPool.GetExactArray(size);
			fixed (int* arr3 = obj3)
			{
				Marshal.Copy((IntPtr)arr3, arrayData, 0, size);
			}
			break;
		}
		case DBField.SaveType.Float:
		{
			float[] obj2 = (float[])p;
			int size = obj2.Length * 4;
			arrayData = _arrayPool.GetExactArray(size);
			fixed (float* arr4 = obj2)
			{
				Marshal.Copy((IntPtr)arr4, arrayData, 0, size);
			}
			break;
		}
		case DBField.SaveType.Double:
		{
			double[] obj = (double[])p;
			int size = obj.Length * 8;
			arrayData = _arrayPool.GetExactArray(size);
			fixed (double* arr2 = obj)
			{
				Marshal.Copy((IntPtr)arr2, arrayData, 0, size);
			}
			break;
		}
		}
		return arrayData;
	}

	private unsafe static object GetDataItem(byte[] array, DBField.SaveType saveType)
	{
		switch (saveType)
		{
		case DBField.SaveType.Short:
		{
			short[] outArrayS = new short[array.Length / 2];
			fixed (byte* parray = array)
			{
				Marshal.Copy((IntPtr)parray, outArrayS, 0, outArrayS.Length);
			}
			return outArrayS;
		}
		case DBField.SaveType.Int:
		{
			int[] outArrayI = new int[array.Length / 4];
			fixed (byte* parray3 = array)
			{
				Marshal.Copy((IntPtr)parray3, outArrayI, 0, outArrayI.Length);
			}
			return outArrayI;
		}
		case DBField.SaveType.Float:
		{
			float[] outArrayF = new float[array.Length / 4];
			fixed (byte* parray4 = array)
			{
				Marshal.Copy((IntPtr)parray4, outArrayF, 0, outArrayF.Length);
			}
			return outArrayF;
		}
		case DBField.SaveType.Double:
		{
			double[] outArrayD = new double[array.Length / 8];
			fixed (byte* parray2 = array)
			{
				Marshal.Copy((IntPtr)parray2, outArrayD, 0, outArrayD.Length);
			}
			return outArrayD;
		}
		default:
			return null;
		}
	}

	[Conditional("ENCRYPT_REFERENCES")]
	private void EncryptBuffer(ref byte[] buffer)
	{
		AesCryptoServiceProvider cipher = new AesCryptoServiceProvider();
		int lengthOfCiphertext = _signatureOfEncryptedFiles.Length + cipher.BlockSize / 8 + buffer.Length + cipher.BlockSize / 8 - buffer.Length % (cipher.BlockSize / 8);
		byte[] ciphertext = _arrayPool.GetExactArray(lengthOfCiphertext);
		try
		{
			cipher.Key = _key;
			using (ICryptoTransform encryptor = cipher.CreateEncryptor())
			{
				using MemoryStream ciphertextStream = new MemoryStream(ciphertext);
				using CryptoStream cryptoStream = new CryptoStream(ciphertextStream, encryptor, CryptoStreamMode.Write);
				ciphertextStream.Write(_signatureOfEncryptedFiles, 0, _signatureOfEncryptedFiles.Length);
				ciphertextStream.Write(cipher.IV, 0, cipher.IV.Length);
				cryptoStream.Write(buffer, 0, buffer.Length);
			}
			_arrayPool.ReleaseArray(buffer);
			buffer = ciphertext;
		}
		catch (Exception e)
		{
			_arrayPool.ReleaseArray(ciphertext);
			_log.Error("Cannot encrypt the contents of a reference file.", e);
		}
	}

	private void DecryptBuffer(ref byte[] buffer)
	{
		try
		{
			byte[] cleartext;
			using (MemoryStream ciphertextStream = new MemoryStream(buffer))
			{
				for (int i = 0; i < _signatureOfEncryptedFiles.Length; i++)
				{
					if (ciphertextStream.ReadByte() != _signatureOfEncryptedFiles[i])
					{
						return;
					}
				}
				AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
				byte[] iv = aesCryptoServiceProvider.IV;
				ciphertextStream.Read(iv, 0, iv.Length);
				aesCryptoServiceProvider.Key = _key;
				aesCryptoServiceProvider.IV = iv;
				using ICryptoTransform decryptor = aesCryptoServiceProvider.CreateDecryptor();
				using CryptoStream cryptoStream = new CryptoStream(ciphertextStream, decryptor, CryptoStreamMode.Read);
				cleartext = new byte[buffer.Length];
				int count = cryptoStream.Read(cleartext, 0, buffer.Length);
				Array.Resize(ref cleartext, count);
			}
			buffer = cleartext;
		}
		catch (Exception e)
		{
			_log.Error("Cannot decrypt the contents of a reference file.", e);
		}
	}
}
