using System;
using System.Runtime.InteropServices;

namespace Foxtable
{
	/// <summary>
	/// 外部表生成器
	/// </summary>
	// Token: 0x0200029B RID: 667
	[ComVisible(true)]
	[o_00__("1279")]
	public class OuterTableBuilder : QueryBuilder
	{
		// Token: 0x060021E0 RID: 8672 RVA: 0x000F1039 File Offset: 0x000EF239
		public OuterTableBuilder()
		{
			base.IsDataTable = true;
		}

		// Token: 0x060021E1 RID: 8673 RVA: 0x000F1048 File Offset: 0x000EF248
		public OuterTableBuilder(string A_0)
		{
			base.TableName = A_0;
			base.IsDataTable = true;
		}
	}
}
