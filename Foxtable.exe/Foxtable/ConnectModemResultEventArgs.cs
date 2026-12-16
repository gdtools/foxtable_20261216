using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x0200024F RID: 591
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ConnectModemResultEventArgs
	{
		// Token: 0x06001C56 RID: 7254 RVA: 0x000C4FFC File Offset: 0x000C31FC
		public ConnectModemResultEventArgs(bool A_0)
		{
			this.oooO_OO_o.O0. = A_0;
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06001C57 RID: 7255 RVA: 0x000C500B File Offset: 0x000C320B
		public bool Succeed
		{
			get
			{
				return this.oooO_OO_o.O0.;
			}
		}

		// Token: 0x04000BFE RID: 3070
		private bool <<EMPTY_NAME>>;
	}
}
