using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004C2 RID: 1218
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ContextCommandEventArgs
	{
		// Token: 0x06005074 RID: 20596 RVA: 0x00239AE9 File Offset: 0x00237CE9
		public ContextCommandEventArgs(ContextCommand A_0)
		{
			this.O0o00.0. = A_0;
		}

		/// <summary>
		/// 返回触发时间的快捷菜单命令
		/// </summary>
		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x06005075 RID: 20597 RVA: 0x00239AF8 File Offset: 0x00237CF8
		public ContextCommand Command
		{
			get
			{
				return this.O0o00.0.;
			}
		}

		// Token: 0x0400211A RID: 8474
		private ContextCommand <<EMPTY_NAME>>;
	}
}
