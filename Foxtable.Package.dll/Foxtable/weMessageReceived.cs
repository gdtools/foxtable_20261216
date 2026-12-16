using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000189 RID: 393
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class weMessageReceived
	{
		// Token: 0x06001234 RID: 4660 RVA: 0x0006EB60 File Offset: 0x0006CD60
		public weMessageReceived(IMClient A_0, string A_1, int A_2, string A_3)
		{
			this.oo.__ooO. = A_0;
			this.OO_o._OoO0. = A_1;
			this.oo.__ooO. = A_2;
			this.oO._O_OooO. = A_3;
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06001235 RID: 4661 RVA: 0x0006EB85 File Offset: 0x0006CD85
		public IMClient Client
		{
			get
			{
				return this.oo.__ooO.;
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06001236 RID: 4662 RVA: 0x0006EB8D File Offset: 0x0006CD8D
		public string WeChatID
		{
			get
			{
				return this.OO_o._OoO0.;
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06001237 RID: 4663 RVA: 0x0006EB95 File Offset: 0x0006CD95
		public int ContentType
		{
			get
			{
				return this.oo.__ooO.;
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06001238 RID: 4664 RVA: 0x0006EB9D File Offset: 0x0006CD9D
		public string Content
		{
			get
			{
				return this.oO._O_OooO.;
			}
		}

		// Token: 0x04000708 RID: 1800
		private IMClient <<EMPTY_NAME>>;

		// Token: 0x04000709 RID: 1801
		private string <<EMPTY_NAME>>;

		// Token: 0x0400070A RID: 1802
		private int <<EMPTY_NAME>>;

		// Token: 0x0400070B RID: 1803
		private string <<EMPTY_NAME>>;
	}
}
