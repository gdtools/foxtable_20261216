using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004DE RID: 1246
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ColColection : IEnumerable<Col>
	{
		// Token: 0x06005025 RID: 20517 RVA: 0x00218E5F File Offset: 0x0021705F
		public ColColection(XLColumnCollection A_0)
		{
			this.OoO._0_O. = A_0;
		}

		// Token: 0x17001210 RID: 4624
		// (get) Token: 0x06005026 RID: 20518 RVA: 0x00218E6E File Offset: 0x0021706E
		public int Count
		{
			get
			{
				return this.OoO._0_O..Count;
			}
		}

		// Token: 0x17001211 RID: 4625
		// (get) Token: 0x06005027 RID: 20519 RVA: 0x00218E7B File Offset: 0x0021707B
		// (set) Token: 0x06005028 RID: 20520 RVA: 0x00218E88 File Offset: 0x00217088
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

		// Token: 0x17001212 RID: 4626
		public Col this[int Index]
		{
			get
			{
				return new Col(this.OoO._0_O.[Index]);
			}
		}

		// Token: 0x0600502A RID: 20522 RVA: 0x00218EA9 File Offset: 0x002170A9
		public void Clear()
		{
			this.OoO._0_O..Clear();
		}

		// Token: 0x0600502B RID: 20523 RVA: 0x00218EB6 File Offset: 0x002170B6
		public Col Add()
		{
			return new Col(this.OoO._0_O..Add());
		}

		// Token: 0x0600502C RID: 20524 RVA: 0x00218EC8 File Offset: 0x002170C8
		public Col Insert(int Index)
		{
			return new Col(this.OoO._0_O..Insert(Index));
		}

		// Token: 0x0600502D RID: 20525 RVA: 0x00218EDB File Offset: 0x002170DB
		public void Remove(Col Col)
		{
			this.OoO._0_O..Remove(Col.OoO._0_O.);
		}

		// Token: 0x0600502E RID: 20526 RVA: 0x00218EEF File Offset: 0x002170EF
		public void RemoveAt(int Index)
		{
			this.OoO._0_O..RemoveAt(Index);
		}

		// Token: 0x0600502F RID: 20527 RVA: 0x00218EFE File Offset: 0x002170FE
		public IEnumerator<Col> GetEnumerator()
		{
			return new a(this.OoO._0_O.);
		}

		// Token: 0x06005030 RID: 20528 RVA: 0x00218F0B File Offset: 0x0021710B
		public IEnumerator GetEnumerator1()
		{
			return new a(this.OoO._0_O.);
		}

		// Token: 0x0400218C RID: 8588
		private XLColumnCollection <<EMPTY_NAME>>;
	}
}
