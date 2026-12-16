using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x0200049C RID: 1180
	[o_00__("1095")]
	internal class RibbonQat : RibbonItemContainer
	{
		// Token: 0x06004FEF RID: 20463 RVA: 0x0023950F File Offset: 0x0023770F
		public RibbonQat(DataRow A_0) : base(A_0)
		{
			base.Name = "快速访问栏";
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x06004FF0 RID: 20464 RVA: 0x0023952C File Offset: 0x0023772C
		[Browsable(false)]
		public new string Name
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x06004FF1 RID: 20465 RVA: 0x0023953C File Offset: 0x0023773C
		// (set) Token: 0x06004FF2 RID: 20466 RVA: 0x00239544 File Offset: 0x00237744
		[Description("快速访问菜单是否位于Ribbon的下方。")]
		[o_oo_oOo__(100.0)]
		[Category("属性")]
		[DisplayName("处于下端")]
		public bool BelowRibbon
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

		// Token: 0x040020AB RID: 8363
		private bool <<EMPTY_NAME>>;
	}
}
