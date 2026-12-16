using System;
using System.Collections.Generic;

namespace Foxtable
{
	// Token: 0x0200029E RID: 670
	internal class DataTypePair
	{
		// Token: 0x060022BF RID: 8895 RVA: 0x000EDA94 File Offset: 0x000EBC94
		public DataTypePair(string A_0, ColumnDataTypeEnum A_1)
		{
			this.o00O.O0oooO0o_. = A_0;
			this.o0oo0O._. = A_1;
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x060022C0 RID: 8896 RVA: 0x000EDAAA File Offset: 0x000EBCAA
		public string DisplayName
		{
			get
			{
				return this.o00O.O0oooO0o_.;
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x060022C1 RID: 8897 RVA: 0x000EDAB2 File Offset: 0x000EBCB2
		public ColumnDataTypeEnum DataType
		{
			get
			{
				return this.o0oo0O._.;
			}
		}

		// Token: 0x060022C2 RID: 8898 RVA: 0x000EDABC File Offset: 0x000EBCBC
		public static List<DataTypePair> CreateDataTypePairs(bool IsADOX)
		{
			List<DataTypePair> list = new List<DataTypePair>();
			list.Add(new DataTypePair("字符", ColumnDataTypeEnum.String));
			list.Add(new DataTypePair("日期时间", ColumnDataTypeEnum.DateTime));
			list.Add(new DataTypePair("逻辑", ColumnDataTypeEnum.Boolean));
			list.Add(new DataTypePair("整数", ColumnDataTypeEnum.Integer));
			if (!IsADOX)
			{
				list.Add(new DataTypePair("长整数", ColumnDataTypeEnum.Long));
			}
			list.Add(new DataTypePair("短整数", ColumnDataTypeEnum.Short));
			list.Add(new DataTypePair("微整数", ColumnDataTypeEnum.Byte));
			list.Add(new DataTypePair("双精度小数", ColumnDataTypeEnum.Double));
			list.Add(new DataTypePair("单精度小数", ColumnDataTypeEnum.Single));
			list.Add(new DataTypePair("高精度小数", ColumnDataTypeEnum.Decimal));
			list.Add(new DataTypePair("备注", ColumnDataTypeEnum.Text));
			return list;
		}

		// Token: 0x04000E4F RID: 3663
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E50 RID: 3664
		private ColumnDataTypeEnum <<EMPTY_NAME>>;
	}
}
