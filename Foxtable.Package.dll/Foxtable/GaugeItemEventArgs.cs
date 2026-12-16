using System;
using System.ComponentModel;
using System.Windows.Forms;
using C1.Win.C1Gauge;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200014C RID: 332
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GaugeItemEventArgs : ControlEventArgs
	{
		// Token: 0x06000F89 RID: 3977 RVA: 0x00068DFC File Offset: 0x00066FFC
		public GaugeItemEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ItemEventArgs A_2) : base(A_0, A_1)
		{
			this.O0._0. = A_2;
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000F8A RID: 3978 RVA: 0x00068E0D File Offset: 0x0006700D
		public C1GaugeBase Gauge
		{
			get
			{
				return this.O0._0..Gauge;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000F8B RID: 3979 RVA: 0x00068E1A File Offset: 0x0006701A
		public C1Gauge Container
		{
			get
			{
				return this.O0._0..Container;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000F8C RID: 3980 RVA: 0x00068E27 File Offset: 0x00067027
		public object Item
		{
			get
			{
				return this.O0._0..Item;
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000F8D RID: 3981 RVA: 0x00068E34 File Offset: 0x00067034
		public bool ItemEnabled
		{
			get
			{
				return this.O0._0..ItemEnabled;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000F8E RID: 3982 RVA: 0x00068E41 File Offset: 0x00067041
		public bool ItemHot
		{
			get
			{
				return this.O0._0..ItemHot;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000F8F RID: 3983 RVA: 0x00068E4E File Offset: 0x0006704E
		public bool ItemPressed
		{
			get
			{
				return this.O0._0..ItemPressed;
			}
		}

		// Token: 0x040005F6 RID: 1526
		private ItemEventArgs <<EMPTY_NAME>>;
	}
}
