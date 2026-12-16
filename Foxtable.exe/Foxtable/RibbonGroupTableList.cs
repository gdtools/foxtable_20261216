using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x02000498 RID: 1176
	[O000o00("RibbonGroupTableList")]
	internal class RibbonGroupTableList : RibbonItem
	{
		// Token: 0x06004FDF RID: 20447 RVA: 0x0023941E File Offset: 0x0023761E
		public RibbonGroupTableList(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x06004FE0 RID: 20448 RVA: 0x0023942F File Offset: 0x0023762F
		// (set) Token: 0x06004FE1 RID: 20449 RVA: 0x0023944A File Offset: 0x0023764A
		[Category("属性")]
		[o_oo_oOo__(1.1)]
		[DisplayName("标题")]
		public string Text
		{
			get
			{
				if (this.o0OO_O.oO_o. == null)
				{
					this.o0OO_O.oO_o. = "";
				}
				return this.o0OO_O.oO_o.;
			}
			set
			{
				this.o0OO_O.oO_o. = value;
			}
		}

		// Token: 0x040020A6 RID: 8358
		private string <<EMPTY_NAME>>;
	}
}
