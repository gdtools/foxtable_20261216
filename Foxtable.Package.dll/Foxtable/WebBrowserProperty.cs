using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x0200042F RID: 1071
	internal class WebBrowserProperty : ControlPropertyBase
	{
		// Token: 0x06004641 RID: 17985 RVA: 0x001C6408 File Offset: 0x001C4608
		public WebBrowserProperty(ControlHolder A_0) : base(A_0)
		{
			this.o0OO0o._0. = (o___o0_O)A_0.ChildControl;
		}

		// Token: 0x1700104D RID: 4173
		// (get) Token: 0x06004642 RID: 17986 RVA: 0x001C6422 File Offset: 0x001C4622
		// (set) Token: 0x06004643 RID: 17987 RVA: 0x001C642A File Offset: 0x001C462A
		[o_oo_oOo__(2.1)]
		[DisplayName("地址")]
		[MergableProperty(true)]
		[Category("基本")]
		[DefaultValue(2)]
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

		// Token: 0x04001CB9 RID: 7353
		private o___o0_O <<EMPTY_NAME>>;

		// Token: 0x04001CBA RID: 7354
		private string <<EMPTY_NAME>>;
	}
}
