using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x0200048F RID: 1167
	[O000o00("RibbonTableViewList")]
	internal class RibbonTableViewList : RibbonItem
	{
		// Token: 0x06004D60 RID: 19808 RVA: 0x002026D1 File Offset: 0x002008D1
		public RibbonTableViewList(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001185 RID: 4485
		// (get) Token: 0x06004D61 RID: 19809 RVA: 0x002026E2 File Offset: 0x002008E2
		// (set) Token: 0x06004D62 RID: 19810 RVA: 0x002026FD File Offset: 0x002008FD
		[o_oo_oOo__(1.1)]
		[Category("属性")]
		[DisplayName("标题")]
		public string Text
		{
			get
			{
				if (this.Oo.ooo. == null)
				{
					this.Oo.ooo. = "";
				}
				return this.Oo.ooo.;
			}
			set
			{
				this.Oo.ooo. = value;
			}
		}

		// Token: 0x04001FC8 RID: 8136
		private string <<EMPTY_NAME>>;
	}
}
