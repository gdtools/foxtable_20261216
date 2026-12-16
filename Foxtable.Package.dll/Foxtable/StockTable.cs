using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x0200008C RID: 140
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class StockTable
	{
		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x0001CEFF File Offset: 0x0001B0FF
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x0001CF07 File Offset: 0x0001B107
		public DataTable DataTable { get; set; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x0001CF10 File Offset: 0x0001B110
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x0001CF18 File Offset: 0x0001B118
		public string MaterialCol { get; set; }

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x0001CF21 File Offset: 0x0001B121
		// (set) Token: 0x0600052C RID: 1324 RVA: 0x0001CF29 File Offset: 0x0001B129
		public string QuantityCol { get; set; }

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x0001CF32 File Offset: 0x0001B132
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x0001CF3A File Offset: 0x0001B13A
		public string MinimumCol { get; set; }

		// Token: 0x0400011E RID: 286
		[CompilerGenerated]
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x0400011F RID: 287
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000120 RID: 288
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000121 RID: 289
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;
	}
}
