using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x0200008E RID: 142
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class PriceTable
	{
		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x0001CF86 File Offset: 0x0001B186
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x0001CF8E File Offset: 0x0001B18E
		public DataTable DataTable { get; set; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0001CF97 File Offset: 0x0001B197
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x0001CF9F File Offset: 0x0001B19F
		public string MaterialCol { get; set; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x0001CFA8 File Offset: 0x0001B1A8
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x0001CFB0 File Offset: 0x0001B1B0
		public string PriceCol { get; set; }

		// Token: 0x04000125 RID: 293
		[CompilerGenerated]
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000126 RID: 294
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000127 RID: 295
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;
	}
}
