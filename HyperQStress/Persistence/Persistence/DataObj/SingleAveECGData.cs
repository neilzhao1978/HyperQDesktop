using System;

namespace Persistence.DataObj
{
	public class SingleAveECGData : TestBased
	{
		public static string FIELD_ROW = "Row";

		public static string FIELD_DATA = "Data";

		public static string FIELD_NUMCOMPLEX = "NumComplex";

		public static string FIELD_NUMBLOCKS = "NumBlocks";

		private int _row;

		private float[] _data;

		private int[] _numComplex;

		private int _numBlocks;

		public int Row
		{
			get
			{
				return _row;
			}
			set
			{
				_row = value;
			}
		}

		public float[] Data
		{
			get
			{
				return _data;
			}
			set
			{
				_data = value;
			}
		}

		public int[] NumComplex
		{
			get
			{
				return _numComplex;
			}
			set
			{
				_numComplex = value;
			}
		}

		public int NumBlocks
		{
			get
			{
				return _numBlocks;
			}
			set
			{
				_numBlocks = value;
			}
		}

		public override BaseDataObject CreateInstance()
		{
			return new SingleAveECGData();
		}

		protected override void UpdateKeys()
		{
			base.UpdateKeys();
			_keys.Add("Row");
			_keys.Add("Data");
			_keys.Add("NumComplex");
			_keys.Add("NumBlocks");
		}

		protected override void UpdateValues()
		{
			base.UpdateValues();
			_values["Row"] = _row;
			_values["Data"] = _data;
			_values["NumComplex"] = _numComplex;
			_values["NumBlocks"] = _numBlocks;
		}

		public override void UpdateProperties()
		{
			base.UpdateProperties();
			object obj = _values["Row"];
			if (obj != DBNull.Value)
			{
				_row = (int)obj;
			}
			object obj2 = _values["Data"];
			if (obj2 != DBNull.Value)
			{
				_data = (float[])obj2;
			}
			object obj3 = _values["NumComplex"];
			if (obj3 != DBNull.Value)
			{
				_numComplex = (int[])obj3;
			}
			object obj4 = _values["NumBlocks"];
			if (obj4 != DBNull.Value)
			{
				_numBlocks = (int)obj4;
			}
		}
	}
}
