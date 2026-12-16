using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020001AC RID: 428
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ListViewRowEventArgs : ControlEventArgs
	{
		// Token: 0x060014FB RID: 5371 RVA: 0x00097619 File Offset: 0x00095819
		public ListViewRowEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ListViewRow A_2, int A_3) : base(A_0, A_1)
		{
			this.O_.ooO0oOoO_O. = A_2;
			this.O_.ooO0oOoO_O. = A_3;
		}

		/// <summary>
		/// 触发事件的行
		/// </summary>
		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x060014FC RID: 5372 RVA: 0x00097632 File Offset: 0x00095832
		public ListViewRow Row
		{
			get
			{
				return this.O_.ooO0oOoO_O.;
			}
		}

		/// <summary>
		/// 行位置
		/// </summary>
		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x060014FD RID: 5373 RVA: 0x0009763A File Offset: 0x0009583A
		public int Index
		{
			get
			{
				return this.O_.ooO0oOoO_O.;
			}
		}

		// Token: 0x0400084C RID: 2124
		private ListViewRow <<EMPTY_NAME>>;

		// Token: 0x0400084D RID: 2125
		private int <<EMPTY_NAME>>;

		// Token: 0x0400084E RID: 2126
		private bool <<EMPTY_NAME>>;
	}
}
