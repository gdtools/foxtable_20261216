using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020000B1 RID: 177
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class NetworkAvailabilityEventArgs
	{
		// Token: 0x06000712 RID: 1810 RVA: 0x000271B0 File Offset: 0x000253B0
		public NetworkAvailabilityEventArgs(bool A_0)
		{
			this.O_o_O0000.O0_o. = A_0;
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x000271BF File Offset: 0x000253BF
		public bool IsAvailable
		{
			get
			{
				return this.O_o_O0000.O0_o.;
			}
		}

		// Token: 0x04000203 RID: 515
		private bool <<EMPTY_NAME>>;
	}
}
