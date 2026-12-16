using System;
using System.Drawing;
using System.Windows.Forms;
using C1.Win.C1Chart;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000154 RID: 340
	public class ChartMouseEventArgs : ControlMouseEventArgs
	{
		// Token: 0x06001076 RID: 4214 RVA: 0x0007DF8C File Offset: 0x0007C18C
		public ChartMouseEventArgs(System.Windows.Forms.Control A_0, MouseButtons A_1, int A_2, int A_3, int A_4, int A_5, Foxtable.WinForm.Form A_6) : base(A_0, A_1, A_2, A_3, A_4, A_5, A_6)
		{
			this.O_O0ooO_00o_.O. = -1;
			this.oO.Oo. = -1;
			this.oO__o00Oo0_.O. = (C1Chart)A_0;
			int num = -1;
			Point p = System.Windows.Forms.Control.MousePosition;
			p = this.oO__o00Oo0_.O..PointToClient(p);
			if (this.oO__o00Oo0_.O..ChartGroups[0].CoordToDataIndex(p.X, p.Y, CoordinateFocusEnum.XandYCoord, ref this.O_O0ooO_00o_.O., ref this.oO.Oo., ref num) && num > 6)
			{
				this.O_O0ooO_00o_.O. = -1;
				this.oO.Oo. = -1;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x0007E020 File Offset: 0x0007C220
		public int SeriesIndex
		{
			get
			{
				return this.O_O0ooO_00o_.O.;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06001078 RID: 4216 RVA: 0x0007E028 File Offset: 0x0007C228
		public int PointsIndex
		{
			get
			{
				return this.oO.Oo.;
			}
		}

		// Token: 0x0400065F RID: 1631
		private C1Chart <<EMPTY_NAME>>;

		// Token: 0x04000660 RID: 1632
		private readonly int <<EMPTY_NAME>>;

		// Token: 0x04000661 RID: 1633
		private readonly int <<EMPTY_NAME>>;
	}
}
