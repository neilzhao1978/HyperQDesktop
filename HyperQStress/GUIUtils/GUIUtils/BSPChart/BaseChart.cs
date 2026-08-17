using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils.BSPChart
{
	public abstract class BaseChart : Control
	{
		private List<Annotation> _captions = new List<Annotation>(1);

		private readonly List<Annotation> _notes = new List<Annotation>(0);

		private Background _background;

		public List<XAxis> xAxis = new List<XAxis>(1);

		public List<YAxis> yAxis = new List<YAxis>(1);

		public List<BaseSerie> Series = new List<BaseSerie>(1);

		public int CountOfSeries => Series.Count;

		protected Background Background
		{
			get
			{
				return _background;
			}
			set
			{
				_background = value;
			}
		}

		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				if (_captions.Count < 1)
				{
					CaptionsCount(1);
				}
				_captions[0].Text = value;
				base.Text = value;
				Invalidate();
			}
		}

		public XAxis PrimaryXAxis
		{
			get
			{
				if (xAxis.Count > 0)
				{
					return xAxis[0];
				}
				return null;
			}
		}

		public YAxis PrimaryYAxis
		{
			get
			{
				if (yAxis.Count > 0)
				{
					return yAxis[0];
				}
				return null;
			}
		}

		public new Padding Padding
		{
			get
			{
				return base.Padding;
			}
			set
			{
				base.Padding = value;
				foreach (XAxis item in xAxis)
				{
					item.Location = value.Left;
					item.Size = base.Width - value.Horizontal;
				}
				foreach (YAxis item2 in yAxis)
				{
					item2.Location = value.Top;
					item2.Size = base.Width - value.Vertical;
				}
			}
		}

		[Browsable(false)]
		public int NotesCount
		{
			get
			{
				return _notes.Count;
			}
			set
			{
				if (value < _notes.Count)
				{
					Captions.RemoveRange(value, _notes.Count - value);
				}
				if (value > _notes.Count)
				{
					for (int i = _notes.Count; i < value; i++)
					{
						Annotation annotation = new Annotation(this);
						annotation.xAxis = PrimaryXAxis;
						annotation.yAxis = PrimaryYAxis;
						annotation.Text = "";
						annotation.AntiAlias = false;
						_notes.Add(annotation);
					}
				}
			}
		}

		protected List<Annotation> Captions
		{
			get
			{
				return _captions;
			}
			set
			{
				_captions = value;
			}
		}

		public BaseChart()
		{
			SetStyle(ControlStyles.AllPaintingInWmPaint, value: true);
			SetStyle(ControlStyles.DoubleBuffer, value: true);
			SetStyle(ControlStyles.ResizeRedraw, value: true);
			SetStyle(ControlStyles.UserPaint, value: true);
			SetStyle(ControlStyles.SupportsTransparentBackColor, value: true);
			base.Resize += OnResize;
		}

		public virtual void Clear()
		{
			for (int i = 0; i < CountOfSeries; i++)
			{
				Series[i].Clear();
			}
		}

		public abstract void RedrawChart(Graphics g, Rectangle r);

		public override void Refresh()
		{
			Graphics g = CreateGraphics();
			Rectangle rectangle = new Rectangle(0, 0, base.Width, base.Height);
			_background.Draw(g, rectangle);
			RedrawChart(g, rectangle);
			RefreshCaptions(g, rectangle);
			RefreshNotes(g, rectangle);
		}

		public virtual void SetAxisSize()
		{
			foreach (XAxis item in xAxis)
			{
				item.ParentSize = base.Width;
				item.Size = base.Width - Padding.Horizontal;
			}
			foreach (YAxis item2 in yAxis)
			{
				item2.ParentSize = base.Height;
				item2.Size = base.Height - Padding.Vertical;
			}
		}

		public string GetCaptionText(int index)
		{
			if (index >= _captions.Count)
			{
				return "";
			}
			return _captions[index].Text;
		}

		public void SetCaptionText(int index, string text)
		{
			if (index < _captions.Count)
			{
				_captions[index].Text = text;
			}
		}

		public Annotation Note(int index)
		{
			if (index >= _notes.Count)
			{
				return null;
			}
			return _notes[index];
		}

		public virtual void ResizeChart()
		{
			SetAxisSize();
			CalculateAxisXLimits();
			CalculateAxisYLimits();
			Invalidate();
		}

		protected void RefreshCaptions(Graphics g, Rectangle rect)
		{
			foreach (Annotation caption in _captions)
			{
				caption.Draw(g, rect);
			}
		}

		protected void RefreshNotes(Graphics g, Rectangle rect)
		{
			foreach (Annotation note in _notes)
			{
				note.Draw(g, rect);
			}
		}

		protected abstract void CalculateAxisXLimits();

		protected abstract void CalculateAxisYLimits();

		protected void CaptionsCount(int count)
		{
			if (count < _captions.Count)
			{
				Captions.RemoveRange(count, _captions.Count - count);
				Captions.RemoveRange(count, _captions.Count - count);
			}
			if (count > _captions.Count)
			{
				for (int i = _captions.Count; i < count; i++)
				{
					Annotation annotation = new Annotation(this);
					annotation.xAxis = PrimaryXAxis;
					annotation.yAxis = PrimaryYAxis;
					annotation.Text = "";
					_captions.Add(annotation);
				}
			}
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			if (e != null && e.Graphics != null)
			{
				_background.Draw(e.Graphics, e.ClipRectangle);
				RedrawChart(e.Graphics, e.ClipRectangle);
				RefreshCaptions(e.Graphics, e.ClipRectangle);
				RefreshNotes(e.Graphics, e.ClipRectangle);
			}
		}

		private void OnResize(object sender, EventArgs e)
		{
			ResizeChart();
		}
	}
}
