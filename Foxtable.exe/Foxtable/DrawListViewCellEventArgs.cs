using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020001A8 RID: 424
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DrawListViewCellEventArgs : ControlEventArgs
	{
		// Token: 0x060014DF RID: 5343 RVA: 0x00097450 File Offset: 0x00095650
		public DrawListViewCellEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ListViewRow A_2, int A_3, int A_4, DrawListViewSubItemEventArgs A_5) : base(A_0, A_1)
		{
		}

		// Token: 0x060014E0 RID: 5344 RVA: 0x0009745A File Offset: 0x0009565A
		public void DrawDefault()
		{
			this.OOO.o..DrawDefault = true;
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x00097468 File Offset: 0x00095668
		public void DrawText()
		{
			this.OOO.o..DrawText();
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x00097475 File Offset: 0x00095675
		public void DrawBackGroud()
		{
			this.OOO.o..DrawBackground();
		}

		// Token: 0x04000840 RID: 2112
		private ListViewRow <<EMPTY_NAME>>;

		// Token: 0x04000841 RID: 2113
		private int <<EMPTY_NAME>>;

		// Token: 0x04000842 RID: 2114
		private DrawListViewSubItemEventArgs <<EMPTY_NAME>>;
	}
}
