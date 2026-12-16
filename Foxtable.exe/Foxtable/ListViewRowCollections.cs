using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020001B6 RID: 438
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ListViewRowCollections : IEnumerable<ListViewRow>
	{
		// Token: 0x0600155E RID: 5470 RVA: 0x00098A8D File Offset: 0x00096C8D
		public ListViewRowCollections(System.Windows.Forms.ListView.ListViewItemCollection A_0)
		{
			this.o_0.0OO_. = A_0;
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x00098A9C File Offset: 0x00096C9C
		public ListViewRowCollections(System.Windows.Forms.ListView A_0)
		{
			this.o_0.0OO_. = A_0.Items;
			this.o_0.0OO_. = A_0;
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06001560 RID: 5472 RVA: 0x00098AB7 File Offset: 0x00096CB7
		public int Count
		{
			get
			{
				return this.o_0.0OO_..Count;
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06001561 RID: 5473 RVA: 0x00098AC4 File Offset: 0x00096CC4
		public bool Contains
		{
			get
			{
				return this.o_0.0OO_..ContainsKey(key);
			}
		}

		// Token: 0x17000423 RID: 1059
		public ListViewRow this[int Index]
		{
			get
			{
				return new ListViewRow(this.o_0.0OO_.[Index]);
			}
		}

		// Token: 0x17000424 RID: 1060
		public ListViewRow this[string Key]
		{
			get
			{
				return new ListViewRow(this.o_0.0OO_.[Key]);
			}
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x00098AF8 File Offset: 0x00096CF8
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

		// Token: 0x06001565 RID: 5477 RVA: 0x00098C05 File Offset: 0x00096E05
		public void Clear()
		{
			this.o_0.0OO_..Clear();
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x00098C12 File Offset: 0x00096E12
		public void Delete(int Index)
		{
			new ListViewRow(this.o_0.0OO_.[Index]).Delete();
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x00098C2A File Offset: 0x00096E2A
		public void Delete(string Key)
		{
			new ListViewRow(this.o_0.0OO_.[Key]).Delete();
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x00098C42 File Offset: 0x00096E42
		public void Delete(ListViewRow item)
		{
			item.Delete();
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x00098C4A File Offset: 0x00096E4A
		public IEnumerator<ListViewRow> GetEnumerator()
		{
			return new OOooo_(this.o_0.0OO_.);
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x00098C57 File Offset: 0x00096E57
		public IEnumerator GetEnumerator1()
		{
			return new OOooo_(this.o_0.0OO_.);
		}

		// Token: 0x04000860 RID: 2144
		private System.Windows.Forms.ListView.ListViewItemCollection <<EMPTY_NAME>>;

		// Token: 0x04000861 RID: 2145
		private System.Windows.Forms.ListView <<EMPTY_NAME>>;
	}
}
