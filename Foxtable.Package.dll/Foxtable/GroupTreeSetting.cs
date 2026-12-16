using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x0200009B RID: 155
	[ComVisible(true)]
	public class GroupTreeSetting
	{
		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x0001E127 File Offset: 0x0001C327
		// (set) Token: 0x060005BB RID: 1467 RVA: 0x0001E12F File Offset: 0x0001C32F
		public object[] GroupCols { get; set; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x0001E138 File Offset: 0x0001C338
		// (set) Token: 0x060005BD RID: 1469 RVA: 0x0001E140 File Offset: 0x0001C340
		public object[] AggregateCols { get; set; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x0001E149 File Offset: 0x0001C349
		// (set) Token: 0x060005BF RID: 1471 RVA: 0x0001E151 File Offset: 0x0001C351
		public string[] ValueCols { get; set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x0001E15A File Offset: 0x0001C35A
		// (set) Token: 0x060005C1 RID: 1473 RVA: 0x0001E162 File Offset: 0x0001C362
		public string SortCol { get; set; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x0001E16B File Offset: 0x0001C36B
		// (set) Token: 0x060005C3 RID: 1475 RVA: 0x0001E173 File Offset: 0x0001C373
		public bool SortDesc { get; set; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x0001E17C File Offset: 0x0001C37C
		internal string[] GroupCols2
		{
			get
			{
				return O0_0_O__.oO_0.o0o0o.(this.GroupCols);
			}
		}

		// Token: 0x0400015E RID: 350
		[CompilerGenerated]
		private object[] <<EMPTY_NAME>>;

		// Token: 0x0400015F RID: 351
		[CompilerGenerated]
		private object[] <<EMPTY_NAME>>;

		// Token: 0x04000160 RID: 352
		[CompilerGenerated]
		private string[] <<EMPTY_NAME>>;

		// Token: 0x04000161 RID: 353
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000162 RID: 354
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;
	}
}
