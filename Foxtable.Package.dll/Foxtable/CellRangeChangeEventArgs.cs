using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002EE RID: 750
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CellRangeChangeEventArgs
	{
		// Token: 0x06002785 RID: 10117 RVA: 0x0010BD95 File Offset: 0x00109F95
		public CellRangeChangeEventArgs(Table A_0, CellRange A_1, CellRange A_2)
		{
			this.OO00.00. = A_0;
			this.OO00.00. = A_1;
			this.o_O__o_o.0O00O. = A_2;
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06002786 RID: 10118 RVA: 0x0010BDB2 File Offset: 0x00109FB2
		public Table Table
		{
			get
			{
				return this.OO00.00.;
			}
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06002787 RID: 10119 RVA: 0x0010BDBA File Offset: 0x00109FBA
		public CellRange OldRange
		{
			get
			{
				return this.OO00.00.;
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06002788 RID: 10120 RVA: 0x0010BDC2 File Offset: 0x00109FC2
		public CellRange NewRange
		{
			get
			{
				return this.o_O__o_o.0O00O.;
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06002789 RID: 10121 RVA: 0x0010BDCA File Offset: 0x00109FCA
		// (set) Token: 0x0600278A RID: 10122 RVA: 0x0010BDD2 File Offset: 0x00109FD2
		public bool Cancel
		{
			get
			{
				return this.OO00.00.;
			}
			set
			{
				this.OO00.00. = value;
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x0600278B RID: 10123 RVA: 0x0010BDDB File Offset: 0x00109FDB
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04001063 RID: 4195
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001064 RID: 4196
		private CellRange <<EMPTY_NAME>>;

		// Token: 0x04001065 RID: 4197
		private CellRange <<EMPTY_NAME>>;

		// Token: 0x04001066 RID: 4198
		private bool <<EMPTY_NAME>>;
	}
}
