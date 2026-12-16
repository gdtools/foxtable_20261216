using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x02000488 RID: 1160
	[O000o00("RibbonMenuButton")]
	[o_00__("1105")]
	internal class RibbonMenuButton : RibbonDropDownItem
	{
		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x06004D2E RID: 19758 RVA: 0x002024B5 File Offset: 0x002006B5
		// (set) Token: 0x06004D2F RID: 19759 RVA: 0x002024D0 File Offset: 0x002006D0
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

		// Token: 0x06004D30 RID: 19760 RVA: 0x002024D9 File Offset: 0x002006D9
		public RibbonMenuButton(DataRow A_0) : base(A_0)
		{
			this.O0.0O_0o_o_O_. = true;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x06004D31 RID: 19761 RVA: 0x002024F1 File Offset: 0x002006F1
		// (set) Token: 0x06004D32 RID: 19762 RVA: 0x002024F9 File Offset: 0x002006F9
		[DisplayName("显示箭头")]
		[DefaultValue(true)]
		[o_oo_oOo__(1.2)]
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

		// Token: 0x04001FB8 RID: 8120
		private string <<EMPTY_NAME>>;

		// Token: 0x04001FB9 RID: 8121
		private bool <<EMPTY_NAME>>;
	}
}
