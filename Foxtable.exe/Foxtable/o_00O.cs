using System;
using System.Reflection;
using C1.Win.C1FlexGrid;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020004D8 RID: 1240
	internal class o_00O : Oo_O0_O_
	{
		// Token: 0x0600519A RID: 20890 RVA: 0x0024540C File Offset: 0x0024360C
		public o_00O(Table A_0, CellRange A_1)
		{
			this.oo0.0O0O_o_. = A_0;
			this.o__OO._ooO. = A_1;
			this.o__OO._ooO. = A_0.foxGrid.O0._.(A_1);
		}

		// Token: 0x0600519B RID: 20891 RVA: 0x00245434 File Offset: 0x00243634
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

		// Token: 0x0600519C RID: 20892 RVA: 0x00245824 File Offset: 0x00243A24
		public void <<EMPTY_NAME>>()
		{
			this.o__OO._ooO.();
		}

		// Token: 0x04002185 RID: 8581
		private Table <<EMPTY_NAME>>;

		// Token: 0x04002186 RID: 8582
		private CellRange <<EMPTY_NAME>>;

		// Token: 0x04002187 RID: 8583
		private string <<EMPTY_NAME>>;
	}
}
