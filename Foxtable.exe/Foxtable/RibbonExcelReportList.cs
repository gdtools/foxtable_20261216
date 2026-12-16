using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x02000495 RID: 1173
	[O000o00("RibbonExcelReportList")]
	internal class RibbonExcelReportList : RibbonItem
	{
		// Token: 0x06004FBD RID: 20413 RVA: 0x002392A8 File Offset: 0x002374A8
		public RibbonExcelReportList(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001161 RID: 4449
		// (get) Token: 0x06004FBE RID: 20414 RVA: 0x002392B9 File Offset: 0x002374B9
		// (set) Token: 0x06004FBF RID: 20415 RVA: 0x002392D4 File Offset: 0x002374D4
		[Category("属性")]
		[o_oo_oOo__(1.1)]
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

		// Token: 0x04002098 RID: 8344
		private string <<EMPTY_NAME>>;
	}
}
