using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003F2 RID: 1010
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ListItemFormatEventArgs : ControlEventArgs
	{
		// Token: 0x0600418A RID: 16778 RVA: 0x001D8F4B File Offset: 0x001D714B
		public ListItemFormatEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, DataRowView A_2) : base(A_0, A_1)
		{
			this.O_OoO.O___. = A_2;
		}

		/// <summary>
		/// 列表项目准备显示的内容
		/// </summary>
		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x0600418B RID: 16779 RVA: 0x001D8F5C File Offset: 0x001D715C
		// (set) Token: 0x0600418C RID: 16780 RVA: 0x001D8F64 File Offset: 0x001D7164
		public string Value
		{
			get
			{
				return this.O_OoO.O___.;
			}
			set
			{
				this.O_OoO.O___. = value;
			}
		}

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x0600418D RID: 16781 RVA: 0x001D8F6D File Offset: 0x001D716D
		// (set) Token: 0x0600418E RID: 16782 RVA: 0x001D8F75 File Offset: 0x001D7175
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Text
		{
			get
			{
				return this.O_OoO.O___.;
			}
			set
			{
				this.O_OoO.O___. = value;
			}
		}

		/// <summary>
		/// 准备显示的行，DataRow类型
		/// </summary>
		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x0600418F RID: 16783 RVA: 0x001D8F7E File Offset: 0x001D717E
		public DataRow ListItem
		{
			get
			{
				return new DataRow(this.O_OoO.O___..Row);
			}
		}

		// Token: 0x04001A6D RID: 6765
		private DataRowView <<EMPTY_NAME>>;

		// Token: 0x04001A6E RID: 6766
		private string <<EMPTY_NAME>>;
	}
}
