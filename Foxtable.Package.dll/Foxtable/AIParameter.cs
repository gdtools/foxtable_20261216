using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001DA RID: 474
	public class AIParameter
	{
		// Token: 0x06001701 RID: 5889 RVA: 0x000944C9 File Offset: 0x000926C9
		public AIParameter()
		{
			this.ArrayItemType = "string";
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06001702 RID: 5890 RVA: 0x000944DC File Offset: 0x000926DC
		// (set) Token: 0x06001703 RID: 5891 RVA: 0x000944E4 File Offset: 0x000926E4
		public string Name { get; set; }

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06001704 RID: 5892 RVA: 0x000944ED File Offset: 0x000926ED
		// (set) Token: 0x06001705 RID: 5893 RVA: 0x000944F5 File Offset: 0x000926F5
		public string Type { get; set; }

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001706 RID: 5894 RVA: 0x000944FE File Offset: 0x000926FE
		// (set) Token: 0x06001707 RID: 5895 RVA: 0x00094506 File Offset: 0x00092706
		public string Description { get; set; }

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06001708 RID: 5896 RVA: 0x0009450F File Offset: 0x0009270F
		// (set) Token: 0x06001709 RID: 5897 RVA: 0x00094517 File Offset: 0x00092717
		public bool IsRequired { get; set; }

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x0600170A RID: 5898 RVA: 0x00094520 File Offset: 0x00092720
		// (set) Token: 0x0600170B RID: 5899 RVA: 0x00094528 File Offset: 0x00092728
		public string ArrayItemType { get; set; }

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x0600170C RID: 5900 RVA: 0x00094531 File Offset: 0x00092731
		// (set) Token: 0x0600170D RID: 5901 RVA: 0x00094539 File Offset: 0x00092739
		public IEnumerable<object> EnumValues { get; set; }

		// Token: 0x04000924 RID: 2340
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000925 RID: 2341
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000926 RID: 2342
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000927 RID: 2343
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000928 RID: 2344
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000929 RID: 2345
		[CompilerGenerated]
		private IEnumerable<object> <<EMPTY_NAME>>;
	}
}
