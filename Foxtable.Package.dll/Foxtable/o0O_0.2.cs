using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020004CA RID: 1226
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o0O_0 : Oo_O0_O_
	{
		// Token: 0x06004EBF RID: 20159 RVA: 0x0020A4A4 File Offset: 0x002086A4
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

		// Token: 0x06004EC0 RID: 20160 RVA: 0x0020A4DC File Offset: 0x002086DC
		public void <<EMPTY_NAME>>()
		{
			this.oOO_O.__.();
		}

		// Token: 0x06004EC1 RID: 20161 RVA: 0x0020A4E4 File Offset: 0x002086E4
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

		// Token: 0x040020A1 RID: 8353
		private Table <<EMPTY_NAME>>;

		// Token: 0x040020A2 RID: 8354
		private int <<EMPTY_NAME>>;

		// Token: 0x040020A3 RID: 8355
		private int <<EMPTY_NAME>>;
	}
}
