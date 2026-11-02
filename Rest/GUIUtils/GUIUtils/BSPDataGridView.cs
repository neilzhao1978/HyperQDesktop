using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{

public partial class BSPDataGridView : DataGridView
{
	protected int _numRow;

	public static Color LIGHT_GRAY = Color.FromArgb(244, 244, 244);

	public static Color DARK_GRAY = Color.FromArgb(228, 228, 228);

	private static int sortColID = -1;

	private static SortOrder sortOrder = SortOrder.Descending;

	private IContainer components;

	protected BSPVScrollbar bspvScrollbar;

	public int SortedColumnID => sortColID;

	public SortOrder SaveSortOrder => sortOrder;

	private bool _systemLook;

	// The standard scroll bar in place of the drawn one (DialogLayout).
	public bool SystemLook
	{
		get
		{
			return _systemLook;
		}
		set
		{
			_systemLook = value;
			bspvScrollbar.Visible = false;
			base.ScrollBars = (value ? ScrollBars.Both : ScrollBars.None);
		}
	}

	public BSPDataGridView()
	{
		InitializeComponent();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		base.OnPaint(e);
		if (_systemLook)
		{
			return;
		}
		int rowCount = base.RowCount;
		if (rowCount != _numRow)
		{
			_numRow = rowCount;
			int num = base.ColumnHeadersHeight;
			int num2 = base.Height - num;
			int num3 = base.RowTemplate.Height;
			int num4 = num3 * rowCount;
			if (num4 > num2)
			{
				bspvScrollbar.UpdateDataGrid(this);
				int num5 = num4 - num2;
				int unVisibleRows = (int)Math.Ceiling((double)num5 / (double)num3);
				bspvScrollbar.UpdateSize(base.Height - BSPVScrollbar.BUTTON_MIN_SIZE, num5, unVisibleRows, rowCount);
				bspvScrollbar.Location = new Point(base.Width - bspvScrollbar.Width - 2, 2);
				bspvScrollbar.Visible = true;
				bspvScrollbar.BringToFront();
				int firstDisplayedScrollingRowIndex = base.FirstDisplayedScrollingRowIndex;
				bspvScrollbar.UpdateSelectedRow(firstDisplayedScrollingRowIndex);
			}
			else
			{
				bspvScrollbar.Visible = false;
			}
		}
	}

	protected override void OnScroll(ScrollEventArgs e)
	{
		base.OnScroll(e);
		if (bspvScrollbar.Visible)
		{
			int firstDisplayedScrollingRowIndex = base.FirstDisplayedScrollingRowIndex;
			bspvScrollbar.UpdateSelectedRow(firstDisplayedScrollingRowIndex);
		}
	}

	protected override void OnSorted(EventArgs e)
	{
		base.OnSorted(e);
		sortColID = base.SortedColumn.DisplayIndex;
		sortOrder = base.SortOrder;
	}

	public new virtual void Paint(Graphics g, Point rec)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		ArrayList arrayList3 = new ArrayList();
		int num4 = rec.X;
		StringFormat stringFormat = new StringFormat();
		stringFormat.Alignment = StringAlignment.Near;
		stringFormat.LineAlignment = StringAlignment.Center;
		stringFormat.Trimming = StringTrimming.EllipsisCharacter;
		try
		{
			foreach (DataGridViewColumn column in base.Columns)
			{
				int num5 = column.Width;
				num3 = (int)g.MeasureString(column.HeaderText, column.InheritedStyle.Font, num5).Height + 11;
				arrayList.Add(num4);
				arrayList2.Add(num5);
				arrayList3.Add(column.GetType());
				num4 += num5;
				num += num5;
			}
			int num6 = 0;
			int num7 = rec.Y;
			int num8 = 0;
			DataGridViewRow dataGridViewRow = base.Rows[num6];
			int num9 = dataGridViewRow.Height;
			bool flag = false;
			if (base.ColumnHeadersVisible)
			{
				foreach (DataGridViewColumn column2 in base.Columns)
				{
					g.FillRectangle(new SolidBrush(Color.LightGray), new Rectangle((int)arrayList[num8], num7, (int)arrayList2[num8], num3));
					g.DrawString(column2.HeaderText, column2.InheritedStyle.Font, new SolidBrush(column2.InheritedStyle.ForeColor), new RectangleF((int)arrayList[num8], num7, (int)arrayList2[num8], num3), stringFormat);
					num8++;
				}
				num7 += num3;
				num2 += num3;
			}
			while (num6 < base.Rows.Count - 1)
			{
				dataGridViewRow = base.Rows[num6];
				num9 = dataGridViewRow.Height;
				num8 = 0;
				foreach (DataGridViewCell cell in dataGridViewRow.Cells)
				{
					Color color = LIGHT_GRAY;
					if (flag)
					{
						color = DARK_GRAY;
					}
					g.FillRectangle(new SolidBrush(color), new Rectangle((int)arrayList[num8], num7, (int)arrayList2[num8], num9));
					if (((Type)arrayList3[num8]).Name == "DataGridViewTextBoxColumn" || ((Type)arrayList3[num8]).Name == "DataGridViewLinkColumn")
					{
						if (cell.InheritedStyle.Alignment == DataGridViewContentAlignment.MiddleCenter)
						{
							SizeF sizeF = g.MeasureString(cell.Value.ToString(), cell.InheritedStyle.Font);
							int num10 = ((int)arrayList2[num8] - (int)sizeF.Width) / 2;
							g.DrawString(cell.Value.ToString(), cell.InheritedStyle.Font, new SolidBrush(cell.InheritedStyle.ForeColor), new RectangleF((int)arrayList[num8] + num10, num7, (int)arrayList2[num8], num9), stringFormat);
						}
						else
						{
							g.DrawString(cell.Value.ToString(), cell.InheritedStyle.Font, new SolidBrush(cell.InheritedStyle.ForeColor), new RectangleF((int)arrayList[num8], num7, (int)arrayList2[num8], num9), stringFormat);
						}
					}
					else if (((Type)arrayList3[num8]).Name == "DataGridViewImageColumn")
					{
						Rectangle rectangle = new Rectangle((int)arrayList[num8], num7, (int)arrayList2[num8], num9);
						Size size = ((Image)cell.FormattedValue).Size;
						g.DrawImage((Image)cell.FormattedValue, new Rectangle((int)arrayList[num8] + (rectangle.Width - size.Width) / 2, num7 + (rectangle.Height - size.Height) / 2, ((Image)cell.FormattedValue).Width, ((Image)cell.FormattedValue).Height));
					}
					num8++;
				}
				num7 += num9;
				num6++;
				flag = !flag;
			}
			g.DrawRectangle(Pens.Gray, new Rectangle(rec.X, rec.Y, num, num7 - rec.Y));
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	public void PaintSimple(Graphics g, Point rec)
	{
		int num = 0;
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		ArrayList arrayList3 = new ArrayList();
		int num2 = rec.X;
		StringFormat stringFormat = new StringFormat();
		stringFormat.Alignment = StringAlignment.Near;
		stringFormat.LineAlignment = StringAlignment.Center;
		stringFormat.Trimming = StringTrimming.EllipsisCharacter;
		try
		{
			foreach (DataGridViewColumn column in base.Columns)
			{
				int num3 = column.Width;
				num = (int)g.MeasureString(column.HeaderText, column.InheritedStyle.Font, num3).Height + 11;
				arrayList.Add(num2);
				arrayList2.Add(num3);
				arrayList3.Add(column.GetType());
				num2 += num3;
			}
			int num4 = 0;
			int num5 = rec.Y;
			int num6 = 0;
			DataGridViewRow dataGridViewRow = base.Rows[num4];
			int num7 = dataGridViewRow.Height;
			bool flag = false;
			if (base.ColumnHeadersVisible)
			{
				foreach (DataGridViewColumn column2 in base.Columns)
				{
					g.FillRectangle(new SolidBrush(Color.LightGray), new Rectangle((int)arrayList[num6], num5, (int)arrayList2[num6], num));
					g.DrawRectangle(Pens.Black, new Rectangle((int)arrayList[num6], num5, (int)arrayList2[num6], num));
					g.DrawString(column2.HeaderText, column2.InheritedStyle.Font, new SolidBrush(column2.InheritedStyle.ForeColor), new RectangleF((int)arrayList[num6], num5, (int)arrayList2[num6], num), stringFormat);
					num6++;
				}
				num5 += num;
			}
			while (num4 < base.Rows.Count - 1)
			{
				dataGridViewRow = base.Rows[num4];
				num7 = dataGridViewRow.Height;
				num6 = 0;
				foreach (DataGridViewCell cell in dataGridViewRow.Cells)
				{
					if (((Type)arrayList3[num6]).Name == "DataGridViewTextBoxColumn" || ((Type)arrayList3[num6]).Name == "DataGridViewLinkColumn")
					{
						g.DrawString(cell.Value.ToString(), cell.InheritedStyle.Font, new SolidBrush(cell.InheritedStyle.ForeColor), new RectangleF((int)arrayList[num6], num5, (int)arrayList2[num6], num7), stringFormat);
					}
					else if (((Type)arrayList3[num6]).Name == "DataGridViewImageColumn")
					{
						Rectangle rectangle = new Rectangle((int)arrayList[num6], num5, (int)arrayList2[num6], num7);
						Size size = ((Image)cell.FormattedValue).Size;
						g.DrawImage((Image)cell.FormattedValue, new Rectangle((int)arrayList[num6] + (rectangle.Width - size.Width) / 2, num5 + (rectangle.Height - size.Height) / 2, ((Image)cell.FormattedValue).Width, ((Image)cell.FormattedValue).Height));
					}
					g.DrawRectangle(Pens.Black, new Rectangle((int)arrayList[num6], num5, (int)arrayList2[num6], num7));
					num6++;
				}
				num5 += num7;
				num4++;
				flag = !flag;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		base.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(109, 134, 163);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		base.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 177);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		base.DefaultCellStyle = dataGridViewCellStyle2;
		base.EnableHeadersVisualStyles = false;
		base.GridColor = System.Drawing.Color.FromArgb(200, 200, 200);
		base.Location = new System.Drawing.Point(32, 95);
		base.MultiSelect = false;
		base.RowHeadersVisible = false;
		base.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
		base.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(189, 225, 255);
		base.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.SystemColors.ControlText;
		base.Size = new System.Drawing.Size(483, 410);
		this.bspvScrollbar = new GUIUtils.BSPVScrollbar();
		this.bspvScrollbar.Visible = false;
		base.ScrollBars = System.Windows.Forms.ScrollBars.None;
		base.Controls.Add(this.bspvScrollbar);
	}
}
}
