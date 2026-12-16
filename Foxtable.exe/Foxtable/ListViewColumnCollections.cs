using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001AF RID: 431
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class ListViewColumnCollections : IEnumerable<ListViewColumn>
	{
		// Token: 0x06001510 RID: 5392 RVA: 0x000981ED File Offset: 0x000963ED
		internal ListViewColumnCollections(O0o__o_0O_ A_0, System.Windows.Forms.ListView.ColumnHeaderCollection A_1)
		{
			this.O_OoO.O___. = A_0;
			this.O_OoO.O___. = A_1;
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06001511 RID: 5393 RVA: 0x00098203 File Offset: 0x00096403
		public int Count
		{
			get
			{
				return this.O_OoO.O___..Count;
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06001512 RID: 5394 RVA: 0x00098210 File Offset: 0x00096410
		public bool Contains
		{
			get
			{
				return this.O_OoO.O___..ContainsKey(key);
			}
		}

		// Token: 0x1700040B RID: 1035
		public ListViewColumn this[int Index]
		{
			get
			{
				return new ListViewColumn(this.O_OoO.O___.[Index]);
			}
		}

		// Token: 0x1700040C RID: 1036
		public ListViewColumn this[string Key]
		{
			get
			{
				ListViewColumn result;
				if (Operators.CompareString(Key, this.O_OoO.O___..OO.0O.(), true) == 0)
				{
					result = new ListViewColumn(this.O_OoO.O___..Columns[0]);
				}
				else
				{
					result = new ListViewColumn(this.O_OoO.O___.[Key]);
				}
				return result;
			}
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x00098281 File Offset: 0x00096481
		public void Clear()
		{
			this.O_OoO.O___..Items.Clear();
			this.O_OoO.O___..Clear();
		}

		// Token: 0x06001516 RID: 5398 RVA: 0x000982A0 File Offset: 0x000964A0
		public ListViewColumn Add()
		{
			ListViewColumn result;
			if (!this.O_OoO.O___.())
			{
				result = null;
			}
			else
			{
				ColumnHeader columnHeader = new ColumnHeader();
				this.O_OoO.O___..Add(columnHeader);
				result = new ListViewColumn(columnHeader);
			}
			return result;
		}

		// Token: 0x06001517 RID: 5399 RVA: 0x000982D4 File Offset: 0x000964D4
		public void Delete(string Key)
		{
			if (this.O_OoO.O___.())
			{
				if (Operators.CompareString(Key, this.O_OoO.O___..OO.0O.(), true) == 0)
				{
					this.O_OoO.O___..RemoveAt(0);
					if (this.O_OoO.O___..Count > 0)
					{
						this.O_OoO.O___..OO.0O.(this.O_OoO.O___..Columns[0].Name);
						return;
					}
				}
				else
				{
					this.O_OoO.O___..RemoveByKey(Key);
				}
			}
		}

		// Token: 0x06001518 RID: 5400 RVA: 0x00098345 File Offset: 0x00096545
		public void Delete(int Index)
		{
			this.O_OoO.O___..RemoveAt(Index);
		}

		// Token: 0x06001519 RID: 5401 RVA: 0x00098353 File Offset: 0x00096553
		public void Delete(ListViewColumn item)
		{
			if (this.O_OoO.O___.())
			{
				this.O_OoO.O___..Remove(item.BaseColumn);
			}
		}

		// Token: 0x0600151A RID: 5402 RVA: 0x0009836E File Offset: 0x0009656E
		public IEnumerator<ListViewColumn> GetEnumerator()
		{
			return new o_00_o_O(this.O_OoO.O___.);
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x0009837B File Offset: 0x0009657B
		public IEnumerator GetEnumerator1()
		{
			return new o_00_o_O(this.O_OoO.O___.);
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x00098388 File Offset: 0x00096588
		private bool <<EMPTY_NAME>>()
		{
			bool result;
			if (this.O_OoO.O___..Items.Count > 0)
			{
				MessageBox.Show("在已经有行的情况下，不能再增加或删除列！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x04000852 RID: 2130
		private System.Windows.Forms.ListView.ColumnHeaderCollection <<EMPTY_NAME>>;

		// Token: 0x04000853 RID: 2131
		private O0o__o_0O_ <<EMPTY_NAME>>;
	}
}
