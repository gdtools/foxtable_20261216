using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x0200041C RID: 1052
	internal class oO00o0Oo : O0O0_O__0Ooo
	{
		// Token: 0x06004616 RID: 17942 RVA: 0x001C57AE File Offset: 0x001C39AE
		internal oO00o0Oo(C1DockingTabPage A_0)
		{
			this.O_.o0. = (C1DockingTab)A_0.Parent;
			this.O_.o0. = A_0;
		}

		// Token: 0x06004617 RID: 17943 RVA: 0x001C57CE File Offset: 0x001C39CE
		internal void <<EMPTY_NAME>>()
		{
			this.O_.o0..TabPages.Remove(this.O_.o0.);
		}

		// Token: 0x04001C7E RID: 7294
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04001C7F RID: 7295
		private C1DockingTabPage <<EMPTY_NAME>>;
	}
}
