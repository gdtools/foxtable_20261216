using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000234 RID: 564
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MobileText
	{
		// Token: 0x06001A44 RID: 6724 RVA: 0x000A8853 File Offset: 0x000A6A53
		public MobileText()
		{
			this.O__.OO0. = "";
			this.OoO._Oo_. = "";
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001A45 RID: 6725 RVA: 0x000A8871 File Offset: 0x000A6A71
		// (set) Token: 0x06001A46 RID: 6726 RVA: 0x000A8879 File Offset: 0x000A6A79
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

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001A47 RID: 6727 RVA: 0x000A8882 File Offset: 0x000A6A82
		// (set) Token: 0x06001A48 RID: 6728 RVA: 0x000A888A File Offset: 0x000A6A8A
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

		// Token: 0x04000B0E RID: 2830
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B0F RID: 2831
		private string <<EMPTY_NAME>>;
	}
}
