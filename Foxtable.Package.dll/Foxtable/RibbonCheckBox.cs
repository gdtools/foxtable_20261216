using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000473 RID: 1139
	[o_00__("1118")]
	[O000o00("RibbonCheckBox")]
	internal class RibbonCheckBox : RibbonButton
	{
		// Token: 0x06004C45 RID: 19525 RVA: 0x00201A9C File Offset: 0x001FFC9C
		public RibbonCheckBox(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001104 RID: 4356
		// (get) Token: 0x06004C46 RID: 19526 RVA: 0x00201AAD File Offset: 0x001FFCAD
		// (set) Token: 0x06004C47 RID: 19527 RVA: 0x00201AB5 File Offset: 0x001FFCB5
		[o_oo_oOo__(1.2)]
		[DisplayName("选中")]
		[DefaultValue(false)]
		[Category("属性")]
		public bool Checked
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

		// Token: 0x17001105 RID: 4357
		// (get) Token: 0x06004C48 RID: 19528 RVA: 0x00201ABE File Offset: 0x001FFCBE
		// (set) Token: 0x06004C49 RID: 19529 RVA: 0x00201AC6 File Offset: 0x001FFCC6
		[Category("事件")]
		[o_oo_oOo__(1.1)]
		[Description("选中状态改变后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString CheckedChanged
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

		// Token: 0x17001106 RID: 4358
		// (get) Token: 0x06004C4A RID: 19530 RVA: 0x00201ACF File Offset: 0x001FFCCF
		// (set) Token: 0x06004C4B RID: 19531 RVA: 0x00201AD2 File Offset: 0x001FFCD2
		[Browsable(false)]
		public new string LargeImage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x04001F5D RID: 8029
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F5E RID: 8030
		private EventString <<EMPTY_NAME>>;
	}
}
