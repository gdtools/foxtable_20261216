using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x02000098 RID: 152
	[ComVisible(true)]
	public class SubtotalGroupCollection : IEnumerable<SubtotalGroup>
	{
		// Token: 0x06000599 RID: 1433 RVA: 0x0001D5FD File Offset: 0x0001B7FD
		public SubtotalGroupCollection()
		{
			this.OoOo.0_o0o. = new List<SubtotalGroup>();
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0001D610 File Offset: 0x0001B810
		public void Add(SubtotalGroup item)
		{
			this.OoOo.0_o0o..Add(item);
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x0001D61E File Offset: 0x0001B81E
		public int Count
		{
			get
			{
				return this.OoOo.0_o0o..Count;
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0001D62B File Offset: 0x0001B82B
		public void Clear()
		{
			this.OoOo.0_o0o..Clear();
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0001D638 File Offset: 0x0001B838
		public IEnumerator<SubtotalGroup> GetEnumerator()
		{
			return (IEnumerator<SubtotalGroup>)this.OoOo.0_o0o..GetEnumerator();
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0001D64F File Offset: 0x0001B84F
		IEnumerator IEnumerable.IEnumerable_GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000172 RID: 370
		public SubtotalGroup this[int A_0]
		{
			get
			{
				return this.OoOo.0_o0o.[A_0];
			}
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0001D665 File Offset: 0x0001B865
		public void AddRange(IEnumerable<SubtotalGroup> items)
		{
			this.OoOo.0_o0o..AddRange(items);
		}

		// Token: 0x0400014F RID: 335
		private List<SubtotalGroup> <<EMPTY_NAME>>;
	}
}
