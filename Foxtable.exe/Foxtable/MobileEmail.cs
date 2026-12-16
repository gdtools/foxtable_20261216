using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x0200023E RID: 574
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MobileEmail
	{
		// Token: 0x06001B80 RID: 7040 RVA: 0x000C0B83 File Offset: 0x000BED83
		public MobileEmail()
		{
			this.oOo0o_._O_0. = "";
			this.Oo._0Oo000oO__. = "";
			this.oo_O0.O. = "";
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001B81 RID: 7041 RVA: 0x000C0BAC File Offset: 0x000BEDAC
		// (set) Token: 0x06001B82 RID: 7042 RVA: 0x000C0BB4 File Offset: 0x000BEDB4
		[DisplayName("邮件地址")]
		[o_oo_oOo__(1.0)]
		public string TO
		{
			get
			{
				return this.oOo0o_._O_0.;
			}
			set
			{
				this.oOo0o_._O_0. = value;
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001B83 RID: 7043 RVA: 0x000C0BBD File Offset: 0x000BEDBD
		// (set) Token: 0x06001B84 RID: 7044 RVA: 0x000C0BC5 File Offset: 0x000BEDC5
		[o_oo_oOo__(2.0)]
		[DisplayName("邮件标题")]
		public string SUB
		{
			get
			{
				return this.Oo._0Oo000oO__.;
			}
			set
			{
				this.Oo._0Oo000oO__. = value;
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001B85 RID: 7045 RVA: 0x000C0BCE File Offset: 0x000BEDCE
		// (set) Token: 0x06001B86 RID: 7046 RVA: 0x000C0BD6 File Offset: 0x000BEDD6
		[o_oo_oOo__(3.0)]
		[DisplayName("邮件正文")]
		public string TXT
		{
			get
			{
				return this.oo_O0.O.;
			}
			set
			{
				this.oo_O0.O. = value;
			}
		}

		// Token: 0x04000B93 RID: 2963
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B94 RID: 2964
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B95 RID: 2965
		private string <<EMPTY_NAME>>;
	}
}
