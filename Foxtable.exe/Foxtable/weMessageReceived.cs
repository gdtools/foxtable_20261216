using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000196 RID: 406
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class weMessageReceived
	{
		// Token: 0x0600133A RID: 4922 RVA: 0x00083F94 File Offset: 0x00082194
		public weMessageReceived(IMClient A_0, string A_1, int A_2, string A_3)
		{
			this.oo.__ooO. = A_0;
			this.OO_o._OoO0. = A_1;
			this.oo.__ooO. = A_2;
			this.oO._O_OooO. = A_3;
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x0600133B RID: 4923 RVA: 0x00083FB9 File Offset: 0x000821B9
		public IMClient Client
		{
			get
			{
				return this.oo.__ooO.;
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x0600133C RID: 4924 RVA: 0x00083FC1 File Offset: 0x000821C1
		public string WeChatID
		{
			get
			{
				return this.OO_o._OoO0.;
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x0600133D RID: 4925 RVA: 0x00083FC9 File Offset: 0x000821C9
		public int ContentType
		{
			get
			{
				return this.oo.__ooO.;
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x0600133E RID: 4926 RVA: 0x00083FD1 File Offset: 0x000821D1
		public string Content
		{
			get
			{
				return this.oO._O_OooO.;
			}
		}

		// Token: 0x0400077C RID: 1916
		private IMClient <<EMPTY_NAME>>;

		// Token: 0x0400077D RID: 1917
		private string <<EMPTY_NAME>>;

		// Token: 0x0400077E RID: 1918
		private int <<EMPTY_NAME>>;

		// Token: 0x0400077F RID: 1919
		private string <<EMPTY_NAME>>;
	}
}
