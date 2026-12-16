using System;
using System.Collections.Generic;
using C1.Win.C1FlexGrid;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200031A RID: 794
	internal class OoOo_
	{
		// Token: 0x06002B29 RID: 11049 RVA: 0x0012E3E8 File Offset: 0x0012C5E8
		internal OoOo_(Table A_0)
		{
			this.O0oO_.o___0_o. = new Dictionary<string, ColumnLayoutSetting>();
			this.O0_00_o0_.ooOO. = A_0;
		}

		// Token: 0x06002B2A RID: 11050 RVA: 0x0012E404 File Offset: 0x0012C604
		internal void <<EMPTY_NAME>>()
		{
			this.O0oO_.o___0_o. = this.O0_00_o0_.ooOO..foxGrid.Row;
			this.ooO._O. = this.O0_00_o0_.ooOO..foxGrid.RowSel;
			this.oO00000_o.o. = this.O0_00_o0_.ooOO..foxGrid.Col;
			this.o._O_O00o_. = this.O0_00_o0_.ooOO..foxGrid.ColSel;
			if (this.O0_00_o0_.ooOO..foxGrid.Cols.Contains("_Locked"))
			{
				this.O0_00_o0_.ooOO..o0000o0.00_.(true);
			}
			this.O0oO_.o___0_o..Clear();
			int @fixed = this.O0_00_o0_.ooOO..foxGrid.Cols.Fixed;
			int num = this.O0_00_o0_.ooOO..foxGrid.Cols.Count - 1;
			for (int i = @fixed; i <= num; i++)
			{
				Column column = this.O0_00_o0_.ooOO..foxGrid.Cols[i];
				if (Operators.CompareString(column.Name, "", true) != 0 && this.O0_00_o0_.ooOO..View.oo_Oo_Oo._oo.().Columns.Contains(column.Name) && !this.O0oO_.o___0_o..ContainsKey(column.Name))
				{
					this.O0oO_.o___0_o..Add(column.Name, new ColumnLayoutSetting(column.Name, column.Width, this.O0_00_o0_.ooOO..View.oo_Oo_Oo._oo.().Columns[column.Name].ReadOnly, column.Visible));
				}
			}
		}

		// Token: 0x06002B2B RID: 11051 RVA: 0x0012E58C File Offset: 0x0012C78C
		internal void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			if (this.O0oO_.o___0_o..ContainsKey(A_0))
			{
				ColumnLayoutSetting columnLayoutSetting = this.O0oO_.o___0_o.[A_0];
				columnLayoutSetting.Name = A_1;
				this.O0oO_.o___0_o..Remove(A_0);
				this.O0oO_.o___0_o..Add(A_1, columnLayoutSetting);
			}
		}

		// Token: 0x06002B2C RID: 11052 RVA: 0x0012E5D8 File Offset: 0x0012C7D8
		internal void <<EMPTY_NAME>>()
		{
			this.O0_00_o0_.ooOO..ClearEditInfos();
			if (this.O0oO_.o___0_o..Count != 0)
			{
				int num = this.O0_00_o0_.ooOO..foxGrid.Cols.Fixed;
				try
				{
					foreach (ColumnLayoutSetting columnLayoutSetting in this.O0oO_.o___0_o..Values)
					{
						if (columnLayoutSetting != null && this.O0_00_o0_.ooOO..foxGrid.Cols.Contains(columnLayoutSetting.Name))
						{
							this.O0_00_o0_.ooOO..foxGrid.Cols[columnLayoutSetting.Name].Move(num);
							this.O0_00_o0_.ooOO..foxGrid.Cols[columnLayoutSetting.Name].Width = columnLayoutSetting.Width;
							this.O0_00_o0_.ooOO..foxGrid.Cols[columnLayoutSetting.Name].Visible = columnLayoutSetting.Visible;
							num++;
						}
					}
				}
				finally
				{
					Dictionary<string, ColumnLayoutSetting>.ValueCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				oO0__0Oo0 oO0__0Oo = this.O0_00_o0_.ooOO..foxGrid;
				this.o._O_O00o_. = Math.Min(oO0__0Oo.Cols.Count - 1, this.o._O_O00o_.);
				this.oO00000_o.o. = Math.Min(oO0__0Oo.Cols.Count - 1, this.oO00000_o.o.);
				this.ooO._O. = Math.Min(oO0__0Oo.Rows.Count - 1, this.ooO._O.);
				this.O0oO_.o___0_o. = Math.Min(oO0__0Oo.Rows.Count - 1, this.O0oO_.o___0_o.);
				this.O0_00_o0_.ooOO..foxGrid.Select(this.O0oO_.o___0_o., this.oO00000_o.o., this.ooO._O., this.o._O_O00o_.);
			}
		}

		// Token: 0x04001186 RID: 4486
		private Dictionary<string, ColumnLayoutSetting> <<EMPTY_NAME>>;

		// Token: 0x04001187 RID: 4487
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001188 RID: 4488
		private int <<EMPTY_NAME>>;

		// Token: 0x04001189 RID: 4489
		private int <<EMPTY_NAME>>;

		// Token: 0x0400118A RID: 4490
		private int <<EMPTY_NAME>>;

		// Token: 0x0400118B RID: 4491
		private int <<EMPTY_NAME>>;
	}
}
