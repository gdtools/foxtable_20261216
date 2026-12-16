using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002FE RID: 766
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ChangeEditEventArgs
	{
		// Token: 0x060029AB RID: 10667 RVA: 0x0012B28C File Offset: 0x0012948C
		public ChangeEditEventArgs(Table A_0, Row A_1, Col A_2, string A_3, RecordGrid A_4)
		{
			this.o0_00.OO00. = A_0;
			this.o0_00.OO00. = A_1;
			this.o0_00.OO00. = A_2;
			this.o0_00.OO00. = A_3;
			this.o0_00.OO00. = A_4;
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x060029AC RID: 10668 RVA: 0x0012B2B9 File Offset: 0x001294B9
		public Table Table
		{
			get
			{
				return this.o0_00.OO00.;
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x060029AD RID: 10669 RVA: 0x0012B2C1 File Offset: 0x001294C1
		public Row Row
		{
			get
			{
				return this.o0_00.OO00.;
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x060029AE RID: 10670 RVA: 0x0012B2C9 File Offset: 0x001294C9
		public Col Col
		{
			get
			{
				return this.o0_00.OO00.;
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x060029AF RID: 10671 RVA: 0x0012B2D1 File Offset: 0x001294D1
		public string Text
		{
			get
			{
				return this.o0_00.OO00.;
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x060029B0 RID: 10672 RVA: 0x0012B2D9 File Offset: 0x001294D9
		public RecordGrid RecordGrid
		{
			get
			{
				return this.o0_00.OO00.;
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x060029B1 RID: 10673 RVA: 0x0012B2E1 File Offset: 0x001294E1
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04001137 RID: 4407
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001138 RID: 4408
		private Row <<EMPTY_NAME>>;

		// Token: 0x04001139 RID: 4409
		private Col <<EMPTY_NAME>>;

		// Token: 0x0400113A RID: 4410
		private string <<EMPTY_NAME>>;

		// Token: 0x0400113B RID: 4411
		private RecordGrid <<EMPTY_NAME>>;
	}
}
