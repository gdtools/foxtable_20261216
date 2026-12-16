using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004C1 RID: 1217
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ContextMenuEventArgs
	{
		// Token: 0x06005072 RID: 20594 RVA: 0x00239AD2 File Offset: 0x00237CD2
		public ContextMenuEventArgs(ContextMenu A_0)
		{
			this.O0o00.0. = A_0;
		}

		/// <summary>
		/// 返回触发事件的快捷菜单
		/// </summary>
		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x06005073 RID: 20595 RVA: 0x00239AE1 File Offset: 0x00237CE1
		public ContextMenu ContextMenu
		{
			get
			{
				return this.O0o00.0.;
			}
		}

		// Token: 0x04002119 RID: 8473
		private ContextMenu <<EMPTY_NAME>>;
	}
}
