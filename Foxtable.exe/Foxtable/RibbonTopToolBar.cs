using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x020004A5 RID: 1189
	internal class RibbonTopToolBar : RibbonItemContainer
	{
		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x06005029 RID: 20521 RVA: 0x0023976D File Offset: 0x0023796D
		[Browsable(false)]
		public new string Name
		{
			get
			{
				return "上工具栏";
			}
		}

		// Token: 0x0600502A RID: 20522 RVA: 0x00239774 File Offset: 0x00237974
		public RibbonTopToolBar(DataRow A_0) : base(A_0)
		{
			base.Name = "上工具栏";
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}
	}
}
