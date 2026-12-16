using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000252 RID: 594
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class LoadEventArgs
	{
		// Token: 0x06001C63 RID: 7267 RVA: 0x000C50B7 File Offset: 0x000C32B7
		public LoadEventArgs(DataTable A_0)
		{
			this.O.O0OOO_. = A_0;
		}

		/// <summary>
		/// 触发事件的DataTable
		/// </summary>
		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06001C64 RID: 7268 RVA: 0x000C50C6 File Offset: 0x000C32C6
		// (set) Token: 0x06001C65 RID: 7269 RVA: 0x000C50CE File Offset: 0x000C32CE
		public DataTable DataTable
		{
			get
			{
				return this.O.O0OOO_.;
			}
			set
			{
				this.O.O0OOO_. = value;
			}
		}

		/// <summary>
		/// 如果设置为True，将取消本次加载
		/// </summary>
		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06001C66 RID: 7270 RVA: 0x000C50D7 File Offset: 0x000C32D7
		// (set) Token: 0x06001C67 RID: 7271 RVA: 0x000C50DF File Offset: 0x000C32DF
		public bool Cancel
		{
			get
			{
				return this.O.O0OOO_.;
			}
			set
			{
				this.O.O0OOO_. = value;
			}
		}

		/// <summary>
		/// 如果Table位于用户窗口中，可通过此属性获取Form对象
		/// </summary>
		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001C68 RID: 7272 RVA: 0x000C50E8 File Offset: 0x000C32E8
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

		// Token: 0x04000C04 RID: 3076
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000C05 RID: 3077
		private bool <<EMPTY_NAME>>;
	}
}
