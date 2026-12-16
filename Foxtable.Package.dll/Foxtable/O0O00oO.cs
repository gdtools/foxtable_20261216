using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x02000425 RID: 1061
	internal class O0O00oO : O0O0_O__0Ooo
	{
		// Token: 0x0600462A RID: 17962 RVA: 0x001C5E38 File Offset: 0x001C4038
		internal O0O00oO(C1DockingTabPage A_0)
		{
			this.oO0.__OO0__ooo. = (C1DockingTab)A_0.Parent;
			this.oO0.__OO0__ooo. = A_0;
			this.oO0.__OO0__ooo. = this.oO0.__OO0__ooo..TabPages.IndexOf(this.oO0.__OO0__ooo.);
		}

		// Token: 0x0600462B RID: 17963 RVA: 0x001C5E74 File Offset: 0x001C4074
		internal void <<EMPTY_NAME>>()
		{
			this.oO0.__OO0__ooo..TabPages.Insert(this.oO0.__OO0__ooo., this.oO0.__OO0__ooo.);
			this.oO0.__OO0__ooo..SelectedTab = this.oO0.__OO0__ooo.;
		}

		// Token: 0x04001C9C RID: 7324
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04001C9D RID: 7325
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x04001C9E RID: 7326
		private int <<EMPTY_NAME>>;
	}
}
