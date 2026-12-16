using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x0200049B RID: 1179
	[O000o00("RibbonPaperList")]
	internal class RibbonPaperList : RibbonItem
	{
		// Token: 0x06004FEC RID: 20460 RVA: 0x002394DA File Offset: 0x002376DA
		public RibbonPaperList(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x06004FED RID: 20461 RVA: 0x002394EB File Offset: 0x002376EB
		// (set) Token: 0x06004FEE RID: 20462 RVA: 0x00239506 File Offset: 0x00237706
		[DisplayName("标题")]
		[o_oo_oOo__(1.1)]
		[Category("属性")]
		public string Text
		{
			get
			{
				if (this.o._OO0. == null)
				{
					this.o._OO0. = "";
				}
				return this.o._OO0.;
			}
			set
			{
				this.o._OO0. = value;
			}
		}

		// Token: 0x040020AA RID: 8362
		private string <<EMPTY_NAME>>;
	}
}
