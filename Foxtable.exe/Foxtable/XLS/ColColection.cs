using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004F1 RID: 1265
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ColColection : IEnumerable<Col>
	{
		// Token: 0x0600530F RID: 21263 RVA: 0x00255D17 File Offset: 0x00253F17
		public ColColection(XLColumnCollection A_0)
		{
			this.OoO._0_O. = A_0;
		}

		// Token: 0x17001215 RID: 4629
		// (get) Token: 0x06005310 RID: 21264 RVA: 0x00255D26 File Offset: 0x00253F26
		public int Count
		{
			get
			{
				return this.OoO._0_O..Count;
			}
		}

		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x06005311 RID: 21265 RVA: 0x00255D33 File Offset: 0x00253F33
		// (set) Token: 0x06005312 RID: 21266 RVA: 0x00255D40 File Offset: 0x00253F40
		public int Frozen
		{
			get
			{
				return this.OoO._0_O..Frozen;
			}
			set
			{
				this.OoO._0_O..Frozen = value;
			}
		}

		// Token: 0x17001217 RID: 4631
		public Col this[int Index]
		{
			get
			{
				return new Col(this.OoO._0_O.[Index]);
			}
		}

		// Token: 0x06005314 RID: 21268 RVA: 0x00255D61 File Offset: 0x00253F61
		public void Clear()
		{
			this.OoO._0_O..Clear();
		}

		// Token: 0x06005315 RID: 21269 RVA: 0x00255D6E File Offset: 0x00253F6E
		public Col Add()
		{
			return new Col(this.OoO._0_O..Add());
		}

		// Token: 0x06005316 RID: 21270 RVA: 0x00255D80 File Offset: 0x00253F80
		public Col Insert(int Index)
		{
			return new Col(this.OoO._0_O..Insert(Index));
		}

		// Token: 0x06005317 RID: 21271 RVA: 0x00255D93 File Offset: 0x00253F93
		public void Remove(Col Col)
		{
			this.OoO._0_O..Remove(Col.OoO._0_O.);
		}

		// Token: 0x06005318 RID: 21272 RVA: 0x00255DA7 File Offset: 0x00253FA7
		public void RemoveAt(int Index)
		{
			this.OoO._0_O..RemoveAt(Index);
		}

		// Token: 0x06005319 RID: 21273 RVA: 0x00255DB6 File Offset: 0x00253FB6
		public IEnumerator<Col> GetEnumerator()
		{
			return new a(this.OoO._0_O.);
		}

		// Token: 0x0600531A RID: 21274 RVA: 0x00255DC3 File Offset: 0x00253FC3
		public IEnumerator GetEnumerator1()
		{
			return new a(this.OoO._0_O.);
		}

		// Token: 0x0400227E RID: 8830
		private XLColumnCollection <<EMPTY_NAME>>;
	}
}
