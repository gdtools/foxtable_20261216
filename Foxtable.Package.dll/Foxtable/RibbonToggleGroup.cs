using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000491 RID: 1169
	[O000o00("RibbonToggleGroup")]
	[o_00__("1128")]
	internal class RibbonToggleGroup : RibbonItemContainer
	{
		// Token: 0x06004D6A RID: 19818 RVA: 0x00202751 File Offset: 0x00200951
		public RibbonToggleGroup(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x06004D6B RID: 19819 RVA: 0x00202762 File Offset: 0x00200962
		// (set) Token: 0x06004D6C RID: 19820 RVA: 0x0020276A File Offset: 0x0020096A
		[DefaultValue(false)]
		[o_oo_oOo__(1.2)]
		[Description("是否允许通过单击分组栏某一按钮，使其弹起。")]
		[Category("属性")]
		[DisplayName("可单击弹起")]
		public bool AllowAllButtonsUp
		{
			get
			{
				return this.o0oo0.0Oo__0_.;
			}
			set
			{
				this.o0oo0.0Oo__0_. = value;
			}
		}

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x06004D6D RID: 19821 RVA: 0x00202773 File Offset: 0x00200973
		// (set) Token: 0x06004D6E RID: 19822 RVA: 0x0020277B File Offset: 0x0020097B
		[Description("某一个状态按钮的状态改变后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.01)]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString PressedButtonChanged
		{
			get
			{
				return this.o0oo0.0Oo__0_.;
			}
			set
			{
				this.o0oo0.0Oo__0_. = value;
			}
		}

		// Token: 0x04001FCD RID: 8141
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001FCE RID: 8142
		private EventString <<EMPTY_NAME>>;
	}
}
