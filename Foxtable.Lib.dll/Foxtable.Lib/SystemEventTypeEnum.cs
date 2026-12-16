using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000028 RID: 40
	[EditorBrowsable(EditorBrowsableState.Never)]
	public enum SystemEventTypeEnum
	{
		// Token: 0x040000DF RID: 223
		None,
		// Token: 0x040000E0 RID: 224
		MainTableChanged = 0,
		// Token: 0x040000E1 RID: 225
		CurrentTableChanged,
		// Token: 0x040000E2 RID: 226
		CurrentChanged = 4,
		// Token: 0x040000E3 RID: 227
		PositionChanged = 8,
		// Token: 0x040000E4 RID: 228
		AfterSelRangeChange = 16,
		// Token: 0x040000E5 RID: 229
		AfterSelChange = 32
	}
}
