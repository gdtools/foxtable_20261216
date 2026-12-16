using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000171 RID: 369
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O_Oo_ : IEnumerator<Strip>
	{
		// Token: 0x0600112E RID: 4398 RVA: 0x0006B7E5 File Offset: 0x000699E5
		public O_Oo_(List<ToolStrip> A_0, Foxtable.WinForm.Form A_1)
		{
			this.OoOOo.o. = -1;
			this.OoOOo.o. = false;
			this.OoOOo.o. = A_0;
			this.OoOOo.o. = A_1;
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x0006B809 File Offset: 0x00069A09
		public Strip <<EMPTY_NAME>>()
		{
			return new Strip(this.OoOOo.o.[this.OoOOo.o.], this.OoOOo.o.);
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x0006B827 File Offset: 0x00069A27
		public object <<EMPTY_NAME>>()
		{
			return new Strip(this.OoOOo.o.[this.OoOOo.o.], this.OoOOo.o.);
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x0006B848 File Offset: 0x00069A48
		public bool <<EMPTY_NAME>>()
		{
			this.OoOOo.o.++;
			return this.OoOOo.o. < this.OoOOo.o..Count;
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x0006B87D File Offset: 0x00069A7D
		public void <<EMPTY_NAME>>()
		{
			this.OoOOo.o. = -1;
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x0006B886 File Offset: 0x00069A86
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (!this.OoOOo.o.)
			{
			}
			this.OoOOo.o. = true;
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x0006B899 File Offset: 0x00069A99
		public void <<EMPTY_NAME>>()
		{
			this.OoOOo.o.(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000686 RID: 1670
		private List<ToolStrip> <<EMPTY_NAME>>;

		// Token: 0x04000687 RID: 1671
		private int <<EMPTY_NAME>>;

		// Token: 0x04000688 RID: 1672
		internal Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x04000689 RID: 1673
		private bool <<EMPTY_NAME>>;
	}
}
