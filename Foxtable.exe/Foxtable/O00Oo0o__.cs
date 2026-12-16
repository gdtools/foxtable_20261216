using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000288 RID: 648
	internal class O00Oo0o__
	{
		// Token: 0x06002080 RID: 8320 RVA: 0x000E15F5 File Offset: 0x000DF7F5
		internal O00Oo0o__(DataRow A_0)
		{
			this.o.Ooo0_. = A_0;
			this.o.Ooo0_. = new o0o__O_OoO(A_0);
		}

		// Token: 0x06002081 RID: 8321 RVA: 0x000E1610 File Offset: 0x000DF810
		internal o0o__O_OoO <<EMPTY_NAME>>()
		{
			return this.o.Ooo0_.;
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06002082 RID: 8322 RVA: 0x000E1618 File Offset: 0x000DF818
		// (set) Token: 0x06002083 RID: 8323 RVA: 0x000E1630 File Offset: 0x000DF830
		internal string Name
		{
			get
			{
				return Conversions.ToString(this.o.Ooo0_.["TableName"]);
			}
			set
			{
				if (O__OO0__O.O0O0.o_.(value))
				{
					foreach (DataRow dataRow in this.o.Ooo0_..Table.Select("", "", DataViewRowState.CurrentRows))
					{
						if (dataRow != this.o.Ooo0_. && Operators.CompareString(Conversions.ToString(this.o.Ooo0_.["TableName"]), Conversions.ToString(dataRow["TableName"]), true) == 0)
						{
							MessageBox.Show("表[" + value + "]已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							return;
						}
					}
					this.o.Ooo0_.["TableName"] = value;
				}
			}
		}

		// Token: 0x06002084 RID: 8324 RVA: 0x000E16DD File Offset: 0x000DF8DD
		internal string <<EMPTY_NAME>>()
		{
			return Conversions.ToString(this.o.Ooo0_.["TableCaption"]);
		}

		// Token: 0x06002085 RID: 8325 RVA: 0x000E16F4 File Offset: 0x000DF8F4
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.o.Ooo0_.["TableCaption"] = A_0;
		}

		// Token: 0x04000D9F RID: 3487
		private o0o__O_OoO <<EMPTY_NAME>>;

		// Token: 0x04000DA0 RID: 3488
		private DataRow <<EMPTY_NAME>>;
	}
}
