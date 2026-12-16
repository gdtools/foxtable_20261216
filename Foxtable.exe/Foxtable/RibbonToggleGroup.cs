using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x020004A3 RID: 1187
	[o_00__("1128")]
	[O000o00("RibbonToggleGroup")]
	internal class RibbonToggleGroup : RibbonItemContainer
	{
		// Token: 0x06005023 RID: 20515 RVA: 0x00239729 File Offset: 0x00237929
		public RibbonToggleGroup(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700118E RID: 4494
		// (get) Token: 0x06005024 RID: 20516 RVA: 0x0023973A File Offset: 0x0023793A
		// (set) Token: 0x06005025 RID: 20517 RVA: 0x00239742 File Offset: 0x00237942
		[DisplayName("可单击弹起")]
		[o_oo_oOo__(1.2)]
		[Category("属性")]
		[Description("是否允许通过单击分组栏某一按钮，使其弹起。")]
		[DefaultValue(false)]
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

		// Token: 0x1700118F RID: 4495
		// (get) Token: 0x06005026 RID: 20518 RVA: 0x0023974B File Offset: 0x0023794B
		// (set) Token: 0x06005027 RID: 20519 RVA: 0x00239753 File Offset: 0x00237953
		[Category("事件")]
		[o_oo_oOo__(0.01)]
		[Description("某一个状态按钮的状态改变后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x040020BD RID: 8381
		private bool <<EMPTY_NAME>>;

		// Token: 0x040020BE RID: 8382
		private EventString <<EMPTY_NAME>>;
	}
}
