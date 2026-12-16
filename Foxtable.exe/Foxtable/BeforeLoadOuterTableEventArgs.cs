using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020002F9 RID: 761
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("0670")]
	public class BeforeLoadOuterTableEventArgs
	{
		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x0600298C RID: 10636 RVA: 0x0012B140 File Offset: 0x00129340
		public UserInfo User
		{
			get
			{
				return this.O._000_OOO.;
			}
		}

		// Token: 0x0600298D RID: 10637 RVA: 0x0012B148 File Offset: 0x00129348
		public BeforeLoadOuterTableEventArgs(string A_0, string A_1, UserInfo A_2)
		{
			this.oo_o_O._o0_oo. = A_0;
			this.O._000_OOO. = A_1;
			this.O._000_OOO. = A_2;
		}

		/// <summary>
		/// 指定用于加载数据的Select语句
		/// </summary>
		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x0600298E RID: 10638 RVA: 0x0012B165 File Offset: 0x00129365
		// (set) Token: 0x0600298F RID: 10639 RVA: 0x0012B16D File Offset: 0x0012936D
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

		/// <summary>
		/// 正在加载的数据表名称
		/// </summary>
		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06002990 RID: 10640 RVA: 0x0012B176 File Offset: 0x00129376
		public string DataTableName
		{
			get
			{
				return this.oo_o_O._o0_oo.;
			}
		}

		/// <summary>
		/// 设置为True，将不加载此表
		/// </summary>
		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06002991 RID: 10641 RVA: 0x0012B17E File Offset: 0x0012937E
		// (set) Token: 0x06002992 RID: 10642 RVA: 0x0012B186 File Offset: 0x00129386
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

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06002993 RID: 10643 RVA: 0x0012B18F File Offset: 0x0012938F
		// (set) Token: 0x06002994 RID: 10644 RVA: 0x0012B197 File Offset: 0x00129397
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

		/// <summary>
		/// 设为True，关闭Foxtable的启动封面
		/// </summary>
		// Token: 0x170008E6 RID: 2278
		// (set) Token: 0x06002995 RID: 10645 RVA: 0x0012B1A0 File Offset: 0x001293A0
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

		// Token: 0x04001128 RID: 4392
		private string <<EMPTY_NAME>>;

		// Token: 0x04001129 RID: 4393
		private string <<EMPTY_NAME>>;

		// Token: 0x0400112A RID: 4394
		private UserInfo <<EMPTY_NAME>>;

		// Token: 0x0400112B RID: 4395
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400112C RID: 4396
		private bool <<EMPTY_NAME>>;
	}
}
