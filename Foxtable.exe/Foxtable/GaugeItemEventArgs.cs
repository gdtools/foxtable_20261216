using System;
using System.ComponentModel;
using System.Windows.Forms;
using C1.Win.C1Gauge;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000159 RID: 345
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GaugeItemEventArgs : ControlEventArgs
	{
		// Token: 0x0600108F RID: 4239 RVA: 0x0007E230 File Offset: 0x0007C430
		public GaugeItemEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ItemEventArgs A_2) : base(A_0, A_1)
		{
			this.O0._0. = A_2;
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06001090 RID: 4240 RVA: 0x0007E241 File Offset: 0x0007C441
		public C1GaugeBase Gauge
		{
			get
			{
				return this.O0._0..Gauge;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06001091 RID: 4241 RVA: 0x0007E24E File Offset: 0x0007C44E
		public C1Gauge Container
		{
			get
			{
				return this.O0._0..Container;
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x0007E25B File Offset: 0x0007C45B
		public object Item
		{
			get
			{
				return this.O0._0..Item;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06001093 RID: 4243 RVA: 0x0007E268 File Offset: 0x0007C468
		public bool ItemEnabled
		{
			get
			{
				return this.O0._0..ItemEnabled;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06001094 RID: 4244 RVA: 0x0007E275 File Offset: 0x0007C475
		public bool ItemHot
		{
			get
			{
				return this.O0._0..ItemHot;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06001095 RID: 4245 RVA: 0x0007E282 File Offset: 0x0007C482
		public bool ItemPressed
		{
			get
			{
				return this.O0._0..ItemPressed;
			}
		}

		// Token: 0x0400066A RID: 1642
		private ItemEventArgs <<EMPTY_NAME>>;
	}
}
