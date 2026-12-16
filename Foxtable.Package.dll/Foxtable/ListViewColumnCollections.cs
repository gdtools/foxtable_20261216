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
	// Token: 0x020001A2 RID: 418
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ListViewColumnCollections : IEnumerable<ListViewColumn>
	{
		// Token: 0x060013C1 RID: 5057 RVA: 0x0007FDC5 File Offset: 0x0007DFC5
		internal ListViewColumnCollections(O0o__o_0O_ A_0, System.Windows.Forms.ListView.ColumnHeaderCollection A_1)
		{
			this.O_OoO.O___. = A_0;
			this.O_OoO.O___. = A_1;
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x060013C2 RID: 5058 RVA: 0x0007FDDB File Offset: 0x0007DFDB
		public int Count
		{
			get
			{
				return this.O_OoO.O___..Count;
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x060013C3 RID: 5059 RVA: 0x0007FDE8 File Offset: 0x0007DFE8
		public bool Contains
		{
			get
			{
				return this.O_OoO.O___..ContainsKey(key);
			}
		}

		// Token: 0x1700040A RID: 1034
		public ListViewColumn this[int Index]
		{
			get
			{
				return new ListViewColumn(this.O_OoO.O___.[Index]);
			}
		}

		// Token: 0x1700040B RID: 1035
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

		// Token: 0x060013C6 RID: 5062 RVA: 0x0007FE59 File Offset: 0x0007E059
		public void Clear()
		{
			this.O_OoO.O___..Items.Clear();
			this.O_OoO.O___..Clear();
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x0007FE78 File Offset: 0x0007E078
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

		// Token: 0x060013C8 RID: 5064 RVA: 0x0007FEAC File Offset: 0x0007E0AC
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

		// Token: 0x060013C9 RID: 5065 RVA: 0x0007FF1D File Offset: 0x0007E11D
		public void Delete(int Index)
		{
			this.O_OoO.O___..RemoveAt(Index);
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x0007FF2B File Offset: 0x0007E12B
		public void Delete(ListViewColumn item)
		{
			if (this.O_OoO.O___.())
			{
				this.O_OoO.O___..Remove(item.BaseColumn);
			}
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x0007FF46 File Offset: 0x0007E146
		public IEnumerator<ListViewColumn> GetEnumerator()
		{
			return new o_00_o_O(this.O_OoO.O___.);
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x0007FF53 File Offset: 0x0007E153
		public IEnumerator GetEnumerator1()
		{
			return new o_00_o_O(this.O_OoO.O___.);
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x0007FF60 File Offset: 0x0007E160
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

		// Token: 0x040007C5 RID: 1989
		private System.Windows.Forms.ListView.ColumnHeaderCollection <<EMPTY_NAME>>;

		// Token: 0x040007C6 RID: 1990
		private O0o__o_0O_ <<EMPTY_NAME>>;
	}
}
