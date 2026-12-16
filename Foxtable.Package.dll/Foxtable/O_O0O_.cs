using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020004C7 RID: 1223
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O_O0O_ : Oo_O0_O_
	{
		// Token: 0x06004EB6 RID: 20150 RVA: 0x0020A060 File Offset: 0x00208260
		public O_O0O_(Table A_0)
		{
			this.O.__0_oo_O_. = new List<string>();
			this.O.__0_oo_O_. = A_0;
			oO0__0Oo0 oO0__0Oo = this.O.__0_oo_O_..foxGrid;
			int @fixed = oO0__0Oo.Cols.Fixed;
			int num = oO0__0Oo.Cols.Count - 1;
			for (int i = @fixed; i <= num; i++)
			{
				if (oO0__0Oo.Cols[i].Visible)
				{
					this.O.__0_oo_O_..Add(oO0__0Oo.Cols[i].Name);
				}
			}
		}

		// Token: 0x06004EB7 RID: 20151 RVA: 0x0020A0E6 File Offset: 0x002082E6
		public void <<EMPTY_NAME>>()
		{
			this.O.__0_oo_O_.();
		}

		// Token: 0x06004EB8 RID: 20152 RVA: 0x0020A0F0 File Offset: 0x002082F0
		public void <<EMPTY_NAME>>()
		{
			oO0__0Oo0 oO0__0Oo = this.O.__0_oo_O_..foxGrid;
			oO0__0Oo.BeginUpdate();
			List<string> list = new List<string>();
			int @fixed = oO0__0Oo.Cols.Fixed;
			int num = oO0__0Oo.Cols.Count - 1;
			for (int i = @fixed; i <= num; i++)
			{
				if (oO0__0Oo.Cols[i].Visible)
				{
					list.Add(oO0__0Oo.Cols[i].Name);
				}
			}
			int fixed2 = oO0__0Oo.Cols.Fixed;
			int num2 = oO0__0Oo.Cols.Count - 1;
			for (int j = fixed2; j <= num2; j++)
			{
				if (this.O.__0_oo_O_..Contains(oO0__0Oo.Cols[j].Name))
				{
					oO0__0Oo.Cols[j].Visible = true;
				}
				else
				{
					oO0__0Oo.Cols[j].Visible = false;
				}
			}
			this.O.__0_oo_O_..Clear();
			this.O.__0_oo_O_..AddRange(list);
			oO0__0Oo.EndUpdate();
		}

		// Token: 0x0400209A RID: 8346
		private Table <<EMPTY_NAME>>;

		// Token: 0x0400209B RID: 8347
		private List<string> <<EMPTY_NAME>>;
	}
}
