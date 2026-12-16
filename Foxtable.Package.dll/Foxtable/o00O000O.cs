using System;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000429 RID: 1065
	internal class o00O000O : O0O0_O__0Ooo
	{
		// Token: 0x06004634 RID: 17972 RVA: 0x001C5FF5 File Offset: 0x001C41F5
		internal o00O000O(ControlHolder A_0)
		{
			this.o._0_O0. = A_0;
			this.o._0_O0. = ((SplitContainer)this.o._0_O0..ChildControl).SplitterDistance;
		}

		// Token: 0x06004635 RID: 17973 RVA: 0x001C601F File Offset: 0x001C421F
		internal void <<EMPTY_NAME>>()
		{
			((SplitContainer)this.o._0_O0..ChildControl).SplitterDistance = this.o._0_O0.;
			this.o._0_O0..Selected = true;
		}

		// Token: 0x04001CA5 RID: 7333
		private ControlHolder <<EMPTY_NAME>>;

		// Token: 0x04001CA6 RID: 7334
		private int <<EMPTY_NAME>>;
	}
}
