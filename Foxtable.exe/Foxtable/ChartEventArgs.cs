using System;
using System.Drawing;
using System.Windows.Forms;
using C1.Win.C1Chart;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000153 RID: 339
	public class ChartEventArgs : ControlEventArgs
	{
		// Token: 0x06001070 RID: 4208 RVA: 0x0007DE60 File Offset: 0x0007C060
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

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06001071 RID: 4209 RVA: 0x0007DF63 File Offset: 0x0007C163
		public int SeriesIndex
		{
			get
			{
				return this.oO__o00Oo0_.O.;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06001072 RID: 4210 RVA: 0x0007DF6B File Offset: 0x0007C16B
		public int PointsIndex
		{
			get
			{
				return this.O__oooooo_0.00.;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06001073 RID: 4211 RVA: 0x0007DF73 File Offset: 0x0007C173
		public int GroupsIndex
		{
			get
			{
				return this.o__o00.0o_.;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x0007DF7B File Offset: 0x0007C17B
		public int X
		{
			get
			{
				return this.O00o_Oo.0.;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06001075 RID: 4213 RVA: 0x0007DF83 File Offset: 0x0007C183
		public int Y
		{
			get
			{
				return this.o.OO_o0O0.;
			}
		}

		// Token: 0x04000659 RID: 1625
		private C1Chart <<EMPTY_NAME>>;

		// Token: 0x0400065A RID: 1626
		private readonly int <<EMPTY_NAME>>;

		// Token: 0x0400065B RID: 1627
		private readonly int <<EMPTY_NAME>>;

		// Token: 0x0400065C RID: 1628
		private readonly int <<EMPTY_NAME>>;

		// Token: 0x0400065D RID: 1629
		private int <<EMPTY_NAME>>;

		// Token: 0x0400065E RID: 1630
		private int <<EMPTY_NAME>>;
	}
}
