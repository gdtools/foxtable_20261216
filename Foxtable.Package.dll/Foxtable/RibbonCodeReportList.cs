using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x02000474 RID: 1140
	[O000o00("RibbonExcelReportList")]
	internal class RibbonCodeReportList : RibbonItem
	{
		// Token: 0x06004C4C RID: 19532 RVA: 0x00201AD4 File Offset: 0x001FFCD4
		public RibbonCodeReportList(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x06004C4D RID: 19533 RVA: 0x00201AE5 File Offset: 0x001FFCE5
		// (set) Token: 0x06004C4E RID: 19534 RVA: 0x00201B00 File Offset: 0x001FFD00
		[Category("属性")]
		[o_oo_oOo__(1.1)]
		[DisplayName("标题")]
		public string Text
		{
			get
			{
				if (this.O_0O_oOOo.0_o. == null)
				{
					this.O_0O_oOOo.0_o. = "";
				}
				return this.O_0O_oOOo.0_o.;
			}
			set
			{
				this.O_0O_oOOo.0_o. = value;
			}
		}

		// Token: 0x04001F5F RID: 8031
		private string <<EMPTY_NAME>>;
	}
}
