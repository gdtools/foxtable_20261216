using System;
using System.Collections.Generic;
using System.ComponentModel;
using C1.Win.C1FlexGrid;

namespace Foxtable
{
	// Token: 0x020004DF RID: 1247
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class oOoOo0__OO0O : Oo_O0_O_
	{
		// Token: 0x060051AF RID: 20911 RVA: 0x00245EB1 File Offset: 0x002440B1
		public oOoOo0__OO0O(Table A_0)
		{
			this.Oo_Oo0O.O. = new List<string>();
			this.oO.O_oo0OOo_oo. = new List<TextAlignEnum>();
			this.oO.O_oo0OOo_oo. = A_0;
		}

		// Token: 0x060051B0 RID: 20912 RVA: 0x00245ED6 File Offset: 0x002440D6
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.Oo_Oo0O.O..Add(A_0);
			this.oO.O_oo0OOo_oo..Add(this.oO.O_oo0OOo_oo..foxGrid.Cols[A_0].TextAlign);
		}

		// Token: 0x060051B1 RID: 20913 RVA: 0x00245F0A File Offset: 0x0024410A
		public void <<EMPTY_NAME>>()
		{
			this.Oo_Oo0O.O.();
		}

		// Token: 0x060051B2 RID: 20914 RVA: 0x00245F14 File Offset: 0x00244114
		public void <<EMPTY_NAME>>()
		{
			int num = this.Oo_Oo0O.O..Count - 1;
			for (int i = 0; i <= num; i++)
			{
				TextAlignEnum textAlign = this.oO.O_oo0OOo_oo..foxGrid.Cols[this.Oo_Oo0O.O.[i]].TextAlign;
				TextAlignEnum textAlignEnum = this.oO.O_oo0OOo_oo.[i];
				if (textAlignEnum != TextAlignEnum.LeftCenter)
				{
					if (textAlignEnum != TextAlignEnum.CenterCenter)
					{
						if (textAlignEnum != TextAlignEnum.RightCenter)
						{
							this.oO.O_oo0OOo_oo..DataTable.DataCols[this.Oo_Oo0O.O.[i]].TextAlign = TextAlignEnum.Default;
						}
						else
						{
							this.oO.O_oo0OOo_oo..DataTable.DataCols[this.Oo_Oo0O.O.[i]].TextAlign = TextAlignEnum.Right;
						}
					}
					else
					{
						this.oO.O_oo0OOo_oo..DataTable.DataCols[this.Oo_Oo0O.O.[i]].TextAlign = TextAlignEnum.Center;
					}
				}
				else
				{
					this.oO.O_oo0OOo_oo..DataTable.DataCols[this.Oo_Oo0O.O.[i]].TextAlign = TextAlignEnum.Left;
				}
				this.oO.O_oo0OOo_oo..DataTable.DataCols[this.Oo_Oo0O.O.[i]].ooO.O.(false);
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable == this.oO.O_oo0OOo_oo..DataTable && table.foxGrid.Cols.Contains(this.Oo_Oo0O.O.[i]))
						{
							table.foxGrid.Cols[this.Oo_Oo0O.O.[i]].TextAlign = this.oO.O_oo0OOo_oo.[i];
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				this.oO.O_oo0OOo_oo.[i] = textAlign;
			}
		}

		// Token: 0x060051B3 RID: 20915 RVA: 0x002460F8 File Offset: 0x002442F8
		public int <<EMPTY_NAME>>()
		{
			return this.Oo_Oo0O.O..Count;
		}

		// Token: 0x04002198 RID: 8600
		private Table <<EMPTY_NAME>>;

		// Token: 0x04002199 RID: 8601
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x0400219A RID: 8602
		private List<TextAlignEnum> <<EMPTY_NAME>>;
	}
}
