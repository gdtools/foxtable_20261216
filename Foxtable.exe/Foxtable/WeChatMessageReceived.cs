using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000195 RID: 405
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class WeChatMessageReceived
	{
		// Token: 0x06001333 RID: 4915 RVA: 0x00083F14 File Offset: 0x00082114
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

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06001334 RID: 4916 RVA: 0x00083F64 File Offset: 0x00082164
		public string Sender
		{
			get
			{
				return this.o00___.o.;
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06001335 RID: 4917 RVA: 0x00083F6C File Offset: 0x0008216C
		public string WeChatID
		{
			get
			{
				return this.oO._O_OooO.;
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06001336 RID: 4918 RVA: 0x00083F74 File Offset: 0x00082174
		public string Content
		{
			get
			{
				return this.o_OO_oO.0OOo_.;
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06001337 RID: 4919 RVA: 0x00083F7C File Offset: 0x0008217C
		public int ContentType
		{
			get
			{
				return this.o00___.o.;
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06001338 RID: 4920 RVA: 0x00083F84 File Offset: 0x00082184
		public IMServer Server
		{
			get
			{
				return this.oo.__ooO.;
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06001339 RID: 4921 RVA: 0x00083F8C File Offset: 0x0008218C
		public bool Buildin
		{
			get
			{
				return this.o00___.o.;
			}
		}

		// Token: 0x04000776 RID: 1910
		private IMServer <<EMPTY_NAME>>;

		// Token: 0x04000777 RID: 1911
		private string <<EMPTY_NAME>>;

		// Token: 0x04000778 RID: 1912
		private string <<EMPTY_NAME>>;

		// Token: 0x04000779 RID: 1913
		private string <<EMPTY_NAME>>;

		// Token: 0x0400077A RID: 1914
		private int <<EMPTY_NAME>>;

		// Token: 0x0400077B RID: 1915
		private bool <<EMPTY_NAME>>;
	}
}
