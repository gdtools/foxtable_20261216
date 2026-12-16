using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020004DA RID: 1242
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O_O0O_ : Oo_O0_O_
	{
		// Token: 0x060051A0 RID: 20896 RVA: 0x002458E8 File Offset: 0x00243AE8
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

		// Token: 0x060051A1 RID: 20897 RVA: 0x0024596E File Offset: 0x00243B6E
		public void <<EMPTY_NAME>>()
		{
			this.O.__0_oo_O_.();
		}

		// Token: 0x060051A2 RID: 20898 RVA: 0x00245978 File Offset: 0x00243B78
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

		// Token: 0x0400218C RID: 8588
		private Table <<EMPTY_NAME>>;

		// Token: 0x0400218D RID: 8589
		private List<string> <<EMPTY_NAME>>;
	}
}
