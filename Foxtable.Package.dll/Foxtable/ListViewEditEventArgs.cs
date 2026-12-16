using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200019E RID: 414
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ListViewEditEventArgs : ListViewRowEventArgs
	{
		// Token: 0x060013AA RID: 5034 RVA: 0x0007F1D0 File Offset: 0x0007D3D0
		public ListViewEditEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ListViewRow A_2, string A_3) : base(A_0, A_1, A_2, A_2.Index)
		{
			this.OOO0o0o0__O.o. = A_3;
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x060013AB RID: 5035 RVA: 0x0007F1E9 File Offset: 0x0007D3E9
		public string NewText
		{
			get
			{
				return this.OOO0o0o0__O.o.;
			}
		}

		// Token: 0x040007BE RID: 1982
		private string <<EMPTY_NAME>>;
	}
}
