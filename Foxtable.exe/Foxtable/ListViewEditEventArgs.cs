using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020001AB RID: 427
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ListViewEditEventArgs : ListViewRowEventArgs
	{
		// Token: 0x060014F9 RID: 5369 RVA: 0x000975F8 File Offset: 0x000957F8
		public ListViewEditEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ListViewRow A_2, string A_3) : base(A_0, A_1, A_2, A_2.Index)
		{
			this.OOO0o0o0__O.o. = A_3;
		}

		/// <summary>
		/// 编辑后的标题内容
		/// </summary>
		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x060014FA RID: 5370 RVA: 0x00097611 File Offset: 0x00095811
		public string NewText
		{
			get
			{
				return this.OOO0o0o0__O.o.;
			}
		}

		// Token: 0x0400084B RID: 2123
		private string <<EMPTY_NAME>>;
	}
}
