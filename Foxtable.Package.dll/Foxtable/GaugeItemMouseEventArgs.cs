using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using C1.Win.C1Gauge;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200014D RID: 333
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GaugeItemMouseEventArgs : GaugeItemEventArgs
	{
		// Token: 0x06000F90 RID: 3984 RVA: 0x00068E5B File Offset: 0x0006705B
		public GaugeItemMouseEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ItemMouseEventArgs A_2) : base(A_0, A_1, A_2)
		{
			this.OO0OOo.__. = A_2;
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000F91 RID: 3985 RVA: 0x00068E6D File Offset: 0x0006706D
		public MouseButtons Button
		{
			get
			{
				return this.OO0OOo.__..Button;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000F92 RID: 3986 RVA: 0x00068E7A File Offset: 0x0006707A
		public int Clicks
		{
			get
			{
				return this.OO0OOo.__..Clicks;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000F93 RID: 3987 RVA: 0x00068E87 File Offset: 0x00067087
		public Point Location
		{
			get
			{
				return this.OO0OOo.__..Location;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000F94 RID: 3988 RVA: 0x00068E94 File Offset: 0x00067094
		public int X
		{
			get
			{
				return this.OO0OOo.__..X;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000F95 RID: 3989 RVA: 0x00068EA1 File Offset: 0x000670A1
		public int Y
		{
			get
			{
				return this.OO0OOo.__..Y;
			}
		}

		// Token: 0x040005F7 RID: 1527
		private ItemMouseEventArgs <<EMPTY_NAME>>;
	}
}
