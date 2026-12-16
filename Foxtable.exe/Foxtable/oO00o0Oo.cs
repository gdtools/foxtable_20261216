using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x0200042C RID: 1068
	internal class oO00o0Oo : O0O0_O__0Ooo
	{
		// Token: 0x060048C5 RID: 18629 RVA: 0x001F549A File Offset: 0x001F369A
		internal oO00o0Oo(C1DockingTabPage A_0)
		{
			this.O_.o0. = (C1DockingTab)A_0.Parent;
			this.O_.o0. = A_0;
		}

		// Token: 0x060048C6 RID: 18630 RVA: 0x001F54BA File Offset: 0x001F36BA
		internal void <<EMPTY_NAME>>()
		{
			this.O_.o0..TabPages.Remove(this.O_.o0.);
		}

		// Token: 0x04001D53 RID: 7507
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04001D54 RID: 7508
		private C1DockingTabPage <<EMPTY_NAME>>;
	}
}
