using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000279 RID: 633
	[DefaultMember("Items")]
	internal class OOO00_0 : IEnumerable<O00Oo0o__>
	{
		// Token: 0x06001E61 RID: 7777 RVA: 0x000C1B6B File Offset: 0x000BFD6B
		internal OOO00_0(OOoOO__0_O_0O A_0)
		{
			this.o.o00o_. = A_0;
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x000C1B7C File Offset: 0x000BFD7C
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

		// Token: 0x06001E63 RID: 7779 RVA: 0x000C1BFC File Offset: 0x000BFDFC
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

		// Token: 0x06001E64 RID: 7780 RVA: 0x000C1C64 File Offset: 0x000BFE64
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

		// Token: 0x06001E65 RID: 7781 RVA: 0x000C1CE8 File Offset: 0x000BFEE8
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

		// Token: 0x06001E66 RID: 7782 RVA: 0x000C1D67 File Offset: 0x000BFF67
		internal int <<EMPTY_NAME>>()
		{
			return this.o.o00o_..o.O0OoOOo..Select("", "", DataViewRowState.CurrentRows).Length;
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x000C1D88 File Offset: 0x000BFF88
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

		// Token: 0x06001E68 RID: 7784 RVA: 0x000C1DE2 File Offset: 0x000BFFE2
		internal IEnumerator <<EMPTY_NAME>>()
		{
			return new Oo_(this);
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x000C1DEA File Offset: 0x000BFFEA
		internal IEnumerator<O00Oo0o__> <<EMPTY_NAME>>()
		{
			return new Oo_(this);
		}

		// Token: 0x04000CBB RID: 3259
		private OOoOO__0_O_0O <<EMPTY_NAME>>;
	}
}
