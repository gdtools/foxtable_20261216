using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using C1.Win.C1Gauge;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200015A RID: 346
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GaugeItemMouseEventArgs : GaugeItemEventArgs
	{
		// Token: 0x06001096 RID: 4246 RVA: 0x0007E28F File Offset: 0x0007C48F
		public GaugeItemMouseEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ItemMouseEventArgs A_2) : base(A_0, A_1, A_2)
		{
			this.OO0OOo.__. = A_2;
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06001097 RID: 4247 RVA: 0x0007E2A1 File Offset: 0x0007C4A1
		public MouseButtons Button
		{
			get
			{
				return this.OO0OOo.__..Button;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06001098 RID: 4248 RVA: 0x0007E2AE File Offset: 0x0007C4AE
		public int Clicks
		{
			get
			{
				return this.OO0OOo.__..Clicks;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06001099 RID: 4249 RVA: 0x0007E2BB File Offset: 0x0007C4BB
		public Point Location
		{
			get
			{
				return this.OO0OOo.__..Location;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x0600109A RID: 4250 RVA: 0x0007E2C8 File Offset: 0x0007C4C8
		public int X
		{
			get
			{
				return this.OO0OOo.__..X;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x0600109B RID: 4251 RVA: 0x0007E2D5 File Offset: 0x0007C4D5
		public int Y
		{
			get
			{
				return this.OO0OOo.__..Y;
			}
		}

		// Token: 0x0400066B RID: 1643
		private ItemMouseEventArgs <<EMPTY_NAME>>;
	}
}
