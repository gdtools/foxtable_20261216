using System;
using System.Drawing;
using System.Windows.Forms;
using C1.Win.C1Chart;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000147 RID: 327
	public class ChartMouseEventArgs : ControlMouseEventArgs
	{
		// Token: 0x06000F70 RID: 3952 RVA: 0x00068B58 File Offset: 0x00066D58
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

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000F71 RID: 3953 RVA: 0x00068BEC File Offset: 0x00066DEC
		public int SeriesIndex
		{
			get
			{
				return this.O_O0ooO_00o_.O.;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000F72 RID: 3954 RVA: 0x00068BF4 File Offset: 0x00066DF4
		public int PointsIndex
		{
			get
			{
				return this.oO.Oo.;
			}
		}

		// Token: 0x040005EB RID: 1515
		private C1Chart <<EMPTY_NAME>>;

		// Token: 0x040005EC RID: 1516
		private readonly int <<EMPTY_NAME>>;

		// Token: 0x040005ED RID: 1517
		private readonly int <<EMPTY_NAME>>;
	}
}
