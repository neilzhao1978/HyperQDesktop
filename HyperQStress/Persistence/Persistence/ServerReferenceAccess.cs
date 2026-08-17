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
			object loadedItem = null;
			try
			{
				using (MySqlConnection connection = (MySqlConnection)_factory.CreateConnection())
				{
					try
					{
						connection.ConnectionString = _factory.ConnectionString;
						connection.Open();
						MySqlCommand command = (MySqlCommand)_factory.CreateCommand();
						command.CommandText = "select file_to_blob(\"" + Reference + "\")";
						command.Connection = connection;
						MySqlDataReader reader = command.ExecuteReader();
						if (!reader.HasRows)
						{
							throw new Exception("");
						}
						reader.Read();
						byte[] buffer = (byte[])reader[0];
						DecryptBuffer(ref buffer);
						loadedItem = GetDataItem(buffer, saveType);
					}
					finally
					{
						connection.Close();
					}
				}
			}
			catch (Exception exception)
			{
				_log.Error("Error reading data from file " + Reference, exception);
			}
			return loadedItem;
		}

		public override bool UpdateItem(object item, string Reference, DBField.SaveType saveType)
		{
			Reference = Reference.Replace("\\", "\\\\");
			int length = Reference.LastIndexOf("\\") + 1;
			string dirPath = Reference.Substring(0, length);
			try
			{
				using (MySqlConnection connection = new MySqlConnection(_factory.ConnectionString))
				{
					connection.ConnectionString = _factory.ConnectionString;
					connection.Open();
					MySqlCommand command = new MySqlCommand();
					command.Connection = connection;
					try
					{
						byte[] dataBytes = GetArray(item, saveType);
						if (dataBytes != null)
						{
							command.CommandText = "select blob_to_file(\"" + dirPath + "\", \"" + Reference + "\", ?Data)";
							command.Parameters.Add("?Data", MySqlDbType.Binary).Value = dataBytes;
							if ((long)command.ExecuteScalar() != dataBytes.Length)
							{
								_log.Error("Error in saving into file " + Reference);
							}
						}
					}
					finally
					{
						connection.Close();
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
			byte[] resultBuffer = null;
			switch (saveType)
			{
			case DBField.SaveType.Short:
			{
				short[] shortValues = (short[])p;
				int byteCount = shortValues.Length * 2;
				resultBuffer = _arrayPool.GetExactArray(byteCount);
				fixed (short* shortValuesPtr = shortValues)
				{
					Marshal.Copy((IntPtr)shortValuesPtr, resultBuffer, 0, byteCount);
				}
				break;
			}
			case DBField.SaveType.Int:
			{
				int[] intValues = (int[])p;
				int byteCount = intValues.Length * 4;
				resultBuffer = _arrayPool.GetExactArray(byteCount);
				fixed (int* intValuesPtr = intValues)
				{
					Marshal.Copy((IntPtr)intValuesPtr, resultBuffer, 0, byteCount);
				}
				break;
			}
			case DBField.SaveType.Float:
			{
				float[] floatValues = (float[])p;
				int byteCount = floatValues.Length * 4;
				resultBuffer = _arrayPool.GetExactArray(byteCount);
				fixed (float* floatValuesPtr = floatValues)
				{
					Marshal.Copy((IntPtr)floatValuesPtr, resultBuffer, 0, byteCount);
				}
				break;
			}
			case DBField.SaveType.Double:
			{
				double[] doubleValues = (double[])p;
				int byteCount = doubleValues.Length * 8;
				resultBuffer = _arrayPool.GetExactArray(byteCount);
				fixed (double* doubleValuesPtr = doubleValues)
				{
					Marshal.Copy((IntPtr)doubleValuesPtr, resultBuffer, 0, byteCount);
				}
				break;
			}
			}
			return resultBuffer;
		}

		private unsafe static object GetDataItem(byte[] array, DBField.SaveType saveType)
		{
			switch (saveType)
			{
			case DBField.SaveType.Short:
			{
				short[] shortValues = new short[array.Length / 2];
				fixed (byte* shortBytesPtr = array)
				{
					Marshal.Copy((IntPtr)shortBytesPtr, shortValues, 0, shortValues.Length);
				}
				return shortValues;
			}
			case DBField.SaveType.Int:
			{
				int[] intValues = new int[array.Length / 4];
				fixed (byte* intBytesPtr = array)
				{
					Marshal.Copy((IntPtr)intBytesPtr, intValues, 0, intValues.Length);
				}
				return intValues;
			}
			case DBField.SaveType.Float:
			{
				float[] floatValues = new float[array.Length / 4];
				fixed (byte* floatBytesPtr = array)
				{
					Marshal.Copy((IntPtr)floatBytesPtr, floatValues, 0, floatValues.Length);
				}
				return floatValues;
			}
			case DBField.SaveType.Double:
			{
				double[] doubleValues = new double[array.Length / 8];
				fixed (byte* doubleBytesPtr = array)
				{
					Marshal.Copy((IntPtr)doubleBytesPtr, doubleValues, 0, doubleValues.Length);
				}
				return doubleValues;
			}
			default:
				return null;
			}
		}

		[Conditional("ENCRYPT_REFERENCES")]
		private void EncryptBuffer(ref byte[] buffer)
		{
			AesCryptoServiceProvider aes = new AesCryptoServiceProvider();
			int arraySize = _signatureOfEncryptedFiles.Length + aes.BlockSize / 8 + buffer.Length + aes.BlockSize / 8 - buffer.Length % (aes.BlockSize / 8);
			byte[] encryptedBuffer = _arrayPool.GetExactArray(arraySize);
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
							encryptStream.Write(buffer, 0, buffer.Length);
						}
					}
				}
				_arrayPool.ReleaseArray(buffer);
				buffer = encryptedBuffer;
			}
			catch (Exception exception)
			{
				_arrayPool.ReleaseArray(encryptedBuffer);
				_log.Error("Cannot encrypt the contents of a reference file.", exception);
			}
		}

		private void DecryptBuffer(ref byte[] buffer)
		{
			try
			{
				byte[] decryptedBuffer;
				using (MemoryStream inputStream = new MemoryStream(buffer))
				{
					for (int i = 0; i < _signatureOfEncryptedFiles.Length; i++)
					{
						if (inputStream.ReadByte() != _signatureOfEncryptedFiles[i])
						{
							return;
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
							decryptedBuffer = new byte[buffer.Length];
							int newSize = decryptStream.Read(decryptedBuffer, 0, buffer.Length);
							Array.Resize(ref decryptedBuffer, newSize);
						}
					}
				}
				buffer = decryptedBuffer;
			}
			catch (Exception exception)
			{
				_log.Error("Cannot decrypt the contents of a reference file.", exception);
			}
		}
	}
}
