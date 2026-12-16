using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x0200002C RID: 44
	[EditorBrowsable(EditorBrowsableState.Never)]
	public enum TableViewSettingEnum
	{
		// Token: 0x040000F9 RID: 249
		None,
		// Token: 0x040000FA RID: 250
		Sort,
		// Token: 0x040000FB RID: 251
		Filter,
		// Token: 0x040000FC RID: 252
		Merge = 4,
		// Token: 0x040000FD RID: 253
		Subtotal = 8,
		// Token: 0x040000FE RID: 254
		PrintInfo = 16,
		// Token: 0x040000FF RID: 255
		ColPosition = 32,
		// Token: 0x04000100 RID: 256
		ColWidth = 64,
		// Token: 0x04000101 RID: 257
		ColVisible = 128,
		// Token: 0x04000102 RID: 258
		RowHeight = 256
	}
}
