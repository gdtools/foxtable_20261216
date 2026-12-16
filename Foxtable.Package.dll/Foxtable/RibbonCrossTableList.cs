using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x0200047A RID: 1146
	[O000o00("RibbonCrossTableList")]
	internal class RibbonCrossTableList : RibbonItem
	{
		// Token: 0x06004C7D RID: 19581 RVA: 0x00201CF0 File Offset: 0x001FFEF0
		public RibbonCrossTableList(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700111D RID: 4381
		// (get) Token: 0x06004C7E RID: 19582 RVA: 0x00201D01 File Offset: 0x001FFF01
		// (set) Token: 0x06004C7F RID: 19583 RVA: 0x00201D1C File Offset: 0x001FFF1C
		[o_oo_oOo__(1.1)]
		[Category("属性")]
		[DisplayName("标题")]
		public string Text
		{
			get
			{
				if (this.ooooOo._000O. == null)
				{
					this.ooooOo._000O. = "";
				}
				return this.ooooOo._000O.;
			}
			set
			{
				this.ooooOo._000O. = value;
			}
		}

		// Token: 0x04001F71 RID: 8049
		private string <<EMPTY_NAME>>;
	}
}
