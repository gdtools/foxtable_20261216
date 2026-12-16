using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200019B RID: 411
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DrawListViewCellEventArgs : ControlEventArgs
	{
		// Token: 0x06001390 RID: 5008 RVA: 0x0007F028 File Offset: 0x0007D228
		public DrawListViewCellEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ListViewRow A_2, int A_3, int A_4, DrawListViewSubItemEventArgs A_5) : base(A_0, A_1)
		{
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x0007F032 File Offset: 0x0007D232
		public void DrawDefault()
		{
			this.OOO.o..DrawDefault = true;
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x0007F040 File Offset: 0x0007D240
		public void DrawText()
		{
			this.OOO.o..DrawText();
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x0007F04D File Offset: 0x0007D24D
		public void DrawBackGroud()
		{
			this.OOO.o..DrawBackground();
		}

		// Token: 0x040007B3 RID: 1971
		private ListViewRow <<EMPTY_NAME>>;

		// Token: 0x040007B4 RID: 1972
		private int <<EMPTY_NAME>>;

		// Token: 0x040007B5 RID: 1973
		private DrawListViewSubItemEventArgs <<EMPTY_NAME>>;
	}
}
