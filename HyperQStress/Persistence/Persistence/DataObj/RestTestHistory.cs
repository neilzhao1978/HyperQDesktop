using System;

namespace Persistence.DataObj
{
	public class RestTestHistory : BaseDataObject
	{
		public static string FIELD_INDEX = "Index";
		public static string FIELD_RAZTHRESHLOD = "RazThreshlod";
		public static string FIELD_MINPOSITIVELEADS = "minPositiveLeads";
		public static string FIELD_MAXQRS = "maxQRS";
		public static string FIELD_POWERLINE = "PowerLine";
		private int _index;
		private float _razThreshlod;
		private int _minPositiveLeads;
		private int _maxQRS;
		private int _powerLine;

		public int Index
		{
			get
			{
				return _index;
			}
			set
			{
				_index = value;
			}
		}

		public float RazThreshlod
		{
			get
			{
				return _razThreshlod;
			}
			set
			{
				_razThreshlod = value;
			}
		}

		public int MinPositiveLeads
		{
			get
			{
				return _minPositiveLeads;
			}
			set
			{
				_minPositiveLeads = value;
			}
		}

		public int MaxQRS
		{
			get
			{
				return _maxQRS;
			}
			set
			{
				_maxQRS = value;
			}
		}

		public int PowerLine
		{
			get
			{
				return _powerLine;
			}
			set
			{
				_powerLine = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new RestTestHistory();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("Index");
			_keys.Add("RazThreshlod");
			_keys.Add("minPositiveLeads");
			_keys.Add("maxQRS");
			_keys.Add("PowerLine");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["Index"] = _index;
			_values["RazThreshlod"] = _razThreshlod;
			_values["minPositiveLeads"] = _minPositiveLeads;
			_values["maxQRS"] = _maxQRS;
			_values["PowerLine"] = _powerLine;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object indexValue = _values["Index"];
			if (indexValue != DBNull.Value)
			{
				_index = (int)indexValue;
			}
			object razThreshlodValue = _values["RazThreshlod"];
			if (razThreshlodValue != DBNull.Value)
			{
				_razThreshlod = (float)razThreshlodValue;
			}
			object minPositiveLeadsValue = _values["minPositiveLeads"];
			if (minPositiveLeadsValue != DBNull.Value)
			{
				_minPositiveLeads = (int)minPositiveLeadsValue;
			}
			object maxQRSValue = _values["maxQRS"];
			if (maxQRSValue != DBNull.Value)
			{
				_maxQRS = (int)maxQRSValue;
			}
			object powerLineValue = _values["PowerLine"];
			if (powerLineValue != DBNull.Value)
			{
				_powerLine = (int)powerLineValue;
			}
		}
	}
}
