using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004BE RID: 1214
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonToggleGroupEventArgs
	{
		// Token: 0x0600506C RID: 20588 RVA: 0x00239A8D File Offset: 0x00237C8D
		public RibbonToggleGroupEventArgs(ToggleGroup A_0)
		{
			this.o0oo0.0Oo__0_. = A_0;
		}

		// Token: 0x170011B1 RID: 4529
		// (get) Token: 0x0600506D RID: 20589 RVA: 0x00239A9C File Offset: 0x00237C9C
		public ToggleGroup ToggleGroup
		{
			get
			{
				return this.o0oo0.0Oo__0_.;
			}
		}

		// Token: 0x04002116 RID: 8470
		private ToggleGroup <<EMPTY_NAME>>;
	}
}
