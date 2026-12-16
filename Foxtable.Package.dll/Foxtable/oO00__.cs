using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x02000424 RID: 1060
	internal class oO00__ : O0O0_O__0Ooo
	{
		// Token: 0x06004628 RID: 17960 RVA: 0x001C5DC8 File Offset: 0x001C3FC8
		internal oO00__(C1NavBarPanel A_0)
		{
			this.O.__0O_00O. = (C1NavBar)A_0.Parent;
			this.oO0.__OO0__ooo. = A_0;
			this.O.__0O_00O. = this.O.__0O_00O..Panels.IndexOf(this.oO0.__OO0__ooo.);
		}

		// Token: 0x06004629 RID: 17961 RVA: 0x001C5E04 File Offset: 0x001C4004
		internal void <<EMPTY_NAME>>()
		{
			this.O.__0O_00O..Panels.Insert(this.O.__0O_00O., this.oO0.__OO0__ooo.);
			this.O.__0O_00O..SelectedButton = this.oO0.__OO0__ooo..Button;
		}

		// Token: 0x04001C99 RID: 7321
		private C1NavBar <<EMPTY_NAME>>;

		// Token: 0x04001C9A RID: 7322
		private C1NavBarPanel <<EMPTY_NAME>>;

		// Token: 0x04001C9B RID: 7323
		private int <<EMPTY_NAME>>;
	}
}
