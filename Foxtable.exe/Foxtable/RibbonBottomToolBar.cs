using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x02000481 RID: 1153
	internal class RibbonBottomToolBar : RibbonItemContainer
	{
		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x06004ED1 RID: 20177 RVA: 0x0023889C File Offset: 0x00236A9C
		[Browsable(false)]
		public new string Name
		{
			get
			{
				return "下工具栏";
			}
		}

		// Token: 0x06004ED2 RID: 20178 RVA: 0x002388A3 File Offset: 0x00236AA3
		public RibbonBottomToolBar(DataRow A_0) : base(A_0)
		{
			base.Name = "下工具栏";
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}
	}
}
