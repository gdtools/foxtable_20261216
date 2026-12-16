using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000232 RID: 562
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MobilePhone
	{
		// Token: 0x06001A38 RID: 6712 RVA: 0x000A87B7 File Offset: 0x000A69B7
		public MobilePhone()
		{
			this.oOo0o_._O_0. = "";
			this.Oo._0Oo000oO__. = "";
			this.oo_O0.O. = "";
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001A39 RID: 6713 RVA: 0x000A87E0 File Offset: 0x000A69E0
		// (set) Token: 0x06001A3A RID: 6714 RVA: 0x000A87E8 File Offset: 0x000A69E8
		[DisplayName("标题")]
		[o_oo_oOo__(1.0)]
		public string SUB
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

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001A3B RID: 6715 RVA: 0x000A87F1 File Offset: 0x000A69F1
		// (set) Token: 0x06001A3C RID: 6716 RVA: 0x000A87F9 File Offset: 0x000A69F9
		[DisplayName("电话")]
		[o_oo_oOo__(2.0)]
		public string TEL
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

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001A3D RID: 6717 RVA: 0x000A8802 File Offset: 0x000A6A02
		// (set) Token: 0x06001A3E RID: 6718 RVA: 0x000A880A File Offset: 0x000A6A0A
		[o_oo_oOo__(3.0)]
		[DisplayName("手机")]
		public string M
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

		// Token: 0x04000B09 RID: 2825
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B0A RID: 2826
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B0B RID: 2827
		private string <<EMPTY_NAME>>;
	}
}
