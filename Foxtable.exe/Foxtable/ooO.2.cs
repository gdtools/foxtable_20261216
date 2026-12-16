using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000181 RID: 385
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ooO : IEnumerator<StripItem>
	{
		// Token: 0x06001266 RID: 4710 RVA: 0x00081409 File Offset: 0x0007F609
		public ooO(ToolStripItemCollection A_0, Foxtable.WinForm.Form A_1)
		{
			this.O_o.oO_o_o. = -1;
			this.O_o.oO_o_o. = false;
			this.O_o.oO_o_o. = A_0;
			this.OOo.0_0OO. = A_1;
		}

		// Token: 0x06001267 RID: 4711 RVA: 0x0008142D File Offset: 0x0007F62D
		public StripItem <<EMPTY_NAME>>()
		{
			return new StripItem(this.O_o.oO_o_o.[this.O_o.oO_o_o.], this.OOo.0_0OO.);
		}

		// Token: 0x06001268 RID: 4712 RVA: 0x0008144B File Offset: 0x0007F64B
		public object <<EMPTY_NAME>>()
		{
			return new StripItem(this.O_o.oO_o_o.[this.O_o.oO_o_o.], this.OOo.0_0OO.);
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x0008146C File Offset: 0x0007F66C
		public bool <<EMPTY_NAME>>()
		{
			this.O_o.oO_o_o.++;
			return this.O_o.oO_o_o. < this.O_o.oO_o_o..Count;
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x000814A1 File Offset: 0x0007F6A1
		public void <<EMPTY_NAME>>()
		{
			this.O_o.oO_o_o. = -1;
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x000814AA File Offset: 0x0007F6AA
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (!this.O_o.oO_o_o.)
			{
			}
			this.O_o.oO_o_o. = true;
		}

		// Token: 0x0600126C RID: 4716 RVA: 0x000814BD File Offset: 0x0007F6BD
		public void <<EMPTY_NAME>>()
		{
			this.OOo.0_0OO.(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000702 RID: 1794
		private ToolStripItemCollection <<EMPTY_NAME>>;

		// Token: 0x04000703 RID: 1795
		private int <<EMPTY_NAME>>;

		// Token: 0x04000704 RID: 1796
		private Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x04000705 RID: 1797
		private bool <<EMPTY_NAME>>;
	}
}
