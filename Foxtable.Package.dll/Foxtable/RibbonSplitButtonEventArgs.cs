using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x0200049F RID: 1183
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonSplitButtonEventArgs
	{
		// Token: 0x06004D98 RID: 19864 RVA: 0x00202982 File Offset: 0x00200B82
		public RibbonSplitButtonEventArgs(SplitButton A_0)
		{
			this.O0O.O__00__Oo0. = A_0;
		}

		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x06004D99 RID: 19865 RVA: 0x00202991 File Offset: 0x00200B91
		public SplitButton SplitButton
		{
			get
			{
				return this.O0O.O__00__Oo0.;
			}
		}

		// Token: 0x04002019 RID: 8217
		private SplitButton <<EMPTY_NAME>>;
	}
}
