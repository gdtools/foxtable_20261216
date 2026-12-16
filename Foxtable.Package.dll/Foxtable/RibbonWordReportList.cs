using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x02000496 RID: 1174
	[O000o00("RibbonWordReportList")]
	internal class RibbonWordReportList : RibbonItem
	{
		// Token: 0x06004D8C RID: 19852 RVA: 0x002028DD File Offset: 0x00200ADD
		public RibbonWordReportList(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001198 RID: 4504
		// (get) Token: 0x06004D8D RID: 19853 RVA: 0x002028EE File Offset: 0x00200AEE
		// (set) Token: 0x06004D8E RID: 19854 RVA: 0x00202909 File Offset: 0x00200B09
		[Category("属性")]
		[o_oo_oOo__(1.1)]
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

		// Token: 0x04001FD7 RID: 8151
		private string <<EMPTY_NAME>>;
	}
}
