using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020001A9 RID: 425
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class ListViewRowCollections : IEnumerable<ListViewRow>
	{
		// Token: 0x0600140F RID: 5135 RVA: 0x00080665 File Offset: 0x0007E865
		public ListViewRowCollections(System.Windows.Forms.ListView.ListViewItemCollection A_0)
		{
			this.o_0.0OO_. = A_0;
		}

		// Token: 0x06001410 RID: 5136 RVA: 0x00080674 File Offset: 0x0007E874
		public ListViewRowCollections(System.Windows.Forms.ListView A_0)
		{
			this.o_0.0OO_. = A_0.Items;
			this.o_0.0OO_. = A_0;
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06001411 RID: 5137 RVA: 0x0008068F File Offset: 0x0007E88F
		public int Count
		{
			get
			{
				return this.o_0.0OO_..Count;
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06001412 RID: 5138 RVA: 0x0008069C File Offset: 0x0007E89C
		public bool Contains
		{
			get
			{
				return this.o_0.0OO_..ContainsKey(key);
			}
		}

		// Token: 0x17000422 RID: 1058
		public ListViewRow this[int Index]
		{
			get
			{
				return new ListViewRow(this.o_0.0OO_.[Index]);
			}
		}

		// Token: 0x17000423 RID: 1059
		public ListViewRow this[string Key]
		{
			get
			{
				return new ListViewRow(this.o_0.0OO_.[Key]);
			}
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x000806D0 File Offset: 0x0007E8D0
		public ListViewRow Add()
		{
			ListViewRow result;
			if (this.o_0.0OO_. == null)
			{
				result = null;
			}
			else if (this.o_0.0OO_..VirtualMode)
			{
				this.o_0.0OO_..VirtualListSize = this.o_0.0OO_..VirtualListSize + 1;
				result = new ListViewRow(this.o_0.0OO_..Items[this.o_0.0OO_..Items.Count - 1]);
			}
			else
			{
				ListViewItem listViewItem = new ListViewItem();
				this.o_0.0OO_..Add(listViewItem);
				if (this.o_0.0OO_..Columns.Count > 0)
				{
					listViewItem.SubItems[0].Name = this.o_0.0OO_..Columns[0].Name;
					int num = this.o_0.0OO_..Columns.Count - 1;
					for (int i = 1; i <= num; i++)
					{
						listViewItem.SubItems.Add("").Name = this.o_0.0OO_..Columns[i].Name;
					}
				}
				result = new ListViewRow(listViewItem);
			}
			return result;
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x000807DD File Offset: 0x0007E9DD
		public void Clear()
		{
			this.o_0.0OO_..Clear();
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x000807EA File Offset: 0x0007E9EA
		public void Delete(int Index)
		{
			new ListViewRow(this.o_0.0OO_.[Index]).Delete();
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x00080802 File Offset: 0x0007EA02
		public void Delete(string Key)
		{
			new ListViewRow(this.o_0.0OO_.[Key]).Delete();
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x0008081A File Offset: 0x0007EA1A
		public void Delete(ListViewRow item)
		{
			item.Delete();
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x00080822 File Offset: 0x0007EA22
		public IEnumerator<ListViewRow> GetEnumerator()
		{
			return new OOooo_(this.o_0.0OO_.);
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x0008082F File Offset: 0x0007EA2F
		public IEnumerator GetEnumerator1()
		{
			return new OOooo_(this.o_0.0OO_.);
		}

		// Token: 0x040007D3 RID: 2003
		private System.Windows.Forms.ListView.ListViewItemCollection <<EMPTY_NAME>>;

		// Token: 0x040007D4 RID: 2004
		private System.Windows.Forms.ListView <<EMPTY_NAME>>;
	}
}
