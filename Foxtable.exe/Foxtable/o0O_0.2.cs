using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020004DD RID: 1245
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o0O_0 : Oo_O0_O_
	{
		// Token: 0x060051A9 RID: 20905 RVA: 0x00245D2C File Offset: 0x00243F2C
		public o0O_0(Table A_0, int A_1, int A_2)
		{
			this.oOO_O.__. = A_0;
			this.oOO_O.__. = A_1;
			if (A_2 == -1)
			{
				this.o0__.0O. = A_0.foxGrid.Rows.DefaultSize;
				return;
			}
			this.o0__.0O. = A_2;
		}

		// Token: 0x060051AA RID: 20906 RVA: 0x00245D64 File Offset: 0x00243F64
		public void <<EMPTY_NAME>>()
		{
			this.oOO_O.__.();
		}

		// Token: 0x060051AB RID: 20907 RVA: 0x00245D6C File Offset: 0x00243F6C
		public void <<EMPTY_NAME>>()
		{
			oO0__0Oo0 oO0__0Oo = this.oOO_O.__..foxGrid;
			int num;
			if (oO0__0Oo.Rows[this.oOO_O.__.].Height == -1)
			{
				num = oO0__0Oo.Rows.DefaultSize;
			}
			else
			{
				num = oO0__0Oo.Rows[this.oOO_O.__.].Height;
			}
			if (oO0__0Oo.Row < oO0__0Oo.Rows.Fixed || this.oOO_O.__..AllowResizeSingleRow)
			{
				oO0__0Oo.Rows[this.oOO_O.__.].Height = this.o0__.0O.;
			}
			else
			{
				oO0__0Oo.BeginUpdate();
				oO0__0Oo.Rows.DefaultSize = this.o0__.0O.;
				int @fixed = oO0__0Oo.Rows.Fixed;
				int num2 = oO0__0Oo.Rows.Count - 1;
				for (int i = @fixed; i <= num2; i++)
				{
					oO0__0Oo.Rows[i].Height = -1;
				}
				oO0__0Oo.EndUpdate();
			}
			this.o0__.0O. = num;
		}

		// Token: 0x04002193 RID: 8595
		private Table <<EMPTY_NAME>>;

		// Token: 0x04002194 RID: 8596
		private int <<EMPTY_NAME>>;

		// Token: 0x04002195 RID: 8597
		private int <<EMPTY_NAME>>;
	}
}
