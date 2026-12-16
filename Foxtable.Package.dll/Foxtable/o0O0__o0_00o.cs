using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020004C9 RID: 1225
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o0O0__o0_00o : Oo_O0_O_
	{
		// Token: 0x06004EBC RID: 20156 RVA: 0x0020A3E8 File Offset: 0x002085E8
		public o0O0__o0_00o(Table A_0, int A_1, int A_2)
		{
			this.OOo_o00_.OO. = A_0;
			this.OOo_o00_.OO. = A_1;
			if (A_2 == -1)
			{
				this.oO___Oo._0. = A_0.foxGrid.Rows.DefaultSize;
				return;
			}
			this.oO___Oo._0. = A_2;
		}

		// Token: 0x06004EBD RID: 20157 RVA: 0x0020A420 File Offset: 0x00208620
		public void <<EMPTY_NAME>>()
		{
			this.OOo_o00_.OO.();
		}

		// Token: 0x06004EBE RID: 20158 RVA: 0x0020A428 File Offset: 0x00208628
		public void <<EMPTY_NAME>>()
		{
			oO0__0Oo0 oO0__0Oo = this.OOo_o00_.OO..foxGrid;
			int num;
			if (oO0__0Oo.Rows[this.OOo_o00_.OO.].Height == -1)
			{
				num = oO0__0Oo.Rows.DefaultSize;
			}
			else
			{
				num = oO0__0Oo.Rows[this.OOo_o00_.OO.].Height;
			}
			oO0__0Oo.Rows[this.OOo_o00_.OO.].Height = this.oO___Oo._0.;
			this.oO___Oo._0. = num;
		}

		// Token: 0x0400209E RID: 8350
		private Table <<EMPTY_NAME>>;

		// Token: 0x0400209F RID: 8351
		private int <<EMPTY_NAME>>;

		// Token: 0x040020A0 RID: 8352
		private int <<EMPTY_NAME>>;
	}
}
