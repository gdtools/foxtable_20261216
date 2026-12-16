using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x02000495 RID: 1173
	[O000o00("RibbonWindowList")]
	internal class RibbonWindowList : RibbonItem
	{
		// Token: 0x06004D89 RID: 19849 RVA: 0x002028A8 File Offset: 0x00200AA8
		public RibbonWindowList(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x06004D8A RID: 19850 RVA: 0x002028B9 File Offset: 0x00200AB9
		// (set) Token: 0x06004D8B RID: 19851 RVA: 0x002028D4 File Offset: 0x00200AD4
		[o_oo_oOo__(1.1)]
		[DisplayName("标题")]
		[Category("属性")]
		public string Text
		{
			get
			{
				if (this.OO_O_0o0.O0_0_. == null)
				{
					this.OO_O_0o0.O0_0_. = "";
				}
				return this.OO_O_0o0.O0_0_.;
			}
			set
			{
				this.OO_O_0o0.O0_0_. = value;
			}
		}

		// Token: 0x04001FD6 RID: 8150
		private string <<EMPTY_NAME>>;
	}
}
