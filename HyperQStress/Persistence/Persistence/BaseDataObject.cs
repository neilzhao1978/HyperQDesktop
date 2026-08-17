using System;
using System.Collections;
using System.Xml;

namespace Persistence
{
	public abstract class BaseDataObject
	{
		public static string FIELD_UNIQUEID = "UniqueId";

		public static string FIELD_DEL = "Deleted";

		public static string FIELD_CREATE = "Created";

		public static string FIELD_MODIFY = "Modified";

		protected ArrayList _keys;

		protected Hashtable _values;

		private Guid _uniqueID;

		private string _ID;

		private DateTime _created;

		private DateTime _modified;

		private bool _deleted;

		private bool _isNew;

		public Guid UniqueID
		{
			get
			{
				return _uniqueID;
			}
			set
			{
				_uniqueID = value;
			}
		}

		public string ID
		{
			get
			{
				return _ID;
			}
			set
			{
				_ID = value;
			}
		}

		public DateTime Created
		{
			get
			{
				return _created;
			}
			set
			{
				_created = value;
			}
		}

		public DateTime Modified
		{
			get
			{
				return _modified;
			}
			set
			{
				_modified = value;
			}
		}

		public bool Deleted
		{
			get
			{
				return _deleted;
			}
			set
			{
				_deleted = value;
			}
		}

		public bool IsNew
		{
			get
			{
				return _isNew;
			}
			set
			{
				_isNew = value;
			}
		}

		public BaseDataObject()
		{
			InitMngFields();
		}

		public void InitMngFields()
		{
			_isNew = true;
			_uniqueID = Guid.NewGuid();
			_ID = _uniqueID.ToString();
			_created = DateTime.Now;
			_modified = DateTime.Now;
			_values = new Hashtable();
		}

		public bool Update()
		{
			return PersistenceLayer.GetInstance().Update(this);
		}

		public bool Update(DBDataTransaction transaction)
		{
			return PersistenceLayer.GetInstance().Update(this, transaction);
		}

		public bool Export(XmlWriter xmlWriter)
		{
			return XmlLayer.GetInstance().Export(this, xmlWriter);
		}

		public bool Delete()
		{
			return PersistenceLayer.GetInstance().Delete(this);
		}

		public bool Delete(DBDataTransaction transaction)
		{
			return PersistenceLayer.GetInstance().Delete(this, transaction);
		}

		public ArrayList GetKeys()
		{
			if (_keys == null)
			{
				_keys = new ArrayList();
				UpdateKeys();
			}
			return _keys;
		}

		public Hashtable GetValues()
		{
			UpdateValues();
			return _values;
		}

		protected virtual void UpdateKeys()
		{
			_keys.Add("UniqueId");
			_keys.Add("Created");
			_keys.Add("Modified");
		}

		protected virtual void UpdateValues()
		{
			_values["UniqueId"] = _uniqueID.ToString();
			_values["Created"] = _created;
			_values["Modified"] = _modified;
		}

		public virtual void UpdateProperties()
		{
			_uniqueID = new Guid((string)_values["UniqueId"]);
			_ID = (string)_values["UniqueId"];
			_created = (DateTime)_values["Created"];
			_modified = (DateTime)_values["Modified"];
		}

		public abstract BaseDataObject CreateInstance();
	}
}
