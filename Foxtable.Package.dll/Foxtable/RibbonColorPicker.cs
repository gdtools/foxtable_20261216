using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000475 RID: 1141
	[O000o00("RibbonColorPicker")]
	[o_00__("1122")]
	internal class RibbonColorPicker : RibbonSplitButton
	{
		// Token: 0x06004C4F RID: 19535 RVA: 0x00201B09 File Offset: 0x001FFD09
		public RibbonColorPicker(DataRow A_0) : base(A_0)
		{
			this.O_0O_oOOo.0_o. = Color.Red;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001108 RID: 4360
		// (get) Token: 0x06004C50 RID: 19536 RVA: 0x00201B25 File Offset: 0x001FFD25
		// (set) Token: 0x06004C51 RID: 19537 RVA: 0x00201B2D File Offset: 0x001FFD2D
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

		// Token: 0x17001109 RID: 4361
		// (get) Token: 0x06004C52 RID: 19538 RVA: 0x00201B36 File Offset: 0x001FFD36
		// (set) Token: 0x06004C53 RID: 19539 RVA: 0x00201B3E File Offset: 0x001FFD3E
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[Description("选择不同颜色后执行。")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.1)]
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

		// Token: 0x1700110A RID: 4362
		// (get) Token: 0x06004C54 RID: 19540 RVA: 0x00201B47 File Offset: 0x001FFD47
		// (set) Token: 0x06004C55 RID: 19541 RVA: 0x00201B4A File Offset: 0x001FFD4A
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

		// Token: 0x04001F60 RID: 8032
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001F61 RID: 8033
		private EventString <<EMPTY_NAME>>;
	}
}
