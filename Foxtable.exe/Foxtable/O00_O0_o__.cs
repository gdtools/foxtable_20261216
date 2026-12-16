using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x0200042B RID: 1067
	internal class O00_O0_o__ : O0O0_O__0Ooo
	{
		// Token: 0x060048C3 RID: 18627 RVA: 0x001F5462 File Offset: 0x001F3662
		internal O00_O0_o__(C1NavBarPanel A_0)
		{
			this.oOoo0O0o_0.0__. = (C1NavBar)A_0.Parent;
			this.oOoo0O0o_0.0__. = A_0;
		}

		// Token: 0x060048C4 RID: 18628 RVA: 0x001F5482 File Offset: 0x001F3682
		internal void <<EMPTY_NAME>>()
		{
			this.oOoo0O0o_0.0__..Panels.Remove(this.oOoo0O0o_0.0__.);
		}

		// Token: 0x04001D51 RID: 7505
		private C1NavBar <<EMPTY_NAME>>;

		// Token: 0x04001D52 RID: 7506
		private C1NavBarPanel <<EMPTY_NAME>>;
	}
}
