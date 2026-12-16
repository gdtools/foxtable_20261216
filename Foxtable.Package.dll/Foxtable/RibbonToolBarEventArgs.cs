using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004AB RID: 1195
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonToolBarEventArgs
	{
		// Token: 0x06004DB1 RID: 19889 RVA: 0x00202A9E File Offset: 0x00200C9E
		public RibbonToolBarEventArgs(ToolBar A_0)
		{
			this.o0oo0.0Oo__0_. = A_0;
		}

		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x06004DB2 RID: 19890 RVA: 0x00202AAD File Offset: 0x00200CAD
		public ToolBar ToolBar
		{
			get
			{
				return this.o0oo0.0Oo__0_.;
			}
		}

		// Token: 0x04002025 RID: 8229
		private ToolBar <<EMPTY_NAME>>;
	}
}
