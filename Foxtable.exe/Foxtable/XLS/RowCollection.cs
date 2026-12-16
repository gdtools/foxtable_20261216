using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004FB RID: 1275
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RowCollection : IEnumerable<Row>
	{
		// Token: 0x0600536B RID: 21355 RVA: 0x00256541 File Offset: 0x00254741
		public RowCollection(XLRowCollection A_0)
		{
			this.O.O_oo0o0_0o. = A_0;
		}

		// Token: 0x17001239 RID: 4665
		// (get) Token: 0x0600536C RID: 21356 RVA: 0x00256550 File Offset: 0x00254750
		public int Count
		{
			get
			{
				return this.O.O_oo0o0_0o..Count;
			}
		}

		// Token: 0x1700123A RID: 4666
		// (get) Token: 0x0600536D RID: 21357 RVA: 0x0025655D File Offset: 0x0025475D
		// (set) Token: 0x0600536E RID: 21358 RVA: 0x0025656A File Offset: 0x0025476A
		public int Frozen
		{
			get
			{
				return this.O.O_oo0o0_0o..Frozen;
			}
			set
			{
				this.O.O_oo0o0_0o..Frozen = value;
			}
		}

		// Token: 0x1700123B RID: 4667
		public Row this[int Index]
		{
			get
			{
				return new Row(this.O.O_oo0o0_0o.[Index]);
			}
		}

		// Token: 0x06005370 RID: 21360 RVA: 0x0025658B File Offset: 0x0025478B
		public void Clear()
		{
			this.O.O_oo0o0_0o..Clear();
		}

		// Token: 0x06005371 RID: 21361 RVA: 0x00256598 File Offset: 0x00254798
		public Row Add()
		{
			return new Row(this.O.O_oo0o0_0o..Add());
		}

		// Token: 0x06005372 RID: 21362 RVA: 0x002565AA File Offset: 0x002547AA
		public Row Insert(int Index)
		{
			return new Row(this.O.O_oo0o0_0o..Insert(Index));
		}

		// Token: 0x06005373 RID: 21363 RVA: 0x002565BD File Offset: 0x002547BD
		public void Remove(Row Row)
		{
			this.O.O_oo0o0_0o..Remove(Row.O.O_oo0o0_0o.);
		}

		// Token: 0x06005374 RID: 21364 RVA: 0x002565D1 File Offset: 0x002547D1
		public void RemoveAt(int Index)
		{
			this.O.O_oo0o0_0o..RemoveAt(Index);
		}

		// Token: 0x06005375 RID: 21365 RVA: 0x002565E0 File Offset: 0x002547E0
		public IEnumerator<Row> GetEnumerator()
		{
			return new c(this.O.O_oo0o0_0o.);
		}

		// Token: 0x06005376 RID: 21366 RVA: 0x002565ED File Offset: 0x002547ED
		public IEnumerator GetEnumerator1()
		{
			return new c(this.O.O_oo0o0_0o.);
		}

		// Token: 0x040022A1 RID: 8865
		private XLRowCollection <<EMPTY_NAME>>;
	}
}
