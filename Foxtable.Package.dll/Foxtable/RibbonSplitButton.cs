using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000476 RID: 1142
	[O000o00("RibbonSplitButton")]
	[o_00__("1107")]
	internal class RibbonSplitButton : RibbonDropDownItem
	{
		// Token: 0x06004C56 RID: 19542 RVA: 0x00201B4C File Offset: 0x001FFD4C
		public RibbonSplitButton(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700110B RID: 4363
		// (get) Token: 0x06004C57 RID: 19543 RVA: 0x00201B5D File Offset: 0x001FFD5D
		// (set) Token: 0x06004C58 RID: 19544 RVA: 0x00201B78 File Offset: 0x001FFD78
		[DisplayName("标题")]
		[o_oo_oOo__(1.1)]
		[Category("属性")]
		public string Text
		{
			get
			{
				if (this.O0O.O__00__Oo0. == null)
				{
					this.O0O.O__00__Oo0. = "";
				}
				return this.O0O.O__00__Oo0.;
			}
			set
			{
				this.O0O.O__00__Oo0. = value;
			}
		}

		// Token: 0x1700110C RID: 4364
		// (get) Token: 0x06004C59 RID: 19545 RVA: 0x00201B81 File Offset: 0x001FFD81
		// (set) Token: 0x06004C5A RID: 19546 RVA: 0x00201B89 File Offset: 0x001FFD89
		[o_oo_oOo__(0.1)]
		[Description("单击按钮后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString Click
		{
			get
			{
				return this.O0O.O__00__Oo0.;
			}
			set
			{
				this.O0O.O__00__Oo0. = value;
			}
		}

		// Token: 0x04001F62 RID: 8034
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F63 RID: 8035
		private EventString <<EMPTY_NAME>>;
	}
}
