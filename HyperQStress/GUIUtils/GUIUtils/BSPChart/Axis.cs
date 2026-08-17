namespace GUIUtils.BSPChart
{
	public abstract class Axis
	{
		public delegate void OnChange();

		protected float _min;

		protected float _max;

		private bool _fixedLength;

		protected int _location;

		private int _parentSize = 100;

		private int _size = 100;

		protected float _scaleFactor = 1f;

		public float ScaleFactor => _scaleFactor;

		public float Min
		{
			get
			{
				return _min;
			}
			set
			{
				if (_min == value)
				{
					return;
				}
				if (_fixedLength)
				{
					float num = _max - _min;
					_min = value;
					_max = _min + num;
				}
				else
				{
					_min = value;
					if (_min >= _max)
					{
						Max = _min + 1f;
					}
					CalulateScaleFactor();
				}
				if (this.OnPropertyChange != null)
				{
					this.OnPropertyChange();
				}
			}
		}

		public float Max
		{
			get
			{
				return _max;
			}
			set
			{
				if (_max == value)
				{
					return;
				}
				if (_fixedLength)
				{
					float num = _max - _min;
					_max = value;
					_min = _max - num;
				}
				else
				{
					_max = value;
					if (_max <= _min)
					{
						Min = _max - 1f;
					}
					CalulateScaleFactor();
				}
				if (this.OnPropertyChange != null)
				{
					this.OnPropertyChange();
				}
			}
		}

		public bool FixedLength
		{
			get
			{
				return _fixedLength;
			}
			set
			{
				_fixedLength = value;
			}
		}

		public int Size
		{
			get
			{
				return _size;
			}
			set
			{
				if (_size != value && value > 0)
				{
					_size = value;
					CalulateScaleFactor();
					if (this.OnPropertyChange != null)
					{
						this.OnPropertyChange();
					}
				}
			}
		}

		public int ParentSize
		{
			get
			{
				return _parentSize;
			}
			set
			{
				if (_parentSize != value && _parentSize > 0)
				{
					_parentSize = value;
				}
			}
		}

		public int Location
		{
			get
			{
				return _location;
			}
			set
			{
				_location = value;
			}
		}

		public event OnChange OnPropertyChange;

		public Axis(int parentSize)
		{
			if (parentSize > 0)
			{
				_parentSize = parentSize;
				_size = parentSize;
			}
		}

		private void CalulateScaleFactor()
		{
			float num = _max - _min;
			if ((double)num > 0.0)
			{
				_scaleFactor = (float)_size / num;
			}
		}

		public abstract float Scale(float value);
	}
}
