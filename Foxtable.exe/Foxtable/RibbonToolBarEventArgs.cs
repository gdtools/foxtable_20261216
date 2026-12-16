using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004BD RID: 1213
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonToolBarEventArgs
	{
		// Token: 0x0600506A RID: 20586 RVA: 0x00239A76 File Offset: 0x00237C76
		public RibbonToolBarEventArgs(ToolBar A_0)
		{
			this.o0oo0.0Oo__0_. = A_0;
		}

		/// <summary>
		/// 返回触发事件的工具栏
		/// </summary>
		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x0600506B RID: 20587 RVA: 0x00239A85 File Offset: 0x00237C85
		public ToolBar ToolBar
		{
			get
			{
				return this.o0oo0.0Oo__0_.;
			}
		}

		// Token: 0x04002115 RID: 8469
		private ToolBar <<EMPTY_NAME>>;
	}
}
