using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001E7 RID: 487
	public class AIParameter
	{
		// Token: 0x06001850 RID: 6224 RVA: 0x000AC8F1 File Offset: 0x000AAAF1
		public AIParameter()
		{
			this.ArrayItemType = "string";
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06001851 RID: 6225 RVA: 0x000AC904 File Offset: 0x000AAB04
		// (set) Token: 0x06001852 RID: 6226 RVA: 0x000AC90C File Offset: 0x000AAB0C
		public string Name { get; set; }

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001853 RID: 6227 RVA: 0x000AC915 File Offset: 0x000AAB15
		// (set) Token: 0x06001854 RID: 6228 RVA: 0x000AC91D File Offset: 0x000AAB1D
		public string Type { get; set; }

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06001855 RID: 6229 RVA: 0x000AC926 File Offset: 0x000AAB26
		// (set) Token: 0x06001856 RID: 6230 RVA: 0x000AC92E File Offset: 0x000AAB2E
		public string Description { get; set; }

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06001857 RID: 6231 RVA: 0x000AC937 File Offset: 0x000AAB37
		// (set) Token: 0x06001858 RID: 6232 RVA: 0x000AC93F File Offset: 0x000AAB3F
		public bool IsRequired { get; set; }

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06001859 RID: 6233 RVA: 0x000AC948 File Offset: 0x000AAB48
		// (set) Token: 0x0600185A RID: 6234 RVA: 0x000AC950 File Offset: 0x000AAB50
		public string ArrayItemType { get; set; }

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x0600185B RID: 6235 RVA: 0x000AC959 File Offset: 0x000AAB59
		// (set) Token: 0x0600185C RID: 6236 RVA: 0x000AC961 File Offset: 0x000AAB61
		public IEnumerable<object> EnumValues { get; set; }

		// Token: 0x040009B1 RID: 2481
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040009B2 RID: 2482
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040009B3 RID: 2483
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040009B4 RID: 2484
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040009B5 RID: 2485
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040009B6 RID: 2486
		[CompilerGenerated]
		private IEnumerable<object> <<EMPTY_NAME>>;
	}
}
