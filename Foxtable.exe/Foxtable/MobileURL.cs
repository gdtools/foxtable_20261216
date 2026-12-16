using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000242 RID: 578
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MobileURL
	{
		// Token: 0x06001B98 RID: 7064 RVA: 0x000C0CBB File Offset: 0x000BEEBB
		public MobileURL()
		{
			this.O__.OO0. = "";
			this.OoO._Oo_. = "";
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001B99 RID: 7065 RVA: 0x000C0CD9 File Offset: 0x000BEED9
		// (set) Token: 0x06001B9A RID: 7066 RVA: 0x000C0CE1 File Offset: 0x000BEEE1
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

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001B9B RID: 7067 RVA: 0x000C0CEA File Offset: 0x000BEEEA
		// (set) Token: 0x06001B9C RID: 7068 RVA: 0x000C0CF2 File Offset: 0x000BEEF2
		[DisplayName("网址")]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x04000B9D RID: 2973
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B9E RID: 2974
		private string <<EMPTY_NAME>>;
	}
}
