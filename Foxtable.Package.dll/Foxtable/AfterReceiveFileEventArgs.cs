using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000181 RID: 385
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class AfterReceiveFileEventArgs
	{
		// Token: 0x0600120C RID: 4620 RVA: 0x0006E8E3 File Offset: 0x0006CAE3
		public AfterReceiveFileEventArgs(string A_0, string A_1, bool A_2)
		{
			this.o.o_. = A_0;
			this.oOO_.O_. = A_1;
			this.o.o_. = A_2;
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x0600120D RID: 4621 RVA: 0x0006E900 File Offset: 0x0006CB00
		public bool Success
		{
			get
			{
				return this.o.o_.;
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x0600120E RID: 4622 RVA: 0x0006E908 File Offset: 0x0006CB08
		public string UserName
		{
			get
			{
				return this.o.o_.;
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x0600120F RID: 4623 RVA: 0x0006E910 File Offset: 0x0006CB10
		public string FileName
		{
			get
			{
				return this.oOO_.O_.;
			}
		}

		// Token: 0x040006EC RID: 1772
		private string <<EMPTY_NAME>>;

		// Token: 0x040006ED RID: 1773
		private string <<EMPTY_NAME>>;

		// Token: 0x040006EE RID: 1774
		private bool <<EMPTY_NAME>>;
	}
}
