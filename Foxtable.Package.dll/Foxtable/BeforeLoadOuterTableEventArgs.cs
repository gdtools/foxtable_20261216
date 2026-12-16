using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020002EA RID: 746
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("0670")]
	public class BeforeLoadOuterTableEventArgs
	{
		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x0600276D RID: 10093 RVA: 0x0010BC9C File Offset: 0x00109E9C
		public UserInfo User
		{
			get
			{
				return this.O._000_OOO.;
			}
		}

		// Token: 0x0600276E RID: 10094 RVA: 0x0010BCA4 File Offset: 0x00109EA4
		public BeforeLoadOuterTableEventArgs(string A_0, string A_1, UserInfo A_2)
		{
			this.oo_o_O._o0_oo. = A_0;
			this.O._000_OOO. = A_1;
			this.O._000_OOO. = A_2;
		}

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x0600276F RID: 10095 RVA: 0x0010BCC1 File Offset: 0x00109EC1
		// (set) Token: 0x06002770 RID: 10096 RVA: 0x0010BCC9 File Offset: 0x00109EC9
		public string SelectString
		{
			get
			{
				return this.O._000_OOO.;
			}
			set
			{
				this.O._000_OOO. = value;
			}
		}

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06002771 RID: 10097 RVA: 0x0010BCD2 File Offset: 0x00109ED2
		public string DataTableName
		{
			get
			{
				return this.oo_o_O._o0_oo.;
			}
		}

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06002772 RID: 10098 RVA: 0x0010BCDA File Offset: 0x00109EDA
		// (set) Token: 0x06002773 RID: 10099 RVA: 0x0010BCE2 File Offset: 0x00109EE2
		public bool Cancel
		{
			get
			{
				return this.O._000_OOO.;
			}
			set
			{
				this.O._000_OOO. = value;
			}
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06002774 RID: 10100 RVA: 0x0010BCEB File Offset: 0x00109EEB
		// (set) Token: 0x06002775 RID: 10101 RVA: 0x0010BCF3 File Offset: 0x00109EF3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool DataServer
		{
			get
			{
				return this.oo_o_O._o0_oo.;
			}
			set
			{
				this.oo_o_O._o0_oo. = value;
			}
		}

		// Token: 0x170008E1 RID: 2273
		// (set) Token: 0x06002776 RID: 10102 RVA: 0x0010BCFC File Offset: 0x00109EFC
		public bool HideSplashForm
		{
			set
			{
				if (value)
				{
					OO_00oOO.CloseSplashForm();
				}
			}
		}

		// Token: 0x04001058 RID: 4184
		private string <<EMPTY_NAME>>;

		// Token: 0x04001059 RID: 4185
		private string <<EMPTY_NAME>>;

		// Token: 0x0400105A RID: 4186
		private UserInfo <<EMPTY_NAME>>;

		// Token: 0x0400105B RID: 4187
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400105C RID: 4188
		private bool <<EMPTY_NAME>>;
	}
}
