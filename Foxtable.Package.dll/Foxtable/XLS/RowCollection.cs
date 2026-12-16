using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004E8 RID: 1256
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RowCollection : IEnumerable<Row>
	{
		// Token: 0x06005081 RID: 20609 RVA: 0x00219689 File Offset: 0x00217889
		public RowCollection(XLRowCollection A_0)
		{
			this.O.O_oo0o0_0o. = A_0;
		}

		// Token: 0x17001234 RID: 4660
		// (get) Token: 0x06005082 RID: 20610 RVA: 0x00219698 File Offset: 0x00217898
		public int Count
		{
			get
			{
				return this.O.O_oo0o0_0o..Count;
			}
		}

		// Token: 0x17001235 RID: 4661
		// (get) Token: 0x06005083 RID: 20611 RVA: 0x002196A5 File Offset: 0x002178A5
		// (set) Token: 0x06005084 RID: 20612 RVA: 0x002196B2 File Offset: 0x002178B2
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

		// Token: 0x17001236 RID: 4662
		public Row this[int Index]
		{
			get
			{
				return new Row(this.O.O_oo0o0_0o.[Index]);
			}
		}

		// Token: 0x06005086 RID: 20614 RVA: 0x002196D3 File Offset: 0x002178D3
		public void Clear()
		{
			this.O.O_oo0o0_0o..Clear();
		}

		// Token: 0x06005087 RID: 20615 RVA: 0x002196E0 File Offset: 0x002178E0
		public Row Add()
		{
			return new Row(this.O.O_oo0o0_0o..Add());
		}

		// Token: 0x06005088 RID: 20616 RVA: 0x002196F2 File Offset: 0x002178F2
		public Row Insert(int Index)
		{
			return new Row(this.O.O_oo0o0_0o..Insert(Index));
		}

		// Token: 0x06005089 RID: 20617 RVA: 0x00219705 File Offset: 0x00217905
		public void Remove(Row Row)
		{
			this.O.O_oo0o0_0o..Remove(Row.O.O_oo0o0_0o.);
		}

		// Token: 0x0600508A RID: 20618 RVA: 0x00219719 File Offset: 0x00217919
		public void RemoveAt(int Index)
		{
			this.O.O_oo0o0_0o..RemoveAt(Index);
		}

		// Token: 0x0600508B RID: 20619 RVA: 0x00219728 File Offset: 0x00217928
		public IEnumerator<Row> GetEnumerator()
		{
			return new c(this.O.O_oo0o0_0o.);
		}

		// Token: 0x0600508C RID: 20620 RVA: 0x00219735 File Offset: 0x00217935
		public IEnumerator GetEnumerator1()
		{
			return new c(this.O.O_oo0o0_0o.);
		}

		// Token: 0x040021AF RID: 8623
		private XLRowCollection <<EMPTY_NAME>>;
	}
}
