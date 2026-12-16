using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x0200049A RID: 1178
	[O000o00("RibbonMenuButton")]
	[o_00__("1105")]
	internal class RibbonMenuButton : RibbonDropDownItem
	{
		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x06004FE7 RID: 20455 RVA: 0x0023948D File Offset: 0x0023768D
		// (set) Token: 0x06004FE8 RID: 20456 RVA: 0x002394A8 File Offset: 0x002376A8
		[o_oo_oOo__(1.1)]
		[Category("属性")]
		[DisplayName("标题")]
		public string Text
		{
			get
			{
				if (this.O0.0O_0o_o_O_. == null)
				{
					this.O0.0O_0o_o_O_. = "";
				}
				return this.O0.0O_0o_o_O_.;
			}
			set
			{
				this.O0.0O_0o_o_O_. = value;
			}
		}

		// Token: 0x06004FE9 RID: 20457 RVA: 0x002394B1 File Offset: 0x002376B1
		public RibbonMenuButton(DataRow A_0) : base(A_0)
		{
			this.O0.0O_0o_o_O_. = true;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x06004FEA RID: 20458 RVA: 0x002394C9 File Offset: 0x002376C9
		// (set) Token: 0x06004FEB RID: 20459 RVA: 0x002394D1 File Offset: 0x002376D1
		[o_oo_oOo__(1.2)]
		[DisplayName("显示箭头")]
		[DefaultValue(true)]
		[Category("属性")]
		public bool ArrowVisible
		{
			get
			{
				return this.O0.0O_0o_o_O_.;
			}
			set
			{
				this.O0.0O_0o_o_O_. = value;
			}
		}

		// Token: 0x040020A8 RID: 8360
		private string <<EMPTY_NAME>>;

		// Token: 0x040020A9 RID: 8361
		private bool <<EMPTY_NAME>>;
	}
}
