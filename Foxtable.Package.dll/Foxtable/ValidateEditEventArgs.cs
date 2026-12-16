using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002FE RID: 766
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ValidateEditEventArgs
	{
		// Token: 0x06002810 RID: 10256 RVA: 0x0010CA6E File Offset: 0x0010AC6E
		public ValidateEditEventArgs(Table A_0, Row A_1, Col A_2, string A_3, RecordGrid A_4)
		{
			this.O0O__.O_oo__. = A_0;
			this.O0O__.O_oo__. = A_1;
			this.O0O__.O_oo__. = A_2;
			this.O0O__.O_oo__. = A_3;
			this.O0O__.O_oo__. = A_4;
		}

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06002811 RID: 10257 RVA: 0x0010CA9B File Offset: 0x0010AC9B
		public Table Table
		{
			get
			{
				return this.O0O__.O_oo__.;
			}
		}

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06002812 RID: 10258 RVA: 0x0010CAA3 File Offset: 0x0010ACA3
		public Row Row
		{
			get
			{
				return this.O0O__.O_oo__.;
			}
		}

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06002813 RID: 10259 RVA: 0x0010CAAB File Offset: 0x0010ACAB
		public Col Col
		{
			get
			{
				return this.O0O__.O_oo__.;
			}
		}

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06002814 RID: 10260 RVA: 0x0010CAB3 File Offset: 0x0010ACB3
		// (set) Token: 0x06002815 RID: 10261 RVA: 0x0010CABB File Offset: 0x0010ACBB
		public string Text
		{
			get
			{
				return this.O0O__.O_oo__.;
			}
			set
			{
				this.O0O__.O_oo__. = value;
			}
		}

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06002816 RID: 10262 RVA: 0x0010CAC4 File Offset: 0x0010ACC4
		// (set) Token: 0x06002817 RID: 10263 RVA: 0x0010CACC File Offset: 0x0010ACCC
		public bool Cancel
		{
			get
			{
				return this.O0O__.O_oo__.;
			}
			set
			{
				this.O0O__.O_oo__. = value;
			}
		}

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x06002818 RID: 10264 RVA: 0x0010CAD5 File Offset: 0x0010ACD5
		public RecordGrid RecordGrid
		{
			get
			{
				return this.O0O__.O_oo__.;
			}
		}

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06002819 RID: 10265 RVA: 0x0010CADD File Offset: 0x0010ACDD
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x040010A5 RID: 4261
		private Table <<EMPTY_NAME>>;

		// Token: 0x040010A6 RID: 4262
		private Row <<EMPTY_NAME>>;

		// Token: 0x040010A7 RID: 4263
		private Col <<EMPTY_NAME>>;

		// Token: 0x040010A8 RID: 4264
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010A9 RID: 4265
		private string <<EMPTY_NAME>>;

		// Token: 0x040010AA RID: 4266
		private RecordGrid <<EMPTY_NAME>>;
	}
}
