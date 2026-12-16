using System;

namespace Foxtable
{
	// Token: 0x02000322 RID: 802
	internal class ColumnLayoutSetting
	{
		// Token: 0x06002D08 RID: 11528 RVA: 0x0014D2F4 File Offset: 0x0014B4F4
		internal ColumnLayoutSetting(string A_0, int A_1, bool A_2, bool A_3)
		{
			this.oOO_.__ooOO0. = A_0;
			this.oO_0OO0.0OO0. = A_1;
			this.O0.__0o0_. = A_3;
		}

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06002D09 RID: 11529 RVA: 0x0014D312 File Offset: 0x0014B512
		// (set) Token: 0x06002D0A RID: 11530 RVA: 0x0014D31A File Offset: 0x0014B51A
		internal string Name
		{
			get
			{
				return this.oOO_.__ooOO0.;
			}
			set
			{
				this.oOO_.__ooOO0. = value;
			}
		}

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x06002D0B RID: 11531 RVA: 0x0014D323 File Offset: 0x0014B523
		internal int Width
		{
			get
			{
				return this.oO_0OO0.0OO0.;
			}
		}

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06002D0C RID: 11532 RVA: 0x0014D32B File Offset: 0x0014B52B
		internal bool Visible
		{
			get
			{
				return this.O0.__0o0_.;
			}
		}

		// Token: 0x04001244 RID: 4676
		private string <<EMPTY_NAME>>;

		// Token: 0x04001245 RID: 4677
		private int <<EMPTY_NAME>>;

		// Token: 0x04001246 RID: 4678
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001247 RID: 4679
		private bool <<EMPTY_NAME>>;
	}
}
