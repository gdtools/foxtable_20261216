using System;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000439 RID: 1081
	internal class o00O000O : O0O0_O__0Ooo
	{
		// Token: 0x060048E3 RID: 18659 RVA: 0x001F5CE1 File Offset: 0x001F3EE1
		internal o00O000O(ControlHolder A_0)
		{
			this.o._0_O0. = A_0;
			this.o._0_O0. = ((SplitContainer)this.o._0_O0..ChildControl).SplitterDistance;
		}

		// Token: 0x060048E4 RID: 18660 RVA: 0x001F5D0B File Offset: 0x001F3F0B
		internal void <<EMPTY_NAME>>()
		{
			((SplitContainer)this.o._0_O0..ChildControl).SplitterDistance = this.o._0_O0.;
			this.o._0_O0..Selected = true;
		}

		// Token: 0x04001D7A RID: 7546
		private ControlHolder <<EMPTY_NAME>>;

		// Token: 0x04001D7B RID: 7547
		private int <<EMPTY_NAME>>;
	}
}
