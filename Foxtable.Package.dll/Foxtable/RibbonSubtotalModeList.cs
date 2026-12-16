using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x0200048C RID: 1164
	[O000o00("RibbbonSubtotalModeList")]
	internal class RibbonSubtotalModeList : RibbonItem
	{
		// Token: 0x06004D41 RID: 19777 RVA: 0x00202595 File Offset: 0x00200795
		public RibbonSubtotalModeList(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x06004D42 RID: 19778 RVA: 0x002025A6 File Offset: 0x002007A6
		// (set) Token: 0x06004D43 RID: 19779 RVA: 0x002025C1 File Offset: 0x002007C1
		[Category("属性")]
		[DisplayName("标题")]
		[o_oo_oOo__(1.1)]
		public string Text
		{
			get
			{
				if (this.Oo00o._. == null)
				{
					this.Oo00o._. = "";
				}
				return this.Oo00o._.;
			}
			set
			{
				this.Oo00o._. = value;
			}
		}

		// Token: 0x04001FBC RID: 8124
		private string <<EMPTY_NAME>>;
	}
}
