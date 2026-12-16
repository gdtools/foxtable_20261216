using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000255 RID: 597
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class SentMsgStatusEventArgs
	{
		// Token: 0x06001C71 RID: 7281 RVA: 0x000C5198 File Offset: 0x000C3398
		public SentMsgStatusEventArgs(uint A_0, string A_1, string A_2, short A_3, bool A_4)
		{
			this.O0.__o0. = A_0;
			this.O0.__o0. = A_1;
			this.o_0.o_O0o_o_. = A_2;
			this.O0.__o0. = A_3;
			this.O0.__o0. = A_4;
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001C72 RID: 7282 RVA: 0x000C51C5 File Offset: 0x000C33C5
		public uint MsgID
		{
			get
			{
				return this.O0.__o0.;
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001C73 RID: 7283 RVA: 0x000C51CD File Offset: 0x000C33CD
		public string DestNumber
		{
			get
			{
				return this.O0.__o0.;
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001C74 RID: 7284 RVA: 0x000C51D5 File Offset: 0x000C33D5
		public string Content
		{
			get
			{
				return this.o_0.o_O0o_o_.;
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001C75 RID: 7285 RVA: 0x000C51DD File Offset: 0x000C33DD
		public short SplitIndex
		{
			get
			{
				return this.O0.__o0.;
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001C76 RID: 7286 RVA: 0x000C51E5 File Offset: 0x000C33E5
		public bool Succeed
		{
			get
			{
				return this.O0.__o0.;
			}
		}

		// Token: 0x04000C0C RID: 3084
		private uint <<EMPTY_NAME>>;

		// Token: 0x04000C0D RID: 3085
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C0E RID: 3086
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C0F RID: 3087
		private short <<EMPTY_NAME>>;

		// Token: 0x04000C10 RID: 3088
		private bool <<EMPTY_NAME>>;
	}
}
