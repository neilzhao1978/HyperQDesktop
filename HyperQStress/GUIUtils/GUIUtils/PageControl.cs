using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GUIUtils
{
	public class PageControl : UserControl
	{
		private PagePanel selectedPage;

		private PageCollection pages;

		private IContainer components;

		[Category("Layout")]
		[Description("Gets or sets which edge of the parent container a control is docked to.")]
		public new DockStyle Dock
		{
			get
			{
				return base.Dock;
			}
			set
			{
				base.Dock = value;
			}
		}

		[Category("PageControl")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Gets the collection of pages.")]
		public PageCollection Pages => pages;

		[Category("PageControl")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public PagePanel SelectedPage
		{
			get
			{
				return selectedPage;
			}
			set
			{
				ActivatePage(value);
			}
		}

		[Category("PageControl")]
		[Description("Gets or sets the currently-selected wizard page by index.")]
		public int SelectedIndex
		{
			get
			{
				return pages.IndexOf(selectedPage);
			}
			set
			{
				if (pages.Count != 0)
				{
					if (value < -1 || value >= pages.Count)
					{
						throw new ArgumentOutOfRangeException("SelectedIndex", value, "The page index must be between 0 and " + Convert.ToString(pages.Count - 1));
					}
					ActivatePage(value);
				}
			}
		}

		public PageControl()
		{
			InitializeComponent();
			SetStyle(ControlStyles.AllPaintingInWmPaint, value: true);
			SetStyle(ControlStyles.DoubleBuffer, value: true);
			SetStyle(ControlStyles.ResizeRedraw, value: true);
			SetStyle(ControlStyles.UserPaint, value: true);
			pages = new PageCollection(this);
		}

		private void ActivatePage(int index)
		{
			if (index >= 0 && index < pages.Count)
			{
				ActivatePage(pages[index]);
			}
		}

		private void ActivatePage(PagePanel page)
		{
			if (selectedPage != page && pages.Contains(page))
			{
				if (selectedPage != null)
				{
					selectedPage.Visible = false;
				}
				selectedPage = page;
				if (selectedPage != null)
				{
					selectedPage.Visible = true;
				}
			}
		}

		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (pages.Count > 0)
			{
				ActivatePage(0);
			}
		}

		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			foreach (PagePanel page in pages)
			{
				if (page != null)
				{
					page.Size = base.Size;
					page.SetBounds(0, 0, base.Width, base.Height);
				}
			}
		}

		protected override void OnControlAdded(ControlEventArgs e)
		{
			if (!(e.Control is PagePanel))
			{
				if (selectedPage != null)
				{
					selectedPage.Controls.Add(e.Control);
				}
			}
			else
			{
				e.Control.Parent = this;
				base.OnControlAdded(e);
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
			base.SuspendLayout();
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.Name = "PageControl";
			base.ResumeLayout(false);
		}
	}
}
