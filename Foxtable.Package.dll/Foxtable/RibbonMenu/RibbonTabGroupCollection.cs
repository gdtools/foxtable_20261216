using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Ribbon;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000035 RID: 53
	[ComVisible(true)]
	[o_00__("3088")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonTabGroupCollection : IEnumerable
	{
		// Token: 0x060001BC RID: 444 RVA: 0x00004D13 File Offset: 0x00002F13
		public RibbonTabGroupCollection(RibbonTabGroupCollection A_0)
		{
			this.o._0oO. = A_0;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00004D22 File Offset: 0x00002F22
		public void Add(TabGroup tabGroup)
		{
			this.o._0oO..Add(tabGroup.RibbonTabGroup);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00004D36 File Offset: 0x00002F36
		public void Insert(int Index, TabGroup tabGroup)
		{
			this.o._0oO..Insert(Index, tabGroup.RibbonTabGroup);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00004D4A File Offset: 0x00002F4A
		public void Remove(TabGroup tabGroup)
		{
			if (this.o._0oO..Contains(tabGroup.RibbonTabGroup))
			{
				this.o._0oO..Remove(tabGroup.RibbonTabGroup);
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00004D70 File Offset: 0x00002F70
		public void Remove(string tgpName)
		{
			if (this.o._0oO..Contains(tgpName))
			{
				this.o._0oO..Remove(this.o._0oO.[tgpName]);
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00004D97 File Offset: 0x00002F97
		public void RemoveAt(int Index)
		{
			this.o._0oO..RemoveAt(Index);
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x00004DA5 File Offset: 0x00002FA5
		public int Count
		{
			get
			{
				return this.o._0oO..Count;
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00004DB2 File Offset: 0x00002FB2
		public void Clear()
		{
			this.o._0oO..Clear();
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00004DBF File Offset: 0x00002FBF
		public bool Contains(string Name)
		{
			return this.o._0oO..Contains(Name);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00004DCD File Offset: 0x00002FCD
		public bool Contains(TabGroup g)
		{
			return this.o._0oO..Contains(g.RibbonTabGroup);
		}

		// Token: 0x170000C5 RID: 197
		[EditorBrowsable(EditorBrowsableState.Never)]
		public TabGroup this[object A_0]
		{
			get
			{
				TabGroup result;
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

		// Token: 0x170000C6 RID: 198
		public TabGroup this[int A_0]
		{
			get
			{
				TabGroup result;
				if (A_0 >= 0 && A_0 <= this.o._0oO..Count - 1)
				{
					result = new TabGroup(this.o._0oO.[A_0]);
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x170000C7 RID: 199
		public TabGroup this[string A_0]
		{
			get
			{
				TabGroup result;
				if (this.o._0oO..Contains(A_0))
				{
					result = new TabGroup(this.o._0oO.[A_0]);
				}
				else
				{
					MessageBox.Show("菜单中不存在名为\"" + A_0 + "\"的TabGroup！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					result = null;
				}
				return result;
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00004E9C File Offset: 0x0000309C
		public IEnumerator GetEnumerator()
		{
			return new RibbonTabGroupEnumerator(this);
		}

		// Token: 0x04000057 RID: 87
		private RibbonTabGroupCollection <<EMPTY_NAME>>;
	}
}
