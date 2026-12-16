using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000246 RID: 582
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class NewMessageEventArgs
	{
		// Token: 0x06001B1A RID: 6938 RVA: 0x000ACD04 File Offset: 0x000AAF04
		public NewMessageEventArgs(short A_0, short A_1, string A_2, string A_3, DateTime A_4)
		{
			this.O_o_O0000.O0_o. = A_0;
			this.O0__.0O. = A_1;
			this.O_o_O0000.O0_o. = A_2;
			this.O0__.0O. = A_3;
			this.O_o_O0000.O0_o. = A_4;
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001B1B RID: 6939 RVA: 0x000ACD31 File Offset: 0x000AAF31
		public short Type
		{
			get
			{
				return this.O_o_O0000.O0_o.;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001B1C RID: 6940 RVA: 0x000ACD39 File Offset: 0x000AAF39
		public string Content
		{
			get
			{
				return this.O0__.0O.;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001B1D RID: 6941 RVA: 0x000ACD41 File Offset: 0x000AAF41
		public short Index
		{
			get
			{
				return this.O0__.0O.;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001B1E RID: 6942 RVA: 0x000ACD49 File Offset: 0x000AAF49
		public string FromNumber
		{
			get
			{
				return this.O_o_O0000.O0_o.;
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06001B1F RID: 6943 RVA: 0x000ACD51 File Offset: 0x000AAF51
		public DateTime SentTime
		{
			get
			{
				return this.O_o_O0000.O0_o.;
			}
		}

		// Token: 0x04000B79 RID: 2937
		private short <<EMPTY_NAME>>;

		// Token: 0x04000B7A RID: 2938
		private short <<EMPTY_NAME>>;

		// Token: 0x04000B7B RID: 2939
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B7C RID: 2940
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B7D RID: 2941
		private DateTime <<EMPTY_NAME>>;
	}
}
