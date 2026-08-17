namespace Persistence
{
	public class DBField
	{
		public enum SaveType
		{
			None,
			Float,
			Int,
			Double,
			Short
		}

		private string _fieldName;

		private string _type;

		private bool _isReference;

		private bool _primaryKey;

		private bool _indexKey;

		private bool _append;

		private int _length;

		private SaveType _saveType;

		public string FieldName => _fieldName;

		public string ValueType => _type;

		public bool PrimaryKey
		{
			get
			{
				return _primaryKey;
			}
			set
			{
				_primaryKey = value;
			}
		}

		public bool IndexKey
		{
			get
			{
				return _indexKey;
			}
			set
			{
				_indexKey = value;
			}
		}

		public bool IsReference
		{
			get
			{
				return _isReference;
			}
			set
			{
				_isReference = value;
			}
		}

		public bool Append
		{
			get
			{
				return _append;
			}
			set
			{
				_append = value;
			}
		}

		public int Length => _length;

		public SaveType RefSaveType => _saveType;

		public DBField(string fieldName, string dbtype, bool isReference, bool indexKey, bool primaryKey, bool append, SaveType saveType)
			: this(fieldName, dbtype, isReference, indexKey, primaryKey, append, saveType, 1)
		{
		}

		public DBField(string fieldName, string dbtype, bool isReference, bool indexKey, bool primaryKey, bool append, SaveType saveType, int length)
		{
			_fieldName = fieldName;
			_type = dbtype;
			_isReference = isReference;
			_primaryKey = primaryKey;
			_indexKey = indexKey;
			_append = append;
			_saveType = saveType;
			_length = length;
		}
	}
}
