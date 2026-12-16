using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000242 RID: 578
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ConnectModemResultEventArgs
	{
		// Token: 0x06001B07 RID: 6919 RVA: 0x000ACBD4 File Offset: 0x000AADD4
		public ConnectModemResultEventArgs(bool A_0)
		{
			this.oooO_OO_o.O0. = A_0;
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06001B08 RID: 6920 RVA: 0x000ACBE3 File Offset: 0x000AADE3
		public bool Succeed
		{
			get
			{
				return this.oooO_OO_o.O0.;
			}
		}

		// Token: 0x04000B71 RID: 2929
		private bool <<EMPTY_NAME>>;
	}
}
