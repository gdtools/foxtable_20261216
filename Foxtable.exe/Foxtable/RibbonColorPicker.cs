using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000487 RID: 1159
	[o_00__("1122")]
	[O000o00("RibbonColorPicker")]
	internal class RibbonColorPicker : RibbonSplitButton
	{
		// Token: 0x06004F08 RID: 20232 RVA: 0x00238AE3 File Offset: 0x00236CE3
		public RibbonColorPicker(DataRow A_0) : base(A_0)
		{
			this.O_0O_oOOo.0_o. = Color.Red;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700110D RID: 4365
		// (get) Token: 0x06004F09 RID: 20233 RVA: 0x00238AFF File Offset: 0x00236CFF
		// (set) Token: 0x06004F0A RID: 20234 RVA: 0x00238B07 File Offset: 0x00236D07
		[DisplayName("颜色")]
		[o_oo_oOo__(1.2)]
		[Category("属性")]
		[DefaultValue(-65536)]
		public Color Color
		{
			get
			{
				return this.O_0O_oOOo.0_o.;
			}
			set
			{
				this.O_0O_oOOo.0_o. = value;
			}
		}

		// Token: 0x1700110E RID: 4366
		// (get) Token: 0x06004F0B RID: 20235 RVA: 0x00238B10 File Offset: 0x00236D10
		// (set) Token: 0x06004F0C RID: 20236 RVA: 0x00238B18 File Offset: 0x00236D18
		[o_oo_oOo__(0.1)]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("选择不同颜色后执行。")]
		[Category("事件")]
		public EventString SelectedColorChanged
		{
			get
			{
				return this.O_0O_oOOo.0_o.;
			}
			set
			{
				this.O_0O_oOOo.0_o. = value;
			}
		}

		// Token: 0x1700110F RID: 4367
		// (get) Token: 0x06004F0D RID: 20237 RVA: 0x00238B21 File Offset: 0x00236D21
		// (set) Token: 0x06004F0E RID: 20238 RVA: 0x00238B24 File Offset: 0x00236D24
		[Browsable(false)]
		public new Hashtable Items
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x04002050 RID: 8272
		private Color <<EMPTY_NAME>>;

		// Token: 0x04002051 RID: 8273
		private EventString <<EMPTY_NAME>>;
	}
}
