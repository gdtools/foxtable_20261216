using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x02000479 RID: 1145
	[o_00__("1098")]
	internal class RibbonConfigToolBar : RibbonItemContainer
	{
		// Token: 0x1700111C RID: 4380
		// (get) Token: 0x06004C7B RID: 19579 RVA: 0x00201CCD File Offset: 0x001FFECD
		[Browsable(false)]
		public new string Name
		{
			get
			{
				return "配置栏";
			}
		}

		// Token: 0x06004C7C RID: 19580 RVA: 0x00201CD4 File Offset: 0x001FFED4
		public RibbonConfigToolBar(DataRow A_0) : base(A_0)
		{
			base.Name = "配置栏";
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}
	}
}
