using System;
using System.Drawing;
using System.Windows.Forms;
using C1.Win.C1Chart;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000146 RID: 326
	public class ChartEventArgs : ControlEventArgs
	{
		// Token: 0x06000F6A RID: 3946 RVA: 0x00068A2C File Offset: 0x00066C2C
		public ChartEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1) : base(A_0, A_1)
		{
			this.oO__o00Oo0_.O. = -1;
			this.O__oooooo_0.00. = -1;
			this.o__o00.0o_. = -1;
			this.oO__o00Oo0_.O. = (C1Chart)A_0;
			int num = -1;
			Point p = System.Windows.Forms.Control.MousePosition;
			p = this.oO__o00Oo0_.O..PointToClient(p);
			this.O00o_Oo.0. = p.X;
			this.o.OO_o0O0. = p.Y;
			if (this.oO__o00Oo0_.O..ChartGroups[0].CoordToDataIndex(p.X, p.Y, CoordinateFocusEnum.XandYCoord, ref this.oO__o00Oo0_.O., ref this.O__oooooo_0.00., ref num))
			{
				if (num <= 6)
				{
					this.o__o00.0o_. = 0;
					return;
				}
				this.oO__o00Oo0_.O. = -1;
				this.O__oooooo_0.00. = -1;
			}
			if (this.oO__o00Oo0_.O..ChartGroups[1].CoordToDataIndex(p.X, p.Y, CoordinateFocusEnum.XandYCoord, ref this.oO__o00Oo0_.O., ref this.O__oooooo_0.00., ref num))
			{
				if (num <= 6)
				{
					this.o__o00.0o_. = 1;
					return;
				}
				this.oO__o00Oo0_.O. = -1;
				this.O__oooooo_0.00. = -1;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000F6B RID: 3947 RVA: 0x00068B2F File Offset: 0x00066D2F
		public int SeriesIndex
		{
			get
			{
				return this.oO__o00Oo0_.O.;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000F6C RID: 3948 RVA: 0x00068B37 File Offset: 0x00066D37
		public int PointsIndex
		{
			get
			{
				return this.O__oooooo_0.00.;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000F6D RID: 3949 RVA: 0x00068B3F File Offset: 0x00066D3F
		public int GroupsIndex
		{
			get
			{
				return this.o__o00.0o_.;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000F6E RID: 3950 RVA: 0x00068B47 File Offset: 0x00066D47
		public int X
		{
			get
			{
				return this.O00o_Oo.0.;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000F6F RID: 3951 RVA: 0x00068B4F File Offset: 0x00066D4F
		public int Y
		{
			get
			{
				return this.o.OO_o0O0.;
			}
		}

		// Token: 0x040005E5 RID: 1509
		private C1Chart <<EMPTY_NAME>>;

		// Token: 0x040005E6 RID: 1510
		private readonly int <<EMPTY_NAME>>;

		// Token: 0x040005E7 RID: 1511
		private readonly int <<EMPTY_NAME>>;

		// Token: 0x040005E8 RID: 1512
		private readonly int <<EMPTY_NAME>>;

		// Token: 0x040005E9 RID: 1513
		private int <<EMPTY_NAME>>;

		// Token: 0x040005EA RID: 1514
		private int <<EMPTY_NAME>>;
	}
}
