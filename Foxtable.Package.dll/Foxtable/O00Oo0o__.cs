using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000278 RID: 632
	internal class O00Oo0o__
	{
		// Token: 0x06001E5B RID: 7771 RVA: 0x000C1A59 File Offset: 0x000BFC59
		internal O00Oo0o__(DataRow A_0)
		{
			this.o.Ooo0_. = A_0;
			this.o.Ooo0_. = new o0o__O_OoO(A_0);
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x000C1A74 File Offset: 0x000BFC74
		internal o0o__O_OoO <<EMPTY_NAME>>()
		{
			return this.o.Ooo0_.;
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06001E5D RID: 7773 RVA: 0x000C1A7C File Offset: 0x000BFC7C
		// (set) Token: 0x06001E5E RID: 7774 RVA: 0x000C1A94 File Offset: 0x000BFC94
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

		// Token: 0x06001E5F RID: 7775 RVA: 0x000C1B41 File Offset: 0x000BFD41
		internal string <<EMPTY_NAME>>()
		{
			return Conversions.ToString(this.o.Ooo0_.["TableCaption"]);
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x000C1B58 File Offset: 0x000BFD58
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.o.Ooo0_.["TableCaption"] = A_0;
		}

		// Token: 0x04000CB9 RID: 3257
		private o0o__O_OoO <<EMPTY_NAME>>;

		// Token: 0x04000CBA RID: 3258
		private DataRow <<EMPTY_NAME>>;
	}
}
