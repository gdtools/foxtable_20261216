using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x0200048B RID: 1163
	[o_00__("1098")]
	internal class RibbonConfigToolBar : RibbonItemContainer
	{
		// Token: 0x17001121 RID: 4385
		// (get) Token: 0x06004F34 RID: 20276 RVA: 0x00238CA7 File Offset: 0x00236EA7
		[Browsable(false)]
		public new string Name
		{
			get
			{
				return "配置栏";
			}
		}

		// Token: 0x06004F35 RID: 20277 RVA: 0x00238CAE File Offset: 0x00236EAE
		public RibbonConfigToolBar(DataRow A_0) : base(A_0)
		{
			base.Name = "配置栏";
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}
	}
}
