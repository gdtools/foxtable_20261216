using System;
using System.Collections.Generic;

namespace Foxtable
{
	// Token: 0x020001BD RID: 445
	internal class oOO_O : IMBuddy
	{
		// Token: 0x060014D9 RID: 5337 RVA: 0x00081A68 File Offset: 0x0007FC68
		internal oOO_O(string A_0, string A_1, IMBuddy A_2, string A_3, string A_4) : base(A_0, A_2.WanIP, A_1)
		{
			this.o0_OO0__.oooO_. = A_0;
			this.o0.o_O_Oo_00o_. = A_1;
			this.o0_OO0__.oooO_. = A_2;
			this.o0_OO0__.oooO_. = DateTime.Now;
			this.O._0oOOoooOoO. = A_3;
			this.O0o0oO0oO.0oO0. = A_4;
			this.o0_OO0__.oooO_. = new List<string>();
			this.o0_OO0__.oooO_..AddRange(A_4.Split(new char[]
			{
				','
			}));
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x00081ADB File Offset: 0x0007FCDB
		internal string <<EMPTY_NAME>>()
		{
			return this.o0_OO0__.oooO_.;
		}

		// Token: 0x060014DB RID: 5339 RVA: 0x00081AE3 File Offset: 0x0007FCE3
		internal string <<EMPTY_NAME>>()
		{
			return this.o0.o_O_Oo_00o_.;
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x00081AEB File Offset: 0x0007FCEB
		internal IMBuddy <<EMPTY_NAME>>()
		{
			return this.o0_OO0__.oooO_.;
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x00081AF3 File Offset: 0x0007FCF3
		internal string <<EMPTY_NAME>>()
		{
			return this.O._0oOOoooOoO.;
		}

		// Token: 0x060014DE RID: 5342 RVA: 0x00081AFB File Offset: 0x0007FCFB
		internal string <<EMPTY_NAME>>()
		{
			return this.O0o0oO0oO.0oO0.;
		}

		// Token: 0x060014DF RID: 5343 RVA: 0x00081B03 File Offset: 0x0007FD03
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.O0o0oO0oO.0oO0. = A_0;
		}

		// Token: 0x060014E0 RID: 5344 RVA: 0x00081B0C File Offset: 0x0007FD0C
		internal DateTime <<EMPTY_NAME>>()
		{
			return this.o0_OO0__.oooO_.;
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x00081B14 File Offset: 0x0007FD14
		internal void <<EMPTY_NAME>>(DateTime A_0)
		{
			this.o0_OO0__.oooO_. = A_0;
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x00081B1D File Offset: 0x0007FD1D
		internal List<string> <<EMPTY_NAME>>()
		{
			return this.o0_OO0__.oooO_.;
		}

		// Token: 0x04000837 RID: 2103
		private string <<EMPTY_NAME>>;

		// Token: 0x04000838 RID: 2104
		private string <<EMPTY_NAME>>;

		// Token: 0x04000839 RID: 2105
		private IMBuddy <<EMPTY_NAME>>;

		// Token: 0x0400083A RID: 2106
		private string <<EMPTY_NAME>>;

		// Token: 0x0400083B RID: 2107
		private string <<EMPTY_NAME>>;

		// Token: 0x0400083C RID: 2108
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x0400083D RID: 2109
		private DateTime <<EMPTY_NAME>>;
	}
}
