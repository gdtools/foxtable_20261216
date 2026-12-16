using System;
using System.Runtime.InteropServices;
using C1.Win.C1FlexGrid;

namespace Foxtable
{
	// Token: 0x02000315 RID: 789
	[ComVisible(true)]
	public class CellRange
	{
		// Token: 0x06002A8C RID: 10892 RVA: 0x0012E0BD File Offset: 0x0012C2BD
		public CellRange(Table A_0, CellRange A_1)
		{
			this.OO00.00. = A_0;
			this.OO00.00. = A_1;
		}

		/// <summary>
		/// 返回最上边一行位置
		/// </summary>
		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x06002A8D RID: 10893 RVA: 0x0012E0D3 File Offset: 0x0012C2D3
		public int TopRow
		{
			get
			{
				return this.OO00.00..TopRow - this.OO00.00..foxGrid.Rows.Fixed;
			}
		}

		/// <summary>
		/// 返回最下边一行位置
		/// </summary>
		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06002A8E RID: 10894 RVA: 0x0012E0F6 File Offset: 0x0012C2F6
		public int BottomRow
		{
			get
			{
				return this.OO00.00..BottomRow - this.OO00.00..foxGrid.Rows.Fixed;
			}
		}

		/// <summary>
		/// 返回最左边一列位置
		/// </summary>
		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06002A8F RID: 10895 RVA: 0x0012E119 File Offset: 0x0012C319
		public int LeftCol
		{
			get
			{
				return this.OO00.00..LeftCol - this.OO00.00..foxGrid.Cols.Fixed;
			}
		}

		/// <summary>
		///  返回最右边一列位置
		/// </summary>
		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06002A90 RID: 10896 RVA: 0x0012E13C File Offset: 0x0012C33C
		public int RightCol
		{
			get
			{
				return this.OO00.00..RightCol - this.OO00.00..foxGrid.Cols.Fixed;
			}
		}

		/// <summary>
		/// 返回或设置起始行位置
		/// </summary>
		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06002A91 RID: 10897 RVA: 0x0012E15F File Offset: 0x0012C35F
		// (set) Token: 0x06002A92 RID: 10898 RVA: 0x0012E182 File Offset: 0x0012C382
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

		/// <summary>
		/// 返回或设置结束行位置
		/// </summary>
		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06002A93 RID: 10899 RVA: 0x0012E1A6 File Offset: 0x0012C3A6
		// (set) Token: 0x06002A94 RID: 10900 RVA: 0x0012E1C9 File Offset: 0x0012C3C9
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

		/// <summary>
		/// 返回或设置起始列位置
		/// </summary>
		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06002A95 RID: 10901 RVA: 0x0012E1ED File Offset: 0x0012C3ED
		// (set) Token: 0x06002A96 RID: 10902 RVA: 0x0012E210 File Offset: 0x0012C410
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

		/// <summary>
		/// 返回或设置结束列位置
		/// </summary>
		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06002A97 RID: 10903 RVA: 0x0012E234 File Offset: 0x0012C434
		// (set) Token: 0x06002A98 RID: 10904 RVA: 0x0012E257 File Offset: 0x0012C457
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

		// Token: 0x04001193 RID: 4499
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001194 RID: 4500
		private CellRange <<EMPTY_NAME>>;
	}
}
