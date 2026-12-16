using System;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x02000027 RID: 39
	[ComVisible(true)]
	public enum StateFilterEnum
	{
		// Token: 0x040000D7 RID: 215
		Default,
		// Token: 0x040000D8 RID: 216
		None = 0,
		// Token: 0x040000D9 RID: 217
		Added,
		// Token: 0x040000DA RID: 218
		Modified,
		// Token: 0x040000DB RID: 219
		UnChanged,
		// Token: 0x040000DC RID: 220
		Original,
		// Token: 0x040000DD RID: 221
		ModifiedOriginal
	}
}
