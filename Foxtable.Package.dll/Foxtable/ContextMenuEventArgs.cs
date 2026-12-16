using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004AF RID: 1199
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ContextMenuEventArgs
	{
		// Token: 0x06004DB9 RID: 19897 RVA: 0x00202AFA File Offset: 0x00200CFA
		public ContextMenuEventArgs(ContextMenu A_0)
		{
			this.O0o00.0. = A_0;
		}

		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x06004DBA RID: 19898 RVA: 0x00202B09 File Offset: 0x00200D09
		public ContextMenu ContextMenu
		{
			get
			{
				return this.O0o00.0.;
			}
		}

		// Token: 0x04002029 RID: 8233
		private ContextMenu <<EMPTY_NAME>>;
	}
}
