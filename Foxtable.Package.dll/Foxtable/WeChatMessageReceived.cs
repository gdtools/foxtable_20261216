using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000188 RID: 392
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class WeChatMessageReceived
	{
		// Token: 0x0600122D RID: 4653 RVA: 0x0006EAE0 File Offset: 0x0006CCE0
		public WeChatMessageReceived(IMServer A_0, string A_1, string A_2, string A_3, int A_4, bool A_5)
		{
			this.oo.__ooO. = A_0;
			this.o00___.o. = A_1;
			this.oO._O_OooO. = A_2.Trim(new char[]
			{
				'"'
			});
			this.o_OO_oO.0OOo_. = A_3;
			this.o00___.o. = A_4;
			this.o00___.o. = A_5;
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x0600122E RID: 4654 RVA: 0x0006EB30 File Offset: 0x0006CD30
		public string Sender
		{
			get
			{
				return this.o00___.o.;
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x0600122F RID: 4655 RVA: 0x0006EB38 File Offset: 0x0006CD38
		public string WeChatID
		{
			get
			{
				return this.oO._O_OooO.;
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06001230 RID: 4656 RVA: 0x0006EB40 File Offset: 0x0006CD40
		public string Content
		{
			get
			{
				return this.o_OO_oO.0OOo_.;
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06001231 RID: 4657 RVA: 0x0006EB48 File Offset: 0x0006CD48
		public int ContentType
		{
			get
			{
				return this.o00___.o.;
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06001232 RID: 4658 RVA: 0x0006EB50 File Offset: 0x0006CD50
		public IMServer Server
		{
			get
			{
				return this.oo.__ooO.;
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06001233 RID: 4659 RVA: 0x0006EB58 File Offset: 0x0006CD58
		public bool Buildin
		{
			get
			{
				return this.o00___.o.;
			}
		}

		// Token: 0x04000702 RID: 1794
		private IMServer <<EMPTY_NAME>>;

		// Token: 0x04000703 RID: 1795
		private string <<EMPTY_NAME>>;

		// Token: 0x04000704 RID: 1796
		private string <<EMPTY_NAME>>;

		// Token: 0x04000705 RID: 1797
		private string <<EMPTY_NAME>>;

		// Token: 0x04000706 RID: 1798
		private int <<EMPTY_NAME>>;

		// Token: 0x04000707 RID: 1799
		private bool <<EMPTY_NAME>>;
	}
}
