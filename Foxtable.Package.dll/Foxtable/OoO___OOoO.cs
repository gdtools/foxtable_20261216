using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200009A RID: 154
	internal class OoO___OOoO
	{
		// Token: 0x060005B2 RID: 1458 RVA: 0x0001D92C File Offset: 0x0001BB2C
		internal string <<EMPTY_NAME>>(Table A_0)
		{
			Row row = null;
			Row row2 = null;
			if (A_0.Rows.Count > 0)
			{
				row = A_0.Rows[0];
			}
			if (A_0.Rows.Count > 1)
			{
				row2 = A_0.Rows[1];
			}
			string result;
			if (row != null && !this.o0O__0Oo._O.(new Row[]
			{
				row,
				row2
			}))
			{
				result = this.oOo.0ooo0OO.(A_0);
			}
			else if (A_0.Rows.Count == 0)
			{
				result = "1";
			}
			else
			{
				HashSet<int> hashSet = new HashSet<int>();
				int num;
				foreach (DataRow dataRow in A_0.DataTable.BaseTable.Select("sys_Hierarchy_Level= 0", "", DataViewRowState.CurrentRows))
				{
					if (!dataRow.IsNull(this.oO0OOO0.0_o0o0.) && int.TryParse(dataRow[this.oO0OOO0.0_o0o0.].ToString(), out num))
					{
						hashSet.Add(num);
					}
				}
				num = 1;
				while (hashSet.Contains(num))
				{
					num++;
				}
				if (Operators.CompareString(this.oO0OOO0.0_o0o0., "", true) > 0 && this.o0O__0Oo._O. != null && this.o0O__0Oo._O..Length > 0)
				{
					result = Strings.Format(num, new string('0', this.o0O__0Oo._O.[0]));
				}
				else
				{
					result = num.ToString();
				}
			}
			return result;
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001DA84 File Offset: 0x0001BC84
		internal string <<EMPTY_NAME>>(Row A_0, Row A_1)
		{
			string str = A_0[this.oO0OOO0.0_o0o0.].ToString();
			List<Row> children = A_0.GetChildren(false);
			HashSet<int> hashSet = new HashSet<int>();
			string result;
			if (Operators.CompareString(Conversions.ToString(this.O_0__.oo.), "", true) > 0 && Operators.CompareString(this.oO0OOO0.0_o0o0., "", true) > 0)
			{
				if (!this.o0O__0Oo._O.(new Row[]
				{
					A_0,
					A_1
				}))
				{
					result = this.oOo.0ooo0OO.(A_0, A_1);
				}
				else if (children.Count > 0)
				{
					int num;
					try
					{
						foreach (Row row in children)
						{
							if (!row.get_IsNull(this.oO0OOO0.0_o0o0.))
							{
								string[] array = row[this.oO0OOO0.0_o0o0.].ToString().Split(new char[]
								{
									this.O_0__.oo.
								});
								if (int.TryParse(array[array.Length - 1], out num))
								{
									hashSet.Add(num);
								}
							}
						}
					}
					finally
					{
						List<Row>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					num = 1;
					while (hashSet.Contains(num))
					{
						num++;
					}
					result = str + Conversions.ToString(this.O_0__.oo.) + num.ToString();
				}
				else
				{
					result = str + Conversions.ToString(this.O_0__.oo.) + "1";
				}
			}
			else if (Operators.CompareString(this.oO0OOO0.0_o0o0., "", true) > 0 && this.o0O__0Oo._O. != null && this.o0O__0Oo._O..Length > 0)
			{
				int num2 = Conversions.ToInteger(A_0["sys_Hierarchy_Level"]) + 1;
				int num3;
				if (num2 <= this.o0O__0Oo._O..Length - 1)
				{
					num3 = this.o0O__0Oo._O.[num2];
				}
				else
				{
					num3 = this.o0O__0Oo._O.[this.o0O__0Oo._O..Length - 1];
				}
				if (children.Count > 0)
				{
					int num;
					try
					{
						foreach (Row row2 in children)
						{
							if (!row2.get_IsNull(this.oO0OOO0.0_o0o0.) && int.TryParse(Strings.Right(row2[this.oO0OOO0.0_o0o0.].ToString(), num3), out num))
							{
								hashSet.Add(num);
							}
						}
					}
					finally
					{
						List<Row>.Enumerator enumerator2;
						((IDisposable)enumerator2).Dispose();
					}
					num = 1;
					while (hashSet.Contains(num))
					{
						num++;
					}
					result = str + Interaction.IIf(Operators.CompareString(Conversions.ToString(this.O_0__.oo.), "\0", true) == 0, "", this.O_0__.oo.).ToString() + Strings.Format(num, new string('0', num3));
				}
				else
				{
					result = str + Interaction.IIf(Operators.CompareString(Conversions.ToString(this.O_0__.oo.), "\0", true) == 0, "", this.O_0__.oo.).ToString() + Strings.Format(1, new string('0', num3));
				}
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001DD94 File Offset: 0x0001BF94
		private string <<EMPTY_NAME>>(Row A_0, Row A_1)
		{
			string str = A_0[this.oO0OOO0.0_o0o0.].ToString();
			string result;
			if (A_1 == null || A_1.get_IsNull(this.oO0OOO0.0_o0o0.))
			{
				List<Row> children = A_0.GetChildren(false);
				HashSet<string> hashSet = new HashSet<string>();
				try
				{
					foreach (Row row in children)
					{
						string[] array = row[this.oO0OOO0.0_o0o0.].ToString().Split(new char[]
						{
							this.O_0__.oo.
						});
						hashSet.Add(array[array.Length - 1]);
					}
				}
				finally
				{
					List<Row>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				int num = 1;
				while (hashSet.Contains("新项目" + num.ToString()))
				{
					num++;
				}
				string str2 = "新项目" + num.ToString();
				result = str + Conversions.ToString(this.O_0__.oo.) + str2;
			}
			else
			{
				string[] array2 = A_1[this.oO0OOO0.0_o0o0.].ToString().Split(new char[]
				{
					this.O_0__.oo.
				});
				result = str + Conversions.ToString(this.O_0__.oo.) + array2[array2.Length - 1];
			}
			return result;
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0001DEE0 File Offset: 0x0001C0E0
		private string <<EMPTY_NAME>>(Table A_0)
		{
			HashSet<string> hashSet = new HashSet<string>();
			try
			{
				foreach (Row row in A_0.Rows)
				{
					if (row.Hierarchy == 0)
					{
						hashSet.Add(row[this.oO0OOO0.0_o0o0.].ToString());
					}
				}
			}
			finally
			{
				IEnumerator<Row> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			int num = 1;
			while (hashSet.Contains("新项目" + num.ToString()))
			{
				num++;
			}
			return "新项目" + num.ToString();
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0001DF88 File Offset: 0x0001C188
		internal bool <<EMPTY_NAME>>(params Row[] A_0)
		{
			foreach (Row row in A_0)
			{
				if (row != null)
				{
					foreach (string text in row[this.oO0OOO0.0_o0o0.].ToString().Split(new char[]
					{
						this.O_0__.oo.
					}))
					{
						int num;
						if (Operators.CompareString(text, "", true) > 0 && !int.TryParse(text, out num))
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0001E010 File Offset: 0x0001C210
		internal string <<EMPTY_NAME>>(Table A_0)
		{
			HashSet<string> hashSet = new HashSet<string>();
			try
			{
				foreach (Row row in A_0.Rows)
				{
					hashSet.Add(row[this.o0O__0Oo._O.].ToString());
					hashSet.Add(row[this.o_.oO00_.].ToString());
				}
			}
			finally
			{
				IEnumerator<Row> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			int num = 1;
			string result;
			if (A_0.DataTable.DataCols[this.o0O__0Oo._O.].IsNumeric)
			{
				while (hashSet.Contains(num.ToString()))
				{
					num++;
				}
				result = num.ToString();
			}
			else
			{
				while (hashSet.Contains("新项目" + num.ToString()))
				{
					num++;
				}
				result = "新项目" + num.ToString();
			}
			return result;
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0001E104 File Offset: 0x0001C304
		internal string <<EMPTY_NAME>>(Row A_0)
		{
			Table table = A_0.Table;
			return this.oO0OOO0.0_o0o0.(table);
		}

		// Token: 0x04000158 RID: 344
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000159 RID: 345
		internal string <<EMPTY_NAME>>;

		// Token: 0x0400015A RID: 346
		internal string <<EMPTY_NAME>>;

		// Token: 0x0400015B RID: 347
		internal char <<EMPTY_NAME>>;

		// Token: 0x0400015C RID: 348
		internal int[] <<EMPTY_NAME>>;

		// Token: 0x0400015D RID: 349
		internal string[] <<EMPTY_NAME>>;
	}
}
