using System.Collections.Generic;
using log4net;

namespace Persistence
{
	internal class ByteArrayPool
	{
		private static readonly ILog _log = LogManager.GetLogger(typeof(ByteArrayPool));
		private List<byte[]> _byteArrayList;
		private List<bool> _usedArrayList;
		private const int DEFAULT_INITIAL_ITEM_SIZE = 2000;
		private const int DEFAULT_POOL_SIZE = 5;

		public ByteArrayPool(int numArrays, int arrInitialSize)
		{
			_byteArrayList = new List<byte[]>();
			_usedArrayList = new List<bool>();
			for (int i = 0; i < numArrays; i++)
			{
				byte[] buffer = new byte[arrInitialSize];
				_byteArrayList.Add(buffer);
				_usedArrayList.Add(item: false);
			}
		}

		public ByteArrayPool(int numArrays)
			: this(numArrays, 2000)
		{
		}

		public ByteArrayPool()
			: this(5, 2000)
		{
		}

		public byte[] GetArray(int arraySize)
		{
			for (int i = 0; i < _byteArrayList.Count; i++)
			{
				if (_usedArrayList[i])
				{
					continue;
				}
				lock (_byteArrayList[i])
				{
					if (!_usedArrayList[i])
					{
						_usedArrayList[i] = true;
						if (_byteArrayList[i].Length < arraySize)
						{
							_byteArrayList[i] = new byte[arraySize * 2];
						}
					}
					return _byteArrayList[i];
				}
			}
			byte[] newArray = new byte[arraySize * 2];
			_usedArrayList.Add(item: true);
			_byteArrayList.Add(newArray);
			return newArray;
		}

		public byte[] GetExactArray(int arraySize)
		{
			for (int i = 0; i < _byteArrayList.Count; i++)
			{
				if (_usedArrayList[i])
				{
					continue;
				}
				lock (_byteArrayList[i])
				{
					if (!_usedArrayList[i] && _byteArrayList[i].Length == arraySize)
					{
						_usedArrayList[i] = true;
						return _byteArrayList[i];
					}
				}
			}
			byte[] newArray = new byte[arraySize];
			_usedArrayList.Add(item: true);
			_byteArrayList.Add(newArray);
			return newArray;
		}

		public void ReleaseArray(byte[] arr)
		{
			for (int i = 0; i < _byteArrayList.Count; i++)
			{
				if (_byteArrayList[i] == arr)
				{
					lock (_byteArrayList[i])
					{
						_usedArrayList[i] = false;
						break;
					}
				}
			}
		}
	}
}
