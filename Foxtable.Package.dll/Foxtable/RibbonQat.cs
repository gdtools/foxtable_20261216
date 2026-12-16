using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x0200048A RID: 1162
	[o_00__("1095")]
	internal class RibbonQat : RibbonItemContainer
	{
		// Token: 0x06004D36 RID: 19766 RVA: 0x00202537 File Offset: 0x00200737
		public RibbonQat(DataRow A_0) : base(A_0)
		{
			base.Name = "快速访问栏";
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x06004D37 RID: 19767 RVA: 0x00202554 File Offset: 0x00200754
		[Browsable(false)]
		public new string Name
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x06004D38 RID: 19768 RVA: 0x00202564 File Offset: 0x00200764
		// (set) Token: 0x06004D39 RID: 19769 RVA: 0x0020256C File Offset: 0x0020076C
		[Category("属性")]
		[o_oo_oOo__(100.0)]
		[DisplayName("处于下端")]
		[Description("快速访问菜单是否位于Ribbon的下方。")]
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

		// Token: 0x04001FBB RID: 8123
		private bool <<EMPTY_NAME>>;
	}
}
