using System;
using System.ComponentModel;
using System.Windows.Forms;
using C1.Win.C1Command;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002AA RID: 682
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TopicPageEventArgs : ControlEventArgs
	{
		// Token: 0x06002409 RID: 9225 RVA: 0x000FAB35 File Offset: 0x000F8D35
		public TopicPageEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, C1TopicBarPageEventArgs A_2) : base(A_0, A_1)
		{
			this.o._0Oo00OOO. = new TopicPage(A_2.Page);
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x0600240A RID: 9226 RVA: 0x000FAB50 File Offset: 0x000F8D50
		public TopicPage Page
		{
			get
			{
				return this.o._0Oo00OOO.;
			}
		}

		// Token: 0x04000EEE RID: 3822
		private TopicPage <<EMPTY_NAME>>;
	}
}
