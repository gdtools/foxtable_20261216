using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004BF RID: 1215
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonTabEventArgs
	{
		// Token: 0x0600506E RID: 20590 RVA: 0x00239AA4 File Offset: 0x00237CA4
		public RibbonTabEventArgs(Tab A_0)
		{
			this.Oo.ooo. = A_0;
		}

		/// <summary>
		/// 返回触发事件的功能区
		/// </summary>
		// Token: 0x170011B2 RID: 4530
		// (get) Token: 0x0600506F RID: 20591 RVA: 0x00239AB3 File Offset: 0x00237CB3
		public Tab Tab
		{
			get
			{
				return this.Oo.ooo.;
			}
		}

		// Token: 0x04002117 RID: 8471
		private Tab <<EMPTY_NAME>>;
	}
}
