using System;

namespace Foxtable
{
	// Token: 0x02000313 RID: 787
	internal class ColumnLayoutSetting
	{
		// Token: 0x06002AE9 RID: 10985 RVA: 0x0012DD84 File Offset: 0x0012BF84
		internal ColumnLayoutSetting(string A_0, int A_1, bool A_2, bool A_3)
		{
			this.oOO_.__ooOO0. = A_0;
			this.oO_0OO0.0OO0. = A_1;
			this.O0.__0o0_. = A_3;
		}

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x06002AEA RID: 10986 RVA: 0x0012DDA2 File Offset: 0x0012BFA2
		// (set) Token: 0x06002AEB RID: 10987 RVA: 0x0012DDAA File Offset: 0x0012BFAA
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

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x06002AEC RID: 10988 RVA: 0x0012DDB3 File Offset: 0x0012BFB3
		internal int Width
		{
			get
			{
				return this.oO_0OO0.0OO0.;
			}
		}

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x06002AED RID: 10989 RVA: 0x0012DDBB File Offset: 0x0012BFBB
		internal bool Visible
		{
			get
			{
				return this.O0.__0o0_.;
			}
		}

		// Token: 0x04001174 RID: 4468
		private string <<EMPTY_NAME>>;

		// Token: 0x04001175 RID: 4469
		private int <<EMPTY_NAME>>;

		// Token: 0x04001176 RID: 4470
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001177 RID: 4471
		private bool <<EMPTY_NAME>>;
	}
}
