using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000250 RID: 592
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FilterEventArgs
	{
		// Token: 0x06001C58 RID: 7256 RVA: 0x000C5013 File Offset: 0x000C3213
		public FilterEventArgs(Table A_0, string A_1)
		{
			this.Oo_0_o__.o_oo_. = A_0;
			this.Oo_0_o__.o_oo_. = A_1;
		}

		/// <summary>
		/// 触发事件的Table
		/// </summary>
		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06001C59 RID: 7257 RVA: 0x000C5029 File Offset: 0x000C3229
		public Table Table
		{
			get
			{
				return this.Oo_0_o__.o_oo_.;
			}
		}

		/// <summary>
		/// 返回或设置筛选条件
		/// </summary>
		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06001C5A RID: 7258 RVA: 0x000C5031 File Offset: 0x000C3231
		// (set) Token: 0x06001C5B RID: 7259 RVA: 0x000C5039 File Offset: 0x000C3239
		public string Filter
		{
			get
			{
				return this.Oo_0_o__.o_oo_.;
			}
			set
			{
				this.Oo_0_o__.o_oo_. = value;
			}
		}

		/// <summary>
		/// 如果设为True，取消本次筛选
		/// </summary>
		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001C5C RID: 7260 RVA: 0x000C5042 File Offset: 0x000C3242
		// (set) Token: 0x06001C5D RID: 7261 RVA: 0x000C504A File Offset: 0x000C324A
		public bool Cancel
		{
			get
			{
				return this.Oo_0_o__.o_oo_.;
			}
			set
			{
				this.Oo_0_o__.o_oo_. = value;
			}
		}

		/// <summary>
		/// 如果Table位于用户窗口中，可通过此属性获取Form对象
		/// </summary>
		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001C5E RID: 7262 RVA: 0x000C5053 File Offset: 0x000C3253
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04000BFF RID: 3071
		private Table <<EMPTY_NAME>>;

		// Token: 0x04000C00 RID: 3072
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C01 RID: 3073
		private bool <<EMPTY_NAME>>;
	}
}
