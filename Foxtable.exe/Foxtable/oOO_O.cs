using System;
using System.Collections.Generic;

namespace Foxtable
{
	// Token: 0x020001CA RID: 458
	internal class oOO_O : IMBuddy
	{
		// Token: 0x06001628 RID: 5672 RVA: 0x00099E90 File Offset: 0x00098090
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

		// Token: 0x06001629 RID: 5673 RVA: 0x00099F03 File Offset: 0x00098103
		internal string <<EMPTY_NAME>>()
		{
			return this.o0_OO0__.oooO_.;
		}

		// Token: 0x0600162A RID: 5674 RVA: 0x00099F0B File Offset: 0x0009810B
		internal string <<EMPTY_NAME>>()
		{
			return this.o0.o_O_Oo_00o_.;
		}

		// Token: 0x0600162B RID: 5675 RVA: 0x00099F13 File Offset: 0x00098113
		internal IMBuddy <<EMPTY_NAME>>()
		{
			return this.o0_OO0__.oooO_.;
		}

		// Token: 0x0600162C RID: 5676 RVA: 0x00099F1B File Offset: 0x0009811B
		internal string <<EMPTY_NAME>>()
		{
			return this.O._0oOOoooOoO.;
		}

		// Token: 0x0600162D RID: 5677 RVA: 0x00099F23 File Offset: 0x00098123
		internal string <<EMPTY_NAME>>()
		{
			return this.O0o0oO0oO.0oO0.;
		}

		// Token: 0x0600162E RID: 5678 RVA: 0x00099F2B File Offset: 0x0009812B
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.O0o0oO0oO.0oO0. = A_0;
		}

		// Token: 0x0600162F RID: 5679 RVA: 0x00099F34 File Offset: 0x00098134
		internal DateTime <<EMPTY_NAME>>()
		{
			return this.o0_OO0__.oooO_.;
		}

		// Token: 0x06001630 RID: 5680 RVA: 0x00099F3C File Offset: 0x0009813C
		internal void <<EMPTY_NAME>>(DateTime A_0)
		{
			this.o0_OO0__.oooO_. = A_0;
		}

		// Token: 0x06001631 RID: 5681 RVA: 0x00099F45 File Offset: 0x00098145
		internal List<string> <<EMPTY_NAME>>()
		{
			return this.o0_OO0__.oooO_.;
		}

		// Token: 0x040008C4 RID: 2244
		private string <<EMPTY_NAME>>;

		// Token: 0x040008C5 RID: 2245
		private string <<EMPTY_NAME>>;

		// Token: 0x040008C6 RID: 2246
		private IMBuddy <<EMPTY_NAME>>;

		// Token: 0x040008C7 RID: 2247
		private string <<EMPTY_NAME>>;

		// Token: 0x040008C8 RID: 2248
		private string <<EMPTY_NAME>>;

		// Token: 0x040008C9 RID: 2249
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x040008CA RID: 2250
		private DateTime <<EMPTY_NAME>>;
	}
}
