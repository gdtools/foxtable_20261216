using System;
using System.Collections.Generic;

namespace Foxtable
{
	// Token: 0x020002AE RID: 686
	internal class DataTypePair
	{
		// Token: 0x060024E3 RID: 9443 RVA: 0x0010D624 File Offset: 0x0010B824
		public DataTypePair(string A_0, ColumnDataTypeEnum A_1)
		{
			this.o00O.O0oooO0o_. = A_0;
			this.o0oo0O._. = A_1;
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x060024E4 RID: 9444 RVA: 0x0010D63A File Offset: 0x0010B83A
		public string DisplayName
		{
			get
			{
				return this.o00O.O0oooO0o_.;
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x060024E5 RID: 9445 RVA: 0x0010D642 File Offset: 0x0010B842
		public ColumnDataTypeEnum DataType
		{
			get
			{
				return this.o0oo0O._.;
			}
		}

		// Token: 0x060024E6 RID: 9446 RVA: 0x0010D64C File Offset: 0x0010B84C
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

		// Token: 0x04000F34 RID: 3892
		private string <<EMPTY_NAME>>;

		// Token: 0x04000F35 RID: 3893
		private ColumnDataTypeEnum <<EMPTY_NAME>>;
	}
}
