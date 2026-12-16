using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x020004A8 RID: 1192
	[O000o00("RibbonWordReportList")]
	internal class RibbonWordReportList : RibbonItem
	{
		// Token: 0x06005045 RID: 20549 RVA: 0x002398B5 File Offset: 0x00237AB5
		public RibbonWordReportList(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x06005046 RID: 20550 RVA: 0x002398C6 File Offset: 0x00237AC6
		// (set) Token: 0x06005047 RID: 20551 RVA: 0x002398E1 File Offset: 0x00237AE1
		[o_oo_oOo__(1.1)]
		[Category("属性")]
		[DisplayName("标题")]
		public string Text
		{
			get
			{
				if (this.Oo_0Ooo.___oo. == null)
				{
					this.Oo_0Ooo.___oo. = "";
				}
				return this.Oo_0Ooo.___oo.;
			}
			set
			{
				this.Oo_0Ooo.___oo. = value;
			}
		}

		// Token: 0x040020C7 RID: 8391
		private string <<EMPTY_NAME>>;
	}
}
