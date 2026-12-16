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
	// Token: 0x02000276 RID: 630
	[DefaultMember("Item")]
	internal class o0o__O_OoO : IEnumerable<O_0>
	{
		// Token: 0x06001E4A RID: 7754 RVA: 0x000C169A File Offset: 0x000BF89A
		internal o0o__O_OoO(DataRow A_0)
		{
			this.O.oo0_0o__. = A_0;
		}

		// Token: 0x06001E4B RID: 7755 RVA: 0x000C16AC File Offset: 0x000BF8AC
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

		// Token: 0x06001E4C RID: 7756 RVA: 0x000C1724 File Offset: 0x000BF924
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

		// Token: 0x06001E4D RID: 7757 RVA: 0x000C1772 File Offset: 0x000BF972
		internal int <<EMPTY_NAME>>()
		{
			return this.O.oo0_0o__..GetChildRows("Re1", DataRowVersion.Current).Length;
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x000C178C File Offset: 0x000BF98C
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

		// Token: 0x06001E4F RID: 7759 RVA: 0x000C17F0 File Offset: 0x000BF9F0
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

		// Token: 0x06001E50 RID: 7760 RVA: 0x000C1914 File Offset: 0x000BFB14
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

		// Token: 0x06001E51 RID: 7761 RVA: 0x000C1968 File Offset: 0x000BFB68
		internal void <<EMPTY_NAME>>(int A_0)
		{
			DataRow[] childRows = this.O.oo0_0o__..GetChildRows("Re1", DataRowVersion.Current);
			if (childRows.Length > A_0 & A_0 >= 0)
			{
				childRows[A_0].Delete();
			}
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x000C19A3 File Offset: 0x000BFBA3
		internal IEnumerator <<EMPTY_NAME>>()
		{
			return new oOOOO_(this);
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x000C19AB File Offset: 0x000BFBAB
		internal IEnumerator<O_0> <<EMPTY_NAME>>()
		{
			return new oOOOO_(this);
		}

		// Token: 0x04000CB5 RID: 3253
		private DataRow <<EMPTY_NAME>>;
	}
}
