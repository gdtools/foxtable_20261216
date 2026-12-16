using System;
using System.Net.WebSockets;

namespace Foxtable
{
	// Token: 0x02000205 RID: 517
	public class WsConnectResult
	{
		// Token: 0x060019AB RID: 6571 RVA: 0x000B7794 File Offset: 0x000B5994
		public WsConnectResult(string A_0, WebSocket A_1)
		{
			this.ErrMsg = A_0;
			this.WebSocket = A_1;
		}

		// Token: 0x04000AA9 RID: 2729
		public string ErrMsg;

		// Token: 0x04000AAA RID: 2730
		public WebSocket WebSocket;
	}
}
