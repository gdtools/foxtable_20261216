using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200024B RID: 587
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("2638")]
	public class BeforeAddFileEventArgs
	{
		// Token: 0x06001C2F RID: 7215 RVA: 0x000C4D5A File Offset: 0x000C2F5A
		public BeforeAddFileEventArgs(DataTable A_0, DataRow A_1, DataCol A_2)
		{
			this.O0oO.o. = A_0;
			this.O_.O0O0O. = A_1;
			this.O_.O0O0O. = A_2;
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x000C4D77 File Offset: 0x000C2F77
		public BeforeAddFileEventArgs(DataTable A_0, DataRow A_1, DataCol A_2, bool A_3)
		{
			this.O0oO.o. = A_0;
			this.O_.O0O0O. = A_1;
			this.O_.O0O0O. = A_2;
			this.o._ooOo_0o. = A_3;
		}

		/// <summary>
		/// 触发事件的DataTable
		/// </summary>
		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06001C31 RID: 7217 RVA: 0x000C4D9C File Offset: 0x000C2F9C
		public DataTable DataTable
		{
			get
			{
				return this.O0oO.o.;
			}
		}

		/// <summary>
		/// 触发事件的DataRow
		/// </summary>
		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06001C32 RID: 7218 RVA: 0x000C4DA4 File Offset: 0x000C2FA4
		public DataRow DataRow
		{
			get
			{
				return this.O_.O0O0O.;
			}
		}

		/// <summary>
		/// 触发事件的DataCol
		/// </summary>
		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06001C33 RID: 7219 RVA: 0x000C4DAC File Offset: 0x000C2FAC
		public DataCol DataCol
		{
			get
			{
				return this.O_.O0O0O.;
			}
		}

		/// <summary>
		/// 用于设置打开文件对话框的初始目录
		/// </summary>
		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06001C34 RID: 7220 RVA: 0x000C4DB4 File Offset: 0x000C2FB4
		// (set) Token: 0x06001C35 RID: 7221 RVA: 0x000C4DBC File Offset: 0x000C2FBC
		public string Path
		{
			get
			{
				return this.O0oO.o.;
			}
			set
			{
				this.O0oO.o. = value;
			}
		}

		/// <summary>
		/// 是否是添加目录
		/// </summary>
		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06001C36 RID: 7222 RVA: 0x000C4DC5 File Offset: 0x000C2FC5
		public bool IsDir
		{
			get
			{
				return this.o._ooOo_0o.;
			}
		}

		/// <summary>
		/// 是否取消此次添加操作
		/// </summary>
		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06001C37 RID: 7223 RVA: 0x000C4DCD File Offset: 0x000C2FCD
		// (set) Token: 0x06001C38 RID: 7224 RVA: 0x000C4DD5 File Offset: 0x000C2FD5
		public bool Cancel
		{
			get
			{
				return this.O_.O0O0O.;
			}
			set
			{
				this.O_.O0O0O. = value;
			}
		}

		/// <summary>
		/// 如果Table位于用户窗口中，可通过此属性获取Form对象
		/// </summary>
		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001C39 RID: 7225 RVA: 0x000C4DE0 File Offset: 0x000C2FE0
		public Form Form
		{
			get
			{
				Form result;
				if (OO_00oOO.Tables.get_Contains(this.DataTable.Name))
				{
					result = OO_00oOO.Tables[this.DataTable.Name].Form;
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x04000BE9 RID: 3049
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000BEA RID: 3050
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04000BEB RID: 3051
		private DataCol <<EMPTY_NAME>>;

		// Token: 0x04000BEC RID: 3052
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BED RID: 3053
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000BEE RID: 3054
		private bool <<EMPTY_NAME>>;
	}
}
