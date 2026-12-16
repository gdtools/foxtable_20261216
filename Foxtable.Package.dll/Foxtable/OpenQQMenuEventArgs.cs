using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000183 RID: 387
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class OpenQQMenuEventArgs
	{
		// Token: 0x06001216 RID: 4630 RVA: 0x0006E95E File Offset: 0x0006CB5E
		public OpenQQMenuEventArgs(string A_0, string A_1, int A_2, string A_3, DateTime A_4)
		{
			this.OO0OO.____. = A_0;
			this.O._0_00oo. = A_1;
			this.OO0OO.____. = A_2;
			this.O__.__0_0Oo_0. = A_3;
			this.OO0OO.____. = A_4;
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06001217 RID: 4631 RVA: 0x0006E98B File Offset: 0x0006CB8B
		public string BuddyName
		{
			get
			{
				return this.OO0OO.____.;
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06001218 RID: 4632 RVA: 0x0006E993 File Offset: 0x0006CB93
		public string Content
		{
			get
			{
				return this.O._0_00oo.;
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06001219 RID: 4633 RVA: 0x0006E99B File Offset: 0x0006CB9B
		public int ContentType
		{
			get
			{
				return this.OO0OO.____.;
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x0600121A RID: 4634 RVA: 0x0006E9A3 File Offset: 0x0006CBA3
		public string Sender
		{
			get
			{
				return this.O__.__0_0Oo_0.;
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x0600121B RID: 4635 RVA: 0x0006E9AB File Offset: 0x0006CBAB
		public DateTime Sendtime
		{
			get
			{
				return this.OO0OO.____.;
			}
		}

		// Token: 0x040006F3 RID: 1779
		private string <<EMPTY_NAME>>;

		// Token: 0x040006F4 RID: 1780
		private string <<EMPTY_NAME>>;

		// Token: 0x040006F5 RID: 1781
		private int <<EMPTY_NAME>>;

		// Token: 0x040006F6 RID: 1782
		private string <<EMPTY_NAME>>;

		// Token: 0x040006F7 RID: 1783
		private DateTime <<EMPTY_NAME>>;
	}
}
