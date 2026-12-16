using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000253 RID: 595
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class NewMessageEventArgs
	{
		// Token: 0x06001C69 RID: 7273 RVA: 0x000C512C File Offset: 0x000C332C
		public NewMessageEventArgs(short A_0, short A_1, string A_2, string A_3, DateTime A_4)
		{
			this.O_o_O0000.O0_o. = A_0;
			this.O0__.0O. = A_1;
			this.O_o_O0000.O0_o. = A_2;
			this.O0__.0O. = A_3;
			this.O_o_O0000.O0_o. = A_4;
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001C6A RID: 7274 RVA: 0x000C5159 File Offset: 0x000C3359
		public short Type
		{
			get
			{
				return this.O_o_O0000.O0_o.;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001C6B RID: 7275 RVA: 0x000C5161 File Offset: 0x000C3361
		public string Content
		{
			get
			{
				return this.O0__.0O.;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001C6C RID: 7276 RVA: 0x000C5169 File Offset: 0x000C3369
		public short Index
		{
			get
			{
				return this.O0__.0O.;
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06001C6D RID: 7277 RVA: 0x000C5171 File Offset: 0x000C3371
		public string FromNumber
		{
			get
			{
				return this.O_o_O0000.O0_o.;
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001C6E RID: 7278 RVA: 0x000C5179 File Offset: 0x000C3379
		public DateTime SentTime
		{
			get
			{
				return this.O_o_O0000.O0_o.;
			}
		}

		// Token: 0x04000C06 RID: 3078
		private short <<EMPTY_NAME>>;

		// Token: 0x04000C07 RID: 3079
		private short <<EMPTY_NAME>>;

		// Token: 0x04000C08 RID: 3080
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C09 RID: 3081
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C0A RID: 3082
		private DateTime <<EMPTY_NAME>>;
	}
}
