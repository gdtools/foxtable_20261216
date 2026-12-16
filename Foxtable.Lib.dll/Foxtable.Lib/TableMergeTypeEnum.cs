using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x0200002A RID: 42
	[EditorBrowsable(EditorBrowsableState.Never)]
	public enum TableMergeTypeEnum
	{
		// Token: 0x040000F1 RID: 241
		UpdateExistRow,
		// Token: 0x040000F2 RID: 242
		SkipExistRow,
		// Token: 0x040000F3 RID: 243
		IgnorePrimaryKey
	}
}
