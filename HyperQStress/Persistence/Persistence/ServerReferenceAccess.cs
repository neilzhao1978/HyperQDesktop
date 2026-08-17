using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using MySql.Data.MySqlClient;
using log4net;

namespace Persistence
{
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
			object result = null;
			try
			{
				using (MySqlConnection mySqlConnection = (MySqlConnection)_factory.CreateConnection())
				{
					try
					{
						mySqlConnection.ConnectionString = _factory.ConnectionString;
						mySqlConnection.Open();
						MySqlCommand obj = (MySqlCommand)_factory.CreateCommand();
						obj.CommandText = "select file_to_blob(\"" + Reference + "\")";
						obj.Connection = mySqlConnection;
						MySqlDataReader mySqlDataReader = obj.ExecuteReader();
						if (!mySqlDataReader.HasRows)
						{
							throw new Exception("");
						}
						mySqlDataReader.Read();
						byte[] buffer = (byte[])mySqlDataReader[0];
						DecryptBuffer(ref buffer);
						result = GetDataItem(buffer, saveType);
					}
					finally
					{
						mySqlConnection.Close();
					}
				}
			}
			catch (Exception exception)
			{
				_log.Error("Error reading data from file " + Reference, exception);
			}
			return result;
		}

		public override bool UpdateItem(object item, string Reference, DBField.SaveType saveType)
		{
			Reference = Reference.Replace("\\", "\\\\");
			int length = Reference.LastIndexOf("\\") + 1;
			string text = Reference.Substring(0, length);
			try
			{
				using (MySqlConnection mySqlConnection = new MySqlConnection(_factory.ConnectionString))
				{
					mySqlConnection.ConnectionString = _factory.ConnectionString;
					mySqlConnection.Open();
					MySqlCommand mySqlCommand = new MySqlCommand();
					mySqlCommand.Connection = mySqlConnection;
					try
					{
						byte[] array = GetArray(item, saveType);
						if (array != null)
						{
							mySqlCommand.CommandText = "select blob_to_file(\"" + text + "\", \"" + Reference + "\", ?Data)";
							mySqlCommand.Parameters.Add("?Data", MySqlDbType.Binary).Value = array;
							if ((long)mySqlCommand.ExecuteScalar() != array.Length)
							{
								_log.Error("Error in saving into file " + Reference);
							}
						}
					}
					finally
					{
						mySqlConnection.Close();
					}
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
				using (IDbConnection dbConnection = _factory.CreateConnection())
				{
					try
					{
						dbConnection.ConnectionString = _factory.ConnectionString;
						dbConnection.Open();
						IDbCommand dbCommand = _factory.CreateCommand();
						dbCommand.CommandText = "select remove_file(\"" + Reference + "\")";
						dbCommand.Connection = dbConnection;
						dbCommand.ExecuteNonQuery();
					}
					finally
					{
						dbConnection.Close();
					}
				}
			}
			catch (Exception exception)
			{
				_log.Error("Error removing file " + Reference, exception);
				return false;
			}
			return true;
		}

		private unsafe byte[] GetArray(object p, DBField.SaveType saveType)
		{
			byte[] array = null;
			switch (saveType)
			{
			case DBField.SaveType.Short:
			{
				short[] obj4 = (short[])p;
				int num = obj4.Length * 2;
				array = _arrayPool.GetExactArray(num);
				fixed (short* ptr4 = obj4)
				{
					Marshal.Copy((IntPtr)ptr4, array, 0, num);
				}
				break;
			}
			case DBField.SaveType.Int:
			{
				int[] obj3 = (int[])p;
				int num = obj3.Length * 4;
				array = _arrayPool.GetExactArray(num);
				fixed (int* ptr3 = obj3)
				{
					Marshal.Copy((IntPtr)ptr3, array, 0, num);
				}
				break;
			}
			case DBField.SaveType.Float:
			{
				float[] obj2 = (float[])p;
				int num = obj2.Length * 4;
				array = _arrayPool.GetExactArray(num);
				fixed (float* ptr2 = obj2)
				{
					Marshal.Copy((IntPtr)ptr2, array, 0, num);
				}
				break;
			}
			case DBField.SaveType.Double:
			{
				double[] obj = (double[])p;
				int num = obj.Length * 8;
				array = _arrayPool.GetExactArray(num);
				fixed (double* ptr = obj)
				{
					Marshal.Copy((IntPtr)ptr, array, 0, num);
				}
				break;
			}
			}
			return array;
		}

		private unsafe static object GetDataItem(byte[] array, DBField.SaveType saveType)
		{
			switch (saveType)
			{
			case DBField.SaveType.Short:
			{
				short[] array5 = new short[array.Length / 2];
				fixed (byte* ptr4 = array)
				{
					Marshal.Copy((IntPtr)ptr4, array5, 0, array5.Length);
				}
				return array5;
			}
			case DBField.SaveType.Int:
			{
				int[] array3 = new int[array.Length / 4];
				fixed (byte* ptr2 = array)
				{
					Marshal.Copy((IntPtr)ptr2, array3, 0, array3.Length);
				}
				return array3;
			}
			case DBField.SaveType.Float:
			{
				float[] array4 = new float[array.Length / 4];
				fixed (byte* ptr3 = array)
				{
					Marshal.Copy((IntPtr)ptr3, array4, 0, array4.Length);
				}
				return array4;
			}
			case DBField.SaveType.Double:
			{
				double[] array2 = new double[array.Length / 8];
				fixed (byte* ptr = array)
				{
					Marshal.Copy((IntPtr)ptr, array2, 0, array2.Length);
				}
				return array2;
			}
			default:
				return null;
			}
		}

		[Conditional("ENCRYPT_REFERENCES")]
		private void EncryptBuffer(ref byte[] buffer)
		{
			AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
			int arraySize = _signatureOfEncryptedFiles.Length + aesCryptoServiceProvider.BlockSize / 8 + buffer.Length + aesCryptoServiceProvider.BlockSize / 8 - buffer.Length % (aesCryptoServiceProvider.BlockSize / 8);
			byte[] exactArray = _arrayPool.GetExactArray(arraySize);
			try
			{
				aesCryptoServiceProvider.Key = _key;
				using (ICryptoTransform transform = aesCryptoServiceProvider.CreateEncryptor())
				{
					using (MemoryStream memoryStream = new MemoryStream(exactArray))
					{
						using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
						{
							memoryStream.Write(_signatureOfEncryptedFiles, 0, _signatureOfEncryptedFiles.Length);
							memoryStream.Write(aesCryptoServiceProvider.IV, 0, aesCryptoServiceProvider.IV.Length);
							cryptoStream.Write(buffer, 0, buffer.Length);
						}
					}
				}
				_arrayPool.ReleaseArray(buffer);
				buffer = exactArray;
			}
			catch (Exception exception)
			{
				_arrayPool.ReleaseArray(exactArray);
				_log.Error("Cannot encrypt the contents of a reference file.", exception);
			}
		}

		private void DecryptBuffer(ref byte[] buffer)
		{
			try
			{
				byte[] array;
				using (MemoryStream memoryStream = new MemoryStream(buffer))
				{
					for (int i = 0; i < _signatureOfEncryptedFiles.Length; i++)
					{
						if (memoryStream.ReadByte() != _signatureOfEncryptedFiles[i])
						{
							return;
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
							array = new byte[buffer.Length];
							int newSize = cryptoStream.Read(array, 0, buffer.Length);
							Array.Resize(ref array, newSize);
						}
					}
				}
				buffer = array;
			}
			catch (Exception exception)
			{
				_log.Error("Cannot decrypt the contents of a reference file.", exception);
			}
		}
	}
}
