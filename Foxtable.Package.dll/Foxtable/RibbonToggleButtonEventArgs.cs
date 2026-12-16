using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x0200049E RID: 1182
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonToggleButtonEventArgs
	{
		// Token: 0x06004D96 RID: 19862 RVA: 0x0020296B File Offset: 0x00200B6B
		public RibbonToggleButtonEventArgs(ToggleButton A_0)
		{
			this.o0oo0.0Oo__0_. = A_0;
		}

		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x06004D97 RID: 19863 RVA: 0x0020297A File Offset: 0x00200B7A
		public ToggleButton ToggleButton
		{
			get
			{
				return this.o0oo0.0Oo__0_.;
			}
		}

		// Token: 0x04002018 RID: 8216
		private ToggleButton <<EMPTY_NAME>>;
	}
}
