using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x0200048C RID: 1164
	[O000o00("RibbonCrossTableList")]
	internal class RibbonCrossTableList : RibbonItem
	{
		// Token: 0x06004F36 RID: 20278 RVA: 0x00238CCA File Offset: 0x00236ECA
		public RibbonCrossTableList(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001122 RID: 4386
		// (get) Token: 0x06004F37 RID: 20279 RVA: 0x00238CDB File Offset: 0x00236EDB
		// (set) Token: 0x06004F38 RID: 20280 RVA: 0x00238CF6 File Offset: 0x00236EF6
		[o_oo_oOo__(1.1)]
		[DisplayName("标题")]
		[Category("属性")]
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

		// Token: 0x04002061 RID: 8289
		private string <<EMPTY_NAME>>;
	}
}
