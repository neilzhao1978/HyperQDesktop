using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{
	public class BSPDataGridView : DataGridView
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
				int headerHeight = base.ColumnHeadersHeight;
				int visibleHeight = base.Height - headerHeight;
				int rowHeight = base.RowTemplate.Height;
				int contentHeight = rowHeight * rowCount;
				if (contentHeight > visibleHeight)
				{
					bspvScrollbar.UpdateDataGrid(this);
					int hiddenHeight = contentHeight - visibleHeight;
					int unVisibleRows = (int)Math.Ceiling((double)hiddenHeight / (double)rowHeight);
					bspvScrollbar.UpdateSize(base.Height - BSPVScrollbar.BUTTON_MIN_SIZE, hiddenHeight, unVisibleRows, rowCount);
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
			int totalWidth = 0;
			int totalHeight = 0;
			int headerRowHeight = 0;
			ArrayList columnXs = new ArrayList();
			ArrayList columnWidths = new ArrayList();
			ArrayList columnTypes = new ArrayList();
			int xPos = rec.X;
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Near;
			stringFormat.LineAlignment = StringAlignment.Center;
			stringFormat.Trimming = StringTrimming.EllipsisCharacter;
			try
			{
				foreach (DataGridViewColumn column in base.Columns)
				{
					int columnWidth = column.Width;
					headerRowHeight = (int)g.MeasureString(column.HeaderText, column.InheritedStyle.Font, columnWidth).Height + 11;
					columnXs.Add(xPos);
					columnWidths.Add(columnWidth);
					columnTypes.Add(column.GetType());
					xPos += columnWidth;
					totalWidth += columnWidth;
				}
				int rowIndex = 0;
				int yPos = rec.Y;
				int colIndex = 0;
				int rowHeight = base.Rows[rowIndex].Height;
				bool alternate = false;
				if (base.ColumnHeadersVisible)
				{
					foreach (DataGridViewColumn column2 in base.Columns)
					{
						g.FillRectangle(new SolidBrush(Color.LightGray), new Rectangle((int)columnXs[colIndex], yPos, (int)columnWidths[colIndex], headerRowHeight));
						g.DrawString(column2.HeaderText, column2.InheritedStyle.Font, new SolidBrush(column2.InheritedStyle.ForeColor), new RectangleF((int)columnXs[colIndex], yPos, (int)columnWidths[colIndex], headerRowHeight), stringFormat);
						colIndex++;
					}
					yPos += headerRowHeight;
					totalHeight += headerRowHeight;
				}
				while (rowIndex < base.Rows.Count - 1)
				{
					DataGridViewRow dataGridViewRow = base.Rows[rowIndex];
					rowHeight = dataGridViewRow.Height;
					colIndex = 0;
					foreach (DataGridViewCell cell in dataGridViewRow.Cells)
					{
						Color rowColor = LIGHT_GRAY;
						if (alternate)
						{
							rowColor = DARK_GRAY;
						}
						g.FillRectangle(new SolidBrush(rowColor), new Rectangle((int)columnXs[colIndex], yPos, (int)columnWidths[colIndex], rowHeight));
						if (((Type)columnTypes[colIndex]).Name == "DataGridViewTextBoxColumn" || ((Type)columnTypes[colIndex]).Name == "DataGridViewLinkColumn")
						{
							if (cell.InheritedStyle.Alignment == DataGridViewContentAlignment.MiddleCenter)
							{
								SizeF textSize = g.MeasureString(cell.Value.ToString(), cell.InheritedStyle.Font);
								int centerOffset = ((int)columnWidths[colIndex] - (int)textSize.Width) / 2;
								g.DrawString(cell.Value.ToString(), cell.InheritedStyle.Font, new SolidBrush(cell.InheritedStyle.ForeColor), new RectangleF((int)columnXs[colIndex] + centerOffset, yPos, (int)columnWidths[colIndex], rowHeight), stringFormat);
							}
							else
							{
								g.DrawString(cell.Value.ToString(), cell.InheritedStyle.Font, new SolidBrush(cell.InheritedStyle.ForeColor), new RectangleF((int)columnXs[colIndex], yPos, (int)columnWidths[colIndex], rowHeight), stringFormat);
							}
						}
						else if (((Type)columnTypes[colIndex]).Name == "DataGridViewImageColumn")
						{
							Rectangle rectangle = new Rectangle((int)columnXs[colIndex], yPos, (int)columnWidths[colIndex], rowHeight);
							Size size = ((Image)cell.FormattedValue).Size;
							g.DrawImage((Image)cell.FormattedValue, new Rectangle((int)columnXs[colIndex] + (rectangle.Width - size.Width) / 2, yPos + (rectangle.Height - size.Height) / 2, ((Image)cell.FormattedValue).Width, ((Image)cell.FormattedValue).Height));
						}
						colIndex++;
					}
					yPos += rowHeight;
					rowIndex++;
					alternate = !alternate;
				}
				g.DrawRectangle(Pens.Gray, new Rectangle(rec.X, rec.Y, totalWidth, yPos - rec.Y));
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		public void PaintSimple(Graphics g, Point rec)
		{
			int headerRowHeight = 0;
			ArrayList columnXs = new ArrayList();
			ArrayList columnWidths = new ArrayList();
			ArrayList columnTypes = new ArrayList();
			int xPos = rec.X;
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Near;
			stringFormat.LineAlignment = StringAlignment.Center;
			stringFormat.Trimming = StringTrimming.EllipsisCharacter;
			try
			{
				foreach (DataGridViewColumn column in base.Columns)
				{
					int columnWidth = column.Width;
					headerRowHeight = (int)g.MeasureString(column.HeaderText, column.InheritedStyle.Font, columnWidth).Height + 11;
					columnXs.Add(xPos);
					columnWidths.Add(columnWidth);
					columnTypes.Add(column.GetType());
					xPos += columnWidth;
				}
				int rowIndex = 0;
				int yPos = rec.Y;
				int colIndex = 0;
				int rowHeight = base.Rows[rowIndex].Height;
				bool alternate = false;
				if (base.ColumnHeadersVisible)
				{
					foreach (DataGridViewColumn column2 in base.Columns)
					{
						g.FillRectangle(new SolidBrush(Color.LightGray), new Rectangle((int)columnXs[colIndex], yPos, (int)columnWidths[colIndex], headerRowHeight));
						g.DrawRectangle(Pens.Black, new Rectangle((int)columnXs[colIndex], yPos, (int)columnWidths[colIndex], headerRowHeight));
						g.DrawString(column2.HeaderText, column2.InheritedStyle.Font, new SolidBrush(column2.InheritedStyle.ForeColor), new RectangleF((int)columnXs[colIndex], yPos, (int)columnWidths[colIndex], headerRowHeight), stringFormat);
						colIndex++;
					}
					yPos += headerRowHeight;
				}
				while (rowIndex < base.Rows.Count - 1)
				{
					DataGridViewRow dataGridViewRow = base.Rows[rowIndex];
					rowHeight = dataGridViewRow.Height;
					colIndex = 0;
					foreach (DataGridViewCell cell in dataGridViewRow.Cells)
					{
						if (((Type)columnTypes[colIndex]).Name == "DataGridViewTextBoxColumn" || ((Type)columnTypes[colIndex]).Name == "DataGridViewLinkColumn")
						{
							g.DrawString(cell.Value.ToString(), cell.InheritedStyle.Font, new SolidBrush(cell.InheritedStyle.ForeColor), new RectangleF((int)columnXs[colIndex], yPos, (int)columnWidths[colIndex], rowHeight), stringFormat);
						}
						else if (((Type)columnTypes[colIndex]).Name == "DataGridViewImageColumn")
						{
							Rectangle rectangle = new Rectangle((int)columnXs[colIndex], yPos, (int)columnWidths[colIndex], rowHeight);
							Size size = ((Image)cell.FormattedValue).Size;
							g.DrawImage((Image)cell.FormattedValue, new Rectangle((int)columnXs[colIndex] + (rectangle.Width - size.Width) / 2, yPos + (rectangle.Height - size.Height) / 2, ((Image)cell.FormattedValue).Width, ((Image)cell.FormattedValue).Height));
						}
						g.DrawRectangle(Pens.Black, new Rectangle((int)columnXs[colIndex], yPos, (int)columnWidths[colIndex], rowHeight));
						colIndex++;
					}
					yPos += rowHeight;
					rowIndex++;
					alternate = !alternate;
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
