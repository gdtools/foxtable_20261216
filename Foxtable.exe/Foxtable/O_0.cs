using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000285 RID: 645
	internal class O_0
	{
		// Token: 0x06002065 RID: 8293 RVA: 0x000E1035 File Offset: 0x000DF235
		internal O_0(DataRow A_0)
		{
			this.oO_O0O.oO00_0. = A_0;
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06002066 RID: 8294 RVA: 0x000E1044 File Offset: 0x000DF244
		// (set) Token: 0x06002067 RID: 8295 RVA: 0x000E105C File Offset: 0x000DF25C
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

		// Token: 0x06002068 RID: 8296 RVA: 0x000E1134 File Offset: 0x000DF334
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

		// Token: 0x06002069 RID: 8297 RVA: 0x000E1172 File Offset: 0x000DF372
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.oO_O0O.oO00_0.["Caption"] = A_0;
		}

		// Token: 0x0600206A RID: 8298 RVA: 0x000E1185 File Offset: 0x000DF385
		internal int <<EMPTY_NAME>>()
		{
			return Conversions.ToInteger(this.oO_O0O.oO00_0.["MaxLength"]);
		}

		// Token: 0x0600206B RID: 8299 RVA: 0x000E119C File Offset: 0x000DF39C
		internal void <<EMPTY_NAME>>(int A_0)
		{
			if (O_0.oO_O0O.oO00_0.(A_0))
			{
				this.oO_O0O.oO00_0.["Maxlength"] = A_0;
			}
		}

		// Token: 0x0600206C RID: 8300 RVA: 0x000E11BC File Offset: 0x000DF3BC
		internal ColumnDataTypeEnum <<EMPTY_NAME>>()
		{
			return (ColumnDataTypeEnum)Conversions.ToInteger(this.oO_O0O.oO00_0.["DataType"]);
		}

		// Token: 0x0600206D RID: 8301 RVA: 0x000E11D3 File Offset: 0x000DF3D3
		internal void <<EMPTY_NAME>>(ColumnDataTypeEnum A_0)
		{
			this.oO_O0O.oO00_0.["DataType"] = A_0;
		}

		// Token: 0x0600206E RID: 8302 RVA: 0x000E11EC File Offset: 0x000DF3EC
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

		// Token: 0x04000D9A RID: 3482
		private DataRow <<EMPTY_NAME>>;
	}
}
