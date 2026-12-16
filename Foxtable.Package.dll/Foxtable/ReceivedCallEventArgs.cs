using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000247 RID: 583
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ReceivedCallEventArgs
	{
		// Token: 0x06001B20 RID: 6944 RVA: 0x000ACD59 File Offset: 0x000AAF59
		public ReceivedCallEventArgs(string A_0)
		{
			this.oo0.0O0O_o_. = A_0;
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001B21 RID: 6945 RVA: 0x000ACD68 File Offset: 0x000AAF68
		public string FromNumber
		{
			get
			{
				return this.oo0.0O0O_o_.;
			}
		}

		// Token: 0x04000B7E RID: 2942
		private string <<EMPTY_NAME>>;
	}
}
