using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x02000489 RID: 1161
	[O000o00("RibbonPaperList")]
	internal class RibbonPaperList : RibbonItem
	{
		// Token: 0x06004D33 RID: 19763 RVA: 0x00202502 File Offset: 0x00200702
		public RibbonPaperList(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x06004D34 RID: 19764 RVA: 0x00202513 File Offset: 0x00200713
		// (set) Token: 0x06004D35 RID: 19765 RVA: 0x0020252E File Offset: 0x0020072E
		[Category("属性")]
		[DisplayName("标题")]
		[o_oo_oOo__(1.1)]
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

		// Token: 0x04001FBA RID: 8122
		private string <<EMPTY_NAME>>;
	}
}
