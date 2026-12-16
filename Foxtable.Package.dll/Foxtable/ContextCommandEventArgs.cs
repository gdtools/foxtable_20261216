using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004B0 RID: 1200
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ContextCommandEventArgs
	{
		// Token: 0x06004DBB RID: 19899 RVA: 0x00202B11 File Offset: 0x00200D11
		public ContextCommandEventArgs(ContextCommand A_0)
		{
			this.O0o00.0. = A_0;
		}

		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x06004DBC RID: 19900 RVA: 0x00202B20 File Offset: 0x00200D20
		public ContextCommand Command
		{
			get
			{
				return this.O0o00.0.;
			}
		}

		// Token: 0x0400202A RID: 8234
		private ContextCommand <<EMPTY_NAME>>;
	}
}
