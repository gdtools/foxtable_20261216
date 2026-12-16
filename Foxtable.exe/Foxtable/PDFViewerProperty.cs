using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000177 RID: 375
	internal class PDFViewerProperty : ControlPropertyBase
	{
		// Token: 0x060011E6 RID: 4582 RVA: 0x0007FFB0 File Offset: 0x0007E1B0
		public PDFViewerProperty(ControlHolder A_0) : base(A_0)
		{
			this.O0.o0o. = true;
			this.OO.0_O. = true;
			this.O.O0_oO0O_OO. = (o__o00_O)A_0.ChildControl;
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x060011E7 RID: 4583 RVA: 0x0007FFD8 File Offset: 0x0007E1D8
		// (set) Token: 0x060011E8 RID: 4584 RVA: 0x0007FFE0 File Offset: 0x0007E1E0
		[DefaultValue(true)]
		[Description("是否显示工具栏")]
		[Category("基本")]
		[DisplayName("显示工具栏")]
		[o_oo_oOo__(3.0)]
		public bool RibbonVisible
		{
			get
			{
				return this.O0.o0o.;
			}
			set
			{
				this.O0.o0o. = value;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x060011E9 RID: 4585 RVA: 0x0007FFE9 File Offset: 0x0007E1E9
		// (set) Token: 0x060011EA RID: 4586 RVA: 0x0007FFF1 File Offset: 0x0007E1F1
		[o_oo_oOo__(3.0)]
		[DisplayName("显示状态栏")]
		[DefaultValue(true)]
		[Description("是否显示状态栏")]
		[Category("基本")]
		public bool StatusBarVisible
		{
			get
			{
				return this.OO.0_O.;
			}
			set
			{
				this.OO.0_O. = value;
			}
		}

		// Token: 0x040006D5 RID: 1749
		private o__o00_O <<EMPTY_NAME>>;

		// Token: 0x040006D6 RID: 1750
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006D7 RID: 1751
		private bool <<EMPTY_NAME>>;
	}
}
