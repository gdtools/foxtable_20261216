using System;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000426 RID: 1062
	internal class ParentChildPair
	{
		// Token: 0x0600462C RID: 17964 RVA: 0x001C5EA3 File Offset: 0x001C40A3
		internal ParentChildPair(ControlHolder A_0)
		{
			this.Holder = A_0;
			this.Parent = A_0.Parent;
		}

		// Token: 0x04001C9F RID: 7327
		internal ControlHolder Holder;

		// Token: 0x04001CA0 RID: 7328
		internal Control Parent;
	}
}
