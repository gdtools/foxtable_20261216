using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x0200016A RID: 362
	internal class PDFViewerProperty : ControlPropertyBase
	{
		// Token: 0x060010E0 RID: 4320 RVA: 0x0006AB7C File Offset: 0x00068D7C
		public PDFViewerProperty(ControlHolder A_0) : base(A_0)
		{
			this.O0.o0o. = true;
			this.OO.0_O. = true;
			this.O.O0_oO0O_OO. = (o__o00_O)A_0.ChildControl;
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x060010E1 RID: 4321 RVA: 0x0006ABA4 File Offset: 0x00068DA4
		// (set) Token: 0x060010E2 RID: 4322 RVA: 0x0006ABAC File Offset: 0x00068DAC
		[Category("基本")]
		[DisplayName("显示工具栏")]
		[DefaultValue(true)]
		[o_oo_oOo__(3.0)]
		[Description("是否显示工具栏")]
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

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x060010E3 RID: 4323 RVA: 0x0006ABB5 File Offset: 0x00068DB5
		// (set) Token: 0x060010E4 RID: 4324 RVA: 0x0006ABBD File Offset: 0x00068DBD
		[Description("是否显示状态栏")]
		[Category("基本")]
		[DisplayName("显示状态栏")]
		[DefaultValue(true)]
		[o_oo_oOo__(3.0)]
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

		// Token: 0x04000661 RID: 1633
		private o__o00_O <<EMPTY_NAME>>;

		// Token: 0x04000662 RID: 1634
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000663 RID: 1635
		private bool <<EMPTY_NAME>>;
	}
}
