using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x02000486 RID: 1158
	[O000o00("RibbonExcelReportList")]
	internal class RibbonCodeReportList : RibbonItem
	{
		// Token: 0x06004F05 RID: 20229 RVA: 0x00238AAE File Offset: 0x00236CAE
		public RibbonCodeReportList(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700110C RID: 4364
		// (get) Token: 0x06004F06 RID: 20230 RVA: 0x00238ABF File Offset: 0x00236CBF
		// (set) Token: 0x06004F07 RID: 20231 RVA: 0x00238ADA File Offset: 0x00236CDA
		[o_oo_oOo__(1.1)]
		[DisplayName("标题")]
		[Category("属性")]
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

		// Token: 0x0400204F RID: 8271
		private string <<EMPTY_NAME>>;
	}
}
