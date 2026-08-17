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
			object rowValue = _values["Row"];
			if (rowValue != DBNull.Value)
			{
				_row = (int)rowValue;
			}
			object dataValue = _values["Data"];
			if (dataValue != DBNull.Value)
			{
				_data = (float[])dataValue;
			}
			object numComplexValue = _values["NumComplex"];
			if (numComplexValue != DBNull.Value)
			{
				_numComplex = (int[])numComplexValue;
			}
			object numBlocksValue = _values["NumBlocks"];
			if (numBlocksValue != DBNull.Value)
			{
				_numBlocks = (int)numBlocksValue;
			}
		}
	}
}
