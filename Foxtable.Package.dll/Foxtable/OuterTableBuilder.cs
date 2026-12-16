using System;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x0200028B RID: 651
	[o_00__("1279")]
	[ComVisible(true)]
	public class OuterTableBuilder : QueryBuilder
	{
		// Token: 0x06001FBB RID: 8123 RVA: 0x000D149D File Offset: 0x000CF69D
		public OuterTableBuilder()
		{
			base.IsDataTable = true;
		}

		// Token: 0x06001FBC RID: 8124 RVA: 0x000D14AC File Offset: 0x000CF6AC
		public OuterTableBuilder(string A_0)
		{
			base.TableName = A_0;
			base.IsDataTable = true;
		}
	}
}
