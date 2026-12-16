using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Ribbon;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000031 RID: 49
	[o_00__("2483")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class RibbonGroupCollection : IEnumerable
	{
		// Token: 0x06000184 RID: 388 RVA: 0x0000474A File Offset: 0x0000294A
		public RibbonGroupCollection(RibbonGroupCollection A_0)
		{
			this.o_0O.O_ooo_O0. = A_0;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00004759 File Offset: 0x00002959
		public void Add(Group Group)
		{
			this.o_0O.O_ooo_O0..Add(Group.ooO0O0o.O.);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000476D File Offset: 0x0000296D
		public void Insert(int Index, Group Group)
		{
			this.o_0O.O_ooo_O0..Insert(Index, Group.ooO0O0o.O.);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00004781 File Offset: 0x00002981
		public void Remove(Group Group)
		{
			this.o_0O.O_ooo_O0..Remove(Group.ooO0O0o.O.);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00004794 File Offset: 0x00002994
		public void RemoveAt(int Index)
		{
			this.o_0O.O_ooo_O0..RemoveAt(Index);
		}

		// Token: 0x170000AE RID: 174
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Group this[object A_0]
		{
			get
			{
				Group result;
				if (A_0 is string)
				{
					result = this[Conversions.ToString(A_0)];
				}
				else
				{
					result = this[Conversions.ToInteger(A_0)];
				}
				return result;
			}
		}

		// Token: 0x170000AF RID: 175
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Group this[int A_0]
		{
			get
			{
				Group result;
				if (A_0 < 0 | A_0 > this.o_0O.O_ooo_O0..Count - 1)
				{
					result = null;
				}
				else
				{
					result = new Group(this.o_0O.O_ooo_O0.[A_0]);
				}
				return result;
			}
		}

		// Token: 0x170000B0 RID: 176
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Group this[string A_0]
		{
			get
			{
				Group result;
				if (this.o_0O.O_ooo_O0..Contains(A_0))
				{
					result = this[this.o_0O.O_ooo_O0..IndexOf(this.o_0O.O_ooo_O0.[A_0])];
				}
				else
				{
					MessageBox.Show("菜单中不存在名为\"" + A_0 + "\"的功能组！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					result = null;
				}
				return result;
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00004870 File Offset: 0x00002A70
		public void Clear()
		{
			this.o_0O.O_ooo_O0..Clear();
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600018D RID: 397 RVA: 0x0000487D File Offset: 0x00002A7D
		public int Count
		{
			get
			{
				return this.o_0O.O_ooo_O0..Count;
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000488A File Offset: 0x00002A8A
		public bool Contains(string Name)
		{
			return this.o_0O.O_ooo_O0..Contains(Name);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00004898 File Offset: 0x00002A98
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Contains(Group g)
		{
			return this.o_0O.O_ooo_O0..Contains(g.ooO0O0o.O.);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x000048AB File Offset: 0x00002AAB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator()
		{
			return new RibbonGroupEnumerator(this);
		}

		// Token: 0x04000051 RID: 81
		private RibbonGroupCollection <<EMPTY_NAME>>;
	}
}
