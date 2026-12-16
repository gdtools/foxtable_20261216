using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using C1.FlexMap;
using C1.Win.Map;

namespace Foxtable
{
	// Token: 0x0200013A RID: 314
	[ComVisible(true)]
	public class VectorRecord
	{
		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000F3E RID: 3902 RVA: 0x000681A7 File Offset: 0x000663A7
		public C1.Win.Map.VectorItem VectorItem { get; }

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000F3F RID: 3903 RVA: 0x000681AF File Offset: 0x000663AF
		public IGeoGeometryRecordData Data { get; }

		// Token: 0x06000F40 RID: 3904 RVA: 0x000681B7 File Offset: 0x000663B7
		internal VectorRecord(C1.Win.Map.VectorItem A_0, IGeoGeometryRecordData A_1)
		{
			this.VectorItem = A_0;
			this.Data = A_1;
		}

		// Token: 0x040005DD RID: 1501
		[CompilerGenerated]
		private C1.Win.Map.VectorItem <<EMPTY_NAME>>;

		// Token: 0x040005DE RID: 1502
		[CompilerGenerated]
		private IGeoGeometryRecordData <<EMPTY_NAME>>;
	}
}
