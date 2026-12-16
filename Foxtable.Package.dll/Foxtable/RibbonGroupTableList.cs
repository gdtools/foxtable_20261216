using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x02000486 RID: 1158
	[O000o00("RibbonGroupTableList")]
	internal class RibbonGroupTableList : RibbonItem
	{
		// Token: 0x06004D26 RID: 19750 RVA: 0x00202446 File Offset: 0x00200646
		public RibbonGroupTableList(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x06004D27 RID: 19751 RVA: 0x00202457 File Offset: 0x00200657
		// (set) Token: 0x06004D28 RID: 19752 RVA: 0x00202472 File Offset: 0x00200672
		[o_oo_oOo__(1.1)]
		[DisplayName("标题")]
		[Category("属性")]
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

		// Token: 0x04001FB6 RID: 8118
		private string <<EMPTY_NAME>>;
	}
}
