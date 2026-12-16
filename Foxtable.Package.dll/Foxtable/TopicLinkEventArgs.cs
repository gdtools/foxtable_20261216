using System;
using System.ComponentModel;
using System.Windows.Forms;
using C1.Win.C1Command;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003E3 RID: 995
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TopicLinkEventArgs : ControlEventArgs
	{
		// Token: 0x06003F23 RID: 16163 RVA: 0x001B3A04 File Offset: 0x001B1C04
		public TopicLinkEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, C1TopicBarClickEventArgs A_2) : base(A_0, A_1)
		{
			this.o._0Oo00OOO. = new TopicLink(A_2.Link);
			this.o._0Oo00OOO. = new TopicPage(A_2.Page);
		}

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06003F24 RID: 16164 RVA: 0x001B3A30 File Offset: 0x001B1C30
		public TopicLink Link
		{
			get
			{
				return this.o._0Oo00OOO.;
			}
		}

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x06003F25 RID: 16165 RVA: 0x001B3A38 File Offset: 0x001B1C38
		public TopicPage Page
		{
			get
			{
				return this.o._0Oo00OOO.;
			}
		}

		// Token: 0x0400199F RID: 6559
		private TopicLink <<EMPTY_NAME>>;

		// Token: 0x040019A0 RID: 6560
		private TopicPage <<EMPTY_NAME>>;
	}
}
