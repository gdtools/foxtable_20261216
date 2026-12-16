using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x0200043F RID: 1087
	internal class WebBrowserProperty : ControlPropertyBase
	{
		// Token: 0x060048F0 RID: 18672 RVA: 0x001F60F4 File Offset: 0x001F42F4
		public WebBrowserProperty(ControlHolder A_0) : base(A_0)
		{
			this.o0OO0o._0. = (o___o0_O)A_0.ChildControl;
		}

		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x060048F1 RID: 18673 RVA: 0x001F610E File Offset: 0x001F430E
		// (set) Token: 0x060048F2 RID: 18674 RVA: 0x001F6116 File Offset: 0x001F4316
		[DefaultValue(2)]
		[DisplayName("地址")]
		[Category("基本")]
		[o_oo_oOo__(2.1)]
		[MergableProperty(true)]
		public string Address
		{
			get
			{
				return this.o0OO0o._0.;
			}
			set
			{
				this.o0OO0o._0. = value;
			}
		}

		// Token: 0x04001D8E RID: 7566
		private o___o0_O <<EMPTY_NAME>>;

		// Token: 0x04001D8F RID: 7567
		private string <<EMPTY_NAME>>;
	}
}
