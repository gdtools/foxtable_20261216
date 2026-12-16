using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004BC RID: 1212
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonGroupEventArgs
	{
		// Token: 0x06005068 RID: 20584 RVA: 0x00239A5F File Offset: 0x00237C5F
		public RibbonGroupEventArgs(Group A_0)
		{
			this.o0OO_O.oO_o. = A_0;
		}

		/// <summary>
		/// 返回触发事件的功能组
		/// </summary>
		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x06005069 RID: 20585 RVA: 0x00239A6E File Offset: 0x00237C6E
		public Group Group
		{
			get
			{
				return this.o0OO_O.oO_o.;
			}
		}

		// Token: 0x04002114 RID: 8468
		private Group <<EMPTY_NAME>>;
	}
}
