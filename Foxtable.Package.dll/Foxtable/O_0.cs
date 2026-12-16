using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000275 RID: 629
	internal class O_0
	{
		// Token: 0x06001E40 RID: 7744 RVA: 0x000C1499 File Offset: 0x000BF699
		internal O_0(DataRow A_0)
		{
			this.oO_O0O.oO00_0. = A_0;
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06001E41 RID: 7745 RVA: 0x000C14A8 File Offset: 0x000BF6A8
		// (set) Token: 0x06001E42 RID: 7746 RVA: 0x000C14C0 File Offset: 0x000BF6C0
		internal string Name
		{
			get
			{
				return Conversions.ToString(this.oO_O0O.oO00_0.["ColumnName"]);
			}
			set
			{
				value = value.Replace("＿", "_");
				if (O__OO0__O.O_0.Oooo.(value))
				{
					foreach (DataRow dataRow in this.oO_O0O.oO00_0..Table.Select("TableName = '" + Conversions.ToString(this.oO_O0O.oO00_0.["TableName"]) + "'"))
					{
						if (dataRow != this.oO_O0O.oO00_0. && Operators.CompareString(Conversions.ToString(this.oO_O0O.oO00_0.["ColumnName"]), Conversions.ToString(dataRow["ColumnName"]), true) == 0)
						{
							MessageBox.Show("列[" + value + "]已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							return;
						}
					}
					this.oO_O0O.oO00_0.["ColumnName"] = value;
				}
			}
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x000C1598 File Offset: 0x000BF798
		internal string <<EMPTY_NAME>>()
		{
			string result;
			if (this.oO_O0O.oO00_0..IsNull("Caption"))
			{
				result = "";
			}
			else
			{
				result = Conversions.ToString(this.oO_O0O.oO00_0.["Caption"]);
			}
			return result;
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x000C15D6 File Offset: 0x000BF7D6
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.oO_O0O.oO00_0.["Caption"] = A_0;
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x000C15E9 File Offset: 0x000BF7E9
		internal int <<EMPTY_NAME>>()
		{
			return Conversions.ToInteger(this.oO_O0O.oO00_0.["MaxLength"]);
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x000C1600 File Offset: 0x000BF800
		internal void <<EMPTY_NAME>>(int A_0)
		{
			if (O_0.oO_O0O.oO00_0.(A_0))
			{
				this.oO_O0O.oO00_0.["Maxlength"] = A_0;
			}
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x000C1620 File Offset: 0x000BF820
		internal ColumnDataTypeEnum <<EMPTY_NAME>>()
		{
			return (ColumnDataTypeEnum)Conversions.ToInteger(this.oO_O0O.oO00_0.["DataType"]);
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x000C1637 File Offset: 0x000BF837
		internal void <<EMPTY_NAME>>(ColumnDataTypeEnum A_0)
		{
			this.oO_O0O.oO00_0.["DataType"] = A_0;
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x000C1650 File Offset: 0x000BF850
		internal static bool <<EMPTY_NAME>>(int A_0)
		{
			bool result;
			if (A_0 > 255)
			{
				MessageBox.Show("字符列长度不能超过255！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else if (A_0 < 1)
			{
				MessageBox.Show("字符列长度不能小于1！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x04000CB4 RID: 3252
		private DataRow <<EMPTY_NAME>>;
	}
}
