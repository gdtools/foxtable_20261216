using System;
using System.Collections;
using System.ComponentModel;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000025 RID: 37
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ContextMenuEnumerator : IEnumerator
	{
		// Token: 0x06000127 RID: 295 RVA: 0x0000395A File Offset: 0x00001B5A
		public ContextMenuEnumerator(ContextMenuCollection A_0)
		{
			this.OO._0. = -1;
			this.OO._0. = A_0;
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00003970 File Offset: 0x00001B70
		public object Current
		{
			get
			{
				return this.OO._0.[this.OO._0.];
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00003984 File Offset: 0x00001B84
		public bool MoveNext()
		{
			this.OO._0.++;
			return this.OO._0. < this.OO._0..Count;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000039B9 File Offset: 0x00001BB9
		public void Reset()
		{
			this.OO._0. = -1;
		}

		// Token: 0x0400003C RID: 60
		private ContextMenuCollection <<EMPTY_NAME>>;

		// Token: 0x0400003D RID: 61
		private int <<EMPTY_NAME>>;
	}
}
