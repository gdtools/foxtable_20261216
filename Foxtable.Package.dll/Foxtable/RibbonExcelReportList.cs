using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x02000483 RID: 1155
	[O000o00("RibbonExcelReportList")]
	internal class RibbonExcelReportList : RibbonItem
	{
		// Token: 0x06004D04 RID: 19716 RVA: 0x002022D0 File Offset: 0x002004D0
		public RibbonExcelReportList(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700115C RID: 4444
		// (get) Token: 0x06004D05 RID: 19717 RVA: 0x002022E1 File Offset: 0x002004E1
		// (set) Token: 0x06004D06 RID: 19718 RVA: 0x002022FC File Offset: 0x002004FC
		[o_oo_oOo__(1.1)]
		[Category("属性")]
		[DisplayName("标题")]
		public string Text
		{
			get
			{
				if (this.Oo_0.0oO. == null)
				{
					this.Oo_0.0oO. = "";
				}
				return this.Oo_0.0oO.;
			}
			set
			{
				this.Oo_0.0oO. = value;
			}
		}

		// Token: 0x04001FA8 RID: 8104
		private string <<EMPTY_NAME>>;
	}
}
