using System;
using System.Net.WebSockets;

namespace Foxtable
{
	// Token: 0x020001F8 RID: 504
	public class WsConnectResult
	{
		// Token: 0x0600185C RID: 6236 RVA: 0x0009F36C File Offset: 0x0009D56C
		public WsConnectResult(string A_0, WebSocket A_1)
		{
			this.ErrMsg = A_0;
			this.WebSocket = A_1;
		}

		// Token: 0x04000A1C RID: 2588
		public string ErrMsg;

		// Token: 0x04000A1D RID: 2589
		public WebSocket WebSocket;
	}
}
