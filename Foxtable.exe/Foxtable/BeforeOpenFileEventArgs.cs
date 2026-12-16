using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200024E RID: 590
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("2637")]
	public class BeforeOpenFileEventArgs
	{
		// Token: 0x06001C4B RID: 7243 RVA: 0x000C4F32 File Offset: 0x000C3132
		public BeforeOpenFileEventArgs(DataTable A_0, DataRow A_1, DataCol A_2, string A_3, bool A_4)
		{
			if (A_3 == DBNull.Value)
			{
				A_3 = null;
			}
			this.oO_O_O.0. = A_0;
			this.oO_O_O.0. = A_1;
			this.oO_O_O.0. = A_2;
			this.oO_O_O.0. = A_3;
			this.o.oOooooo. = A_4;
		}

		/// <summary>
		/// 触发事件的DataTable
		/// </summary>
		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06001C4C RID: 7244 RVA: 0x000C4F6B File Offset: 0x000C316B
		public DataTable DataTable
		{
			get
			{
				return this.oO_O_O.0.;
			}
		}

		/// <summary>
		/// 触发事件的DataRow
		/// </summary>
		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001C4D RID: 7245 RVA: 0x000C4F73 File Offset: 0x000C3173
		public DataRow DataRow
		{
			get
			{
				return this.oO_O_O.0.;
			}
		}

		/// <summary>
		/// 触发事件的DataCol
		/// </summary>
		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001C4E RID: 7246 RVA: 0x000C4F7B File Offset: 0x000C317B
		public DataCol DataCol
		{
			get
			{
				return this.oO_O_O.0.;
			}
		}

		/// <summary>
		/// 返回或设置即将打开的文件
		/// </summary>
		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06001C4F RID: 7247 RVA: 0x000C4F83 File Offset: 0x000C3183
		// (set) Token: 0x06001C50 RID: 7248 RVA: 0x000C4F8B File Offset: 0x000C318B
		public string FileName
		{
			get
			{
				return this.oO_O_O.0.;
			}
			set
			{
				this.oO_O_O.0. = value;
			}
		}

		/// <summary>
		/// 是否取消此次打开操作
		/// </summary>
		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001C51 RID: 7249 RVA: 0x000C4F94 File Offset: 0x000C3194
		// (set) Token: 0x06001C52 RID: 7250 RVA: 0x000C4F9C File Offset: 0x000C319C
		public bool Cancel
		{
			get
			{
				return this.oO_O_O.0.;
			}
			set
			{
				this.oO_O_O.0. = value;
			}
		}

		/// <summary>
		/// 是否自动更新附件，仅在使用FTP管理远程文件的时候有效
		/// </summary>
		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06001C53 RID: 7251 RVA: 0x000C4FA5 File Offset: 0x000C31A5
		// (set) Token: 0x06001C54 RID: 7252 RVA: 0x000C4FAD File Offset: 0x000C31AD
		public bool AutoUpdate
		{
			get
			{
				return this.o.oOooooo.;
			}
			set
			{
				this.o.oOooooo. = value;
			}
		}

		/// <summary>
		/// 如果Table位于用户窗口中，可通过此属性获取Form对象
		/// </summary>
		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06001C55 RID: 7253 RVA: 0x000C4FB8 File Offset: 0x000C31B8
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

		// Token: 0x04000BF8 RID: 3064
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000BF9 RID: 3065
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04000BFA RID: 3066
		private DataCol <<EMPTY_NAME>>;

		// Token: 0x04000BFB RID: 3067
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BFC RID: 3068
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000BFD RID: 3069
		private bool <<EMPTY_NAME>>;
	}
}
