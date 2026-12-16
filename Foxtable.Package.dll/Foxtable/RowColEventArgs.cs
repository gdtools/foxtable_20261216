using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000095 RID: 149
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RowColEventArgs
	{
		// Token: 0x06000581 RID: 1409 RVA: 0x0001D433 File Offset: 0x0001B633
		public RowColEventArgs(Table A_0, Row A_1, Col A_2, RecordGrid A_3)
		{
			this.o0_.00_oo_00O. = true;
			this.o0oO__.0. = A_0;
			this.o0oO__.0. = A_1;
			this.Oo_0Ooo.___oo. = A_2;
			this.o0oO__.0. = A_3;
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x0001D45F File Offset: 0x0001B65F
		public Table Table
		{
			get
			{
				return this.o0oO__.0.;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0001D467 File Offset: 0x0001B667
		public Row Row
		{
			get
			{
				return this.o0oO__.0.;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x0001D46F File Offset: 0x0001B66F
		public Col Col
		{
			get
			{
				return this.Oo_0Ooo.___oo.;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0001D477 File Offset: 0x0001B677
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x0001D47F File Offset: 0x0001B67F
		public bool Cancel
		{
			get
			{
				return this.Oo_0Ooo.___oo.;
			}
			set
			{
				this.Oo_0Ooo.___oo. = value;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0001D488 File Offset: 0x0001B688
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x0001D490 File Offset: 0x0001B690
		public bool IsFocusCell
		{
			get
			{
				return this.Oo_O.OoOOOO00o.;
			}
			internal set
			{
				this.Oo_O.OoOOOO00o. = value;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x0001D499 File Offset: 0x0001B699
		public RecordGrid RecordGrid
		{
			get
			{
				return this.o0oO__.0.;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x0001D4A1 File Offset: 0x0001B6A1
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x0001D4AE File Offset: 0x0001B6AE
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x0001D4B6 File Offset: 0x0001B6B6
		public bool Continue
		{
			get
			{
				return this.o0_.00_oo_00O.;
			}
			set
			{
				this.o0_.00_oo_00O. = value;
			}
		}

		// Token: 0x04000141 RID: 321
		private Table <<EMPTY_NAME>>;

		// Token: 0x04000142 RID: 322
		private Row <<EMPTY_NAME>>;

		// Token: 0x04000143 RID: 323
		private Col <<EMPTY_NAME>>;

		// Token: 0x04000144 RID: 324
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000145 RID: 325
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000146 RID: 326
		private RecordGrid <<EMPTY_NAME>>;

		// Token: 0x04000147 RID: 327
		private bool <<EMPTY_NAME>>;
	}
}
