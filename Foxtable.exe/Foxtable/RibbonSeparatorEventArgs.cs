using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004C0 RID: 1216
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonSeparatorEventArgs
	{
		// Token: 0x06005070 RID: 20592 RVA: 0x00239ABB File Offset: 0x00237CBB
		public RibbonSeparatorEventArgs(Separator A_0)
		{
			this.O0O.O__00__Oo0. = A_0;
		}

		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x06005071 RID: 20593 RVA: 0x00239ACA File Offset: 0x00237CCA
		public Separator Separator
		{
			get
			{
				return this.O0O.O__00__Oo0.;
			}
		}

		// Token: 0x04002118 RID: 8472
		private Separator <<EMPTY_NAME>>;
	}
}
