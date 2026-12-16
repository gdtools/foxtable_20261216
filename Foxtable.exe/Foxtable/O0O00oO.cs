using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x02000435 RID: 1077
	internal class O0O00oO : O0O0_O__0Ooo
	{
		// Token: 0x060048D9 RID: 18649 RVA: 0x001F5B24 File Offset: 0x001F3D24
		internal O0O00oO(C1DockingTabPage A_0)
		{
			this.oO0.__OO0__ooo. = (C1DockingTab)A_0.Parent;
			this.oO0.__OO0__ooo. = A_0;
			this.oO0.__OO0__ooo. = this.oO0.__OO0__ooo..TabPages.IndexOf(this.oO0.__OO0__ooo.);
		}

		// Token: 0x060048DA RID: 18650 RVA: 0x001F5B60 File Offset: 0x001F3D60
		internal void <<EMPTY_NAME>>()
		{
			this.oO0.__OO0__ooo..TabPages.Insert(this.oO0.__OO0__ooo., this.oO0.__OO0__ooo.);
			this.oO0.__OO0__ooo..SelectedTab = this.oO0.__OO0__ooo.;
		}

		// Token: 0x04001D71 RID: 7537
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04001D72 RID: 7538
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x04001D73 RID: 7539
		private int <<EMPTY_NAME>>;
	}
}
