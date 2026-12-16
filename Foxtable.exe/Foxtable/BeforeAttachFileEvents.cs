using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200024C RID: 588
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("2209")]
	public class BeforeAttachFileEvents
	{
		// Token: 0x06001C3A RID: 7226 RVA: 0x000C4E24 File Offset: 0x000C3024
		public BeforeAttachFileEvents(DataTable A_0, DataRow A_1, DataCol A_2, string A_3, string A_4, string A_5)
		{
			if (A_4 == DBNull.Value)
			{
				A_4 = null;
			}
			this.O0oO.o. = A_0;
			this.O0oO.o. = A_1;
			this.O0oO.o. = A_2;
			this.o._ooOo_0o. = A_5;
			this.O0oO.o. = A_4;
			this.Oo_0O0.oOoOO_. = A_3;
		}

		/// <summary>
		/// 触发事件的DataTable
		/// </summary>
		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001C3B RID: 7227 RVA: 0x000C4E70 File Offset: 0x000C3070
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
		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06001C3C RID: 7228 RVA: 0x000C4E78 File Offset: 0x000C3078
		public DataRow DataRow
		{
			get
			{
				return this.O0oO.o.;
			}
		}

		/// <summary>
		/// 触发事件的DataCol
		/// </summary>
		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06001C3D RID: 7229 RVA: 0x000C4E80 File Offset: 0x000C3080
		public DataCol DataCol
		{
			get
			{
				return this.O0oO.o.;
			}
		}

		/// <summary>
		/// 指定存放文件的子目录
		/// </summary>
		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06001C3E RID: 7230 RVA: 0x000C4E88 File Offset: 0x000C3088
		// (set) Token: 0x06001C3F RID: 7231 RVA: 0x000C4E90 File Offset: 0x000C3090
		public string SubFolder
		{
			get
			{
				return this.o._ooOo_0o.;
			}
			set
			{
				this.o._ooOo_0o. = value;
			}
		}

		/// <summary>
		/// 获取要添加文件的来源目录
		/// </summary>
		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06001C40 RID: 7232 RVA: 0x000C4E99 File Offset: 0x000C3099
		public string SourceFolder
		{
			get
			{
				return this.Oo_0O0.oOoOO_.;
			}
		}

		/// <summary>
		/// 要添加文件的名称，你可以根据需要改名
		/// </summary>
		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06001C41 RID: 7233 RVA: 0x000C4EA1 File Offset: 0x000C30A1
		// (set) Token: 0x06001C42 RID: 7234 RVA: 0x000C4EA9 File Offset: 0x000C30A9
		public string FileName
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
		/// 是否取消此次添加
		/// </summary>
		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001C43 RID: 7235 RVA: 0x000C4EB2 File Offset: 0x000C30B2
		// (set) Token: 0x06001C44 RID: 7236 RVA: 0x000C4EBA File Offset: 0x000C30BA
		public bool Cancel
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
		/// 如果Table位于用户窗口中，可通过此属性获取Form对象
		/// </summary>
		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06001C45 RID: 7237 RVA: 0x000C4EC4 File Offset: 0x000C30C4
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

		// Token: 0x04000BEF RID: 3055
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000BF0 RID: 3056
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04000BF1 RID: 3057
		private DataCol <<EMPTY_NAME>>;

		// Token: 0x04000BF2 RID: 3058
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BF3 RID: 3059
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BF4 RID: 3060
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BF5 RID: 3061
		private bool <<EMPTY_NAME>>;
	}
}
