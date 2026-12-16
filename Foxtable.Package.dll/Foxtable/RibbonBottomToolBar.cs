using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x0200046F RID: 1135
	internal class RibbonBottomToolBar : RibbonItemContainer
	{
		// Token: 0x170010EF RID: 4335
		// (get) Token: 0x06004C18 RID: 19480 RVA: 0x002018C2 File Offset: 0x001FFAC2
		[Browsable(false)]
		public new string Name
		{
			get
			{
				return "下工具栏";
			}
		}

		// Token: 0x06004C19 RID: 19481 RVA: 0x002018C9 File Offset: 0x001FFAC9
		public RibbonBottomToolBar(DataRow A_0) : base(A_0)
		{
			base.Name = "下工具栏";
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}
	}
}
