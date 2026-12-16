using System;
using System.ComponentModel;
using System.Windows.Forms;
using C1.Win.C1Command;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002BA RID: 698
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TopicPageEventArgs : ControlEventArgs
	{
		// Token: 0x0600262D RID: 9773 RVA: 0x0011A6C5 File Offset: 0x001188C5
		public TopicPageEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, C1TopicBarPageEventArgs A_2) : base(A_0, A_1)
		{
			this.o._0Oo00OOO. = new TopicPage(A_2.Page);
		}

		/// <summary>
		/// 触发事件的页面
		/// </summary>
		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x0600262E RID: 9774 RVA: 0x0011A6E0 File Offset: 0x001188E0
		public TopicPage Page
		{
			get
			{
				return this.o._0Oo00OOO.;
			}
		}

		// Token: 0x04000FD3 RID: 4051
		private TopicPage <<EMPTY_NAME>>;
	}
}
