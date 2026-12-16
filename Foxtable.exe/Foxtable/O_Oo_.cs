using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200017E RID: 382
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O_Oo_ : IEnumerator<Strip>
	{
		// Token: 0x06001234 RID: 4660 RVA: 0x00080C19 File Offset: 0x0007EE19
		public O_Oo_(List<ToolStrip> A_0, Foxtable.WinForm.Form A_1)
		{
			this.OoOOo.o. = -1;
			this.OoOOo.o. = false;
			this.OoOOo.o. = A_0;
			this.OoOOo.o. = A_1;
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x00080C3D File Offset: 0x0007EE3D
		public Strip <<EMPTY_NAME>>()
		{
			return new Strip(this.OoOOo.o.[this.OoOOo.o.], this.OoOOo.o.);
		}

		// Token: 0x06001236 RID: 4662 RVA: 0x00080C5B File Offset: 0x0007EE5B
		public object <<EMPTY_NAME>>()
		{
			return new Strip(this.OoOOo.o.[this.OoOOo.o.], this.OoOOo.o.);
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x00080C7C File Offset: 0x0007EE7C
		public bool <<EMPTY_NAME>>()
		{
			this.OoOOo.o.++;
			return this.OoOOo.o. < this.OoOOo.o..Count;
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x00080CB1 File Offset: 0x0007EEB1
		public void <<EMPTY_NAME>>()
		{
			this.OoOOo.o. = -1;
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x00080CBA File Offset: 0x0007EEBA
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (!this.OoOOo.o.)
			{
			}
			this.OoOOo.o. = true;
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x00080CCD File Offset: 0x0007EECD
		public void <<EMPTY_NAME>>()
		{
			this.OoOOo.o.(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040006FA RID: 1786
		private List<ToolStrip> <<EMPTY_NAME>>;

		// Token: 0x040006FB RID: 1787
		private int <<EMPTY_NAME>>;

		// Token: 0x040006FC RID: 1788
		internal Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x040006FD RID: 1789
		private bool <<EMPTY_NAME>>;
	}
}
