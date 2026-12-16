using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using C1.FlexMap;
using C1.Win.Map;

namespace Foxtable
{
	// Token: 0x02000147 RID: 327
	[ComVisible(true)]
	public class VectorRecord
	{
		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06001044 RID: 4164 RVA: 0x0007D5DB File Offset: 0x0007B7DB
		public C1.Win.Map.VectorItem VectorItem { get; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06001045 RID: 4165 RVA: 0x0007D5E3 File Offset: 0x0007B7E3
		public IGeoGeometryRecordData Data { get; }

		// Token: 0x06001046 RID: 4166 RVA: 0x0007D5EB File Offset: 0x0007B7EB
		internal VectorRecord(C1.Win.Map.VectorItem A_0, IGeoGeometryRecordData A_1)
		{
			this.VectorItem = A_0;
			this.Data = A_1;
		}

		// Token: 0x04000651 RID: 1617
		[CompilerGenerated]
		private C1.Win.Map.VectorItem <<EMPTY_NAME>>;

		// Token: 0x04000652 RID: 1618
		[CompilerGenerated]
		private IGeoGeometryRecordData <<EMPTY_NAME>>;
	}
}
