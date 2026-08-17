using System;

namespace Persistence.DataObj
{
	public class StressTestHistory : BaseDataObject
	{
		public static string FIELD_INDEX = "Index";
		public static string FIELD_ABS_REDUCTION = "AbsReduction";
		public static string FIELD_ABS_REDUCTION_THR = "AbsReductionThr";
		public static string FIELD_REL_REDUCTION = "RelReduction";
		public static string FIELD_REL_REDUCTION_THR = "RelReductionThr";
		public static string FIELD_MAX_QRS = "MaxQRS";
		public static string FIELD_MIN_POS_LEADS = "MinPosLeads";
		public static string FIELD_MIN_VALID_LEADS = "MinValidLeads";
		public static string FIELD_ON_SET = "OnSet";
		public static string FIELD_OFF_SET = "OffSet";
		public static string FIELD_POWER_LINE_FILTER = "PowerLineFilter";
		private int _index;
		private float _absReduction;
		private float _absReduction_Thr;
		private int _relReduction;
		private float _relReduction_Thr;
		private int _maxQRS;
		private int _minPosLeads;
		private int _minValidLeads;
		private int _onSet;
		private int _offSet;
		private int _powerLineFilter;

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

		public int MinPosLeads
		{
			get
			{
				return _minPosLeads;
			}
			set
			{
				_minPosLeads = value;
			}
		}

		public int MinValidLeads
		{
			get
			{
				return _minValidLeads;
			}
			set
			{
				_minValidLeads = value;
			}
		}

		public int PowerLineFilter
		{
			get
			{
				return _powerLineFilter;
			}
			set
			{
				_powerLineFilter = value;
			}
		}

		public float AbsReduction
		{
			get
			{
				return _absReduction;
			}
			set
			{
				_absReduction = value;
			}
		}

		public float AbsReductionThr
		{
			get
			{
				return _absReduction_Thr;
			}
			set
			{
				_absReduction_Thr = value;
			}
		}

		public int RelReduction
		{
			get
			{
				return _relReduction;
			}
			set
			{
				_relReduction = value;
			}
		}

		public float RelReductionThr
		{
			get
			{
				return _relReduction_Thr;
			}
			set
			{
				_relReduction_Thr = value;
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

		public int OnSet
		{
			get
			{
				return _onSet;
			}
			set
			{
				_onSet = value;
			}
		}

		public int OffSet
		{
			get
			{
				return _offSet;
			}
			set
			{
				_offSet = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new StressTestHistory();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("Index");
			_keys.Add("AbsReduction");
			_keys.Add("AbsReductionThr");
			_keys.Add("RelReduction");
			_keys.Add("RelReductionThr");
			_keys.Add("MaxQRS");
			_keys.Add("MinPosLeads");
			_keys.Add("MinValidLeads");
			_keys.Add("OnSet");
			_keys.Add("OffSet");
			_keys.Add("PowerLineFilter");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["Index"] = _index;
			_values["AbsReduction"] = _absReduction;
			_values["AbsReductionThr"] = _absReduction_Thr;
			_values["RelReduction"] = _relReduction;
			_values["RelReductionThr"] = _relReduction_Thr;
			_values["MaxQRS"] = _maxQRS;
			_values["MinPosLeads"] = _minPosLeads;
			_values["MinValidLeads"] = _minValidLeads;
			_values["OnSet"] = _onSet;
			_values["OffSet"] = _offSet;
			_values["PowerLineFilter"] = _powerLineFilter;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object indexValue = _values["Index"];
			if (indexValue != DBNull.Value)
			{
				_index = (int)indexValue;
			}
			object absReductionValue = _values["AbsReduction"];
			if (absReductionValue != DBNull.Value)
			{
				_absReduction = (float)absReductionValue;
			}
			object absReductionThrValue = _values["AbsReductionThr"];
			if (absReductionThrValue != DBNull.Value)
			{
				_absReduction_Thr = (float)absReductionThrValue;
			}
			object relReductionValue = _values["RelReduction"];
			if (relReductionValue != DBNull.Value)
			{
				_relReduction = (int)relReductionValue;
			}
			object relReductionThrValue = _values["RelReductionThr"];
			if (relReductionThrValue != DBNull.Value)
			{
				_relReduction_Thr = (float)relReductionThrValue;
			}
			object maxQRSValue = _values["MaxQRS"];
			if (maxQRSValue != DBNull.Value)
			{
				_maxQRS = (int)maxQRSValue;
			}
			object minPosLeadsValue = _values["MinPosLeads"];
			if (minPosLeadsValue != DBNull.Value)
			{
				_minPosLeads = (int)minPosLeadsValue;
			}
			object minValidLeadsValue = _values["MinValidLeads"];
			if (minValidLeadsValue != DBNull.Value)
			{
				_minValidLeads = (int)minValidLeadsValue;
			}
			object onSetValue = _values["OnSet"];
			if (onSetValue != DBNull.Value)
			{
				_onSet = (int)onSetValue;
			}
			object offSetValue = _values["OffSet"];
			if (offSetValue != DBNull.Value)
			{
				_offSet = (int)offSetValue;
			}
			object powerLineFilterValue = _values["PowerLineFilter"];
			if (powerLineFilterValue != DBNull.Value)
			{
				_powerLineFilter = (int)powerLineFilterValue;
			}
		}
	}
}
