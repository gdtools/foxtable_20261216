using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000488 RID: 1160
	[O000o00("RibbonSplitButton")]
	[o_00__("1107")]
	internal class RibbonSplitButton : RibbonDropDownItem
	{
		// Token: 0x06004F0F RID: 20239 RVA: 0x00238B26 File Offset: 0x00236D26
		public RibbonSplitButton(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001110 RID: 4368
		// (get) Token: 0x06004F10 RID: 20240 RVA: 0x00238B37 File Offset: 0x00236D37
		// (set) Token: 0x06004F11 RID: 20241 RVA: 0x00238B52 File Offset: 0x00236D52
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

		// Token: 0x17001111 RID: 4369
		// (get) Token: 0x06004F12 RID: 20242 RVA: 0x00238B5B File Offset: 0x00236D5B
		// (set) Token: 0x06004F13 RID: 20243 RVA: 0x00238B63 File Offset: 0x00236D63
		[Description("单击按钮后执行。")]
		[o_oo_oOo__(0.1)]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x04002052 RID: 8274
		private string <<EMPTY_NAME>>;

		// Token: 0x04002053 RID: 8275
		private EventString <<EMPTY_NAME>>;
	}
}
