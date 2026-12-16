using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004C3 RID: 1219
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ContextCommandMenuEventArgs
	{
		// Token: 0x06005076 RID: 20598 RVA: 0x00239B00 File Offset: 0x00237D00
		public ContextCommandMenuEventArgs(ContextCommandMenu A_0)
		{
			this.O0o00.0. = A_0;
		}

		/// <summary>
		/// 返回触发事件的子菜单
		/// </summary>
		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x06005077 RID: 20599 RVA: 0x00239B0F File Offset: 0x00237D0F
		public ContextCommandMenu CommandMenu
		{
			get
			{
				return this.O0o00.0.;
			}
		}

		// Token: 0x0400211B RID: 8475
		private ContextCommandMenu <<EMPTY_NAME>>;
	}
}
