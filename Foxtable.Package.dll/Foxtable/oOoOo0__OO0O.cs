using System;
using System.Collections.Generic;
using System.ComponentModel;
using C1.Win.C1FlexGrid;

namespace Foxtable
{
	// Token: 0x020004CC RID: 1228
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class oOoOo0__OO0O : Oo_O0_O_
	{
		// Token: 0x06004EC5 RID: 20165 RVA: 0x0020A629 File Offset: 0x00208829
		public oOoOo0__OO0O(Table A_0)
		{
			this.Oo_Oo0O.O. = new List<string>();
			this.oO.O_oo0OOo_oo. = new List<TextAlignEnum>();
			this.oO.O_oo0OOo_oo. = A_0;
		}

		// Token: 0x06004EC6 RID: 20166 RVA: 0x0020A64E File Offset: 0x0020884E
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.Oo_Oo0O.O..Add(A_0);
			this.oO.O_oo0OOo_oo..Add(this.oO.O_oo0OOo_oo..foxGrid.Cols[A_0].TextAlign);
		}

		// Token: 0x06004EC7 RID: 20167 RVA: 0x0020A682 File Offset: 0x00208882
		public void <<EMPTY_NAME>>()
		{
			this.Oo_Oo0O.O.();
		}

		// Token: 0x06004EC8 RID: 20168 RVA: 0x0020A68C File Offset: 0x0020888C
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

		// Token: 0x06004EC9 RID: 20169 RVA: 0x0020A870 File Offset: 0x00208A70
		public int <<EMPTY_NAME>>()
		{
			return this.Oo_Oo0O.O..Count;
		}

		// Token: 0x040020A6 RID: 8358
		private Table <<EMPTY_NAME>>;

		// Token: 0x040020A7 RID: 8359
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x040020A8 RID: 8360
		private List<TextAlignEnum> <<EMPTY_NAME>>;
	}
}
