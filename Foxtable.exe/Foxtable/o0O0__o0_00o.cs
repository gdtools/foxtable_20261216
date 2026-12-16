using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020004DC RID: 1244
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o0O0__o0_00o : Oo_O0_O_
	{
		// Token: 0x060051A6 RID: 20902 RVA: 0x00245C70 File Offset: 0x00243E70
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

		// Token: 0x060051A7 RID: 20903 RVA: 0x00245CA8 File Offset: 0x00243EA8
		public void <<EMPTY_NAME>>()
		{
			this.OOo_o00_.OO.();
		}

		// Token: 0x060051A8 RID: 20904 RVA: 0x00245CB0 File Offset: 0x00243EB0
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

		// Token: 0x04002190 RID: 8592
		private Table <<EMPTY_NAME>>;

		// Token: 0x04002191 RID: 8593
		private int <<EMPTY_NAME>>;

		// Token: 0x04002192 RID: 8594
		private int <<EMPTY_NAME>>;
	}
}
