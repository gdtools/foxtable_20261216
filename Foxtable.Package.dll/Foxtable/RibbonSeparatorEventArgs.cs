using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004AE RID: 1198
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonSeparatorEventArgs
	{
		// Token: 0x06004DB7 RID: 19895 RVA: 0x00202AE3 File Offset: 0x00200CE3
		public RibbonSeparatorEventArgs(Separator A_0)
		{
			this.O0O.O__00__Oo0. = A_0;
		}

		// Token: 0x170011AE RID: 4526
		// (get) Token: 0x06004DB8 RID: 19896 RVA: 0x00202AF2 File Offset: 0x00200CF2
		public Separator Separator
		{
			get
			{
				return this.O0O.O__00__Oo0.;
			}
		}

		// Token: 0x04002028 RID: 8232
		private Separator <<EMPTY_NAME>>;
	}
}
