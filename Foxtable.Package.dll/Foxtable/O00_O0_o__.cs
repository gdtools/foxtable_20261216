using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x0200041B RID: 1051
	internal class O00_O0_o__ : O0O0_O__0Ooo
	{
		// Token: 0x06004614 RID: 17940 RVA: 0x001C5776 File Offset: 0x001C3976
		internal O00_O0_o__(C1NavBarPanel A_0)
		{
			this.oOoo0O0o_0.0__. = (C1NavBar)A_0.Parent;
			this.oOoo0O0o_0.0__. = A_0;
		}

		// Token: 0x06004615 RID: 17941 RVA: 0x001C5796 File Offset: 0x001C3996
		internal void <<EMPTY_NAME>>()
		{
			this.oOoo0O0o_0.0__..Panels.Remove(this.oOoo0O0o_0.0__.);
		}

		// Token: 0x04001C7C RID: 7292
		private C1NavBar <<EMPTY_NAME>>;

		// Token: 0x04001C7D RID: 7293
		private C1NavBarPanel <<EMPTY_NAME>>;
	}
}
