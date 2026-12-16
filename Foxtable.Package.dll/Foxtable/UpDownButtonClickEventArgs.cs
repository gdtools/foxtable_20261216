using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002AC RID: 684
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class UpDownButtonClickEventArgs : ControlEventArgs
	{
		// Token: 0x0600240E RID: 9230 RVA: 0x000FAB81 File Offset: 0x000F8D81
		public UpDownButtonClickEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, int A_2) : base(A_0, A_1)
		{
			this.oOoo0oOOo_._Oo. = A_2;
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x0600240F RID: 9231 RVA: 0x000FAB92 File Offset: 0x000F8D92
		public int Direction
		{
			get
			{
				return this.oOoo0oOOo_._Oo.;
			}
		}

		// Token: 0x04000EF1 RID: 3825
		private int <<EMPTY_NAME>>;
	}
}
