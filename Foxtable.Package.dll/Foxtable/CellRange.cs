using System;
using System.Runtime.InteropServices;
using C1.Win.C1FlexGrid;

namespace Foxtable
{
	// Token: 0x02000306 RID: 774
	[ComVisible(true)]
	public class CellRange
	{
		// Token: 0x0600286D RID: 10349 RVA: 0x0010EC19 File Offset: 0x0010CE19
		public CellRange(Table A_0, CellRange A_1)
		{
			this.OO00.00. = A_0;
			this.OO00.00. = A_1;
		}

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x0600286E RID: 10350 RVA: 0x0010EC2F File Offset: 0x0010CE2F
		public int TopRow
		{
			get
			{
				return this.OO00.00..TopRow - this.OO00.00..foxGrid.Rows.Fixed;
			}
		}

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x0600286F RID: 10351 RVA: 0x0010EC52 File Offset: 0x0010CE52
		public int BottomRow
		{
			get
			{
				return this.OO00.00..BottomRow - this.OO00.00..foxGrid.Rows.Fixed;
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06002870 RID: 10352 RVA: 0x0010EC75 File Offset: 0x0010CE75
		public int LeftCol
		{
			get
			{
				return this.OO00.00..LeftCol - this.OO00.00..foxGrid.Cols.Fixed;
			}
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06002871 RID: 10353 RVA: 0x0010EC98 File Offset: 0x0010CE98
		public int RightCol
		{
			get
			{
				return this.OO00.00..RightCol - this.OO00.00..foxGrid.Cols.Fixed;
			}
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x06002872 RID: 10354 RVA: 0x0010ECBB File Offset: 0x0010CEBB
		// (set) Token: 0x06002873 RID: 10355 RVA: 0x0010ECDE File Offset: 0x0010CEDE
		public int RowSel
		{
			get
			{
				return this.OO00.00..r1 - this.OO00.00..foxGrid.Rows.Fixed;
			}
			set
			{
				this.OO00.00..r1 = value + this.OO00.00..foxGrid.Rows.Fixed;
			}
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x06002874 RID: 10356 RVA: 0x0010ED02 File Offset: 0x0010CF02
		// (set) Token: 0x06002875 RID: 10357 RVA: 0x0010ED25 File Offset: 0x0010CF25
		public int RowEnd
		{
			get
			{
				return this.OO00.00..r2 - this.OO00.00..foxGrid.Rows.Fixed;
			}
			set
			{
				this.OO00.00..r2 = value + this.OO00.00..foxGrid.Rows.Fixed;
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06002876 RID: 10358 RVA: 0x0010ED49 File Offset: 0x0010CF49
		// (set) Token: 0x06002877 RID: 10359 RVA: 0x0010ED6C File Offset: 0x0010CF6C
		public int ColSel
		{
			get
			{
				return this.OO00.00..c1 - this.OO00.00..foxGrid.Cols.Fixed;
			}
			set
			{
				this.OO00.00..c1 = value + this.OO00.00..foxGrid.Cols.Fixed;
			}
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06002878 RID: 10360 RVA: 0x0010ED90 File Offset: 0x0010CF90
		// (set) Token: 0x06002879 RID: 10361 RVA: 0x0010EDB3 File Offset: 0x0010CFB3
		public int ColEnd
		{
			get
			{
				return this.OO00.00..c2 - this.OO00.00..foxGrid.Cols.Fixed;
			}
			set
			{
				this.OO00.00..c2 = value + this.OO00.00..foxGrid.Cols.Fixed;
			}
		}

		// Token: 0x040010C3 RID: 4291
		private Table <<EMPTY_NAME>>;

		// Token: 0x040010C4 RID: 4292
		private CellRange <<EMPTY_NAME>>;
	}
}
