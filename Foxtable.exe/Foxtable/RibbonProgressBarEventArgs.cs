using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004B7 RID: 1207
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonProgressBarEventArgs
	{
		// Token: 0x0600505E RID: 20574 RVA: 0x002399EC File Offset: 0x00237BEC
		public RibbonProgressBarEventArgs(ProgressBar A_0)
		{
			this.O0O.O__00__Oo0. = A_0;
		}

		/// <summary>
		/// 返回触发时间的进度条
		/// </summary>
		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x0600505F RID: 20575 RVA: 0x002399FB File Offset: 0x00237BFB
		public ProgressBar ProgressBar
		{
			get
			{
				return this.O0O.O__00__Oo0.;
			}
		}

		// Token: 0x0400210F RID: 8463
		private ProgressBar <<EMPTY_NAME>>;
	}
}
