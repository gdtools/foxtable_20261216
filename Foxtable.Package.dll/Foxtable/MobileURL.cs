using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000235 RID: 565
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MobileURL
	{
		// Token: 0x06001A49 RID: 6729 RVA: 0x000A8893 File Offset: 0x000A6A93
		public MobileURL()
		{
			this.O__.OO0. = "";
			this.OoO._Oo_. = "";
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001A4A RID: 6730 RVA: 0x000A88B1 File Offset: 0x000A6AB1
		// (set) Token: 0x06001A4B RID: 6731 RVA: 0x000A88B9 File Offset: 0x000A6AB9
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

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001A4C RID: 6732 RVA: 0x000A88C2 File Offset: 0x000A6AC2
		// (set) Token: 0x06001A4D RID: 6733 RVA: 0x000A88CA File Offset: 0x000A6ACA
		[o_oo_oOo__(2.0)]
		[DisplayName("网址")]
		public string URL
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

		// Token: 0x04000B10 RID: 2832
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B11 RID: 2833
		private string <<EMPTY_NAME>>;
	}
}
