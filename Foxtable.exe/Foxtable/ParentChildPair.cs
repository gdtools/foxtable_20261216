using System;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000436 RID: 1078
	internal class ParentChildPair
	{
		// Token: 0x060048DB RID: 18651 RVA: 0x001F5B8F File Offset: 0x001F3D8F
		internal ParentChildPair(ControlHolder A_0)
		{
			this.Holder = A_0;
			this.Parent = A_0.Parent;
		}

		// Token: 0x04001D74 RID: 7540
		internal ControlHolder Holder;

		// Token: 0x04001D75 RID: 7541
		internal Control Parent;
	}
}
