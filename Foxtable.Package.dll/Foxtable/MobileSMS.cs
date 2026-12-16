using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000233 RID: 563
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MobileSMS
	{
		// Token: 0x06001A3F RID: 6719 RVA: 0x000A8813 File Offset: 0x000A6A13
		public MobileSMS()
		{
			this.oOo0o_._O_0. = "";
			this.Oo._0Oo000oO__. = "";
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06001A40 RID: 6720 RVA: 0x000A8831 File Offset: 0x000A6A31
		// (set) Token: 0x06001A41 RID: 6721 RVA: 0x000A8839 File Offset: 0x000A6A39
		[o_oo_oOo__(1.0)]
		[DisplayName("手机号码")]
		public string SM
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

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001A42 RID: 6722 RVA: 0x000A8842 File Offset: 0x000A6A42
		// (set) Token: 0x06001A43 RID: 6723 RVA: 0x000A884A File Offset: 0x000A6A4A
		[DisplayName("短信正文")]
		[o_oo_oOo__(2.0)]
		public string TXT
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

		// Token: 0x04000B0C RID: 2828
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B0D RID: 2829
		private string <<EMPTY_NAME>>;
	}
}
