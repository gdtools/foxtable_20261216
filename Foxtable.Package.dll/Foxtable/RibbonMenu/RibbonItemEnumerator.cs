using System;
using System.Collections;
using System.ComponentModel;

namespace Foxtable.RibbonMenu
{
	// Token: 0x0200002C RID: 44
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonItemEnumerator : IEnumerator
	{
		// Token: 0x0600015C RID: 348 RVA: 0x00003F16 File Offset: 0x00002116
		public RibbonItemEnumerator(RibbonItemCollection A_0)
		{
			this.oOoO_0o_o00._. = -1;
			this.oOoO_0o_o00._. = A_0;
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00003F2C File Offset: 0x0000212C
		public object Current
		{
			get
			{
				return this.oOoO_0o_o00._.[this.oOoO_0o_o00._.];
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00003F40 File Offset: 0x00002140
		public bool MoveNext()
		{
			this.oOoO_0o_o00._.++;
			return this.oOoO_0o_o00._. < this.oOoO_0o_o00._..Count;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00003F75 File Offset: 0x00002175
		public void Reset()
		{
			this.oOoO_0o_o00._. = -1;
		}

		// Token: 0x04000048 RID: 72
		private RibbonItemCollection <<EMPTY_NAME>>;

		// Token: 0x04000049 RID: 73
		private int <<EMPTY_NAME>>;
	}
}
