using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000174 RID: 372
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ooO : IEnumerator<StripItem>
	{
		// Token: 0x06001160 RID: 4448 RVA: 0x0006BFD5 File Offset: 0x0006A1D5
		public ooO(ToolStripItemCollection A_0, Foxtable.WinForm.Form A_1)
		{
			this.O_o.oO_o_o. = -1;
			this.O_o.oO_o_o. = false;
			this.O_o.oO_o_o. = A_0;
			this.OOo.0_0OO. = A_1;
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x0006BFF9 File Offset: 0x0006A1F9
		public StripItem <<EMPTY_NAME>>()
		{
			return new StripItem(this.O_o.oO_o_o.[this.O_o.oO_o_o.], this.OOo.0_0OO.);
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x0006C017 File Offset: 0x0006A217
		public object <<EMPTY_NAME>>()
		{
			return new StripItem(this.O_o.oO_o_o.[this.O_o.oO_o_o.], this.OOo.0_0OO.);
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x0006C038 File Offset: 0x0006A238
		public bool <<EMPTY_NAME>>()
		{
			this.O_o.oO_o_o.++;
			return this.O_o.oO_o_o. < this.O_o.oO_o_o..Count;
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x0006C06D File Offset: 0x0006A26D
		public void <<EMPTY_NAME>>()
		{
			this.O_o.oO_o_o. = -1;
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x0006C076 File Offset: 0x0006A276
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (!this.O_o.oO_o_o.)
			{
			}
			this.O_o.oO_o_o. = true;
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x0006C089 File Offset: 0x0006A289
		public void <<EMPTY_NAME>>()
		{
			this.OOo.0_0OO.(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400068E RID: 1678
		private ToolStripItemCollection <<EMPTY_NAME>>;

		// Token: 0x0400068F RID: 1679
		private int <<EMPTY_NAME>>;

		// Token: 0x04000690 RID: 1680
		private Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x04000691 RID: 1681
		private bool <<EMPTY_NAME>>;
	}
}
