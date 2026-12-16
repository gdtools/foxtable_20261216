using System;
using System.ComponentModel;
using System.Net;

namespace Foxtable
{
	// Token: 0x020001B8 RID: 440
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class UDPClient_MessageReceived
	{
		// Token: 0x06001496 RID: 5270 RVA: 0x000813DC File Offset: 0x0007F5DC
		internal UDPClient_MessageReceived(UDPClient A_0, UDPClient.OOO_O_OO A_1)
		{
			this.oooo0__.o. = A_0;
			this.O.ooo_O. = A_1;
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06001497 RID: 5271 RVA: 0x000813F2 File Offset: 0x0007F5F2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public UDPClient UDPclient
		{
			get
			{
				return this.oooo0__.o.;
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06001498 RID: 5272 RVA: 0x000813FA File Offset: 0x0007F5FA
		public byte[] Bytes
		{
			get
			{
				return this.O.ooo_O..O.ooo_O.();
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06001499 RID: 5273 RVA: 0x00081407 File Offset: 0x0007F607
		public string Message
		{
			get
			{
				return this.UDPclient.o.0O_oO000..GetString(this.Bytes);
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x0600149A RID: 5274 RVA: 0x0008141F File Offset: 0x0007F61F
		// (set) Token: 0x0600149B RID: 5275 RVA: 0x00081427 File Offset: 0x0007F627
		public string ReturnValue
		{
			get
			{
				return this.oooo0__.o.;
			}
			set
			{
				this.oooo0__.o. = value;
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x0600149C RID: 5276 RVA: 0x00081430 File Offset: 0x0007F630
		// (set) Token: 0x0600149D RID: 5277 RVA: 0x00081438 File Offset: 0x0007F638
		public byte[] ReturnBytes
		{
			get
			{
				return this.oooo0__.o.;
			}
			set
			{
				this.oooo0__.o. = value;
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x0600149E RID: 5278 RVA: 0x00081441 File Offset: 0x0007F641
		public IPEndPoint IPEndpoint
		{
			get
			{
				return this.O.ooo_O..O.ooo_O.();
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x0600149F RID: 5279 RVA: 0x0008144E File Offset: 0x0007F64E
		public string IP
		{
			get
			{
				return this.O.ooo_O..O.ooo_O.().Address.ToString();
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x060014A0 RID: 5280 RVA: 0x00081465 File Offset: 0x0007F665
		public int Port
		{
			get
			{
				return this.O.ooo_O..O.ooo_O.().Port;
			}
		}

		// Token: 0x04000809 RID: 2057
		private UDPClient <<EMPTY_NAME>>;

		// Token: 0x0400080A RID: 2058
		private UDPClient.OOO_O_OO <<EMPTY_NAME>>;

		// Token: 0x0400080B RID: 2059
		private string <<EMPTY_NAME>>;

		// Token: 0x0400080C RID: 2060
		private byte[] <<EMPTY_NAME>>;
	}
}
