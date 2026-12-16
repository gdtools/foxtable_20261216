using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200030C RID: 780
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TableEventArgs
	{
		// Token: 0x06002A2C RID: 10796 RVA: 0x0012BEEE File Offset: 0x0012A0EE
		public TableEventArgs(Table A_0)
		{
			this.OOo_o.O0. = A_0;
		}

		/// <summary>
		/// 触发发事件的Table
		/// </summary>
		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06002A2D RID: 10797 RVA: 0x0012BEFD File Offset: 0x0012A0FD
		public Table Table
		{
			get
			{
				return this.OOo_o.O0.;
			}
		}

		/// <summary>
		/// 如果Table位于用户窗口中，可通过此属性获取Form对象
		/// </summary>
		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06002A2E RID: 10798 RVA: 0x0012BF05 File Offset: 0x0012A105
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04001174 RID: 4468
		private Table <<EMPTY_NAME>>;
	}
}
