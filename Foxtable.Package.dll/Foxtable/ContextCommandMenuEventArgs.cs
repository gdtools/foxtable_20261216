using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004B1 RID: 1201
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ContextCommandMenuEventArgs
	{
		// Token: 0x06004DBD RID: 19901 RVA: 0x00202B28 File Offset: 0x00200D28
		public ContextCommandMenuEventArgs(ContextCommandMenu A_0)
		{
			this.O0o00.0. = A_0;
		}

		// Token: 0x170011B1 RID: 4529
		// (get) Token: 0x06004DBE RID: 19902 RVA: 0x00202B37 File Offset: 0x00200D37
		public ContextCommandMenu CommandMenu
		{
			get
			{
				return this.O0o00.0.;
			}
		}

		// Token: 0x0400202B RID: 8235
		private ContextCommandMenu <<EMPTY_NAME>>;
	}
}
