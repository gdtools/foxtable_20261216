using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000289 RID: 649
	[DefaultMember("Items")]
	internal class OOO00_0 : IEnumerable<O00Oo0o__>
	{
		// Token: 0x06002086 RID: 8326 RVA: 0x000E1707 File Offset: 0x000DF907
		internal OOO00_0(OOoOO__0_O_0O A_0)
		{
			this.o.o00o_. = A_0;
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x000E1718 File Offset: 0x000DF918
		internal O00Oo0o__ <<EMPTY_NAME>>(string A_0)
		{
			foreach (DataRow dataRow in this.o.o00o_..o.O0OoOOo..Select("", "", DataViewRowState.CurrentRows))
			{
				if (Operators.CompareString(A_0, Conversions.ToString(dataRow["TableName"]), true) == 0)
				{
					return new O00Oo0o__(dataRow);
				}
			}
			MessageBox.Show("表[" + A_0 + "]不存在，或者已经被删除！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return null;
		}

		// Token: 0x06002088 RID: 8328 RVA: 0x000E1798 File Offset: 0x000DF998
		internal O00Oo0o__ <<EMPTY_NAME>>(int A_0)
		{
			int num = 0;
			foreach (DataRow a_ in this.o.o00o_..o.O0OoOOo..Select("", "", DataViewRowState.CurrentRows))
			{
				if (num == A_0)
				{
					return new O00Oo0o__(a_);
				}
				num++;
			}
			MessageBox.Show("表索引超出范围！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return null;
		}

		// Token: 0x06002089 RID: 8329 RVA: 0x000E1800 File Offset: 0x000DFA00
		internal void <<EMPTY_NAME>>(string A_0)
		{
			if (!this.o.Ooo0_.(A_0))
			{
				MessageBox.Show("表[" + A_0 + "]不存在，或者已经被删除！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			foreach (DataRow dataRow in this.o.o00o_..o.O0OoOOo..Select("", "", DataViewRowState.CurrentRows))
			{
				if (Operators.CompareString(A_0, Conversions.ToString(dataRow["TableName"]), true) == 0)
				{
					dataRow.Delete();
					return;
				}
			}
		}

		// Token: 0x0600208A RID: 8330 RVA: 0x000E1884 File Offset: 0x000DFA84
		internal O00Oo0o__ <<EMPTY_NAME>>(string A_0)
		{
			O00Oo0o__ result;
			if (this.o.Ooo0_.(A_0))
			{
				MessageBox.Show("表[" + A_0 + "]已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = null;
			}
			else if (!O__OO0__O.O0O0.o_.(A_0))
			{
				result = null;
			}
			else
			{
				DataRow dataRow = this.o.o00o_..o.O0OoOOo..NewRow();
				dataRow["TableName"] = A_0;
				this.o.o00o_..o.O0OoOOo..Rows.Add(dataRow);
				result = new O00Oo0o__(dataRow);
			}
			return result;
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x000E1903 File Offset: 0x000DFB03
		internal int <<EMPTY_NAME>>()
		{
			return this.o.o00o_..o.O0OoOOo..Select("", "", DataViewRowState.CurrentRows).Length;
		}

		// Token: 0x0600208C RID: 8332 RVA: 0x000E1924 File Offset: 0x000DFB24
		internal bool <<EMPTY_NAME>>(string A_0)
		{
			DataRow[] array = this.o.o00o_..o.O0OoOOo..Select("", "", DataViewRowState.CurrentRows);
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (Operators.CompareString(Conversions.ToString(array[i]["TableName"]), A_0, true) == 0)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x0600208D RID: 8333 RVA: 0x000E197E File Offset: 0x000DFB7E
		internal IEnumerator <<EMPTY_NAME>>()
		{
			return new Oo_(this);
		}

		// Token: 0x0600208E RID: 8334 RVA: 0x000E1986 File Offset: 0x000DFB86
		internal IEnumerator<O00Oo0o__> <<EMPTY_NAME>>()
		{
			return new Oo_(this);
		}

		// Token: 0x04000DA1 RID: 3489
		private OOoOO__0_O_0O <<EMPTY_NAME>>;
	}
}
