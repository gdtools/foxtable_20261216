using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x02000434 RID: 1076
	internal class oO00__ : O0O0_O__0Ooo
	{
		// Token: 0x060048D7 RID: 18647 RVA: 0x001F5AB4 File Offset: 0x001F3CB4
		internal oO00__(C1NavBarPanel A_0)
		{
			this.O.__0O_00O. = (C1NavBar)A_0.Parent;
			this.oO0.__OO0__ooo. = A_0;
			this.O.__0O_00O. = this.O.__0O_00O..Panels.IndexOf(this.oO0.__OO0__ooo.);
		}

		// Token: 0x060048D8 RID: 18648 RVA: 0x001F5AF0 File Offset: 0x001F3CF0
		internal void <<EMPTY_NAME>>()
		{
			this.O.__0O_00O..Panels.Insert(this.O.__0O_00O., this.oO0.__OO0__ooo.);
			this.O.__0O_00O..SelectedButton = this.oO0.__OO0__ooo..Button;
		}

		// Token: 0x04001D6E RID: 7534
		private C1NavBar <<EMPTY_NAME>>;

		// Token: 0x04001D6F RID: 7535
		private C1NavBarPanel <<EMPTY_NAME>>;

		// Token: 0x04001D70 RID: 7536
		private int <<EMPTY_NAME>>;
	}
}
