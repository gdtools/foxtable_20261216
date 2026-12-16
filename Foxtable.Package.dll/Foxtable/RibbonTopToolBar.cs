using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x02000493 RID: 1171
	internal class RibbonTopToolBar : RibbonItemContainer
	{
		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x06004D70 RID: 19824 RVA: 0x00202795 File Offset: 0x00200995
		[Browsable(false)]
		public new string Name
		{
			get
			{
				return "上工具栏";
			}
		}

		// Token: 0x06004D71 RID: 19825 RVA: 0x0020279C File Offset: 0x0020099C
		public RibbonTopToolBar(DataRow A_0) : base(A_0)
		{
			base.Name = "上工具栏";
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}
	}
}
