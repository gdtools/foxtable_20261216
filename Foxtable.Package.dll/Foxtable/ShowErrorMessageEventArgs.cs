using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000249 RID: 585
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ShowErrorMessageEventArgs
	{
		// Token: 0x06001B28 RID: 6952 RVA: 0x000ACDC5 File Offset: 0x000AAFC5
		public ShowErrorMessageEventArgs(Exception A_0, string A_1)
		{
			this.Oo0o.0o_O. = A_0;
			this.Oo0o.0o_O. = A_1;
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001B29 RID: 6953 RVA: 0x000ACDDB File Offset: 0x000AAFDB
		// (set) Token: 0x06001B2A RID: 6954 RVA: 0x000ACDE3 File Offset: 0x000AAFE3
		public bool Cancel
		{
			get
			{
				return this.Oo0o.0o_O.;
			}
			set
			{
				this.Oo0o.0o_O. = value;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001B2B RID: 6955 RVA: 0x000ACDEC File Offset: 0x000AAFEC
		public Exception ex
		{
			get
			{
				return this.Oo0o.0o_O.;
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001B2C RID: 6956 RVA: 0x000ACDF4 File Offset: 0x000AAFF4
		public string Event
		{
			get
			{
				return this.Oo0o.0o_O.;
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001B2D RID: 6957 RVA: 0x000ACDFC File Offset: 0x000AAFFC
		public string Message1
		{
			get
			{
				return this.ex.Message;
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06001B2E RID: 6958 RVA: 0x000ACE09 File Offset: 0x000AB009
		public string Message2
		{
			get
			{
				return this.ex.ToString();
			}
		}

		// Token: 0x04000B84 RID: 2948
		private Exception <<EMPTY_NAME>>;

		// Token: 0x04000B85 RID: 2949
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B86 RID: 2950
		private bool <<EMPTY_NAME>>;
	}
}
