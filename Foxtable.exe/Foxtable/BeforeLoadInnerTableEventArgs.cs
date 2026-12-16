using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020002F8 RID: 760
	[o_00__("0669")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class BeforeLoadInnerTableEventArgs
	{
		// Token: 0x06002980 RID: 10624 RVA: 0x0012B08F File Offset: 0x0012928F
		public BeforeLoadInnerTableEventArgs(string A_0, string A_1, string A_2, UserInfo A_3)
		{
			this.OoOOoO0o__.O. = A_0;
			this.oO_.0. = A_1;
			this.O00.0. = A_2;
			this.O._000_OOO. = A_3;
		}

		/// <summary>
		/// 触发事件的DataTable
		/// </summary>
		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06002981 RID: 10625 RVA: 0x0012B0B4 File Offset: 0x001292B4
		public string DataTableName
		{
			get
			{
				string result;
				if (this.OoOOoO0o__.O..StartsWith("~TMPCLP"))
				{
					result = this.OoOOoO0o__.O..Substring(7);
				}
				else
				{
					result = this.OoOOoO0o__.O.;
				}
				return result;
			}
		}

		/// <summary>
		/// 指定加载的字段(列)，不同字段用逗号分割
		/// </summary>
		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06002982 RID: 10626 RVA: 0x0012B0EA File Offset: 0x001292EA
		// (set) Token: 0x06002983 RID: 10627 RVA: 0x0012B0F2 File Offset: 0x001292F2
		public string Fields
		{
			get
			{
				return this.oO_.0.;
			}
			set
			{
				this.oO_.0. = value;
			}
		}

		/// <summary>
		/// 设置过滤条件，只加载符合此条件的数据
		/// </summary>
		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06002984 RID: 10628 RVA: 0x0012B0FB File Offset: 0x001292FB
		// (set) Token: 0x06002985 RID: 10629 RVA: 0x0012B103 File Offset: 0x00129303
		public string Filter
		{
			get
			{
				return this.O00.0.;
			}
			set
			{
				this.O00.0. = value;
			}
		}

		/// <summary>
		/// 登录用户
		/// </summary>
		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06002986 RID: 10630 RVA: 0x0012B10C File Offset: 0x0012930C
		public UserInfo User
		{
			get
			{
				return this.O._000_OOO.;
			}
		}

		/// <summary>
		/// 直接指定用于加载数据的Select语句
		/// </summary>
		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06002987 RID: 10631 RVA: 0x0012B114 File Offset: 0x00129314
		// (set) Token: 0x06002988 RID: 10632 RVA: 0x0012B11C File Offset: 0x0012931C
		public string SelectString
		{
			get
			{
				return this.O.o__oO.;
			}
			set
			{
				this.O.o__oO. = value;
			}
		}

		/// <summary>
		/// 设置为True，将不加载此表
		/// </summary>
		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06002989 RID: 10633 RVA: 0x0012B125 File Offset: 0x00129325
		// (set) Token: 0x0600298A RID: 10634 RVA: 0x0012B12D File Offset: 0x0012932D
		public bool Cancel
		{
			get
			{
				return this.OoOOoO0o__.O.;
			}
			set
			{
				this.OoOOoO0o__.O. = value;
			}
		}

		/// <summary>
		/// 设为True，关闭Foxtable的启动封面
		/// </summary>
		// Token: 0x170008E0 RID: 2272
		// (set) Token: 0x0600298B RID: 10635 RVA: 0x0012B136 File Offset: 0x00129336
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

		// Token: 0x04001122 RID: 4386
		private string <<EMPTY_NAME>>;

		// Token: 0x04001123 RID: 4387
		private string <<EMPTY_NAME>>;

		// Token: 0x04001124 RID: 4388
		private string <<EMPTY_NAME>>;

		// Token: 0x04001125 RID: 4389
		private UserInfo <<EMPTY_NAME>>;

		// Token: 0x04001126 RID: 4390
		private string <<EMPTY_NAME>>;

		// Token: 0x04001127 RID: 4391
		private bool <<EMPTY_NAME>>;
	}
}
