using System;
using System.ComponentModel;
using System.Windows.Forms;
using C1.Win.C1Command;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003F3 RID: 1011
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TopicLinkEventArgs : ControlEventArgs
	{
		// Token: 0x06004190 RID: 16784 RVA: 0x001D8F90 File Offset: 0x001D7190
		public TopicLinkEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, C1TopicBarClickEventArgs A_2) : base(A_0, A_1)
		{
			this.o._0Oo00OOO. = new TopicLink(A_2.Link);
			this.o._0Oo00OOO. = new TopicPage(A_2.Page);
		}

		/// <summary>
		/// 所单击的任务
		/// </summary>
		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06004191 RID: 16785 RVA: 0x001D8FBC File Offset: 0x001D71BC
		public TopicLink Link
		{
			get
			{
				return this.o._0Oo00OOO.;
			}
		}

		/// <summary>
		/// 任务所在的页面
		/// </summary>
		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06004192 RID: 16786 RVA: 0x001D8FC4 File Offset: 0x001D71C4
		public TopicPage Page
		{
			get
			{
				return this.o._0Oo00OOO.;
			}
		}

		// Token: 0x04001A6F RID: 6767
		private TopicLink <<EMPTY_NAME>>;

		// Token: 0x04001A70 RID: 6768
		private TopicPage <<EMPTY_NAME>>;
	}
}
