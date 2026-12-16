using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000286 RID: 646
	[DefaultMember("Item")]
	internal class o0o__O_OoO : IEnumerable<O_0>
	{
		// Token: 0x0600206F RID: 8303 RVA: 0x000E1236 File Offset: 0x000DF436
		internal o0o__O_OoO(DataRow A_0)
		{
			this.O.oo0_0o__. = A_0;
		}

		// Token: 0x06002070 RID: 8304 RVA: 0x000E1248 File Offset: 0x000DF448
		internal O_0 <<EMPTY_NAME>>(string A_0)
		{
			foreach (DataRow dataRow in this.O.oo0_0o__..GetChildRows("Re1", DataRowVersion.Current))
			{
				if (Operators.CompareString(Conversions.ToString(dataRow["ColumnName"]), A_0, true) == 0)
				{
					return new O_0(dataRow);
				}
			}
			MessageBox.Show("列[" + A_0 + "]不存在，或者已经被删除！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return null;
		}

		// Token: 0x06002071 RID: 8305 RVA: 0x000E12C0 File Offset: 0x000DF4C0
		internal O_0 <<EMPTY_NAME>>(int A_0)
		{
			DataRow[] childRows = this.O.oo0_0o__..GetChildRows("Re1", DataRowVersion.Current);
			O_0 result;
			if (childRows.Length > A_0 && A_0 >= 0)
			{
				result = new O_0(childRows[A_0]);
			}
			else
			{
				MessageBox.Show("列索引超出范围！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = null;
			}
			return result;
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x000E130E File Offset: 0x000DF50E
		internal int <<EMPTY_NAME>>()
		{
			return this.O.oo0_0o__..GetChildRows("Re1", DataRowVersion.Current).Length;
		}

		// Token: 0x06002073 RID: 8307 RVA: 0x000E1328 File Offset: 0x000DF528
		internal bool <<EMPTY_NAME>>(string A_0)
		{
			checked
			{
				bool result;
				if (O__OO0__O.oO0.o0O..Contains(A_0))
				{
					result = false;
				}
				else
				{
					DataRow[] childRows = this.O.oo0_0o__..GetChildRows("Re1", DataRowVersion.Current);
					for (int i = 0; i < childRows.Length; i++)
					{
						if (Operators.CompareString(Conversions.ToString(childRows[i]["ColumnName"]), A_0, true) == 0)
						{
							return true;
						}
					}
					result = false;
				}
				return result;
			}
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x000E138C File Offset: 0x000DF58C
		internal O_0 <<EMPTY_NAME>>(string A_0, ColumnDataTypeEnum A_1, int A_2 = -2147483648)
		{
			O_0 result;
			if (this.oO_O0O.oO00_0.(A_0))
			{
				MessageBox.Show("列[" + A_0 + "]已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = null;
			}
			else if (!O__OO0__O.O_0.Oooo.(A_0))
			{
				result = null;
			}
			else if (A_2 != -2147483648 && !O_0.oO_O0O.oO00_0.(A_2))
			{
				result = null;
			}
			else
			{
				DataRow dataRow = this.O.oo0_0o__..Table.DataSet.Tables["tblColumns"].NewRow();
				dataRow["TableName"] = RuntimeHelpers.GetObjectValue(this.O.oo0_0o__.["TableName"]);
				dataRow["ColumnName"] = A_0;
				dataRow["DataType"] = A_1;
				if (A_2 != -2147483648)
				{
					dataRow["MaxLength"] = A_2;
				}
				else
				{
					dataRow["MaxLength"] = 16;
				}
				this.O.oo0_0o__..Table.DataSet.Tables["tblColumns"].Rows.Add(dataRow);
				result = new O_0(dataRow);
			}
			return result;
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x000E14B0 File Offset: 0x000DF6B0
		internal void <<EMPTY_NAME>>(string A_0)
		{
			foreach (DataRow dataRow in this.O.oo0_0o__..GetChildRows("Re1", DataRowVersion.Current))
			{
				if (Operators.CompareString(Conversions.ToString(dataRow["ColumnName"]), A_0, true) == 0)
				{
					dataRow.Delete();
				}
			}
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x000E1504 File Offset: 0x000DF704
		internal void <<EMPTY_NAME>>(int A_0)
		{
			DataRow[] childRows = this.O.oo0_0o__..GetChildRows("Re1", DataRowVersion.Current);
			if (childRows.Length > A_0 & A_0 >= 0)
			{
				childRows[A_0].Delete();
			}
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x000E153F File Offset: 0x000DF73F
		internal IEnumerator <<EMPTY_NAME>>()
		{
			return new oOOOO_(this);
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x000E1547 File Offset: 0x000DF747
		internal IEnumerator<O_0> <<EMPTY_NAME>>()
		{
			return new oOOOO_(this);
		}

		// Token: 0x04000D9B RID: 3483
		private DataRow <<EMPTY_NAME>>;
	}
}
