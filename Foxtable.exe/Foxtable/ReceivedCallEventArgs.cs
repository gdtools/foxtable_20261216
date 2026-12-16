using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000254 RID: 596
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ReceivedCallEventArgs
	{
		// Token: 0x06001C6F RID: 7279 RVA: 0x000C5181 File Offset: 0x000C3381
		public ReceivedCallEventArgs(string A_0)
		{
			this.oo0.0O0O_o_. = A_0;
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001C70 RID: 7280 RVA: 0x000C5190 File Offset: 0x000C3390
		public string FromNumber
		{
			get
			{
				return this.oo0.0O0O_o_.;
			}
		}

		// Token: 0x04000C0B RID: 3083
		private string <<EMPTY_NAME>>;
	}
}
