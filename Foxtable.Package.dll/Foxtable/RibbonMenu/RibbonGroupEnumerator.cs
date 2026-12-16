using System;
using System.Collections;
using System.ComponentModel;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000030 RID: 48
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonGroupEnumerator : IEnumerator
	{
		// Token: 0x06000180 RID: 384 RVA: 0x000046E1 File Offset: 0x000028E1
		public RibbonGroupEnumerator(RibbonGroupCollection A_0)
		{
			this.o_0O.O_ooo_O0. = -1;
			this.o_0O.O_ooo_O0. = A_0;
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000181 RID: 385 RVA: 0x000046F7 File Offset: 0x000028F7
		public object Current
		{
			get
			{
				return this.o_0O.O_ooo_O0.[this.o_0O.O_ooo_O0.];
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000470C File Offset: 0x0000290C
		public bool MoveNext()
		{
			this.o_0O.O_ooo_O0.++;
			return this.o_0O.O_ooo_O0. < this.o_0O.O_ooo_O0..Count;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00004741 File Offset: 0x00002941
		public void Reset()
		{
			this.o_0O.O_ooo_O0. = -1;
		}

		// Token: 0x0400004F RID: 79
		private RibbonGroupCollection <<EMPTY_NAME>>;

		// Token: 0x04000050 RID: 80
		private int <<EMPTY_NAME>>;
	}
}
