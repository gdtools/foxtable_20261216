using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x0200049E RID: 1182
	[O000o00("RibbbonSubtotalModeList")]
	internal class RibbonSubtotalModeList : RibbonItem
	{
		// Token: 0x06004FFA RID: 20474 RVA: 0x0023956D File Offset: 0x0023776D
		public RibbonSubtotalModeList(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x06004FFB RID: 20475 RVA: 0x0023957E File Offset: 0x0023777E
		// (set) Token: 0x06004FFC RID: 20476 RVA: 0x00239599 File Offset: 0x00237799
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

		// Token: 0x040020AC RID: 8364
		private string <<EMPTY_NAME>>;
	}
}
