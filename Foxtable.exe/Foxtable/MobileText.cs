using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000241 RID: 577
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MobileText
	{
		// Token: 0x06001B93 RID: 7059 RVA: 0x000C0C7B File Offset: 0x000BEE7B
		public MobileText()
		{
			this.O__.OO0. = "";
			this.OoO._Oo_. = "";
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001B94 RID: 7060 RVA: 0x000C0C99 File Offset: 0x000BEE99
		// (set) Token: 0x06001B95 RID: 7061 RVA: 0x000C0CA1 File Offset: 0x000BEEA1
		[DisplayName("标题")]
		[o_oo_oOo__(1.0)]
		public string SUB
		{
			get
			{
				return this.O__.OO0.;
			}
			set
			{
				this.O__.OO0. = value;
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001B96 RID: 7062 RVA: 0x000C0CAA File Offset: 0x000BEEAA
		// (set) Token: 0x06001B97 RID: 7063 RVA: 0x000C0CB2 File Offset: 0x000BEEB2
		[o_oo_oOo__(2.0)]
		[DisplayName("正文")]
		public string TXT
		{
			get
			{
				return this.OoO._Oo_.;
			}
			set
			{
				this.OoO._Oo_. = value;
			}
		}

		// Token: 0x04000B9B RID: 2971
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B9C RID: 2972
		private string <<EMPTY_NAME>>;
	}
}
