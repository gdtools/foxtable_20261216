using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000094 RID: 148
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MouseHoverCellEventArgs : RowColEventArgs
	{
		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x0001D40D File Offset: 0x0001B60D
		// (set) Token: 0x0600057F RID: 1407 RVA: 0x0001D415 File Offset: 0x0001B615
		public bool Hovering { get; set; }

		// Token: 0x06000580 RID: 1408 RVA: 0x0001D41E File Offset: 0x0001B61E
		public MouseHoverCellEventArgs(Table A_0, Row A_1, Col A_2, RecordGrid A_3, bool A_4) : base(A_0, A_1, A_2, A_3)
		{
			this.Hovering = A_4;
		}

		// Token: 0x04000140 RID: 320
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;
	}
}
