using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004A5 RID: 1189
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonProgressBarEventArgs
	{
		// Token: 0x06004DA5 RID: 19877 RVA: 0x00202A14 File Offset: 0x00200C14
		public RibbonProgressBarEventArgs(ProgressBar A_0)
		{
			this.O0O.O__00__Oo0. = A_0;
		}

		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x06004DA6 RID: 19878 RVA: 0x00202A23 File Offset: 0x00200C23
		public ProgressBar ProgressBar
		{
			get
			{
				return this.O0O.O__00__Oo0.;
			}
		}

		// Token: 0x0400201F RID: 8223
		private ProgressBar <<EMPTY_NAME>>;
	}
}
