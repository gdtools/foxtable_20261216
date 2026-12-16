using System;
using System.Reflection;
using C1.Win.C1FlexGrid;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020004C5 RID: 1221
	internal class o_00O : Oo_O0_O_
	{
		// Token: 0x06004EB0 RID: 20144 RVA: 0x00209B84 File Offset: 0x00207D84
		public o_00O(Table A_0, CellRange A_1)
		{
			this.oo0.0O0O_o_. = A_0;
			this.o__OO._ooO. = A_1;
			this.o__OO._ooO. = A_0.foxGrid.O0._.(A_1);
		}

		// Token: 0x06004EB1 RID: 20145 RVA: 0x00209BAC File Offset: 0x00207DAC
		public void <<EMPTY_NAME>>()
		{
			string text = this.oo0.0O0O_o_..foxGrid.O0._.(this.o__OO._ooO.);
			this.oo0.0O0O_o_..foxGrid.Select(this.o__OO._ooO..r1, this.o__OO._ooO..c1, this.o__OO._ooO..r2, this.o__OO._ooO..c2);
			string[,] array = new string[this.o__OO._ooO..r2 - this.o__OO._ooO..r1 + 1, this.o__OO._ooO..c2 - this.o__OO._ooO..c1 + 1];
			if (Operators.CompareString(this.o__OO._ooO., "", true) == 0)
			{
				int upperBound = array.GetUpperBound(0);
				for (int i = 0; i <= upperBound; i++)
				{
					int upperBound2 = array.GetUpperBound(1);
					for (int j = 0; j <= upperBound2; j++)
					{
						array[i, j] = "";
					}
				}
			}
			else
			{
				string[] array2 = this.o__OO._ooO..Split(new char[]
				{
					'\r'
				});
				int upperBound3 = array.GetUpperBound(0);
				for (int k = 0; k <= upperBound3; k++)
				{
					string[] array3 = array2[k].Split(new char[]
					{
						'\t'
					});
					int upperBound4 = array.GetUpperBound(1);
					for (int l = 0; l <= upperBound4; l++)
					{
						array[k, l] = array3[l];
					}
				}
			}
			int r = this.o__OO._ooO..r1;
			int r2 = this.o__OO._ooO..r2;
			for (int m = r; m <= r2; m++)
			{
				if (this.oo0.0O0O_o_..foxGrid.Rows[m].DataIndex != -1)
				{
					int c = this.o__OO._ooO..c1;
					int c2 = this.o__OO._ooO..c2;
					for (int n = c; n <= c2; n++)
					{
						if (Operators.CompareString(this.oo0.0O0O_o_..foxGrid[m, n].ToString(), array[m - this.o__OO._ooO..r1, n - this.o__OO._ooO..c1], true) != 0)
						{
							if (Operators.CompareString(array[m - this.o__OO._ooO..r1, n - this.o__OO._ooO..c1], "", true) == 0)
							{
								this.oo0.0O0O_o_..foxGrid[m, n] = DBNull.Value;
							}
							else
							{
								this.oo0.0O0O_o_..foxGrid[m, n] = array[m - this.o__OO._ooO..r1, n - this.o__OO._ooO..c1];
							}
							if (this.oo0.0O0O_o_..foxGrid.Rows[m].DataIndex != -1)
							{
								OooOOoOOo.o__o0__O_0O.0_.(this.oo0.0O0O_o_..View.O_.o_oOo_O.(this.oo0.0O0O_o_..foxGrid.Rows[m].DataIndex).Row);
								MethodInfo o_OoO0o.oo. = this.oo0.0O0O_o_..DataTable.O_OoO0o.oo.;
								if (o_OoO0o.oo. != null && OO_00oOO.SystemReady)
								{
									RowColEventArgs rowColEventArgs = new RowColEventArgs(this.oo0.0O0O_o_., new Row(this.oo0.0O0O_o_., this.oo0.0O0O_o_..View.O_.o_oOo_O.(this.oo0.0O0O_o_..foxGrid.Rows[m].DataIndex)), this.oo0.0O0O_o_..Cols[this.oo0.0O0O_o_..foxGrid.Cols[n].Name], null);
									try
									{
										o_OoO0o.oo..Invoke(null, new object[]
										{
											rowColEventArgs
										});
									}
									catch (Exception a_)
									{
										O0_0_O__.o0OOo__._o.(a_, "表，" + this.oo0.0O0O_o_..DataTable.Name + "，AfterEdit");
									}
								}
							}
						}
					}
				}
			}
			this.o__OO._ooO. = text;
		}

		// Token: 0x06004EB2 RID: 20146 RVA: 0x00209F9C File Offset: 0x0020819C
		public void <<EMPTY_NAME>>()
		{
			this.o__OO._ooO.();
		}

		// Token: 0x04002093 RID: 8339
		private Table <<EMPTY_NAME>>;

		// Token: 0x04002094 RID: 8340
		private CellRange <<EMPTY_NAME>>;

		// Token: 0x04002095 RID: 8341
		private string <<EMPTY_NAME>>;
	}
}
