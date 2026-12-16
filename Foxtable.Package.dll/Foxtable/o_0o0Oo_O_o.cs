using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x0200041F RID: 1055
	internal class o_0o0Oo_O_o : O0O0_O__0Ooo
	{
		// Token: 0x0600461D RID: 17949 RVA: 0x001C5AA1 File Offset: 0x001C3CA1
		internal o_0o0Oo_O_o(C1NavBarPanel A_0)
		{
			this.oooOO.00_0_o. = (C1NavBar)A_0.Parent;
			this.oooOO.00_0_o. = A_0;
			this.oooOO.00_0_o. = this.oooOO.00_0_o..Panels.IndexOf(this.oooOO.00_0_o.);
		}

		// Token: 0x0600461E RID: 17950 RVA: 0x001C5ADD File Offset: 0x001C3CDD
		internal void <<EMPTY_NAME>>()
		{
			this.oooOO.00_0_o..Panels.Insert(this.oooOO.00_0_o., this.oooOO.00_0_o.);
			this.oooOO.00_0_o..o0Oo0.OO__0O.();
			this.oooOO.00_0_o..SelectedButton = this.oooOO.00_0_o..Button;
		}

		// Token: 0x04001C87 RID: 7303
		private C1NavBar <<EMPTY_NAME>>;

		// Token: 0x04001C88 RID: 7304
		private C1NavBarPanel <<EMPTY_NAME>>;

		// Token: 0x04001C89 RID: 7305
		private int <<EMPTY_NAME>>;

		// Token: 0x04001C8A RID: 7306
		internal OO0_0__O0O <<EMPTY_NAME>>;
	}
}
