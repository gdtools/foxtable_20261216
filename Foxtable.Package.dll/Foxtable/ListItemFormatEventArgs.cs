using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003E2 RID: 994
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ListItemFormatEventArgs : ControlEventArgs
	{
		// Token: 0x06003F1D RID: 16157 RVA: 0x001B39BF File Offset: 0x001B1BBF
		public ListItemFormatEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, DataRowView A_2) : base(A_0, A_1)
		{
			this.O_OoO.O___. = A_2;
		}

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06003F1E RID: 16158 RVA: 0x001B39D0 File Offset: 0x001B1BD0
		// (set) Token: 0x06003F1F RID: 16159 RVA: 0x001B39D8 File Offset: 0x001B1BD8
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

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x06003F20 RID: 16160 RVA: 0x001B39E1 File Offset: 0x001B1BE1
		// (set) Token: 0x06003F21 RID: 16161 RVA: 0x001B39E9 File Offset: 0x001B1BE9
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

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x06003F22 RID: 16162 RVA: 0x001B39F2 File Offset: 0x001B1BF2
		public DataRow ListItem
		{
			get
			{
				return new DataRow(this.O_OoO.O___..Row);
			}
		}

		// Token: 0x0400199D RID: 6557
		private DataRowView <<EMPTY_NAME>>;

		// Token: 0x0400199E RID: 6558
		private string <<EMPTY_NAME>>;
	}
}
