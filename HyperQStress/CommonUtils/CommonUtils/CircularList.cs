using System;

namespace CommonUtils
{
	public class CircularList<T>
	{
		protected T[] _items;
		protected int _currPos;
		protected int _lastPos;
		protected bool _loaded;
		private object _lockAdd = new object();

		public int Count
		{
			get
			{
				if (!_loaded)
				{
					return _currPos;
				}
				return _items.Length;
			}
		}

		public int Length => _items.Length;

		public int CurrentPosition
		{
			get
			{
				return _currPos;
			}
			set
			{
				_currPos = value;
			}
		}

		public T this[int index]
		{
			get
			{
				return _items[index % _items.Length];
			}
			set
			{
				RangeCheck(index);
				_items[index] = value;
			}
		}

		public T[] GetData
		{
			get
			{
				T[] data = new T[Count];
				if (!_loaded)
				{
					Array.Copy(_items, data, Count);
				}
				else
				{
					Array.Copy(_items, _currPos, data, 0, _items.Length - _currPos);
					Array.Copy(_items, 0, data, _items.Length - _currPos, _currPos);
				}
				return data;
			}
		}

		public T[] GetLastData
		{
			get
			{
				T[] lastData;
				if (_lastPos > _currPos)
				{
					lastData = new T[_items.Length - _lastPos + _currPos];
					Array.Copy(_items, _lastPos, lastData, 0, _items.Length - _lastPos);
					Array.Copy(_items, 0, lastData, _items.Length - _lastPos, _currPos);
				}
				else
				{
					lastData = new T[_currPos - _lastPos];
					Array.Copy(_items, _lastPos, lastData, 0, _currPos - _lastPos);
				}
				_lastPos = _currPos;
				return lastData;
			}
		}

		public T[] GetBuffer => _items;

		public CircularList(int numItems)
		{
			if (numItems <= 0)
			{
				throw new ArgumentOutOfRangeException("numItems can't be negative or 0.");
			}
			_items = new T[numItems];
			Clear();
		}

		public CircularList<T> Clone()
		{
			if (_items != null)
			{
				CircularList<T> clone = new CircularList<T>(_items.Length);
				Array.Copy(_items, clone._items, clone._items.Length);
				clone._currPos = _currPos;
				clone._lastPos = _lastPos;
				clone._loaded = _loaded;
				return clone;
			}
			return null;
		}

		public bool Copy(ref CircularList<T> copyTo)
		{
			bool success = true;
			if (_items != null)
			{
				int itemCount = _items.Length;
				if (copyTo._items == null || copyTo._items.Length != itemCount)
				{
					copyTo._items = new T[itemCount];
				}
				Array.Copy(_items, copyTo._items, itemCount);
				copyTo._currPos = _currPos;
				copyTo._lastPos = _lastPos;
				copyTo._loaded = _loaded;
			}
			else
			{
				success = false;
			}
			return success;
		}

		public void AddData(T value)
		{
			lock (_lockAdd)
			{
				_items[_currPos] = value;
				if (++_currPos == _items.Length)
				{
					_currPos = 0;
					_loaded = true;
				}
			}
		}

		public void AddData(T[] value, int count)
		{
			if (_currPos + count > _items.Length)
			{
				int sourceOffset = 0;
				if (count > _items.Length)
				{
					sourceOffset = count - _items.Length;
				}
				Array.Copy(value, sourceOffset, _items, _currPos, _items.Length - _currPos);
				Array.Copy(value, sourceOffset + _items.Length - _currPos, _items, 0, count - _items.Length + _currPos);
				_currPos = (_currPos + count - sourceOffset) % _items.Length;
				_loaded = true;
			}
			else
			{
				Array.Copy(value, 0, _items, _currPos, count);
				_currPos += count;
			}
		}

		public void AddData(T[] value)
		{
			AddData(value, value.Length);
		}

		public T[] GetRange(int startIndex, int endIndex)
		{
			RangeCheck(startIndex);
			RangeCheck(endIndex);
			RangeCheck(endIndex - startIndex);
			T[] range = new T[endIndex - startIndex + 1];
			Array.Copy(_items, startIndex, range, 0, endIndex - startIndex + 1);
			return range;
		}

		public int CyclicCopyTo(ref T[] arr, int startIndex, int count)
		{
			return CyclicCopyTo(ref arr, startIndex, count, _currPos);
		}

		public int CyclicCopyTo(ref T[] arr, int startIndex, int count, int currPos)
		{
			if (arr.Length < count)
			{
				count = arr.Length;
			}
			if (count > Count)
			{
				count = Count;
			}
			RangeCheck(startIndex);
			count = Math.Max(count, 0);
			if (_loaded)
			{
				int bufferIndex = (currPos + startIndex) % _items.Length;
				if (bufferIndex + count <= _items.Length)
				{
					Array.Copy(_items, bufferIndex, arr, 0, count);
				}
				else
				{
					Array.Copy(_items, bufferIndex, arr, 0, _items.Length - bufferIndex);
					Array.Copy(_items, 0, arr, _items.Length - bufferIndex, count - (_items.Length - bufferIndex));
				}
			}
			else
			{
				Array.Copy(_items, startIndex, arr, 0, count);
			}
			return count;
		}

		public void Clear()
		{
			_currPos = 0;
			_lastPos = 0;
			_items.Initialize();
			_loaded = false;
		}

		public void SetAll(T val)
		{
			_currPos = 0;
			_loaded = true;
			for (int i = 0; i < _items.Length; i++)
			{
				_items[i] = val;
			}
		}

		protected void RangeCheck(int index)
		{
			if (index < 0)
			{
				index = 0;
			}
			if (index >= _items.Length)
			{
				int originalIndex = index;
				index = _items.Length - 1;
				throw new ArgumentOutOfRangeException("Indexer cannot be greater than or equal to the number of _items in the collection. Index " + originalIndex + " Items.Len: " + _items.Length);
			}
		}
	}
}
