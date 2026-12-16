using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000257 RID: 599
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class SortEventArgs
	{
		// Token: 0x06001C7E RID: 7294 RVA: 0x000C523E File Offset: 0x000C343E
		public SortEventArgs(Table A_0, string A_1)
		{
			this.OO.__o_O_o0. = A_0;
			this.OO.__o_O_o0. = A_1;
		}

		/// <summary>
		/// 触发发事件的Table
		/// </summary>
		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06001C7F RID: 7295 RVA: 0x000C5254 File Offset: 0x000C3454
		public Table Table
		{
			get
			{
				return this.OO.__o_O_o0.;
			}
		}

		/// <summary>
		/// 返回或设置新的排序字段
		/// </summary>
		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06001C80 RID: 7296 RVA: 0x000C525C File Offset: 0x000C345C
		// (set) Token: 0x06001C81 RID: 7297 RVA: 0x000C5264 File Offset: 0x000C3464
		public string Sort
		{
			get
			{
				return this.OO.__o_O_o0.;
			}
			set
			{
				this.OO.__o_O_o0. = value;
			}
		}

		/// <summary>
		/// 如果设为True，可取消本次排序
		/// </summary>
		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001C82 RID: 7298 RVA: 0x000C526D File Offset: 0x000C346D
		// (set) Token: 0x06001C83 RID: 7299 RVA: 0x000C5275 File Offset: 0x000C3475
		public bool Cancel
		{
			get
			{
				return this.OO.__o_O_o0.;
			}
			set
			{
				this.OO.__o_O_o0. = value;
			}
		}

		/// <summary>
		/// 如果Table位于用户窗口中，可通过此属性获取Form对象
		/// </summary>
		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06001C84 RID: 7300 RVA: 0x000C527E File Offset: 0x000C347E
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04000C14 RID: 3092
		private Table <<EMPTY_NAME>>;

		// Token: 0x04000C15 RID: 3093
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C16 RID: 3094
		private bool <<EMPTY_NAME>>;
	}
}
