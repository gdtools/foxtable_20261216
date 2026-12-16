using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000231 RID: 561
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MobileEmail
	{
		// Token: 0x06001A31 RID: 6705 RVA: 0x000A875B File Offset: 0x000A695B
		public MobileEmail()
		{
			this.oOo0o_._O_0. = "";
			this.Oo._0Oo000oO__. = "";
			this.oo_O0.O. = "";
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001A32 RID: 6706 RVA: 0x000A8784 File Offset: 0x000A6984
		// (set) Token: 0x06001A33 RID: 6707 RVA: 0x000A878C File Offset: 0x000A698C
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

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001A34 RID: 6708 RVA: 0x000A8795 File Offset: 0x000A6995
		// (set) Token: 0x06001A35 RID: 6709 RVA: 0x000A879D File Offset: 0x000A699D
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

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001A36 RID: 6710 RVA: 0x000A87A6 File Offset: 0x000A69A6
		// (set) Token: 0x06001A37 RID: 6711 RVA: 0x000A87AE File Offset: 0x000A69AE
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

		// Token: 0x04000B06 RID: 2822
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B07 RID: 2823
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B08 RID: 2824
		private string <<EMPTY_NAME>>;
	}
}
