using System.Collections;

namespace GUIUtils
{
	public class PageCollection : CollectionBase
	{
		private PageControl owner;

		public PagePanel this[int index]
		{
			get
			{
				return (PagePanel)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		internal PageCollection(PageControl owner)
		{
			this.owner = owner;
		}

		public int Add(PagePanel value)
		{
			return base.List.Add(value);
		}

		public void AddRange(PagePanel[] pages)
		{
			foreach (PagePanel value in pages)
			{
				Add(value);
			}
		}

		public int IndexOf(PagePanel value)
		{
			return base.List.IndexOf(value);
		}

		public void Insert(int index, PagePanel value)
		{
			base.List.Insert(index, value);
		}

		public void Remove(PagePanel value)
		{
			base.List.Remove(value);
		}

		public bool Contains(PagePanel value)
		{
			return base.List.Contains(value);
		}

		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			owner.SelectedIndex = index;
		}

		protected override void OnRemoveComplete(int index, object value)
		{
			base.OnRemoveComplete(index, value);
			if (owner.SelectedIndex == index)
			{
				if (index < base.InnerList.Count)
				{
					owner.SelectedIndex = index;
				}
				else
				{
					owner.SelectedIndex = base.InnerList.Count - 1;
				}
			}
		}
	}
}
