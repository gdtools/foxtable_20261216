using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200019F RID: 415
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ListViewRowEventArgs : ControlEventArgs
	{
		// Token: 0x060013AC RID: 5036 RVA: 0x0007F1F1 File Offset: 0x0007D3F1
		public ListViewRowEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ListViewRow A_2, int A_3) : base(A_0, A_1)
		{
			this.O_.ooO0oOoO_O. = A_2;
			this.O_.ooO0oOoO_O. = A_3;
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x060013AD RID: 5037 RVA: 0x0007F20A File Offset: 0x0007D40A
		public ListViewRow Row
		{
			get
			{
				return this.O_.ooO0oOoO_O.;
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x060013AE RID: 5038 RVA: 0x0007F212 File Offset: 0x0007D412
		public int Index
		{
			get
			{
				return this.O_.ooO0oOoO_O.;
			}
		}

		// Token: 0x040007BF RID: 1983
		private ListViewRow <<EMPTY_NAME>>;

		// Token: 0x040007C0 RID: 1984
		private int <<EMPTY_NAME>>;

		// Token: 0x040007C1 RID: 1985
		private bool <<EMPTY_NAME>>;
	}
}
