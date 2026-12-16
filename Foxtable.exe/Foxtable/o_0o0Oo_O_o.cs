using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x0200042F RID: 1071
	internal class o_0o0Oo_O_o : O0O0_O__0Ooo
	{
		// Token: 0x060048CC RID: 18636 RVA: 0x001F578D File Offset: 0x001F398D
		internal o_0o0Oo_O_o(C1NavBarPanel A_0)
		{
			this.oooOO.00_0_o. = (C1NavBar)A_0.Parent;
			this.oooOO.00_0_o. = A_0;
			this.oooOO.00_0_o. = this.oooOO.00_0_o..Panels.IndexOf(this.oooOO.00_0_o.);
		}

		// Token: 0x060048CD RID: 18637 RVA: 0x001F57C9 File Offset: 0x001F39C9
		internal void <<EMPTY_NAME>>()
		{
			this.oooOO.00_0_o..Panels.Insert(this.oooOO.00_0_o., this.oooOO.00_0_o.);
			this.oooOO.00_0_o..o0Oo0.OO__0O.();
			this.oooOO.00_0_o..SelectedButton = this.oooOO.00_0_o..Button;
		}

		// Token: 0x04001D5C RID: 7516
		private C1NavBar <<EMPTY_NAME>>;

		// Token: 0x04001D5D RID: 7517
		private C1NavBarPanel <<EMPTY_NAME>>;

		// Token: 0x04001D5E RID: 7518
		private int <<EMPTY_NAME>>;

		// Token: 0x04001D5F RID: 7519
		internal OO0_0__O0O <<EMPTY_NAME>>;
	}
}
