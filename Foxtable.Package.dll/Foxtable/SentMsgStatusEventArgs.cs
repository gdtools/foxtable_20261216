using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000248 RID: 584
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class SentMsgStatusEventArgs
	{
		// Token: 0x06001B22 RID: 6946 RVA: 0x000ACD70 File Offset: 0x000AAF70
		public SentMsgStatusEventArgs(uint A_0, string A_1, string A_2, short A_3, bool A_4)
		{
			this.O0.__o0. = A_0;
			this.O0.__o0. = A_1;
			this.o_0.o_O0o_o_. = A_2;
			this.O0.__o0. = A_3;
			this.O0.__o0. = A_4;
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001B23 RID: 6947 RVA: 0x000ACD9D File Offset: 0x000AAF9D
		public uint MsgID
		{
			get
			{
				return this.O0.__o0.;
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001B24 RID: 6948 RVA: 0x000ACDA5 File Offset: 0x000AAFA5
		public string DestNumber
		{
			get
			{
				return this.O0.__o0.;
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001B25 RID: 6949 RVA: 0x000ACDAD File Offset: 0x000AAFAD
		public string Content
		{
			get
			{
				return this.o_0.o_O0o_o_.;
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001B26 RID: 6950 RVA: 0x000ACDB5 File Offset: 0x000AAFB5
		public short SplitIndex
		{
			get
			{
				return this.O0.__o0.;
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001B27 RID: 6951 RVA: 0x000ACDBD File Offset: 0x000AAFBD
		public bool Succeed
		{
			get
			{
				return this.O0.__o0.;
			}
		}

		// Token: 0x04000B7F RID: 2943
		private uint <<EMPTY_NAME>>;

		// Token: 0x04000B80 RID: 2944
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B81 RID: 2945
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B82 RID: 2946
		private short <<EMPTY_NAME>>;

		// Token: 0x04000B83 RID: 2947
		private bool <<EMPTY_NAME>>;
	}
}
